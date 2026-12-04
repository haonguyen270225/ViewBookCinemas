
import { useCallback, useEffect, useState } from "react";

import {
    getAdminBookings,
    getAdminBookingById,
    getAdminBookingStatistics
} from "../../../services/adminBookingService.js";

import "./AdminBookings.css";

const BOOKING_STATUS_OPTIONS = [
    { value: "Pending", label: "Chờ thanh toán" },
    { value: "Confirmed", label: "Đã xác nhận" },
    { value: "Cancelled", label: "Đã hủy" },
    { value: "Expired", label: "Đã hết hạn" }
];

const PAYMENT_STATUS_OPTIONS = [
    { value: "Unpaid", label: "Chưa thanh toán" },
    { value: "Paid", label: "Đã thanh toán" },
    { value: "Success", label: "Thành công" },
    { value: "Failed", label: "Thất bại" }
];

const formatPrice = (value) =>
    `${new Intl.NumberFormat("vi-VN").format(Number(value) || 0)}đ`;

const formatDateTime = (value) => {
    if (!value) return "—";

    const date = new Date(value);

    if (Number.isNaN(date.getTime())) return "—";

    return date.toLocaleString("vi-VN", {
        day: "2-digit",
        month: "2-digit",
        year: "numeric",
        hour: "2-digit",
        minute: "2-digit",
        hour12: false
    });
};

const getBookingStatusLabel = (status) => {
    const item = BOOKING_STATUS_OPTIONS.find(
        (option) => option.value === status
    );

    return item?.label || status || "Không xác định";
};

const getPaymentStatusLabel = (status) => {
    const item = PAYMENT_STATUS_OPTIONS.find(
        (option) => option.value === status
    );

    return item?.label || status || "Không xác định";
};

const getBookingStatusClass = (status) => {
    switch (status) {
        case "Confirmed":
            return "confirmed";
        case "Pending":
            return "pending";
        case "Cancelled":
            return "cancelled";
        case "Expired":
            return "expired";
        default:
            return "cancelled";
    }
};

const getPaymentStatusClass = (status) => {
    switch (status) {
        case "Paid":
        case "Success":
            return "confirmed";
        case "Unpaid":
        case "Pending":
            return "pending";
        case "Failed":
            return "cancelled";
        default:
            return "";
    }
};

const getPaymentMethodLabel = (method) => {
    if (method === "MoMo") return "MoMo";
    if (method === "Card") return "Thẻ ngân hàng";

    return method || "—";
};

function AdminBookings() {
    const [bookings, setBookings] = useState([]);
    const [statistics, setStatistics] = useState(null);

    const [isLoading, setIsLoading] = useState(true);
    const [isRefreshing, setIsRefreshing] = useState(false);
    const [error, setError] = useState("");

    const [selectedBooking, setSelectedBooking] = useState(null);
    const [isDetailLoading, setIsDetailLoading] = useState(false);
    const [detailError, setDetailError] = useState("");

    const [searchTerm, setSearchTerm] = useState("");
    const [selectedStatus, setSelectedStatus] = useState("");
    const [selectedPaymentStatus, setSelectedPaymentStatus] = useState("");
    const [selectedDate, setSelectedDate] = useState("");

    const [appliedFilters, setAppliedFilters] = useState({});

    // Tải danh sách và thống kê từ Backend
    const loadBookings = useCallback(async (filters = {}, showLoading = true) => {
        try {
            if (showLoading) {
                setIsLoading(true);
            } else {
                setIsRefreshing(true);
            }

            setError("");

            const [bookingData, statisticsData] = await Promise.all([
                getAdminBookings(filters),
                getAdminBookingStatistics({
                    fromDate: filters.fromDate,
                    toDate: filters.toDate
                })
            ]);

            const sortedBookings = [...bookingData].sort(
                (a, b) =>
                    new Date(b.bookingDate).getTime() -
                    new Date(a.bookingDate).getTime()
            );

            setBookings(sortedBookings);
            setStatistics(statisticsData);
        } catch (err) {
            console.error("Không thể tải dữ liệu đặt vé:", err);
            setError(
                err.message || "Không thể tải dữ liệu đặt vé."
            );
        } finally {
            setIsLoading(false);
            setIsRefreshing(false);
        }
    }, []);

    useEffect(() => {
        loadBookings({}, true);
    }, [loadBookings]);

    // Áp dụng bộ lọc từ Backend
    const handleApplyFilters = async (event) => {
        event.preventDefault();

        const filters = {
            bookingCode: searchTerm.trim() || undefined,
            bookingStatus: selectedStatus || undefined,
            paymentStatus: selectedPaymentStatus || undefined,
            fromDate: selectedDate || undefined,
            toDate: selectedDate || undefined
        };

        setAppliedFilters(filters);
        await loadBookings(filters, true);
    };

    // Xóa bộ lọc
    const handleClearFilters = async () => {
        setSearchTerm("");
        setSelectedStatus("");
        setSelectedPaymentStatus("");
        setSelectedDate("");
        setAppliedFilters({});

        await loadBookings({}, true);
    };

    // Làm mới dữ liệu
    const handleRefresh = async () => {
        await loadBookings(appliedFilters, false);
    };

    // Mở chi tiết đơn đặt vé
    const handleViewDetail = async (bookingId) => {
        try {
            setSelectedBooking(null);
            setDetailError("");
            setIsDetailLoading(true);

            const detail = await getAdminBookingById(bookingId);

            if (!detail) {
                setDetailError("Không tìm thấy đơn đặt vé này.");
                return;
            }

            setSelectedBooking(detail);
        } catch (err) {
            console.error("Không thể tải chi tiết đơn:", err);
            setDetailError(
                err.message || "Không thể tải chi tiết đơn đặt vé."
            );
        } finally {
            setIsDetailLoading(false);
        }
    };

    // Đóng modal chi tiết
    const handleCloseDetail = () => {
        setSelectedBooking(null);
        setDetailError("");
    };

    // Đóng modal khi nhấn Escape
    useEffect(() => {
        const handleKeyDown = (event) => {
            if (event.key === "Escape") {
                handleCloseDetail();
            }
        };

        window.addEventListener("keydown", handleKeyDown);

        return () => {
            window.removeEventListener("keydown", handleKeyDown);
        };
    }, []);

    if (isLoading) {
        return (
            <div className="admin-bookings">
                <div className="admin-bookings-empty">
                    <i className="bi bi-hourglass-split"></i>
                    <h5>Đang tải dữ liệu đặt vé...</h5>
                    <p>Đang kết nối với hệ thống Backend.</p>
                </div>
            </div>
        );
    }

    if (error && bookings.length === 0) {
        return (
            <div className="admin-bookings">
                <div className="admin-bookings-empty">
                    <i className="bi bi-exclamation-circle"></i>
                    <h5>Không thể tải dữ liệu</h5>
                    <p>{error}</p>

                    <button
                        type="button"
                        onClick={() => loadBookings(appliedFilters, true)}
                    >
                        <i className="bi bi-arrow-clockwise"></i>
                        {" "}Thử tải lại
                    </button>
                </div>
            </div>
        );
    }

    return (
        <div className="admin-bookings">
            {/* Tiêu đề */}
            <div className="admin-page-intro admin-bookings-intro">
                <div>
                    <h3>Quản lý đặt vé</h3>
                    <p>
                        Theo dõi đơn đặt vé, thông tin khách hàng,
                        trạng thái đơn và thanh toán.
                    </p>
                </div>

                <button
                    type="button"
                    className="admin-bookings-refresh"
                    onClick={handleRefresh}
                    disabled={isRefreshing}
                >
                    <i className={`bi ${isRefreshing
                        ? "bi-arrow-repeat"
                        : "bi-arrow-clockwise"}`}
                    ></i>
                    {isRefreshing ? "Đang tải..." : "Làm mới"}
                </button>
            </div>

            {/* Thống kê */}
            <div className="admin-bookings-statistics">
                <div className="admin-booking-stat-card">
                    <div className="admin-booking-stat-icon blue">
                        <i className="bi bi-ticket-perforated"></i>
                    </div>
                    <div>
                        <span>Tổng đơn đặt vé</span>
                        <strong>
                            {statistics?.totalBookings ?? 0}
                        </strong>
                    </div>
                </div>

                <div className="admin-booking-stat-card">
                    <div className="admin-booking-stat-icon green">
                        <i className="bi bi-check-circle"></i>
                    </div>
                    <div>
                        <span>Đã xác nhận</span>
                        <strong>
                            {statistics?.confirmedCount ?? 0}
                        </strong>
                    </div>
                </div>

                <div className="admin-booking-stat-card">
                    <div className="admin-booking-stat-icon purple">
                        <i className="bi bi-hourglass-split"></i>
                    </div>
                    <div>
                        <span>Đang chờ</span>
                        <strong>
                            {statistics?.pendingCount ?? 0}
                        </strong>
                    </div>
                </div>

                <div className="admin-booking-stat-card">
                    <div className="admin-booking-stat-icon red">
                        <i className="bi bi-x-circle"></i>
                    </div>
                    <div>
                        <span>Đã hủy</span>
                        <strong>
                            {statistics?.cancelledCount ?? 0}
                        </strong>
                    </div>
                </div>
            </div>

            {/* Thống kê doanh thu */}
            <div className="admin-bookings-list" style={{ padding: "20px" }}>
                <div className="admin-bookings-list-heading" style={{
                    padding: 0,
                    marginBottom: "18px",
                    border: 0
                }}>
                    <div>
                        <h5>Giá trị đặt vé</h5>
                        <p>Tổng hợp số liệu từ API thống kê đặt vé.</p>
                    </div>
                </div>

                <div className="admin-bookings-statistics">
                    <div className="admin-booking-stat-card">
                        <div className="admin-booking-stat-icon green">
                            <i className="bi bi-cash-stack"></i>
                        </div>
                        <div>
                            <span>Tổng doanh thu</span>
                            <strong>{formatPrice(statistics?.totalRevenue)}</strong>
                        </div>
                    </div>

                    <div className="admin-booking-stat-card">
                        <div className="admin-booking-stat-icon blue">
                            <i className="bi bi-ticket"></i>
                        </div>
                        <div>
                            <span>Doanh thu vé</span>
                            <strong>{formatPrice(statistics?.ticketRevenue)}</strong>
                        </div>
                    </div>

                    <div className="admin-booking-stat-card">
                        <div className="admin-booking-stat-icon purple">
                            <i className="bi bi-cup-straw"></i>
                        </div>
                        <div>
                            <span>Doanh thu sản phẩm</span>
                            <strong>{formatPrice(statistics?.productRevenue)}</strong>
                        </div>
                    </div>

                    <div className="admin-booking-stat-card">
                        <div className="admin-booking-stat-icon red">
                            <i className="bi bi-tag"></i>
                        </div>
                        <div>
                            <span>Tổng giảm giá</span>
                            <strong>{formatPrice(statistics?.totalDiscount)}</strong>
                        </div>
                    </div>
                </div>
            </div>

            {/* Thông báo lỗi khi tải lại */}
            {error && (
                <div className="admin-bookings-error">
                    <i className="bi bi-exclamation-circle"></i>
                    {" "}{error}
                </div>
            )}

            {/* Bộ lọc */}
            <section className="admin-bookings-filter">
                <div className="admin-bookings-filter-heading">
                    <div>
                        <h5>
                            <i className="bi bi-funnel"></i>
                            Tìm kiếm và lọc
                        </h5>
                        <p>
                            Tìm theo mã đặt vé, trạng thái và ngày đặt.
                        </p>
                    </div>

                    <button
                        type="button"
                        className="admin-bookings-clear"
                        onClick={handleClearFilters}
                    >
                        Xóa bộ lọc
                    </button>
                </div>

                <form onSubmit={handleApplyFilters}>
                    <div className="admin-bookings-filter-grid">
                        <div className="admin-bookings-field search">
                            <label htmlFor="bookingSearch">
                                Mã đặt vé
                            </label>

                            <div className="admin-bookings-search-box">
                                <i className="bi bi-search"></i>
                                <input
                                    id="bookingSearch"
                                    type="text"
                                    value={searchTerm}
                                    onChange={(event) =>
                                        setSearchTerm(event.target.value)
                                    }
                                    placeholder="Ví dụ: VBC000001"
                                />
                            </div>
                        </div>

                        <div className="admin-bookings-field">
                            <label htmlFor="bookingStatus">
                                Trạng thái đơn
                            </label>

                            <select
                                id="bookingStatus"
                                value={selectedStatus}
                                onChange={(event) =>
                                    setSelectedStatus(event.target.value)
                                }
                            >
                                <option value="">Tất cả trạng thái</option>

                                {BOOKING_STATUS_OPTIONS.map((item) => (
                                    <option
                                        key={item.value}
                                        value={item.value}
                                    >
                                        {item.label}
                                    </option>
                                ))}
                            </select>
                        </div>

                        <div className="admin-bookings-field">
                            <label htmlFor="bookingPayment">
                                Trạng thái thanh toán
                            </label>

                            <select
                                id="bookingPayment"
                                value={selectedPaymentStatus}
                                onChange={(event) =>
                                    setSelectedPaymentStatus(event.target.value)
                                }
                            >
                                <option value="">Tất cả trạng thái</option>

                                {PAYMENT_STATUS_OPTIONS.map((item) => (
                                    <option
                                        key={item.value}
                                        value={item.value}
                                    >
                                        {item.label}
                                    </option>
                                ))}
                            </select>
                        </div>

                        <div className="admin-bookings-field">
                            <label htmlFor="bookingDate">
                                Ngày đặt
                            </label>

                            <input
                                id="bookingDate"
                                type="date"
                                value={selectedDate}
                                onChange={(event) =>
                                    setSelectedDate(event.target.value)
                                }
                            />
                        </div>
                    </div>

                    <div style={{
                        display: "flex",
                        justifyContent: "flex-end",
                        marginTop: "16px"
                    }}>
                        <button
                            type="submit"
                            className="admin-bookings-refresh"
                            disabled={isLoading}
                        >
                            <i className="bi bi-search"></i>
                            Áp dụng bộ lọc
                        </button>
                    </div>
                </form>
            </section>

            {/* Danh sách */}
            <section className="admin-bookings-list">
                <div className="admin-bookings-list-heading">
                    <div>
                        <h5>Danh sách đơn đặt vé</h5>
                        <p>
                            Hiển thị {bookings.length} đơn đặt vé từ Backend.
                        </p>
                    </div>
                </div>

                <div className="admin-bookings-table-wrapper">
                    <table className="admin-bookings-table">
                        <thead>
                            <tr>
                                <th>Mã đơn</th>
                                <th>Khách hàng</th>
                                <th>Ngày đặt</th>
                                <th>Số ghế</th>
                                <th>Số sản phẩm</th>
                                <th>Tổng tiền</th>
                                <th>Thanh toán</th>
                                <th>Trạng thái</th>
                                <th>Thao tác</th>
                            </tr>
                        </thead>

                        <tbody>
                            {bookings.length > 0 ? (
                                bookings.map((booking) => (
                                    <tr key={booking.bookingId}>
                                        <td>
                                            <strong className="admin-booking-code">
                                                {booking.bookingCode}
                                            </strong>
                                        </td>

                                        <td>
                                            <div className="admin-booking-movie">
                                                <strong>
                                                    {booking.fullName || "Chưa cập nhật"}
                                                </strong>
                                                <span>
                                                    {booking.username || "—"}
                                                </span>
                                                <small>
                                                    {booking.email || "—"}
                                                </small>
                                            </div>
                                        </td>

                                        <td>
                                            {formatDateTime(booking.bookingDate)}
                                        </td>

                                        <td>
                                            {booking.totalSeats ?? 0}
                                        </td>

                                        <td>
                                            {booking.totalProducts ?? 0}
                                        </td>

                                        <td>
                                            <strong className="admin-booking-price">
                                                {formatPrice(booking.totalAmount)}
                                            </strong>
                                        </td>

                                        <td>
                                            <span className={`admin-booking-status ${getPaymentStatusClass(
                                                booking.paymentStatus
                                            )}`}>
                                                {getPaymentStatusLabel(
                                                    booking.paymentStatus
                                                )}
                                            </span>
                                        </td>

                                        <td>
                                            <span className={`admin-booking-status ${getBookingStatusClass(
                                                booking.bookingStatus
                                            )}`}>
                                                {getBookingStatusLabel(
                                                    booking.bookingStatus
                                                )}
                                            </span>
                                        </td>

                                        <td>
                                            <div className="admin-booking-actions">
                                                <button
                                                    type="button"
                                                    className="view"
                                                    title="Xem chi tiết"
                                                    onClick={() =>
                                                        handleViewDetail(
                                                            booking.bookingId
                                                        )
                                                    }
                                                >
                                                    <i className="bi bi-eye"></i>
                                                </button>
                                            </div>
                                        </td>
                                    </tr>
                                ))
                            ) : (
                                <tr>
                                    <td colSpan="9">
                                        <div className="admin-bookings-empty">
                                            <i className="bi bi-inbox"></i>
                                            <h5>Không tìm thấy đơn đặt vé</h5>
                                            <p>
                                                Thử thay đổi điều kiện tìm kiếm
                                                hoặc xóa bộ lọc.
                                            </p>
                                        </div>
                                    </td>
                                </tr>
                            )}
                        </tbody>
                    </table>
                </div>
            </section>

            {/* Loading chi tiết */}
            {isDetailLoading && (
                <div className="admin-booking-modal-overlay">
                    <div className="admin-booking-modal">
                        <div className="admin-booking-modal-body">
                            <div className="admin-bookings-empty">
                                <i className="bi bi-hourglass-split"></i>
                                <h5>Đang tải chi tiết đơn đặt vé...</h5>
                            </div>
                        </div>
                    </div>
                </div>
            )}

            {/* Lỗi chi tiết */}
            {detailError && !isDetailLoading && (
                <div className="admin-booking-modal-overlay">
                    <div className="admin-booking-modal">
                        <div className="admin-booking-modal-header">
                            <div>
                                <h4>Không thể tải chi tiết</h4>
                            </div>
                            <button
                                type="button"
                                onClick={handleCloseDetail}
                            >
                                <i className="bi bi-x-lg"></i>
                            </button>
                        </div>

                        <div className="admin-booking-modal-body">
                            <p>{detailError}</p>
                        </div>

                        <div className="admin-booking-modal-footer">
                            <button
                                type="button"
                                className="close"
                                onClick={handleCloseDetail}
                            >
                                Đóng
                            </button>
                        </div>
                    </div>
                </div>
            )}

            {/* Modal chi tiết */}
            {selectedBooking && (
                <div
                    className="admin-booking-modal-overlay"
                    onMouseDown={(event) => {
                        if (event.target === event.currentTarget) {
                            handleCloseDetail();
                        }
                    }}
                >
                    <div className="admin-booking-modal">
                        <div className="admin-booking-modal-header">
                            <div>
                                <h4>Chi tiết đơn đặt vé</h4>
                                <p>{selectedBooking.bookingCode}</p>
                            </div>

                            <button
                                type="button"
                                onClick={handleCloseDetail}
                                aria-label="Đóng"
                            >
                                <i className="bi bi-x-lg"></i>
                            </button>
                        </div>

                        <div className="admin-booking-modal-body">
                            {/* Trạng thái */}
                            <div className="admin-booking-detail-status">
                                <span>
                                    Ngày đặt:{" "}
                                    {formatDateTime(selectedBooking.bookingDate)}
                                </span>

                                <span className={`admin-booking-status ${getBookingStatusClass(
                                    selectedBooking.bookingStatus
                                )}`}>
                                    {getBookingStatusLabel(
                                        selectedBooking.bookingStatus
                                    )}
                                </span>
                            </div>

                            {/* Khách hàng */}
                            <section className="admin-booking-detail-section">
                                <h5>Thông tin khách hàng</h5>

                                <div className="admin-booking-detail-grid">
                                    <div>
                                        <span>Họ và tên</span>
                                        <strong>
                                            {selectedBooking.fullName || "—"}
                                        </strong>
                                    </div>

                                    <div>
                                        <span>Tên tài khoản</span>
                                        <strong>
                                            {selectedBooking.username || "—"}
                                        </strong>
                                    </div>

                                    <div>
                                        <span>Email</span>
                                        <strong>
                                            {selectedBooking.email || "—"}
                                        </strong>
                                    </div>

                                    <div>
                                        <span>User ID</span>
                                        <strong>
                                            {selectedBooking.userId}
                                        </strong>
                                    </div>
                                </div>
                            </section>

                            {/* Ghế và suất chiếu */}
                            <section className="admin-booking-detail-section">
                                <h5>Thông tin vé và suất chiếu</h5>

                                {(selectedBooking.seats || []).length > 0 ? (
                                    <>
                                        {(selectedBooking.seats || []).map((seat) => (
                                            <div
                                                className="admin-booking-detail-items"
                                                key={seat.bookingSeatId}
                                            >
                                                <div>
                                                    <span>
                                                        Ghế {seat.seatRow}
                                                        {seat.seatNumber}
                                                        {" · "}
                                                        {seat.seatTypeName}
                                                    </span>
                                                    <strong>
                                                        {formatPrice(seat.ticketPrice)}
                                                    </strong>
                                                </div>

                                                <div>
                                                    <span>
                                                        {seat.movieTitle || "—"}
                                                        {" · "}
                                                        {seat.movieVersion || "—"}
                                                    </span>
                                                </div>

                                                <div>
                                                    <span>
                                                        {seat.cinemaName || "—"}
                                                        {" · "}
                                                        {seat.roomName || "—"}
                                                    </span>
                                                </div>

                                                <div>
                                                    <span>
                                                        {formatDateTime(seat.startTime)}
                                                        {" – "}
                                                        {formatDateTime(seat.endTime)}
                                                    </span>
                                                </div>

                                                {seat.ticket && (
                                                    <div>
                                                        <span>
                                                            Mã vé: {seat.ticket.ticketCode}
                                                            {" · "}
                                                            {seat.ticket.ticketStatus}
                                                        </span>
                                                    </div>
                                                )}
                                            </div>
                                        ))}
                                    </>
                                ) : (
                                    <p>Đơn đặt vé chưa có thông tin ghế.</p>
                                )}
                            </section>

                            {/* Sản phẩm và combo */}
                            <section className="admin-booking-detail-section">
                                <h5>Sản phẩm và combo</h5>

                                {(selectedBooking.products || []).length > 0 ? (
                                    (selectedBooking.products || []).map((item) => (
                                        <div
                                            className="admin-booking-detail-items"
                                            key={item.bookingProductId}
                                        >
                                            <div>
                                                <span>
                                                    {item.itemName}
                                                    {" × "}
                                                    {item.quantity}
                                                </span>
                                                <strong>
                                                    {formatPrice(item.totalPrice)}
                                                </strong>
                                            </div>
                                        </div>
                                    ))
                                ) : (
                                    <p>Đơn đặt vé không có sản phẩm hoặc combo.</p>
                                )}
                            </section>

                            {/* Khuyến mãi */}
                            <section className="admin-booking-detail-section">
                                <h5>Khuyến mãi</h5>

                                {(selectedBooking.promotions || []).length > 0 ? (
                                    (selectedBooking.promotions || []).map((item) => (
                                        <div
                                            className="admin-booking-detail-items"
                                            key={item.bookingPromotionId}
                                        >
                                            <div>
                                                <span>
                                                    {item.promotionName}
                                                    {" · "}
                                                    {item.promotionCode}
                                                </span>
                                                <strong>
                                                    -{formatPrice(item.discountAmount)}
                                                </strong>
                                            </div>
                                        </div>
                                    ))
                                ) : (
                                    <p>Đơn đặt vé không áp dụng khuyến mãi.</p>
                                )}
                            </section>

                            {/* Thanh toán */}
                            <section className="admin-booking-detail-section">
                                <h5>Lịch sử thanh toán</h5>

                                {(selectedBooking.payments || []).length > 0 ? (
                                    (selectedBooking.payments || []).map((payment) => (
                                        <div
                                            className="admin-booking-detail-items"
                                            key={payment.paymentId}
                                        >
                                            <div>
                                                <span>
                                                    {payment.paymentCode}
                                                </span>
                                                <strong>
                                                    {formatPrice(payment.amount)}
                                                </strong>
                                            </div>

                                            <div>
                                                <span>
                                                    {getPaymentMethodLabel(payment.paymentMethod)}
                                                    {" · "}
                                                    {payment.paymentProvider || "—"}
                                                </span>
                                                <strong>
                                                    {payment.paymentStatus}
                                                </strong>
                                            </div>

                                            <div>
                                                <span>
                                                    Mã giao dịch:{" "}
                                                    {payment.transactionCode || "Chưa có"}
                                                </span>
                                            </div>

                                            <div>
                                                <span>
                                                    Thời gian:{" "}
                                                    {formatDateTime(payment.paidAt)}
                                                </span>
                                            </div>

                                            {payment.failureReason && (
                                                <div>
                                                    <span>
                                                        Lý do thất bại:{" "}
                                                        {payment.failureReason}
                                                    </span>
                                                </div>
                                            )}
                                        </div>
                                    ))
                                ) : (
                                    <p>Chưa có thông tin thanh toán.</p>
                                )}
                            </section>

                            {/* Tổng tiền */}
                            <section className="admin-booking-detail-section">
                                <h5>Tổng kết đơn đặt vé</h5>

                                <div className="admin-booking-detail-items">
                                    <div>
                                        <span>Tiền vé</span>
                                        <strong>
                                            {formatPrice(selectedBooking.ticketAmount)}
                                        </strong>
                                    </div>

                                    <div>
                                        <span>Tiền sản phẩm</span>
                                        <strong>
                                            {formatPrice(selectedBooking.productAmount)}
                                        </strong>
                                    </div>

                                    <div>
                                        <span>Giảm giá</span>
                                        <strong>
                                            -{formatPrice(selectedBooking.discountAmount)}
                                        </strong>
                                    </div>
                                </div>

                                <div className="admin-booking-detail-grand-total">
                                    <span>Tổng thanh toán</span>
                                    <strong>
                                        {formatPrice(selectedBooking.totalAmount)}
                                    </strong>
                                </div>
                            </section>

                            {/* Thông tin trạng thái */}
                            <section className="admin-booking-detail-section">
                                <h5>Thông tin hệ thống</h5>

                                <div className="admin-booking-detail-grid">
                                    <div>
                                        <span>Trạng thái thanh toán</span>
                                        <strong>
                                            {getPaymentStatusLabel(
                                                selectedBooking.paymentStatus
                                            )}
                                        </strong>
                                    </div>

                                    <div>
                                        <span>Ngày xác nhận</span>
                                        <strong>
                                            {formatDateTime(selectedBooking.confirmedAt)}
                                        </strong>
                                    </div>

                                    <div>
                                        <span>Thời hạn đơn</span>
                                        <strong>
                                            {formatDateTime(selectedBooking.expiredAt)}
                                        </strong>
                                    </div>

                                    <div>
                                        <span>Cập nhật lần cuối</span>
                                        <strong>
                                            {formatDateTime(selectedBooking.updatedAt)}
                                        </strong>
                                    </div>
                                </div>
                            </section>
                        </div>

                        <div className="admin-booking-modal-footer">
                            <button
                                type="button"
                                className="close"
                                onClick={handleCloseDetail}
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

export default AdminBookings;
