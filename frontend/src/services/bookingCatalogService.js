import api from "./api.js";

// Kiểm tra dữ liệu danh sách trả về từ API
const ensureArray = (data, label) => {
    if (!Array.isArray(data)) {
        throw new Error(`Dữ liệu ${label} từ máy chủ không hợp lệ.`);
    }

    return data;
};

// Kiểm tra thời gian hoạt động của Combo
// endDate dạng ngày sẽ được tính đến 23:59:59.999
const isComboAvailableByDate = (combo) => {
    const now = new Date();

    if (combo.startDate) {
        const startDate = new Date(combo.startDate);

        if (!Number.isNaN(startDate.getTime())) {
            startDate.setHours(0, 0, 0, 0);

            if (now < startDate) {
                return false;
            }
        }
    }

    if (combo.endDate) {
        const endDate = new Date(combo.endDate);

        if (!Number.isNaN(endDate.getTime())) {
            endDate.setHours(23, 59, 59, 999);

            if (now > endDate) {
                return false;
            }
        }
    }

    return true;
};

// Lấy danh mục, sản phẩm và Combo cho khách hàng đặt vé
export const getBookingCatalog = async () => {
    try {
        const [
            categoriesResponse,
            productsResponse,
            combosResponse
        ] = await Promise.all([
            api.get("/product-categories", {
                params: { status: "Active" }
            }),

            api.get("/products", {
                params: { status: "Active" }
            }),

            api.get("/combos", {
                params: { status: "Active" }
            })
        ]);

        const categories = ensureArray(
            categoriesResponse.data,
            "danh mục sản phẩm"
        ).filter((category) => category.status === true);

        const activeCategoryIds = new Set(
            categories.map((category) => Number(category.categoryId))
        );

        const products = ensureArray(
            productsResponse.data,
            "sản phẩm"
        ).filter(
            (product) =>
                product.status === "Active" &&
                activeCategoryIds.has(Number(product.categoryId))
        );

        const combos = ensureArray(
            combosResponse.data,
            "Combo"
        ).filter(
            (combo) =>
                combo.status === "Active" &&
                isComboAvailableByDate(combo)
        );

        return {
            categories,
            products,
            combos
        };
    } catch (error) {
        console.error("Không thể tải dữ liệu Bắp Nước:", error);

        const message =
            error.response?.data?.message ||
            error.message ||
            "Không thể tải danh sách Bắp Nước và Combo.";

        throw new Error(message);
    }
};