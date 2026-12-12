
import api from "./api.js";

//====================================================
// Chuẩn hóa lỗi từ Backend
//====================================================

const getErrorMessage = (error) => {
    const data = error.response?.data;

    if (data?.message) return data.message;
    if (data?.title) return data.title;

    if (data?.errors) {
        const messages = Object.values(data.errors).flat();
        if (messages.length > 0) return messages[0];
    }

    return error.message || "Không thể xử lý danh mục sản phẩm.";
};

//====================================================
// Chuẩn hóa dữ liệu Backend -> Frontend
//====================================================

const normalizeCategory = (category) => {
    if (!category) return null;

    return {
        categoryId: category.categoryId,
        categoryName: category.categoryName || "",
        description: category.description || "",
        status: Boolean(category.status),
        productCount: Number(category.productCount) || 0,
        createdAt: category.createdAt || null,
        updatedAt: category.updatedAt || null
    };
};

//====================================================
// Chuẩn hóa dữ liệu Frontend -> Backend
//====================================================

const buildCategoryRequest = (data) => ({
    categoryName: String(data.categoryName || "").trim(),
    description: String(data.description || "").trim(),
    status: Boolean(data.status)
});

//====================================================
// Lấy danh sách danh mục
//====================================================

export const getCategories = async (filters = {}) => {
    try {
        const params = {};

        if (filters.keyword?.trim()) {
            params.keyword = filters.keyword.trim();
        }

        if (filters.status === true) {
            params.status = "Active";
        } else if (filters.status === false) {
            params.status = "Inactive";
        }

        const response = await api.get("/product-categories", { params });

        if (!Array.isArray(response.data)) {
            throw new Error("Danh sách danh mục từ Backend không hợp lệ.");
        }

        return response.data.map(normalizeCategory);
    } catch (error) {
        console.error("Không thể tải danh sách danh mục:", error);
        throw new Error(getErrorMessage(error));
    }
};

//====================================================
// Lấy danh mục theo ID
//====================================================

export const getCategoryById = async (id) => {
    try {
        const response = await api.get(
            `/product-categories/${Number(id)}`
        );

        return normalizeCategory(response.data);
    } catch (error) {
        console.error("Không thể tải danh mục:", error);
        throw new Error(getErrorMessage(error));
    }
};

//====================================================
// Lấy danh sách danh mục đang hoạt động
//====================================================

export const getActiveCategories = async () => {
    return getCategories({ status: true });
};

//====================================================
// Thêm danh mục
//====================================================

export const createCategory = async (categoryData) => {
    try {
        const response = await api.post(
            "/product-categories",
            buildCategoryRequest(categoryData)
        );

        return normalizeCategory(response.data);
    } catch (error) {
        console.error("Không thể tạo danh mục:", error);
        throw new Error(getErrorMessage(error));
    }
};

//====================================================
// Cập nhật danh mục
//====================================================

export const updateCategory = async (id, categoryData) => {
    try {
        const response = await api.put(
            `/product-categories/${Number(id)}`,
            buildCategoryRequest(categoryData)
        );

        return normalizeCategory(response.data);
    } catch (error) {
        console.error("Không thể cập nhật danh mục:", error);
        throw new Error(getErrorMessage(error));
    }
};

//====================================================
// Cập nhật trạng thái danh mục
//====================================================

export const updateCategoryStatus = async (id, status) => {
    if (typeof status !== "boolean") {
        throw new Error("Trạng thái danh mục không hợp lệ.");
    }

    try {
        const response = await api.patch(
            `/product-categories/${Number(id)}/status`,
            { status }
        );

        return normalizeCategory(response.data);
    } catch (error) {
        console.error("Không thể cập nhật trạng thái:", error);
        throw new Error(getErrorMessage(error));
    }
};

//====================================================
// Xóa danh mục
//====================================================

export const deleteCategory = async (id) => {
    try {
        await api.delete(`/product-categories/${Number(id)}`);
        return true;
    } catch (error) {
        console.error("Không thể xóa danh mục:", error);
        throw new Error(getErrorMessage(error));
    }
};

//====================================================
// Thống kê danh mục
//====================================================

export const getCategoryStatistics = async () => {
    try {
        const response = await api.get("/product-categories/statistics");
        const data = response.data;

        return {
            total: Number(data?.totalCategories) || 0,
            active: Number(data?.activeCategories) || 0,
            inactive: Number(data?.inactiveCategories) || 0,
            products: Number(data?.totalProducts) || 0
        };
    } catch (error) {
        console.error("Không thể tải thống kê danh mục:", error);
        throw new Error(getErrorMessage(error));
    }
};
