
import api from "./api.js";

const COMBO_STATUS_OPTIONS = ["Active", "Inactive"];

const getErrorMessage = (error) => {
    return (
        error.response?.data?.message ||
        error.response?.data?.title ||
        error.message ||
        "Không thể xử lý dữ liệu Combo."
    );
};

const normalizeCombo = (combo) => ({
    ...combo,
    comboId: Number(combo.comboId),
    price: Number(combo.price),
    stockQuantity: Number(combo.stockQuantity ?? 0),
    status: combo.status || "Active",
    startDate: combo.startDate || null,
    endDate: combo.endDate || null
});

const validateCombo = (data) => {
    if (!data?.comboName?.trim()) {
        throw new Error("Vui lòng nhập tên combo.");
    }

    if (!data?.description?.trim()) {
        throw new Error("Vui lòng nhập mô tả combo.");
    }

    const price = Number(data.price);

    if (
        !Number.isSafeInteger(price) ||
        price < 1000 ||
        price % 1000 !== 0
    ) {
        throw new Error(
            "Giá combo phải là số nguyên dương và chia hết cho 1.000 VNĐ."
        );
    }

    const stockQuantity = Number(data.stockQuantity);

    if (
        !Number.isSafeInteger(stockQuantity) ||
        stockQuantity < 0
    ) {
        throw new Error(
            "Số lượng tồn kho phải là số nguyên không âm."
        );
    }

    if (!COMBO_STATUS_OPTIONS.includes(data.status)) {
        throw new Error("Trạng thái combo không hợp lệ.");
    }

    if (
        data.startDate &&
        data.endDate &&
        new Date(data.endDate) <= new Date(data.startDate)
    ) {
        throw new Error(
            "Ngày kết thúc phải sau ngày bắt đầu."
        );
    }
};

const normalizePayload = (data) => ({
    comboName: data.comboName.trim(),
    description: data.description.trim(),
    price: Number(data.price),
    stockQuantity: Number(data.stockQuantity),
    imageUrl: data.imageUrl?.trim() || null,
    status: data.status,
    startDate: data.startDate || null,
    endDate: data.endDate || null
});

// Lấy toàn bộ Combo từ Backend

export const getCombos = async () => {
    try {
        const response = await api.get("/combos");

        if (!Array.isArray(response.data)) {
            throw new Error(
                "Danh sách Combo từ máy chủ không hợp lệ."
            );
        }

        return response.data.map(normalizeCombo);
    } catch (error) {
        console.error("Không thể tải danh sách Combo:", error);
        throw new Error(getErrorMessage(error));
    }
};

// Lấy Combo theo ID

export const getComboById = async (id) => {
    try {
        const response = await api.get(`/combos/${id}`);
        return normalizeCombo(response.data);
    } catch (error) {
        console.error("Không thể tải Combo:", error);
        throw new Error(getErrorMessage(error));
    }
};

// Lấy Combo đang kinh doanh và còn hàng

export const getActiveCombos = async () => {
    const combos = await getCombos();
    const now = new Date();

    return combos.filter((combo) => {
        if (
            combo.status !== "Active" ||
            combo.stockQuantity <= 0
        ) {
            return false;
        }

        if (
            combo.startDate &&
            new Date(combo.startDate) > now
        ) {
            return false;
        }

        if (
            combo.endDate &&
            new Date(combo.endDate) < now
        ) {
            return false;
        }

        return true;
    });
};

// Thêm Combo

export const createCombo = async (comboData) => {
    try {
        validateCombo(comboData);

        const response = await api.post(
            "/combos",
            normalizePayload(comboData)
        );

        return normalizeCombo(response.data);
    } catch (error) {
        console.error("Không thể tạo Combo:", error);
        throw new Error(getErrorMessage(error));
    }
};

// Cập nhật Combo

export const updateCombo = async (id, comboData) => {
    try {
        validateCombo(comboData);

        const response = await api.put(
            `/combos/${id}`,
            normalizePayload(comboData)
        );

        return normalizeCombo(response.data);
    } catch (error) {
        console.error("Không thể cập nhật Combo:", error);
        throw new Error(getErrorMessage(error));
    }
};

// Cập nhật trạng thái Combo

export const updateComboStatus = async (id, status) => {
    try {
        if (!COMBO_STATUS_OPTIONS.includes(status)) {
            throw new Error("Trạng thái combo không hợp lệ.");
        }

        const response = await api.patch(
            `/combos/${id}/status`,
            { status }
        );

        return normalizeCombo(response.data);
    } catch (error) {
        console.error("Không thể cập nhật trạng thái Combo:", error);
        throw new Error(getErrorMessage(error));
    }
};

// Xóa Combo

export const deleteCombo = async (id) => {
    try {
        await api.delete(`/combos/${id}`);
        return true;
    } catch (error) {
        console.error("Không thể xóa Combo:", error);
        throw new Error(getErrorMessage(error));
    }
};

// Ngừng kinh doanh Combo

export const deactivateCombo = async (id) => {
    return updateComboStatus(id, "Inactive");
};

// Kích hoạt Combo

export const activateCombo = async (id) => {
    return updateComboStatus(id, "Active");
};

// Các hàm tồn kho cũ chỉ thuộc luồng booking LocalStorage.
// Booking hiện tại đã chuyển sang CustomerBookingService và
// Backend tự trừ tồn kho trong transaction tạo đơn.

export const decreaseComboStock = async () => {
    throw new Error(
        "Tồn kho Combo được Backend tự động cập nhật khi tạo đơn đặt vé."
    );
};

export const restoreComboStock = async () => {
    throw new Error(
        "Không hỗ trợ hoàn tồn kho Combo từ luồng LocalStorage cũ."
    );
};
