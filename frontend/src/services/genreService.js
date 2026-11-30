
import api from "./api.js";

// =====================================================
// GENRE API SERVICE
// =====================================================

// Chuẩn hóa lỗi trả về từ backend
const getErrorMessage = (error, defaultMessage) => {
    const status = error.response?.status;
    const responseData = error.response?.data;

    if (status === 401) {
        return "Phiên đăng nhập không hợp lệ hoặc đã hết hạn. Vui lòng đăng nhập lại.";
    }

    if (status === 403) {
        return "Bạn không có quyền thực hiện thao tác này.";
    }

    if (responseData?.message) {
        return responseData.message;
    }

    if (responseData?.errors) {
        return Object.values(responseData.errors)
            .flat()
            .join("\n");
    }

    return error.message || defaultMessage;
};

// Chuyển trạng thái bool API sang giao diện
const mapStatusFromApi = (status) => {
    return status ? "Đang sử dụng" : "Ngừng sử dụng";
};

// Chuyển trạng thái giao diện sang bool API
const mapStatusToApi = (status) => {
    return status === "Đang sử dụng";
};

// Chuyển dữ liệu API sang cấu trúc frontend
const mapGenreFromApi = (genre) => ({
    id: genre.genreId,
    genreId: genre.genreId,

    name: genre.genreName || "",
    description: genre.description || "",

    slug: createSlug(genre.genreName || ""),

    status: mapStatusFromApi(genre.status),

    createdAt: genre.createdAt,
    updatedAt: genre.updatedAt
});

// Tạo slug từ tên thể loại
export const createSlug = (value) => {
    return value
        .toLowerCase()
        .normalize("NFD")
        .replace(/[\u0300-\u036f]/g, "")
        .replace(/đ/g, "d")
        .replace(/[^a-z0-9]+/g, "-")
        .replace(/^-|-$/g, "");
};

// Chuyển dữ liệu frontend thành DTO backend
const mapGenreToApi = (genreData) => ({
    genreName: genreData.name?.trim() || "",
    description: genreData.description?.trim() || null,
    status: mapStatusToApi(genreData.status)
});

// =====================================================
// GET GENRES
// =====================================================

export const getGenres = async () => {
    try {
        const response = await api.get("/genres");

        return (response.data || []).map(mapGenreFromApi);
    } catch (error) {
        console.error("Không thể tải danh sách thể loại:", error);

        throw new Error(
            getErrorMessage(
                error,
                "Không thể tải danh sách thể loại."
            )
        );
    }
};

// GET GENRE BY ID
export const getGenreById = async (id) => {
    try {
        const response = await api.get(`/genres/${id}`);

        return mapGenreFromApi(response.data);
    } catch (error) {
        console.error("Không thể tải thông tin thể loại:", error);

        throw new Error(
            getErrorMessage(
                error,
                "Không thể tải thông tin thể loại."
            )
        );
    }
};

// =====================================================
// CREATE GENRE
// =====================================================

export const createGenre = async (genreData) => {
    try {
        const payload = mapGenreToApi(genreData);

        const response = await api.post("/genres", payload);

        return mapGenreFromApi(response.data);
    } catch (error) {
        console.error("Không thể thêm thể loại:", error);

        throw new Error(
            getErrorMessage(
                error,
                "Không thể thêm thể loại."
            )
        );
    }
};

// =====================================================
// UPDATE GENRE
// =====================================================

export const updateGenre = async (id, genreData) => {
    try {
        const payload = mapGenreToApi(genreData);

        const response = await api.put(
            `/genres/${id}`,
            payload
        );

        return mapGenreFromApi(response.data);
    } catch (error) {
        console.error("Không thể cập nhật thể loại:", error);

        throw new Error(
            getErrorMessage(
                error,
                "Không thể cập nhật thể loại."
            )
        );
    }
};

// =====================================================
// DELETE GENRE
// =====================================================

export const deleteGenre = async (id) => {
    try {
        await api.delete(`/genres/${id}`);

        return true;
    } catch (error) {
        console.error("Không thể xóa thể loại:", error);

        throw new Error(
            getErrorMessage(
                error,
                "Không thể xóa thể loại."
            )
        );
    }
};
