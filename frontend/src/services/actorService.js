
import api from "./api";

// Lấy danh sách diễn viên
export const getActors = async (keyword = "") => {
    try {
        const response = await api.get("/actors", {
            params: keyword.trim()
                ? { keyword: keyword.trim() }
                : {}
        });

        return response.data;
    } catch (error) {
        console.error("Không thể tải danh sách diễn viên:", error);

        throw new Error(
            error.response?.data?.message ||
            "Không thể tải danh sách diễn viên."
        );
    }
};

// Lấy thông tin diễn viên theo ID
export const getActorById = async (actorId) => {
    try {
        const response = await api.get(`/actors/${actorId}`);

        return response.data;
    } catch (error) {
        console.error("Không thể tải thông tin diễn viên:", error);

        throw new Error(
            error.response?.data?.message ||
            "Không thể tải thông tin diễn viên."
        );
    }
};

// Lấy danh sách phim của diễn viên
export const getMoviesByActor = async (actorId) => {
    try {
        const response = await api.get(
            `/actors/${actorId}/movies`
        );

        return response.data;
    } catch (error) {
        console.error("Không thể tải danh sách phim của diễn viên:", error);

        throw new Error(
            error.response?.data?.message ||
            "Không thể tải danh sách phim của diễn viên."
        );
    }
};

// Thêm diễn viên
export const createActor = async (actorData) => {
    try {
        const response = await api.post("/actors", actorData);

        return response.data;
    } catch (error) {
        console.error("Không thể thêm diễn viên:", error);

        throw new Error(
            error.response?.data?.message ||
            "Không thể thêm diễn viên."
        );
    }
};

// Cập nhật diễn viên
export const updateActor = async (actorId, actorData) => {
    try {
        const response = await api.put(
            `/actors/${actorId}`,
            actorData
        );

        return response.data;
    } catch (error) {
        console.error("Không thể cập nhật diễn viên:", error);

        throw new Error(
            error.response?.data?.message ||
            "Không thể cập nhật diễn viên."
        );
    }
};

// Xóa diễn viên
export const deleteActor = async (actorId) => {
    try {
        const response = await api.delete(`/actors/${actorId}`);

        return response.data;
    } catch (error) {
        console.error("Không thể xóa diễn viên:", error);

        throw new Error(
            error.response?.data?.message ||
            "Không thể xóa diễn viên."
        );
    }
};
