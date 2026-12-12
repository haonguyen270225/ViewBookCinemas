
import ExcelJS from "exceljs";

const CHART_COLORS = [
    "#6558D3",
    "#2695D6",
    "#20A77A",
    "#E5A13B",
    "#D66C8B",
    "#7D8BA5"
];

const CHART_TYPE_LABELS = {
    text: "Văn bản",
    bar: "Biểu đồ cột",
    line: "Biểu đồ đường",
    pie: "Biểu đồ quạt"
};

const formatDateTime = (value) => {
    if (!value) return "";

    const date = new Date(value);

    if (Number.isNaN(date.getTime())) return "";

    return date.toLocaleString("vi-VN", {
        day: "2-digit",
        month: "2-digit",
        year: "numeric",
        hour: "2-digit",
        minute: "2-digit",
        hour12: false
    });
};

const formatPrice = (value) =>
    new Intl.NumberFormat("vi-VN").format(Number(value) || 0);

const getPaymentMethod = (payment, labels) =>
    labels[payment.paymentMethod] ||
    payment.paymentMethod ||
    "";

const getPaymentStatus = (payment, labels) =>
    labels[payment.paymentStatus] ||
    payment.paymentStatus ||
    "";

// =====================================================
// 1. TẠO BIỂU ĐỒ ẢNH ĐỂ CHÈN VÀO EXCEL
// =====================================================

const drawChart = (items, type, title) =>
    new Promise((resolve, reject) => {
        if (type === "text") {
            resolve(null);
            return;
        }

        const canvas = document.createElement("canvas");

        canvas.width = 1000;
        canvas.height = 480;

        const ctx = canvas.getContext("2d");

        if (!ctx) {
            reject(new Error("Không thể tạo biểu đồ Excel."));
            return;
        }

        ctx.fillStyle = "#FFFFFF";
        ctx.fillRect(0, 0, canvas.width, canvas.height);

        ctx.fillStyle = "#263047";
        ctx.font = "bold 25px Arial";
        ctx.fillText(title, 35, 45);

        if (!items.length) {
            ctx.font = "20px Arial";
            ctx.fillText("Không có dữ liệu", 35, 100);

            resolve(canvas.toDataURL("image/png"));
            return;
        }

        const values = items.map(
            (item) => Number(item.value) || 0
        );

        const maxValue = Math.max(...values, 1);

        const total = values.reduce(
            (sum, value) => sum + value,
            0
        );

        // Biểu đồ cột
        if (type === "bar") {
            const rowHeight = Math.min(
                65,
                360 / items.length
            );

            items.forEach((item, index) => {
                const value = Number(item.value) || 0;
                const y = 90 + index * rowHeight;

                const barWidth =
                    (value / maxValue) * 600;

                ctx.fillStyle = "#536078";
                ctx.font = "17px Arial";

                ctx.fillText(
                    String(item.label).slice(0, 25),
                    35,
                    y + 22
                );

                ctx.fillStyle = "#6558D3";

                ctx.fillRect(
                    330,
                    y,
                    Math.max(barWidth, 2),
                    25
                );

                ctx.fillStyle = "#263047";
                ctx.fillText(
                    formatPrice(value) + " VND",
                    Math.min(345 + barWidth, 850),
                    y + 20
                );
            });
        }

        // Biểu đồ đường
        if (type === "line") {
            const points = items.map((item, index) => ({
                x:
                    items.length === 1
                        ? 500
                        : 70 + (index * 850) / (items.length - 1),

                y:
                    390 -
                    ((Number(item.value) || 0) / maxValue) * 290
            }));

            ctx.strokeStyle = "#6558D3";
            ctx.lineWidth = 5;
            ctx.beginPath();

            points.forEach((point, index) => {
                if (index === 0) {
                    ctx.moveTo(point.x, point.y);
                } else {
                    ctx.lineTo(point.x, point.y);
                }
            });

            ctx.stroke();

            points.forEach((point, index) => {
                ctx.fillStyle = "#6558D3";
                ctx.beginPath();

                ctx.arc(
                    point.x,
                    point.y,
                    7,
                    0,
                    Math.PI * 2
                );

                ctx.fill();

                ctx.fillStyle = "#263047";
                ctx.font = "14px Arial";

                ctx.fillText(
                    String(items[index].label).slice(0, 12),
                    point.x - 30,
                    430
                );
            });
        }

        // Biểu đồ quạt
        if (type === "pie") {
            let startAngle = -Math.PI / 2;

            items.forEach((item, index) => {
                const value = Number(item.value) || 0;

                const angle =
                    total > 0
                        ? (value / total) * Math.PI * 2
                        : 0;

                ctx.beginPath();
                ctx.moveTo(270, 260);

                ctx.arc(
                    270,
                    260,
                    175,
                    startAngle,
                    startAngle + angle
                );

                ctx.closePath();

                ctx.fillStyle =
                    CHART_COLORS[index % CHART_COLORS.length];

                ctx.fill();

                startAngle += angle;

                const legendY = 115 + index * 52;

                ctx.fillRect(
                    540,
                    legendY - 15,
                    20,
                    20
                );

                ctx.fillStyle = "#263047";
                ctx.font = "17px Arial";

                ctx.fillText(
                    `${item.label}: ${formatPrice(value)} VND`,
                    575,
                    legendY
                );
            });
        }

        resolve(canvas.toDataURL("image/png"));
    });

// =====================================================
// 2. ĐỊNH DẠNG TIÊU ĐỀ
// =====================================================

const styleTitle = (cell, size = 14) => {
    cell.font = {
        bold: true,
        size,
        color: { argb: "FF6558D3" }
    };

    cell.alignment = {
        vertical: "middle"
    };
};

// =====================================================
// 3. TẠO EXCEL TABLE
// =====================================================

const addExcelTable = (
    worksheet,
    {
        name,
        ref,
        columns,
        rows
    }
) => {
    const safeRows = rows.length
        ? rows
        : [columns.map(() => "Không có dữ liệu")];

    worksheet.addTable({
        name,
        ref,
        headerRow: true,
        totalsRow: false,

        style: {
            theme: "TableStyleMedium2",
            showRowStripes: true,
            showColumnStripes: false
        },

        columns: columns.map((column) => ({
            name: column,
            filterButton: true
        })),

        rows: safeRows
    });
};

// =====================================================
// 4. ĐỊNH DẠNG CỘT TIỀN
// =====================================================

const formatMoneyColumn = (
    worksheet,
    column,
    startRow,
    endRow
) => {
    for (let row = startRow; row <= endRow; row += 1) {
        worksheet.getCell(row, column).numFmt =
            '#,##0 "₫"';
    }
};

// =====================================================
// 5. TẠO SHEET THỐNG KÊ
// =====================================================

const createStatisticsSheet = async ({
    workbook,
    report,
    chartTypes,
    fromDate,
    toDate
}) => {
    const worksheet = workbook.addWorksheet("ThongKe");

    worksheet.properties.defaultRowHeight = 21;

    worksheet.columns = [
        { width: 24 },
        { width: 25 },
        { width: 24 },
        { width: 25 },
        { width: 5 },
        { width: 20 },
        { width: 20 },
        { width: 20 },
        { width: 20 },
        { width: 20 },
        { width: 20 },
        { width: 20 }
    ];

    // Tiêu đề báo cáo
    worksheet.mergeCells("A1:L1");

    worksheet.getCell("A1").value =
        "BÁO CÁO THỐNG KÊ VIEWBOOKCINEMAS";

    styleTitle(worksheet.getCell("A1"), 18);

    worksheet.getCell("A1").alignment = {
        horizontal: "center",
        vertical: "middle"
    };

    worksheet.getRow(1).height = 35;

    worksheet.mergeCells("A2:L2");

    worksheet.getCell("A2").value =
        `Thời gian: ${fromDate || "Tất cả"} đến ${toDate || "Hiện tại"}`;

    worksheet.getCell("A2").font = {
        italic: true,
        color: { argb: "FF666666" }
    };

    worksheet.mergeCells("A3:L3");

    worksheet.getCell("A3").value =
        `Ngày xuất báo cáo: ${formatDateTime(new Date())}`;

    worksheet.getCell("A3").font = {
        italic: true,
        color: { argb: "FF666666" }
    };

    const summary = report.summary || {};

    // -------------------------------------------------
    // BẢNG 1: TỔNG QUAN
    // -------------------------------------------------

    worksheet.getCell("A5").value = "1. TỔNG QUAN";
    styleTitle(worksheet.getCell("A5"), 14);

    const summaryRows = [
        ["Doanh thu đơn chưa hủy", Number(summary.activeOrderRevenue) || 0],
        ["Tổng giao dịch", Number(summary.totalTransactions) || 0],
        ["Giao dịch thành công", Number(summary.successful) || 0],
        ["Giao dịch thất bại", Number(summary.failed) || 0],
        ["Giao dịch đang xử lý", Number(summary.pending) || 0],
        ["Vé đã bán", Number(summary.ticketsSold) || 0],
        ["Đơn đã hủy", Number(summary.cancelledBookings) || 0],
        ["Giá trị đã thanh toán của đơn hủy", Number(summary.cancelledPaidAmount) || 0],
        ["Tổng doanh thu giao dịch thành công", Number(summary.grossRevenue) || 0]
    ];

    addExcelTable(worksheet, {
        name: "BangTongQuan",
        ref: "A6",
        columns: ["Chỉ số", "Giá trị"],
        rows: summaryRows
    });

    formatMoneyColumn(worksheet, 2, 7, 7);
    formatMoneyColumn(worksheet, 2, 13, 13);
    formatMoneyColumn(worksheet, 2, 14, 14);

    // -------------------------------------------------
    // CẤU HÌNH 4 BẢNG THỐNG KÊ
    // -------------------------------------------------

    const chartGroups = [
        {
            name: "DoanhThuTheoThoiGian",
            title: "2. DOANH THU THEO THỜI GIAN",
            chartTitle: "Biểu đồ giao dịch thành công",
            type: chartTypes.revenue || "text",

            items: (report.revenueTrend || []).map((item) => ({
                label: item.label,
                value: Number(item.revenue) || 0
            }))
        },
        {
            name: "PhuongThucThanhToan",
            title: "3. PHƯƠNG THỨC THANH TOÁN",
            chartTitle: "Phương thức thanh toán",
            type: chartTypes.method || "text",

            items: (report.methodBreakdown || []).map((item) => ({
                label: item.label,
                value: Number(item.revenue) || 0
            }))
        },
        {
            name: "TopPhim",
            title: "4. TOP PHIM THEO DOANH THU",
            chartTitle: "Top phim theo doanh thu",
            type: chartTypes.movies || "text",

            items: (report.topMovies || []).map((item) => ({
                label: item.name,
                value: Number(item.revenue) || 0
            }))
        },
        {
            name: "TopRap",
            title: "5. TOP RẠP THEO DOANH THU",
            chartTitle: "Top rạp theo doanh thu",
            type: chartTypes.cinemas || "text",

            items: (report.topCinemas || []).map((item) => ({
                label: item.name,
                value: Number(item.revenue) || 0
            }))
        }
    ];

    let currentRow = 17;

    // -------------------------------------------------
    // TẠO BẢNG VÀ BIỂU ĐỒ
    // -------------------------------------------------

    for (const group of chartGroups) {
        worksheet.getCell(`A${currentRow}`).value =
            group.title;

        styleTitle(
            worksheet.getCell(`A${currentRow}`),
            14
        );

        worksheet.getCell(`A${currentRow + 1}`).value =
            `Kiểu hiển thị: ${
                CHART_TYPE_LABELS[group.type] || "Văn bản"
            }`;

        worksheet.getCell(`A${currentRow + 1}`).font = {
            italic: true,
            color: { argb: "FF666666" }
        };

        const tableStartRow = currentRow + 2;

        addExcelTable(worksheet, {
            name: group.name,
            ref: `A${tableStartRow}`,
            columns: ["STT", "Tên thống kê", "Doanh thu (VND)"],

            rows: group.items.length
                ? group.items.map((item, index) => [
                    index + 1,
                    item.label || "Chưa xác định",
                    item.value
                ])
                : [["", "Không có dữ liệu", 0]]
        });

        const dataStartRow = tableStartRow + 1;
        const dataEndRow = tableStartRow + group.items.length;

        if (group.items.length) {
            formatMoneyColumn(
                worksheet,
                3,
                dataStartRow,
                dataEndRow
            );
        }

        // Chèn ảnh biểu đồ nếu người dùng chọn biểu đồ.
        if (group.type !== "text") {
            const imageData = await drawChart(
                group.items,
                group.type,
                group.chartTitle
            );

            if (imageData) {
                const imageId = workbook.addImage({
                    base64: imageData.split(",")[1],
                    extension: "png"
                });

                worksheet.addImage(imageId, {
                    tl: {
                        col: 5,
                        row: currentRow
                    },

                    ext: {
                        width: 650,
                        height: 300
                    }
                });
            }
        }

        // Chừa khoảng trống giữa các nhóm.
        currentRow += Math.max(
            group.items.length + 7,
            13
        );
    }

    // -------------------------------------------------
    // BẢNG GIAO DỊCH GẦN ĐÂY
    // -------------------------------------------------

    currentRow += 2;

    worksheet.getCell(`A${currentRow}`).value =
        "6. GIAO DỊCH GẦN ĐÂY";

    styleTitle(
        worksheet.getCell(`A${currentRow}`),
        14
    );

    currentRow += 1;

    const recentTransactions = report.recentTransactions || [];

    addExcelTable(worksheet, {
        name: "GiaoDichGanDay",
        ref: `A${currentRow}`,

        columns: [
            "Mã giao dịch",
            "Mã đặt vé",
            "Phim",
            "Rạp",
            "Ngày thanh toán",
            "Phương thức",
            "Giá trị (VND)",
            "Trạng thái giao dịch",
            "Trạng thái đơn"
        ],

        rows: recentTransactions.length
            ? recentTransactions.map((payment) => [
                payment.paymentCode || "",
                payment.bookingCode || "",
                payment.movie?.title || "",
                payment.cinema?.name || "",
                formatDateTime(payment.paymentDate),
                payment.paymentMethod || "",
                Number(payment.amount) || 0,
                payment.paymentStatus || "",
                payment.bookingStatus || ""
            ])
            : [["", "", "Không có dữ liệu", "", "", "", 0, "", ""]]
    });

    // Định dạng bảng giao dịch gần đây.
    if (recentTransactions.length) {
        formatMoneyColumn(
            worksheet,
            7,
            currentRow + 1,
            currentRow + recentTransactions.length
        );
    }

    worksheet.views = [
        {
            state: "frozen",
            ySplit: 5
        }
    ];

    return worksheet;
};

// =====================================================
// 6. TẠO SHEET TOÀN BỘ GIAO DỊCH
// =====================================================

const createTransactionSheet = ({
    workbook,
    report,
    paymentMethodLabels,
    paymentStatusLabels
}) => {
    const worksheet = workbook.addWorksheet("GiaoDich");

    worksheet.columns = [
        { header: "Mã giao dịch", key: "paymentCode", width: 28 },
        { header: "Mã đặt vé", key: "bookingCode", width: 28 },
        { header: "Phim", key: "movie", width: 32 },
        { header: "Rạp", key: "cinema", width: 32 },
        { header: "Ngày thanh toán", key: "date", width: 24 },
        { header: "Phương thức", key: "method", width: 22 },
        { header: "Trạng thái giao dịch", key: "status", width: 22 },
        { header: "Giá trị (VND)", key: "amount", width: 22 },
        { header: "Trạng thái đơn", key: "bookingStatus", width: 22 }
    ];

    const transactions = report.allTransactions || [];

    transactions.forEach((payment) => {
        worksheet.addRow({
            paymentCode: payment.paymentCode || "",
            bookingCode: payment.bookingCode || "",
            movie: payment.movie?.title || "",
            cinema: payment.cinema?.name || "",
            date: formatDateTime(payment.paymentDate),

            method: getPaymentMethod(
                payment,
                paymentMethodLabels
            ),

            status: getPaymentStatus(
                payment,
                paymentStatusLabels
            ),

            amount: Number(payment.amount) || 0,
            bookingStatus: payment.bookingStatus || ""
        });
    });

    // Định dạng tiêu đề.
    const header = worksheet.getRow(1);

    header.font = {
        bold: true,
        color: { argb: "FFFFFFFF" }
    };

    header.fill = {
        type: "pattern",
        pattern: "solid",
        fgColor: { argb: "FF6558D3" }
    };

    header.alignment = {
        horizontal: "center",
        vertical: "middle"
    };

    header.height = 28;

    worksheet.views = [
        {
            state: "frozen",
            ySplit: 1
        }
    ];

    if (transactions.length) {
        worksheet.autoFilter = {
            from: "A1",
            to: "I1"
        };

        formatMoneyColumn(
            worksheet,
            8,
            2,
            transactions.length + 1
        );
    }

    return worksheet;
};

// =====================================================
// 7. HÀM XUẤT EXCEL CHÍNH
// =====================================================

export const exportReportExcel = async ({
    report,
    chartTypes = {},
    fromDate = "",
    toDate = "",
    paymentMethodLabels = {},
    paymentStatusLabels = {}
}) => {
    if (!report) {
        throw new Error(
            "Không có dữ liệu báo cáo để xuất."
        );
    }

    const workbook = new ExcelJS.Workbook();

    workbook.creator = "ViewBookCinemas";
    workbook.lastModifiedBy = "ViewBookCinemas";
    workbook.created = new Date();
    workbook.modified = new Date();
    workbook.subject = "Báo cáo thống kê";
    workbook.title = "Báo cáo ViewBookCinemas";
    workbook.company = "ViewBookCinemas";

    workbook.description =
        "Báo cáo doanh thu và hoạt động kinh doanh ViewBookCinemas";

    // Sheet 1: Thống kê.
    await createStatisticsSheet({
        workbook,
        report,
        chartTypes,
        fromDate,
        toDate
    });

    // Sheet 2: Toàn bộ giao dịch.
    createTransactionSheet({
        workbook,
        report,
        paymentMethodLabels,
        paymentStatusLabels
    });

    // Xuất file.
    const buffer = await workbook.xlsx.writeBuffer();

    const blob = new Blob([buffer], {
        type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
    });

    const url = URL.createObjectURL(blob);
    const link = document.createElement("a");

    link.href = url;

    link.download =
        `viewbook-reports-${fromDate || "all"}-to-${toDate || "all"}.xlsx`;

    document.body.appendChild(link);
    link.click();
    link.remove();

    window.setTimeout(() => {
        URL.revokeObjectURL(url);
    }, 1000);
};
