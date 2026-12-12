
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

    return error.message || "Không thể xử lý khuyến mãi.";
};

//====================================================
// Chuẩn hóa dữ liệu Backend -> Frontend
//====================================================

const normalizePromotion = (promotion) => {
    if (!promotion) return null;

    return {
        promotionId: promotion.promotionId,
        promotionCode: promotion.promotionCode || "",
        promotionName: promotion.promotionName || "",
        description: promotion.description || "",

        // Backend: FixedAmount
        // Frontend hiện tại: Fixed
        discountType:
            promotion.discountType === "FixedAmount"
                ? "Fixed"
                : promotion.discountType,

        discountValue: Number(promotion.discountValue) || 0,
        maxDiscountAmount:
            promotion.maxDiscountAmount === null ||
            promotion.maxDiscountAmount === undefined
                ? null
                : Number(promotion.maxDiscountAmount),

        // Backend: MinOrderAmount
        // Frontend hiện tại: minOrderValue
        minOrderValue: Number(promotion.minOrderAmount) || 0,

        // Chỉ lấy phần ngày để tương thích input type="date".
        startDate: promotion.startDate
            ? String(promotion.startDate).slice(0, 10)
            : "",

        endDate: promotion.endDate
            ? String(promotion.endDate).slice(0, 10)
            : "",

        usageLimit:
            promotion.usageLimit === null ||
            promotion.usageLimit === undefined
                ? null
                : Number(promotion.usageLimit),

        usedCount: Number(promotion.usedCount) || 0,
        status: promotion.status || "Inactive",

        createdAt: promotion.createdAt || null,
        updatedAt: promotion.updatedAt || null
    };
};

//====================================================
// Chuẩn hóa dữ liệu Frontend -> Backend
//====================================================

const buildPromotionRequest = (data) => ({
    promotionCode: String(data.promotionCode || "")
        .trim()
        .toUpperCase(),

    promotionName: String(data.promotionName || "").trim(),

    description: String(data.description || "").trim(),

    // Frontend: Fixed
    // Backend: FixedAmount
    discountType:
        data.discountType === "Fixed"
            ? "FixedAmount"
            : data.discountType,

    discountValue: Number(data.discountValue),

    maxDiscountAmount:
        data.discountType === "Percentage" &&
        data.maxDiscountAmount !== "" &&
        data.maxDiscountAmount !== null &&
        data.maxDiscountAmount !== undefined
            ? Number(data.maxDiscountAmount)
            : null,

    // Backend sử dụng MinOrderAmount.
    minOrderAmount: Number(data.minOrderValue) || 0,

    startDate: data.startDate
        ? `${data.startDate}T00:00:00`
        : null,

    endDate: data.endDate
        ? `${data.endDate}T23:59:59`
        : null,

    usageLimit:
        data.usageLimit === "" ||
        data.usageLimit === null ||
        data.usageLimit === undefined
            ? null
            : Number(data.usageLimit),

    status: data.status || "Active"
});

//====================================================
// Lấy danh sách khuyến mãi từ Backend
//====================================================

export const getPromotions = async (filters = {}) => {
    try {
        const params = {};

        if (filters.keyword) {
            params.keyword = filters.keyword;
        }

        if (filters.status && filters.status !== "All") {
            params.status = filters.status;
        }

        if (filters.discountType && filters.discountType !== "All") {
            params.discountType =
                filters.discountType === "Fixed"
                    ? "FixedAmount"
                    : filters.discountType;
        }

        const response = await api.get("/promotions", { params });

        if (!Array.isArray(response.data)) {
            throw new Error("Danh sách khuyến mãi từ Backend không hợp lệ.");
        }

        return response.data.map(normalizePromotion);
    } catch (error) {
        console.error("Không thể tải danh sách khuyến mãi:", error);
        throw new Error(getErrorMessage(error));
    }
};

//====================================================
// Lấy khuyến mãi theo ID
//====================================================

export const getPromotionById = async (id) => {
    try {
        const response = await api.get(`/promotions/${Number(id)}`);
        return normalizePromotion(response.data);
    } catch (error) {
        console.error("Không thể tải thông tin khuyến mãi:", error);
        throw new Error(getErrorMessage(error));
    }
};

//====================================================
// Lấy danh sách khuyến mãi đang hoạt động
//====================================================

const getTodayDate = () => {
    const today = new Date();

    const year = today.getFullYear();
    const month = String(today.getMonth() + 1).padStart(2, "0");
    const day = String(today.getDate()).padStart(2, "0");

    return `${year}-${month}-${day}`;
};

const isPromotionInDateRange = (promotion) => {
    const today = getTodayDate();

    if (promotion.startDate && today < promotion.startDate) {
        return false;
    }

    if (promotion.endDate && today > promotion.endDate) {
        return false;
    }

    return true;
};

export const getActivePromotions = async () => {
    const promotions = await getPromotions({ status: "Active" });

    return promotions.filter((promotion) => {
        if (!isPromotionInDateRange(promotion)) {
            return false;
        }

        if (
            promotion.usageLimit !== null &&
            promotion.usedCount >= promotion.usageLimit
        ) {
            return false;
        }

        return true;
    });
};

//====================================================
// Thêm khuyến mãi
//====================================================

export const createPromotion = async (promotionData) => {
    try {
        const payload = buildPromotionRequest(promotionData);

        const response = await api.post("/promotions", payload);

        return normalizePromotion(response.data);
    } catch (error) {
        console.error("Không thể tạo khuyến mãi:", error);
        throw new Error(getErrorMessage(error));
    }
};

//====================================================
// Cập nhật khuyến mãi
//====================================================

export const updatePromotion = async (id, promotionData) => {
    try {
        const payload = buildPromotionRequest(promotionData);

        const response = await api.put(
            `/promotions/${Number(id)}`,
            payload
        );

        return normalizePromotion(response.data);
    } catch (error) {
        console.error("Không thể cập nhật khuyến mãi:", error);
        throw new Error(getErrorMessage(error));
    }
};

//====================================================
// Cập nhật trạng thái
//====================================================

export const updatePromotionStatus = async (id, status) => {
    if (!["Active", "Inactive"].includes(status)) {
        throw new Error("Trạng thái khuyến mãi không hợp lệ.");
    }

    try {
        const response = await api.patch(
            `/promotions/${Number(id)}/status`,
            { status }
        );

        return normalizePromotion(response.data);
    } catch (error) {
        console.error("Không thể cập nhật trạng thái:", error);
        throw new Error(getErrorMessage(error));
    }
};

//====================================================
// Xóa khuyến mãi
//====================================================

export const deletePromotion = async (id) => {
    try {
        await api.delete(`/promotions/${Number(id)}`);

        return true;
    } catch (error) {
        console.error("Không thể xóa khuyến mãi:", error);
        throw new Error(getErrorMessage(error));
    }
};

//====================================================
// Tính số tiền được giảm
//====================================================

export const calculatePromotionDiscount = (
    promotion,
    orderAmount
) => {
    const amount = Number(orderAmount);

    if (!Number.isSafeInteger(amount) || amount < 0) {
        throw new Error("Giá trị đơn hàng không hợp lệ.");
    }

    if (!promotion) {
        throw new Error("Không tìm thấy thông tin khuyến mãi.");
    }

    const discountValue = Number(promotion.discountValue);

    if (!Number.isFinite(discountValue) || discountValue <= 0) {
        throw new Error("Giá trị giảm giá không hợp lệ.");
    }

    let discountAmount = 0;

    if (promotion.discountType === "Percentage") {
        discountAmount = Math.round(
            (amount * discountValue) / 100
        );

        if (promotion.maxDiscountAmount !== null) {
            const maxDiscount = Number(promotion.maxDiscountAmount);

            if (Number.isFinite(maxDiscount) && maxDiscount > 0) {
                discountAmount = Math.min(
                    discountAmount,
                    maxDiscount
                );
            }
        }
    } else if (promotion.discountType === "Fixed") {
        discountAmount = discountValue;
    } else {
        throw new Error("Loại giảm giá không hợp lệ.");
    }

    return Math.min(amount, discountAmount);
};

//====================================================
// Kiểm tra mã khuyến mãi từ Backend
//====================================================

export const validatePromotionCode = async (code, orderAmount) => {
    const normalizedCode = String(code || "")
        .trim()
        .toUpperCase();

    const amount = Number(orderAmount);

    if (!normalizedCode) {
        throw new Error("Vui lòng nhập mã khuyến mãi.");
    }

    if (!Number.isSafeInteger(amount) || amount <= 0) {
        throw new Error("Tổng giá trị đơn hàng không hợp lệ.");
    }

    try {
        // GET công khai từ Backend.
        const promotions = await getPromotions({
            keyword: normalizedCode,
            status: "Active"
        });

        const promotion = promotions.find(
            (item) =>
                item.promotionCode.toUpperCase() === normalizedCode
        );

        if (!promotion) {
            throw new Error("Mã khuyến mãi không tồn tại hoặc không hoạt động.");
        }

        if (!isPromotionInDateRange(promotion)) {
            throw new Error(
                "Mã khuyến mãi chưa có hiệu lực hoặc đã hết hạn."
            );
        }

        if (
            promotion.usageLimit !== null &&
            promotion.usedCount >= promotion.usageLimit
        ) {
            throw new Error("Mã khuyến mãi đã hết lượt sử dụng.");
        }

        if (amount < promotion.minOrderValue) {
            throw new Error(
                `Đơn hàng phải có giá trị tối thiểu ${new Intl.NumberFormat(
                    "vi-VN"
                ).format(promotion.minOrderValue)}đ để sử dụng mã này.`
            );
        }

        const discountAmount = calculatePromotionDiscount(
            promotion,
            amount
        );

        if (discountAmount <= 0) {
            throw new Error(
                "Mã khuyến mãi không tạo ra giá trị giảm hợp lệ."
            );
        }

        return {
            promotion,
            discountAmount,
            finalAmount: amount - discountAmount
        };
    } catch (error) {
        console.error("Không thể kiểm tra mã khuyến mãi:", error);
        throw new Error(getErrorMessage(error));
    }
};

//====================================================
// Thống kê khuyến mãi từ Backend
//====================================================

export const getPromotionStatistics = async () => {
    try {
        const response = await api.get("/promotions/statistics");

        return {
            total: Number(response.data?.totalPromotions) || 0,
            active: Number(response.data?.activePromotions) || 0,
            inactive: Number(response.data?.inactivePromotions) || 0,
            totalUsed: Number(response.data?.totalUsed) || 0
        };
    } catch (error) {
        console.error("Không thể tải thống kê khuyến mãi:", error);
        throw new Error(getErrorMessage(error));
    }
};

//====================================================
// Lịch sử sử dụng khuyến mãi
// Backend tự tăng UsedCount khi tạo Booking thành công.
// Không cập nhật lượt sử dụng thủ công ở Frontend.
//====================================================

export const increasePromotionUsage = async () => {
    throw new Error(
        "Lượt sử dụng khuyến mãi được Backend ghi nhận tự động khi đặt vé thành công."
    );
};

export const decreasePromotionUsage = async () => {
    throw new Error(
        "Chức năng hoàn lượt khuyến mãi cần được xử lý thông qua nghiệp vụ hủy Booking ở Backend."
    );
};
