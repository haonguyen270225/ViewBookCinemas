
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

// Lấy danh sách giao dịch
export const getPayments = async (filters = {}) => {
    try {
        const response = await api.get("/payments", {
            params: {
                bookingId: filters.bookingId || undefined,
                paymentMethod: filters.paymentMethod || undefined,
                paymentStatus: filters.paymentStatus || undefined,
                fromDate: filters.fromDate || undefined,
                toDate: filters.toDate || undefined
            }
        });

        return Array.isArray(response.data) ? response.data : [];
    } catch (error) {
        throw new Error(
            getErrorMessage(error, "Không thể tải danh sách thanh toán.")
        );
    }
};

// Lấy giao dịch theo ID
export const getPaymentById = async (paymentId) => {
    try {
        const response = await api.get(`/payments/${paymentId}`);
        return response.data;
    } catch (error) {
        if (error.response?.status === 404) {
            return null;
        }

        throw new Error(
            getErrorMessage(error, "Không thể tải thông tin giao dịch.")
        );
    }
};

// Lấy giao dịch theo mã thanh toán
export const getPaymentByCode = async (paymentCode) => {
    try {
        const payments = await getPayments();

        return (
            payments.find(
                (payment) => payment.paymentCode === paymentCode
            ) || null
        );
    } catch (error) {
        throw error;
    }
};

// Lấy giao dịch theo mã đơn đặt vé
export const getPaymentByBookingId = async (bookingId) => {
    try {
        const payments = await getPayments({ bookingId });

        return payments[0] || null;
    } catch (error) {
        throw error;
    }
};

// Lấy thống kê thanh toán
export const getPaymentStatistics = async (filters = {}) => {
    try {
        const response = await api.get("/payments/statistics", {
            params: {
                fromDate: filters.fromDate || undefined,
                toDate: filters.toDate || undefined
            }
        });

        return response.data;
    } catch (error) {
        throw new Error(
            getErrorMessage(error, "Không thể tải thống kê thanh toán.")
        );
    }
};
