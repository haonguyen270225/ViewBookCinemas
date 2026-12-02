
import api from "./api.js";

// Lấy danh sách phiên bản phim
export const getMovieVersions = async (movieId = null) => {
    try {
        const response = await api.get("/movie-versions", {
            params: movieId
                ? { movieId, activeOnly: true }
                : { activeOnly: true }
        });

        return (response.data || []).map((item) => ({
            movieVersionId: item.movieVersionId,
            movieId: item.movieId,
            versionName: item.versionName || "",
            audioLanguage: item.audioLanguage || "",
            subtitleLanguage: item.subtitleLanguage || null,
            versionType: item.versionType || "",
            status: item.status
        }));
    } catch (error) {
        console.error("Không thể tải phiên bản phim:", error);

        const status = error.response?.status;
        const message = error.response?.data?.message;

        if (status === 400 && message) {
            throw new Error(message);
        }

        throw new Error(
            error.message || "Không thể tải danh sách phiên bản phim."
        );
    }
};

// Lấy phiên bản theo phim
export const getMovieVersionsByMovieId = async (movieId) => {
    if (!movieId) return [];

    return getMovieVersions(movieId);
};
