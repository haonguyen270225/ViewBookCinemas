
import { getPayments } from "./paymentService.js";

// =====================================================
// 1. HÀM XỬ LÝ NGÀY THÁNG
// =====================================================

const toDateKey = (value) => {
    if (!value) return "";

    const date = new Date(value);

    if (Number.isNaN(date.getTime())) return "";

    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const day = String(date.getDate()).padStart(2, "0");

    return `${year}-${month}-${day}`;
};

const formatPeriod = (value, groupBy) => {
    const date = new Date(value);

    if (Number.isNaN(date.getTime())) return "";

    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const day = String(date.getDate()).padStart(2, "0");

    return groupBy === "month"
        ? `${year}-${month}`
        : `${year}-${month}-${day}`;
};

const formatPeriodLabel = (key, groupBy) => {
    if (groupBy === "month") {
        const [year, month] = key.split("-");
        return `${month}/${year}`;
    }

    const [, month, day] = key.split("-");
    return `${day}/${month}`;
};

// =====================================================
// 2. HÀM TÍNH TOÁN
// =====================================================

const sumAmounts = (items) =>
    items.reduce(
        (total, item) => total + (Number(item.amount) || 0),
        0
    );

const sortByRevenue = (map) =>
    [...map.entries()]
        .map(([name, revenue]) => ({ name, revenue }))
        .sort((a, b) => b.revenue - a.revenue);

// =====================================================
// 3. CHUẨN HÓA DỮ LIỆU PAYMENT API
// =====================================================

const normalizePayment = (payment) => {
    const totalSeats = Math.max(
        0,
        Number(payment.totalSeats) || 0
    );

    return {
        ...payment,

        // Thông tin phim.
        movie: {
            title: payment.movieTitle || "Chưa xác định"
        },

        // Thông tin rạp.
        cinema: {
            name: payment.cinemaName || "Chưa xác định"
        },

        // Tương thích với các thành phần đang sử dụng seats.length.
        // Số ghế được lấy trực tiếp từ totalSeats của Backend.
        seats: Array.from(
            { length: totalSeats },
            (_, index) => ({
                seatNumber: index + 1
            })
        )
    };
};

// =====================================================
// 4. TỔNG HỢP DỮ LIỆU BÁO CÁO
// =====================================================

export const getReportData = async ({
    fromDate = "",
    toDate = "",
    paymentStatus = "All",
    paymentMethod = "All",
    groupBy = "day"
} = {}) => {
    // Lấy dữ liệu giao dịch thật từ Backend.
    const response = await getPayments();

    // Chuẩn hóa dữ liệu trước khi thống kê.
    const payments = response.map(normalizePayment);

    // -------------------------------------------------
    // LỌC GIAO DỊCH
    // -------------------------------------------------

    const filteredPayments = payments.filter((payment) => {
        const paymentDate = toDateKey(payment.paymentDate);

        if (!paymentDate) return false;

        if (fromDate && paymentDate < fromDate) {
            return false;
        }

        if (toDate && paymentDate > toDate) {
            return false;
        }

        if (
            paymentStatus !== "All" &&
            payment.paymentStatus !== paymentStatus
        ) {
            return false;
        }

        if (
            paymentMethod !== "All" &&
            payment.paymentMethod !== paymentMethod
        ) {
            return false;
        }

        return true;
    });

    // -------------------------------------------------
    // PHÂN LOẠI TRẠNG THÁI GIAO DỊCH
    // -------------------------------------------------

    const successfulPayments = filteredPayments.filter(
        (payment) => payment.paymentStatus === "Success"
    );

    const failedPayments = filteredPayments.filter(
        (payment) => payment.paymentStatus === "Failed"
    );

    const pendingPayments = filteredPayments.filter(
        (payment) => payment.paymentStatus === "Pending"
    );

    // Giao dịch thành công nhưng đơn đặt vé đã hủy.
    const cancelledPaidPayments = successfulPayments.filter(
        (payment) => payment.bookingStatus === "Cancelled"
    );

    // Giao dịch thành công và đơn chưa bị hủy.
    const activePaidPayments = successfulPayments.filter(
        (payment) => payment.bookingStatus !== "Cancelled"
    );

    // -------------------------------------------------
    // DOANH THU THEO NGÀY / THÁNG
    // -------------------------------------------------

    const trendMap = new Map();

    successfulPayments.forEach((payment) => {
        const key = formatPeriod(
            payment.paymentDate,
            groupBy
        );

        if (!key) return;

        trendMap.set(
            key,
            (trendMap.get(key) || 0) +
                (Number(payment.amount) || 0)
        );
    });

    const revenueTrend = [...trendMap.entries()]
        .sort(([a], [b]) => a.localeCompare(b))
        .map(([key, revenue]) => ({
            key,
            label: formatPeriodLabel(key, groupBy),
            revenue
        }));

    // -------------------------------------------------
    // TOP PHIM VÀ TOP RẠP
    // Không tính đơn đã hủy.
    // -------------------------------------------------

    const movieMap = new Map();
    const cinemaMap = new Map();

    activePaidPayments.forEach((payment) => {
        const movieName =
            payment.movieTitle || "Chưa xác định";

        const cinemaName =
            payment.cinemaName || "Chưa xác định";

        const amount = Number(payment.amount) || 0;

        movieMap.set(
            movieName,
            (movieMap.get(movieName) || 0) + amount
        );

        cinemaMap.set(
            cinemaName,
            (cinemaMap.get(cinemaName) || 0) + amount
        );
    });

    // -------------------------------------------------
    // THỐNG KÊ PHƯƠNG THỨC THANH TOÁN
    // -------------------------------------------------

    const methodMap = new Map();

    successfulPayments.forEach((payment) => {
        const method = payment.paymentMethod || "Khác";

        methodMap.set(
            method,
            (methodMap.get(method) || 0) +
                (Number(payment.amount) || 0)
        );
    });

    const methodBreakdown = [...methodMap.entries()]
        .map(([method, revenue]) => ({
            method,

            label:
                method === "MoMo"
                    ? "Ví điện tử MoMo"
                    : method === "Card"
                        ? "Thẻ ngân hàng"
                        : method,

            revenue
        }))
        .sort((a, b) => b.revenue - a.revenue);

    // -------------------------------------------------
    // SẮP XẾP GIAO DỊCH MỚI NHẤT
    // -------------------------------------------------

    const sortedPayments = [...filteredPayments].sort(
        (a, b) =>
            new Date(b.paymentDate || 0).getTime() -
            new Date(a.paymentDate || 0).getTime()
    );

    // -------------------------------------------------
    // TRẢ VỀ DỮ LIỆU BÁO CÁO
    // -------------------------------------------------

    return {
        summary: {
            totalTransactions: filteredPayments.length,

            successful: successfulPayments.length,

            failed: failedPayments.length,

            pending: pendingPayments.length,

            cancelledBookings: filteredPayments.filter(
                (payment) =>
                    payment.bookingStatus === "Cancelled"
            ).length,

            // Tổng giao dịch thanh toán thành công,
            // bao gồm cả đơn đã hủy.
            grossRevenue: sumAmounts(successfulPayments),

            // Doanh thu không tính đơn đã hủy.
            activeOrderRevenue: sumAmounts(activePaidPayments),

            // Giá trị đã thanh toán thuộc đơn đã hủy.
            cancelledPaidAmount: sumAmounts(
                cancelledPaidPayments
            ),

            // Số vé lấy từ totalSeats do Backend cung cấp.
            ticketsSold: activePaidPayments.reduce(
                (total, payment) =>
                    total + (Number(payment.totalSeats) || 0),
                0
            )
        },

        revenueTrend,

        topMovies: sortByRevenue(movieMap).slice(0, 5),

        topCinemas: sortByRevenue(cinemaMap).slice(0, 5),

        methodBreakdown,

        // Dùng cho bảng giao dịch và xuất CSV / Excel.
        allTransactions: sortedPayments,

        recentTransactions: sortedPayments.slice(0, 8)
    };
};
