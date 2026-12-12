import api from "./api.js";

let cachedCategories = [];

const handleError = (error, fallbackMessage) => {
    const message =
        error.response?.data?.message ||
        error.response?.data?.title ||
        error.message ||
        fallbackMessage;

    throw new Error(message);
};

//====================================================
// Danh mục sản phẩm
//====================================================

export const getCategories = async () => {
    try {
        const response = await api.get("/product-categories");

        cachedCategories = Array.isArray(response.data)
            ? response.data
            : [];

        return cachedCategories;
    } catch (error) {
        handleError(error, "Không thể tải danh sách danh mục.");
    }
};

export const getActiveCategories = () => {
    return cachedCategories.filter(
        (category) => category.status === true
    );
};

//====================================================
// Danh sách sản phẩm
//====================================================

export const getProducts = async (filters = {}) => {
    try {
        const response = await api.get("/products", {
            params: {
                keyword: filters.keyword || undefined,
                categoryId: filters.categoryId || undefined,
                status: filters.status || undefined
            }
        });

        return Array.isArray(response.data)
            ? response.data
            : [];
    } catch (error) {
        handleError(error, "Không thể tải danh sách sản phẩm.");
    }
};

//====================================================
// Thống kê sản phẩm
//====================================================

export const getProductStatistics = async () => {
    try {
        const response = await api.get("/products/statistics");
        const data = response.data || {};

        return {
            total: data.totalProducts ?? 0,
            active: data.activeProducts ?? 0,
            inactive: data.inactiveProducts ?? 0,
            stock: data.totalStockQuantity ?? 0
        };
    } catch (error) {
        handleError(error, "Không thể tải thống kê sản phẩm.");
    }
};

//====================================================
// Chi tiết sản phẩm
//====================================================

export const getProductById = async (productId) => {
    try {
        const response = await api.get(`/products/${productId}`);
        return response.data;
    } catch (error) {
        handleError(error, "Không thể tải thông tin sản phẩm.");
    }
};

//====================================================
// Chuẩn hóa dữ liệu gửi Backend
//====================================================

const normalizeProduct = (data) => ({
    categoryId: Number(data.categoryId),
    productName: String(data.productName || "").trim(),
    description: String(data.description || "").trim() || null,
    price: Number(data.price),
    imageUrl: String(data.imageUrl || "").trim() || null,
    stockQuantity: Number(data.stockQuantity),
    status: data.status
});

//====================================================
// Thêm sản phẩm
//====================================================

export const createProduct = async (productData) => {
    try {
        const response = await api.post(
            "/products",
            normalizeProduct(productData)
        );

        return response.data;
    } catch (error) {
        handleError(error, "Không thể thêm sản phẩm.");
    }
};

//====================================================
// Cập nhật sản phẩm
//====================================================

export const updateProduct = async (productId, productData) => {
    try {
        const response = await api.put(
            `/products/${productId}`,
            normalizeProduct(productData)
        );

        return response.data;
    } catch (error) {
        handleError(error, "Không thể cập nhật sản phẩm.");
    }
};

//====================================================
// Cập nhật trạng thái sản phẩm
//====================================================

export const updateProductStatus = async (productId, status) => {
    try {
        const response = await api.patch(
            `/products/${productId}/status`,
            { status }
        );

        return response.data;
    } catch (error) {
        handleError(error, "Không thể cập nhật trạng thái sản phẩm.");
    }
};

//====================================================
// Xóa sản phẩm
//====================================================

export const deleteProduct = async (productId) => {
    try {
        await api.delete(`/products/${productId}`);
        return true;
    } catch (error) {
        handleError(error, "Không thể xóa sản phẩm.");
    }
};