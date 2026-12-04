
import { useEffect, useMemo, useState } from "react";

import {
    getPayments,
    getPaymentStatistics
} from "../../../services/paymentService.js";

import "./AdminPayments.css";

const PAYMENT_METHOD_OPTIONS = [
    { value: "MoMo", label: "Ví điện tử MoMo" },
    { value: "Card", label: "Thẻ ngân hàng" }
];

const PAYMENT_STATUS_OPTIONS = [
    { value: "Success", label: "Thành công" },
    { value: "Failed", label: "Thất bại" },
    { value: "Pending", label: "Đang xử lý" }
];

const formatPrice = (price) =>
    `${new Intl.NumberFormat("vi-VN").format(Number(price) || 0)}đ`;

const formatDateTime = (value) => {
    if (!value) return "Chưa cập nhật";

    const date = new Date(value);

    if (Number.isNaN(date.getTime())) return "Không hợp lệ";

    return date.toLocaleString("vi-VN", {
        day: "2-digit",
        month: "2-digit",
        year: "numeric",
        hour: "2-digit",
        minute: "2-digit",
        hour12: false
    });
};

const getPaymentMethodLabel = (method) =>
    PAYMENT_METHOD_OPTIONS.find(
        (item) => item.value === method
    )?.label || method || "Chưa rõ";

const getPaymentStatusLabel = (status) =>
    PAYMENT_STATUS_OPTIONS.find(
        (item) => item.value === status
    )?.label || status || "Chưa xác định";

const getPaymentStatusClass = (status) => {
    if (status === "Success") return "success";
    if (status === "Failed") return "failed";
    if (status === "Pending") return "pending";
    return "unknown";
};

const getPaymentStatusIcon = (status) => {
    if (status === "Success") return "bi-check-circle-fill";
    if (status === "Failed") return "bi-x-octagon-fill";
    if (status === "Pending") return "bi-clock-history";
    return "bi-question-circle-fill";
};

const getPaymentMethodIcon = (method) => {
    if (method === "MoMo") return "bi-wallet-fill";
    if (method === "Card") return "bi-credit-card-2-front-fill";
    return "bi-credit-card";
};

function AdminPayments() {
    const [payments, setPayments] = useState([]);

    const [statistics, setStatistics] = useState({
        totalTransactions: 0,
        successCount: 0,
        failedCount: 0,
        pendingCount: 0,
        totalAmount: 0,
        successAmount: 0
    });

    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState("");
    const [selectedPayment, setSelectedPayment] = useState(null);
    const [showStatusGuide, setShowStatusGuide] = useState(false);

    const [searchTerm, setSearchTerm] = useState("");
    const [selectedMethod, setSelectedMethod] = useState("Tất cả");
    const [selectedStatus, setSelectedStatus] = useState("Tất cả");
    const [selectedDate, setSelectedDate] = useState("");

    // Tải dữ liệu từ Backend
    const loadPayments = async () => {
        try {
            setIsLoading(true);
            setError("");

            const [paymentData, statisticsData] = await Promise.all([
                getPayments(),
                getPaymentStatistics()
            ]);

            setPayments(Array.isArray(paymentData) ? paymentData : []);

            setStatistics({
                totalTransactions: Number(statisticsData?.totalTransactions) || 0,
                successCount: Number(statisticsData?.successCount) || 0,
                failedCount: Number(statisticsData?.failedCount) || 0,
                pendingCount: Number(statisticsData?.pendingCount) || 0,
                totalAmount: Number(statisticsData?.totalAmount) || 0,
                successAmount: Number(statisticsData?.successAmount) || 0
            });
        } catch (err) {
            console.error("Không thể tải dữ liệu thanh toán:", err);
            setError(err.message || "Không thể tải danh sách thanh toán.");
        } finally {
            setIsLoading(false);
        }
    };

    useEffect(() => {
        loadPayments();
    }, []);

    // Tìm kiếm và lọc
    const filteredPayments = useMemo(() => {
        const keyword = searchTerm.trim().toLocaleLowerCase("vi");

        return payments.filter((payment) => {
            const searchableText = [
                payment.paymentCode,
                payment.transactionCode,
                payment.bookingId,
                payment.paymentMethod,
                payment.paymentProvider
            ]
                .filter(Boolean)
                .join(" ")
                .toLocaleLowerCase("vi");

            const matchesSearch =
                !keyword || searchableText.includes(keyword);

            const matchesMethod =
                selectedMethod === "Tất cả" ||
                payment.paymentMethod === selectedMethod;

            const matchesStatus =
                selectedStatus === "Tất cả" ||
                payment.paymentStatus === selectedStatus;

            const matchesDate =
                !selectedDate ||
                payment.createdAt?.slice(0, 10) === selectedDate;

            return (
                matchesSearch &&
                matchesMethod &&
                matchesStatus &&
                matchesDate
            );
        });
    }, [
        payments,
        searchTerm,
        selectedMethod,
        selectedStatus,
        selectedDate
    ]);

    const handleClearFilters = () => {
        setSearchTerm("");
        setSelectedMethod("Tất cả");
        setSelectedStatus("Tất cả");
        setSelectedDate("");
    };

    const handleViewDetail = (payment) => {
        setSelectedPayment(payment);
    };

    // Loading
    if (isLoading) {
        return (
            <div className="admin-payments">
                <div className="admin-payments-empty">
                    <i className="bi bi-hourglass-split"></i>
                    <h5>Đang tải danh sách thanh toán...</h5>
                </div>
            </div>
        );
    }

    // Error
    if (error) {
        return (
            <div className="admin-payments">
                <div className="admin-payments-empty">
                    <i className="bi bi-exclamation-circle"></i>
                    <h5>Không thể tải dữ liệu</h5>
                    <p>{error}</p>

                    <button
                        type="button"
                        onClick={loadPayments}
                        disabled={isLoading}
                    >
                        <i className="bi bi-arrow-clockwise"></i>
                        Thử tải lại
                    </button>
                </div>
            </div>
        );
    }

    return (
        <div className="admin-payments">
            {/* Tiêu đề */}
            <div className="admin-page-intro admin-payments-intro">
                <div>
                    <h3>Quản lý thanh toán</h3>
                    <p>
                        Theo dõi giao dịch, phương thức thanh toán và
                        doanh thu từ các đơn đặt vé.
                    </p>
                </div>

                <button
                    type="button"
                    className="admin-payments-refresh"
                    onClick={loadPayments}
                    disabled={isLoading}
                >
                    <i className="bi bi-arrow-clockwise"></i>
                    Làm mới
                </button>
            </div>

            {/* Thống kê */}
            <div className="admin-payments-statistics">
                <div className="admin-payment-stat-card">
                    <div className="admin-payment-stat-icon blue">
                        <i className="bi bi-receipt-cutoff"></i>
                    </div>
                    <div>
                        <span>Tổng giao dịch</span>
                        <strong>{statistics.totalTransactions}</strong>
                    </div>
                </div>

                <div className="admin-payment-stat-card">
                    <div className="admin-payment-stat-icon green">
                        <i className="bi bi-check-circle-fill"></i>
                    </div>
                    <div>
                        <span>Thành công</span>
                        <strong>{statistics.successCount}</strong>
                    </div>
                </div>

                <div className="admin-payment-stat-card">
                    <div className="admin-payment-stat-icon red">
                        <i className="bi bi-x-octagon-fill"></i>
                    </div>
                    <div>
                        <span>Thất bại</span>
                        <strong>{statistics.failedCount}</strong>
                    </div>
                </div>

                <div className="admin-payment-stat-card">
                    <div className="admin-payment-stat-icon orange">
                        <i className="bi bi-clock-history"></i>
                    </div>
                    <div>
                        <span>Đang xử lý</span>
                        <strong>{statistics.pendingCount}</strong>
                    </div>
                </div>
            </div>

            {/* Tổng tiền giao dịch */}
            <div className="admin-payments-note">
                <div className="admin-payments-note-icon">
                    <i className="bi bi-cash-stack"></i>
                </div>

                <div className="admin-payments-note-content">
                    <strong>
                        Tổng tiền giao dịch: {formatPrice(statistics.totalAmount)}
                    </strong>
                    <p>
                        Doanh thu từ giao dịch thành công:{" "}
                        <strong>{formatPrice(statistics.successAmount)}</strong>.
                        Giao dịch thất bại hoặc đang xử lý chưa được tính
                        vào doanh thu thành công.
                    </p>
                </div>

                <button
                    type="button"
                    className={`admin-payment-guide-button ${
                        showStatusGuide ? "active" : ""
                    }`}
                    onClick={() =>
                        setShowStatusGuide((current) => !current)
                    }
                    aria-expanded={showStatusGuide}
                >
                    <i className="bi bi-journal-text"></i>
                    Ghi chú trạng thái
                    <i
                        className={`bi ${
                            showStatusGuide
                                ? "bi-chevron-up"
                                : "bi-chevron-down"
                        } guide-chevron`}
                    ></i>
                </button>
            </div>

            {/* Giải thích trạng thái */}
            {showStatusGuide && (
                <section className="admin-payment-status-guide">
                    <div className="admin-payment-status-guide-heading">
                        <div>
                            <h5>
                                <i className="bi bi-info-circle-fill"></i>
                                Ý nghĩa trạng thái giao dịch
                            </h5>
                            <p>
                                Giải thích trạng thái được ghi nhận trong
                                hệ thống thanh toán.
                            </p>
                        </div>

                        <button
                            type="button"
                            onClick={() => setShowStatusGuide(false)}
                            aria-label="Đóng ghi chú"
                        >
                            <i className="bi bi-x-lg"></i>
                        </button>
                    </div>

                    <div className="admin-payment-guide-grid">
                        <div className="admin-payment-guide-item pending">
                            <div className="admin-payment-guide-icon">
                                <i className="bi bi-clock-history"></i>
                            </div>
                            <div>
                                <strong>Đang xử lý</strong>
                                <p>
                                    Giao dịch đã được tạo nhưng chưa có
                                    kết quả thanh toán cuối cùng. Hệ thống
                                    đang chờ phản hồi hoặc xác nhận giao dịch.
                                </p>
                            </div>
                        </div>

                        <div className="admin-payment-guide-item success">
                            <div className="admin-payment-guide-icon">
                                <i className="bi bi-check-circle-fill"></i>
                            </div>
                            <div>
                                <strong>Thành công</strong>
                                <p>
                                    Giao dịch đã được xác nhận thanh toán
                                    thành công. Số tiền được tính vào doanh
                                    thu thanh toán thành công.
                                </p>
                            </div>
                        </div>

                        <div className="admin-payment-guide-item failed">
                            <div className="admin-payment-guide-icon">
                                <i className="bi bi-x-octagon-fill"></i>
                            </div>
                            <div>
                                <strong>Thất bại</strong>
                                <p>
                                    Giao dịch không hoàn tất thành công.
                                    Có thể do bị từ chối, lỗi xử lý hoặc
                                    không thể xác nhận thanh toán.
                                </p>
                            </div>
                        </div>
                    </div>

                    <div className="admin-payment-guide-footnote">
                        <i className="bi bi-lightbulb"></i>
                        Trạng thái giao dịch thanh toán không đồng nghĩa
                        với trạng thái đơn đặt vé. Giao dịch thất bại
                        không có nghĩa đơn đã được hủy; giao dịch thành
                        công cũng không tự động đồng nghĩa đã hoàn tiền.
                    </div>
                </section>
            )}

            {/* Bộ lọc */}
            <section className="admin-payments-filter">
                <div className="admin-payments-filter-heading">
                    <div>
                        <h5>
                            <i className="bi bi-funnel-fill"></i>
                            Tìm kiếm và lọc
                        </h5>
                        <p>
                            Tìm theo mã giao dịch, mã đơn đặt vé hoặc mã
                            giao dịch của nhà cung cấp.
                        </p>
                    </div>

                    <button
                        type="button"
                        className="admin-payments-clear"
                        onClick={handleClearFilters}
                    >
                        <i className="bi bi-arrow-counterclockwise"></i>
                        Xóa bộ lọc
                    </button>
                </div>

                <div className="admin-payments-filter-grid">
                    <div className="admin-payments-field search">
                        <label htmlFor="paymentSearch">Từ khóa</label>

                        <div className="admin-payments-search-box">
                            <i className="bi bi-search"></i>
                            <input
                                id="paymentSearch"
                                type="text"
                                value={searchTerm}
                                onChange={(event) =>
                                    setSearchTerm(event.target.value)
                                }
                                placeholder="Mã giao dịch, mã đơn..."
                            />
                        </div>
                    </div>

                    <div className="admin-payments-field">
                        <label htmlFor="paymentMethod">
                            Phương thức thanh toán
                        </label>

                        <select
                            id="paymentMethod"
                            value={selectedMethod}
                            onChange={(event) =>
                                setSelectedMethod(event.target.value)
                            }
                        >
                            <option value="Tất cả">Tất cả phương thức</option>

                            {PAYMENT_METHOD_OPTIONS.map((item) => (
                                <option key={item.value} value={item.value}>
                                    {item.label}
                                </option>
                            ))}
                        </select>
                    </div>

                    <div className="admin-payments-field">
                        <label htmlFor="paymentStatus">
                            Trạng thái giao dịch
                        </label>

                        <select
                            id="paymentStatus"
                            value={selectedStatus}
                            onChange={(event) =>
                                setSelectedStatus(event.target.value)
                            }
                        >
                            <option value="Tất cả">Tất cả trạng thái</option>

                            {PAYMENT_STATUS_OPTIONS.map((item) => (
                                <option key={item.value} value={item.value}>
                                    {item.label}
                                </option>
                            ))}
                        </select>
                    </div>

                    <div className="admin-payments-field">
                        <label htmlFor="paymentDate">
                            Ngày tạo giao dịch
                        </label>

                        <input
                            id="paymentDate"
                            type="date"
                            value={selectedDate}
                            onChange={(event) =>
                                setSelectedDate(event.target.value)
                            }
                        />
                    </div>
                </div>
            </section>

            {/* Danh sách giao dịch */}
            <section className="admin-payments-list">
                <div className="admin-payments-list-heading">
                    <div>
                        <h5>
                            <i className="bi bi-list-ul"></i>
                            Danh sách giao dịch
                        </h5>
                        <p>
                            Hiển thị {filteredPayments.length} / {payments.length} giao dịch
                        </p>
                    </div>
                </div>

                <div className="admin-payments-table-wrapper">
                    <table className="admin-payments-table">
                        <thead>
                            <tr>
                                <th>Mã giao dịch</th>
                                <th>Mã đơn đặt vé</th>
                                <th>Mã giao dịch nhà cung cấp</th>
                                <th>Ngày tạo</th>
                                <th>Phương thức</th>
                                <th>Số tiền</th>
                                <th>Trạng thái</th>
                                <th>Thao tác</th>
                            </tr>
                        </thead>

                        <tbody>
                            {filteredPayments.length > 0 ? (
                                filteredPayments.map((payment) => (
                                    <tr key={payment.paymentId}>
                                        <td>
                                            <strong className="admin-payment-code">
                                                {payment.paymentCode}
                                            </strong>
                                        </td>

                                        <td>
                                            <strong className="admin-payment-booking-code">
                                                #{payment.bookingId}
                                            </strong>
                                        </td>

                                        <td>
                                            {payment.transactionCode || "Chưa có"}
                                        </td>

                                        <td>
                                            {formatDateTime(payment.createdAt)}
                                        </td>

                                        <td>
                                            <span
                                                className={`admin-payment-method ${
                                                    payment.paymentMethod === "MoMo"
                                                        ? "momo"
                                                        : payment.paymentMethod === "Card"
                                                            ? "card"
                                                            : "other"
                                                }`}
                                            >
                                                <i
                                                    className={`bi ${getPaymentMethodIcon(
                                                        payment.paymentMethod
                                                    )}`}
                                                ></i>

                                                {getPaymentMethodLabel(
                                                    payment.paymentMethod
                                                )}
                                            </span>
                                        </td>

                                        <td>
                                            <strong className="admin-payment-amount">
                                                {formatPrice(payment.amount)}
                                            </strong>
                                        </td>

                                        <td>
                                            <span
                                                className={`admin-payment-status ${getPaymentStatusClass(
                                                    payment.paymentStatus
                                                )}`}
                                            >
                                                <i
                                                    className={`bi ${getPaymentStatusIcon(
                                                        payment.paymentStatus
                                                    )}`}
                                                ></i>
                                                {getPaymentStatusLabel(
                                                    payment.paymentStatus
                                                )}
                                            </span>
                                        </td>

                                        <td>
                                            <button
                                                type="button"
                                                className="admin-payment-detail-button"
                                                onClick={() =>
                                                    handleViewDetail(payment)
                                                }
                                                title="Xem chi tiết giao dịch"
                                            >
                                                <i className="bi bi-eye-fill"></i>
                                                Chi tiết
                                            </button>
                                        </td>
                                    </tr>
                                ))
                            ) : (
                                <tr>
                                    <td colSpan="8">
                                        <div className="admin-payments-no-result">
                                            <i className="bi bi-search"></i>
                                            <strong>
                                                Không tìm thấy giao dịch
                                            </strong>
                                            <span>
                                                Thử thay đổi từ khóa hoặc điều
                                                kiện lọc.
                                            </span>
                                        </div>
                                    </td>
                                </tr>
                            )}
                        </tbody>
                    </table>
                </div>
            </section>

            {/* Modal chi tiết */}
            {selectedPayment && (
                <div
                    className="admin-payment-modal-backdrop"
                    onMouseDown={(event) => {
                        if (event.target === event.currentTarget) {
                            setSelectedPayment(null);
                        }
                    }}
                >
                    <div
                        className="admin-payment-modal"
                        role="dialog"
                        aria-modal="true"
                        aria-labelledby="paymentDetailTitle"
                    >
                        <div className="admin-payment-modal-header">
                            <div>
                                <span>THÔNG TIN GIAO DỊCH</span>
                                <h4 id="paymentDetailTitle">
                                    Chi tiết thanh toán
                                </h4>
                            </div>

                            <button
                                type="button"
                                onClick={() => setSelectedPayment(null)}
                                aria-label="Đóng"
                            >
                                <i className="bi bi-x-lg"></i>
                            </button>
                        </div>

                        <div className="admin-payment-modal-body">
                            <div className="admin-payment-detail-highlight">
                                <span>Số tiền giao dịch</span>
                                <strong>
                                    {formatPrice(selectedPayment.amount)}
                                </strong>

                                <span
                                    className={`admin-payment-status ${getPaymentStatusClass(
                                        selectedPayment.paymentStatus
                                    )}`}
                                >
                                    <i
                                        className={`bi ${getPaymentStatusIcon(
                                            selectedPayment.paymentStatus
                                        )}`}
                                    ></i>
                                    {getPaymentStatusLabel(
                                        selectedPayment.paymentStatus
                                    )}
                                </span>
                            </div>

                            <div className="admin-payment-detail-section">
                                <h5>
                                    <i className="bi bi-receipt"></i>
                                    Thông tin thanh toán
                                </h5>

                                <div className="admin-payment-detail-grid">
                                    <div>
                                        <span>Mã giao dịch</span>
                                        <strong>
                                            {selectedPayment.paymentCode}
                                        </strong>
                                    </div>

                                    <div>
                                        <span>Mã đơn đặt vé</span>
                                        <strong>
                                            #{selectedPayment.bookingId}
                                        </strong>
                                    </div>

                                    <div>
                                        <span>Phương thức</span>
                                        <strong>
                                            {getPaymentMethodLabel(
                                                selectedPayment.paymentMethod
                                            )}
                                        </strong>
                                    </div>

                                    <div>
                                        <span>Nhà cung cấp</span>
                                        <strong>
                                            {selectedPayment.paymentProvider || "Không có"}
                                        </strong>
                                    </div>

                                    <div>
                                        <span>Mã giao dịch nhà cung cấp</span>
                                        <strong>
                                            {selectedPayment.transactionCode || "Chưa có"}
                                        </strong>
                                    </div>

                                    <div>
                                        <span>Ngày tạo giao dịch</span>
                                        <strong>
                                            {formatDateTime(selectedPayment.createdAt)}
                                        </strong>
                                    </div>

                                    <div>
                                        <span>Ngày thanh toán</span>
                                        <strong>
                                            {formatDateTime(selectedPayment.paidAt)}
                                        </strong>
                                    </div>

                                    <div>
                                        <span>Cập nhật lần cuối</span>
                                        <strong>
                                            {formatDateTime(selectedPayment.updatedAt)}
                                        </strong>
                                    </div>
                                </div>
                            </div>

                            {selectedPayment.failureReason && (
                                <div className="admin-payment-detail-section">
                                    <h5>
                                        <i className="bi bi-exclamation-triangle-fill"></i>
                                        Lý do giao dịch thất bại
                                    </h5>

                                    <div className="admin-payment-refund-note">
                                        <i className="bi bi-info-circle-fill"></i>
                                        {selectedPayment.failureReason}
                                    </div>
                                </div>
                            )}
                        </div>

                        <div className="admin-payment-modal-footer">
                            <button
                                type="button"
                                onClick={() => setSelectedPayment(null)}
                            >
                                Đóng
                            </button>
                        </div>
                    </div>
                </div>
            )}
        </div>
    );
}

export default AdminPayments;
