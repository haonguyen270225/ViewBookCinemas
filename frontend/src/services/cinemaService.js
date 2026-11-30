
import api from "./api.js";

//========================= Helpers =========================

// Chuyển dữ liệu từ Backend sang cấu trúc mà AdminCinemas.jsx đang sử dụng.
const mapCinemaFromApi = (cinema) => {
    if (!cinema) return null;

    return {
        id: cinema.cinemaId,
        name: cinema.cinemaName,
        address: cinema.address,
        province: cinema.province,
        district: cinema.district ?? "",
        ward: cinema.ward ?? "",
        phone: cinema.phoneNumber ?? "",
        email: cinema.email ?? "",
        description: cinema.description ?? "",
        image: cinema.imageUrl ?? "",
        openingTime: cinema.openingTime?.slice(0, 5) ?? "",
        closingTime: cinema.closingTime?.slice(0, 5) ?? "",
        status: cinema.status,
        createdAt: cinema.createdAt,
        updatedAt: cinema.updatedAt
    };
};

// Chuyển dữ liệu từ giao diện sang cấu trúc DTO của Backend.
const mapCinemaToApi = (cinema) => ({
    cinemaName: cinema.name?.trim(),
    address: cinema.address?.trim(),
    province: cinema.province?.trim(),
    district: cinema.district?.trim() || null,
    ward: cinema.ward?.trim() || null,
    phoneNumber: cinema.phone?.trim() || null,
    email: cinema.email?.trim() || null,
    description: cinema.description?.trim() || null,
    imageUrl: cinema.image?.trim() || null,
    openingTime: cinema.openingTime || null,
    closingTime: cinema.closingTime || null,
    status: cinema.status
});

// Lấy thông báo lỗi từ Backend hoặc Axios.
const getErrorMessage = (error, fallbackMessage) => {
    const responseData = error.response?.data;

    if (typeof responseData === "string" && responseData.trim()) {
        return responseData;
    }

    if (responseData?.message) {
        return responseData.message;
    }

    if (responseData?.title) {
        return responseData.title;
    }

    return error.message || fallbackMessage;
};

//========================= Cinema API =========================

// Lấy danh sách rạp chiếu.
export const getCinemas = async () => {
    try {
        const response = await api.get("/cinemas");

        return Array.isArray(response.data)
            ? response.data.map(mapCinemaFromApi)
            : [];
    } catch (error) {
        throw new Error(
            getErrorMessage(error, "Không thể tải danh sách rạp chiếu.")
        );
    }
};

// Lấy thông tin chi tiết rạp theo ID.
export const getCinemaById = async (cinemaId) => {
    try {
        const response = await api.get(`/cinemas/${cinemaId}`);

        return mapCinemaFromApi(response.data);
    } catch (error) {
        if (error.response?.status === 404) {
            return null;
        }

        throw new Error(
            getErrorMessage(error, "Không thể tải thông tin rạp chiếu.")
        );
    }
};

// Tạo rạp chiếu mới.
export const createCinema = async (cinemaData) => {
    try {
        const payload = mapCinemaToApi(cinemaData);
        const response = await api.post("/cinemas", payload);

        return mapCinemaFromApi(response.data);
    } catch (error) {
        throw new Error(
            getErrorMessage(error, "Không thể tạo rạp chiếu.")
        );
    }
};

// Cập nhật thông tin rạp chiếu.
export const updateCinema = async (cinemaId, cinemaData) => {
    try {
        const payload = mapCinemaToApi(cinemaData);
        const response = await api.put(
            `/cinemas/${cinemaId}`,
            payload
        );

        return mapCinemaFromApi(response.data);
    } catch (error) {
        throw new Error(
            getErrorMessage(error, "Không thể cập nhật rạp chiếu.")
        );
    }
};

// Xóa rạp chiếu.
export const deleteCinema = async (cinemaId) => {
    try {
        const response = await api.delete(`/cinemas/${cinemaId}`);

        return response.data;
    } catch (error) {
        throw new Error(
            getErrorMessage(error, "Không thể xóa rạp chiếu.")
        );
    }
};
