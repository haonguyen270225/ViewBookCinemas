
import api from "./api.js";

// =====================================================
// MOVIE API SERVICE
// =====================================================

const API_STATUS_TO_UI = {
    NowShowing: "Đang chiếu",
    ComingSoon: "Sắp chiếu",
    Ended: "Ngừng chiếu"
};

const UI_STATUS_TO_API = {
    "Đang chiếu": "NowShowing",
    "Sắp chiếu": "ComingSoon",
    "Ngừng chiếu": "Ended"
};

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
        return Object.values(responseData.errors).flat().join("\n");
    }

    return error.message || defaultMessage;
};

// =====================================================
// MAP API RESPONSE
// =====================================================

const mapMovieFromApi = (movie) => ({
    id: movie.movieId,
    movieId: movie.movieId,

    title: movie.title || "",

    poster: movie.posterUrl || "",
    posterUrl: movie.posterUrl || "",

    trailerUrl: movie.trailerUrl || "",

    genres: (movie.genres || []).map(
        (genre) => genre.genreName
    ),

    genreIds: (movie.genres || []).map(
        (genre) => genre.genreId
    ),

    duration: movie.durationMinutes,

    ageRating: movie.ageRating || "",

    country: movie.language || "",
    language: movie.language || "",

    status:
        API_STATUS_TO_UI[movie.status] ||
        movie.status,

    releaseDate: movie.releaseDate || "",
    endDate: movie.endDate || "",

    description: movie.description || "",

    rating: null,
    isFeatured: false,

    createdAt: movie.createdAt,
    updatedAt: movie.updatedAt
});

// =====================================================
// GENRE API
// =====================================================

export const getActiveGenres = async () => {
    try {
        const response = await api.get("/genres");

        return (response.data || [])
            .filter((genre) => genre.status === true)
            .map((genre) => ({
                id: genre.genreId,
                name: genre.genreName
            }));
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

// =====================================================
// MAP FRONTEND DATA TO BACKEND DTO
// =====================================================

const mapMovieToApi = async (movieData) => {
    const activeGenres = await getActiveGenres();

    const genreNames = (movieData.genres || [])
        .map((genre) => String(genre).trim())
        .filter(Boolean);

    const genreIds = genreNames.map((genreName) => {
        const matchedGenre = activeGenres.find(
            (genre) =>
                genre.name.localeCompare(
                    genreName,
                    "vi",
                    { sensitivity: "base" }
                ) === 0
        );

        if (!matchedGenre) {
            throw new Error(
                `Thể loại "${genreName}" không tồn tại hoặc đã ngừng hoạt động.`
            );
        }

        return matchedGenre.id;
    });

    const uniqueGenreIds = [...new Set(genreIds)];

    if (uniqueGenreIds.length === 0) {
        throw new Error("Vui lòng chọn ít nhất một thể loại hợp lệ.");
    }

    const movieVersions = (movieData.movieVersions || []).map((version) => ({
        versionName: version.versionName?.trim() || "",
        audioLanguage: version.audioLanguage?.trim() || "",
        subtitleLanguage:
            version.subtitleLanguage?.trim() || null,
        versionType: version.versionType || "Original",
        status: version.status !== false
    }));

    return {
        title: movieData.title?.trim() || "",
        description: movieData.description?.trim() || null,

        durationMinutes: Number(movieData.duration),

        releaseDate: movieData.releaseDate || null,
        endDate: movieData.endDate || null,

        ageRating: movieData.ageRating || null,

        language:
            movieData.language?.trim() ||
            movieData.country?.trim() ||
            null,

        director: movieData.director?.trim() || null,

        posterUrl:
            movieData.posterUrl?.trim() ||
            movieData.poster?.trim() ||
            null,

        trailerUrl: movieData.trailerUrl?.trim() || null,

        status:
            UI_STATUS_TO_API[movieData.status] ||
            movieData.status ||
            "ComingSoon",

        genreIds: uniqueGenreIds,

        // Phiên bản phim được gửi cùng yêu cầu tạo phim.
        movieVersions
    };
};

// =====================================================
// MOVIE CRUD
// =====================================================

export const getMovies = async () => {
    try {
        const response = await api.get("/movies");

        return (response.data || []).map(mapMovieFromApi);
    } catch (error) {
        console.error("Không thể tải danh sách phim:", error);

        throw new Error(
            getErrorMessage(error, "Không thể tải danh sách phim.")
        );
    }
};

export const getMovieById = async (id) => {
    try {
        const response = await api.get(`/movies/${id}`);

        return mapMovieFromApi(response.data);
    } catch (error) {
        console.error("Không thể tải thông tin phim:", error);

        throw new Error(
            getErrorMessage(error, "Không thể tải thông tin phim.")
        );
    }
};

export const searchMovies = async (keyword) => {
    try {
        const response = await api.get("/movies/search", {
            params: { keyword }
        });

        return (response.data || []).map(mapMovieFromApi);
    } catch (error) {
        console.error("Không thể tìm kiếm phim:", error);

        throw new Error(
            getErrorMessage(error, "Không thể tìm kiếm phim.")
        );
    }
};

export const createMovie = async (movieData) => {
    try {
        const payload = await mapMovieToApi(movieData);

        const response = await api.post("/movies", payload);

        return mapMovieFromApi(response.data);
    } catch (error) {
        console.error("Không thể thêm phim:", error);

        throw new Error(
            getErrorMessage(error, "Không thể thêm phim.")
        );
    }
};

export const updateMovie = async (id, movieData) => {
    try {
        const payload = await mapMovieToApi(movieData);

        const response = await api.put(`/movies/${id}`, payload);

        return mapMovieFromApi(response.data);
    } catch (error) {
        console.error("Không thể cập nhật phim:", error);

        throw new Error(
            getErrorMessage(error, "Không thể cập nhật phim.")
        );
    }
};

export const deleteMovie = async (id) => {
    try {
        await api.delete(`/movies/${id}`);

        return true;
    } catch (error) {
        console.error("Không thể xóa phim:", error);

        throw new Error(
            getErrorMessage(error, "Không thể xóa phim.")
        );
    }
};
