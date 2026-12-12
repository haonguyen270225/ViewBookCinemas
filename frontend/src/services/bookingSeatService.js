
import api from "./api.js";

// Chuẩn hóa lỗi từ Backend
const getErrorMessage = (error) => {
    return (
        error.response?.data?.message ||
        error.response?.data?.title ||
        error.message ||
        "Không thể tải sơ đồ ghế của suất chiếu."
    );
};

// Lấy sơ đồ ghế theo suất chiếu
export const getBookingSeatsByShowtimeId = async (showtimeId) => {
    if (!Number.isInteger(Number(showtimeId)) || Number(showtimeId) <= 0) {
        throw new Error("Mã suất chiếu không hợp lệ.");
    }

    try {
        const response = await api.get(
            `/showtimes/${showtimeId}/seats`
        );

        const data = response.data;

        if (!Array.isArray(data?.seats)) {
            throw new Error("Dữ liệu sơ đồ ghế từ máy chủ không hợp lệ.");
        }

        const seats = data.seats.map((seat) => ({
            seatId: Number(seat.seatId),
            roomId: Number(data.roomId),

            seatTypeId: Number(seat.seatTypeId),
            seatTypeName: seat.seatTypeName || "",

            additionalPrice: Number(seat.additionalPrice) || 0,

            seatRow: seat.seatRow,
            seatNumber: Number(seat.seatNumber),
            seatCode: seat.seatCode,

            // SeatMap và Booking.jsx hiện sử dụng thuộc tính status.
            status: seat.isAvailable ? "Active" : "Inactive",

            seatStatus: seat.seatStatus,
            isAvailable: Boolean(seat.isAvailable),

            totalPrice: Number(seat.totalPrice) || 0
        }));

        return {
            showtimeId: Number(data.showtimeId),
            roomId: Number(data.roomId),
            basePrice: Number(data.basePrice) || 0,
            seats
        };
    } catch (error) {
        console.error("Không thể tải sơ đồ ghế:", error);

        throw new Error(getErrorMessage(error));
    }
};
