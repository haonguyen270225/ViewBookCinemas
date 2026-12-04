
import api from "./api.js";

// Chuẩn hóa thông báo lỗi từ Backend
const getErrorMessage = (error, fallbackMessage) => {
    return (
        error.response?.data?.message ||
        error.response?.data?.title ||
        error.message ||
        fallbackMessage
    );
};

// Lấy danh sách đặt vé và lọc dữ liệu
export const getAdminBookings = async (filters = {}) => {
    try {
        const response = await api.get("/bookings", {
            params: {
                userId: filters.userId || undefined,
                bookingCode: filters.bookingCode?.trim() || undefined,
                bookingStatus:
                    filters.bookingStatus || undefined,
                paymentStatus:
                    filters.paymentStatus || undefined,
                fromDate: filters.fromDate || undefined,
                toDate: filters.toDate || undefined
            }
        });

        return Array.isArray(response.data)
            ? response.data
            : [];
    } catch (error) {
        throw new Error(
            getErrorMessage(
                error,
                "Không thể tải danh sách đặt vé."
            )
        );
    }
};

// Lấy chi tiết một đơn đặt vé
export const getAdminBookingById = async (bookingId) => {
    try {
        const response = await api.get(
            `/bookings/${bookingId}`
        );

        return response.data;
    } catch (error) {
        if (error.response?.status === 404) {
            return null;
        }

        throw new Error(
            getErrorMessage(
                error,
                "Không thể tải chi tiết đơn đặt vé."
            )
        );
    }
};

// Lấy thống kê đặt vé
export const getAdminBookingStatistics = async (
    filters = {}
) => {
    try {
        const response = await api.get(
            "/bookings/statistics",
            {
                params: {
                    fromDate: filters.fromDate || undefined,
                    toDate: filters.toDate || undefined
                }
            }
        );

        return response.data;
    } catch (error) {
        throw new Error(
            getErrorMessage(
                error,
                "Không thể tải thống kê đặt vé."
            )
        );
    }
};
