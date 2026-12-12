
import api from "./api.js";

//====================================================
// Chuẩn hóa lỗi từ Backend
//====================================================

const getErrorMessage = (error) => {
    const data = error.response?.data;

    if (data?.message) {
        return data.message;
    }

    if (data?.title) {
        return data.title;
    }

    if (data?.errors) {
        const messages = Object.values(data.errors).flat();

        if (messages.length > 0) {
            return messages[0];
        }
    }

    return error.message || "Không thể xử lý đơn đặt vé.";
};

//====================================================
// Chuẩn hóa danh sách sản phẩm và Combo
//====================================================

const buildItems = (quantities, label) => {
    if (!quantities || typeof quantities !== "object") {
        return [];
    }

    return Object.entries(quantities)
        .filter(([, quantity]) => Number(quantity) > 0)
        .map(([id, quantity]) => {
            const normalizedId = Number(id);
            const normalizedQuantity = Number(quantity);

            if (
                !Number.isInteger(normalizedId) ||
                normalizedId <= 0 ||
                !Number.isInteger(normalizedQuantity) ||
                normalizedQuantity <= 0 ||
                normalizedQuantity > 999
            ) {
                throw new Error(
                    `Thông tin ${label} không hợp lệ.`
                );
            }

            return {
                id: normalizedId,
                quantity: normalizedQuantity
            };
        });
};

//====================================================
// Tạo đơn đặt vé qua Backend
// Giữ tương thích với cách gọi hiện tại của Booking.jsx
//====================================================

export const createBooking = async (bookingData) => {
    const {
        showtimeId,
        seatIds,
        selectedProductQuantities = {},
        selectedComboQuantities = {},
        promotionCode = null,
        paymentResult
    } = bookingData || {};

    // 1. Kiểm tra dữ liệu đầu vào

    if (
        !Number.isInteger(Number(showtimeId)) ||
        Number(showtimeId) <= 0
    ) {
        throw new Error("Mã suất chiếu không hợp lệ.");
    }

    if (!Array.isArray(seatIds) || seatIds.length === 0) {
        throw new Error("Vui lòng chọn ít nhất một ghế.");
    }

    const normalizedSeatIds = seatIds.map(Number);

    if (
        normalizedSeatIds.some(
            (seatId) =>
                !Number.isInteger(seatId) ||
                seatId <= 0
        ) ||
        new Set(normalizedSeatIds).size !== normalizedSeatIds.length
    ) {
        throw new Error("Danh sách ghế không hợp lệ hoặc bị trùng.");
    }

    if (
        !paymentResult ||
        paymentResult.paymentStatus !== "Success" ||
        !["MoMo", "Card"].includes(paymentResult.paymentMethod)
    ) {
        throw new Error("Thông tin thanh toán không hợp lệ.");
    }

    const paymentAmount = Number(paymentResult.amount);

    if (
        !Number.isSafeInteger(paymentAmount) ||
        paymentAmount <= 0
    ) {
        throw new Error("Số tiền thanh toán không hợp lệ.");
    }

    // 2. Tạo request theo BookingCreateRequestDto

    const requestData = {
        showtimeId: Number(showtimeId),
        seatIds: normalizedSeatIds,

        products: buildItems(
            selectedProductQuantities,
            "sản phẩm"
        ),

        combos: buildItems(
            selectedComboQuantities,
            "Combo"
        ),

        promotionCode: promotionCode?.trim()
            ? promotionCode.trim().toUpperCase()
            : null,

        paymentMethod: paymentResult.paymentMethod,
        paymentAmount
    };

    // 3. Gửi yêu cầu tạo đơn lên Backend

    try {
        const response = await api.post(
            "/bookings",
            requestData
        );

        const data = response.data;

        if (
            !data ||
            !data.bookingId ||
            !data.bookingCode
        ) {
            throw new Error(
                "Backend không trả về thông tin đơn đặt vé hợp lệ."
            );
        }

        // 4. Chuẩn hóa response để tương thích giao diện hiện tại

        return {
            bookingId: data.bookingId,
            bookingCode: data.bookingCode,
            bookingDate: data.bookingDate,

            bookingStatus: data.bookingStatus,
            paymentStatus: data.paymentStatus,
            paymentMethod: data.paymentMethod,

            ticketAmount: Number(data.ticketAmount) || 0,
            productAmount: Number(data.productAmount) || 0,
            discountAmount: Number(data.discountAmount) || 0,

            totalAmount: Number(data.totalAmount) || 0,

            // Giữ tên totalPrice cho giao diện cũ.
            totalPrice: Number(data.totalAmount) || 0,

            promotionCode: data.promotionCode || null,

            // Giữ cấu trúc promotion để tương thích giao diện cũ.
            promotion: data.promotionCode
                ? {
                    promotionCode: data.promotionCode
                }
                : null
        };
    } catch (error) {
        console.error("Không thể tạo đơn đặt vé:", error);

        throw new Error(getErrorMessage(error));
    }
};

//====================================================
// Lấy danh sách ghế không khả dụng từ Backend
// Không đọc dữ liệu booking trong localStorage
//====================================================

export const getBookedSeatIdsByShowtimeId = async (showtimeId) => {
    if (
        !Number.isInteger(Number(showtimeId)) ||
        Number(showtimeId) <= 0
    ) {
        throw new Error("Mã suất chiếu không hợp lệ.");
    }

    try {
        const response = await api.get(
            `/showtimes/${Number(showtimeId)}/seats`
        );

        const seats = response.data?.seats;

        if (!Array.isArray(seats)) {
            throw new Error(
                "Dữ liệu trạng thái ghế từ Backend không hợp lệ."
            );
        }

        return seats
            .filter((seat) => !seat.isAvailable)
            .map((seat) => Number(seat.seatId));
    } catch (error) {
        console.error("Không thể tải trạng thái ghế:", error);

        throw new Error(getErrorMessage(error));
    }
};
