
import api from "./api.js";

//=================== Chuẩn hóa lỗi API ========================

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

//=================== Chuẩn hóa dữ liệu API ========================

const mapShowtimeFromApi = (item) => ({
    id: item.showtimeId,
    showtimeId: item.showtimeId,

    movieVersionId: item.movieVersionId,
    movieId: item.movieId,
    movieTitle: item.movieTitle || "",

    movieVersion: item.versionName || "",
    versionName: item.versionName || "",
    audioLanguage: item.audioLanguage || "",
    subtitleLanguage: item.subtitleLanguage || null,
    versionType: item.versionType || "",

    cinemaId: item.cinemaId,
    cinemaName: item.cinemaName || "",

    roomId: item.roomId,
    roomName: item.roomName || "",
    roomType: item.roomType || "",

    startTime: item.startTime,
    endTime: item.endTime,

    basePrice: Number(item.basePrice),

    status: item.status || "Scheduled",

    createdAt: item.createdAt,
    updatedAt: item.updatedAt
});

//=================== Chuẩn hóa dữ liệu gửi Backend ========================

const mapShowtimeToApi = (data) => {
    const movieVersionId = Number(data.movieVersionId);
    const roomId = Number(data.roomId);
    const basePrice = Number(data.basePrice);

    if (!Number.isInteger(movieVersionId) || movieVersionId <= 0) {
        throw new Error("Vui lòng chọn phiên bản phim hợp lệ.");
    }

    if (!Number.isInteger(roomId) || roomId <= 0) {
        throw new Error("Vui lòng chọn phòng chiếu hợp lệ.");
    }

    if (!data.startTime || !data.endTime) {
        throw new Error("Vui lòng nhập đầy đủ thời gian chiếu.");
    }

    if (new Date(data.endTime) <= new Date(data.startTime)) {
        throw new Error("Thời gian kết thúc phải sau thời gian bắt đầu.");
    }

    if (!Number.isFinite(basePrice) || basePrice <= 0) {
        throw new Error("Giá vé phải lớn hơn 0.");
    }

    return {
        movieVersionId,
        roomId,
        startTime: data.startTime,
        endTime: data.endTime,
        basePrice,
        status: data.status || "Scheduled"
    };
};

//=================== Lấy danh sách suất chiếu ========================

export const getShowtimes = async (filters = {}) => {
    try {
        const response = await api.get("/showtimes", {
            params: filters
        });

        return (response.data || []).map(mapShowtimeFromApi);
    } catch (error) {
        console.error("Không thể tải danh sách suất chiếu:", error);

        throw new Error(
            getErrorMessage(error, "Không thể tải danh sách suất chiếu.")
        );
    }
};

//=================== Lấy suất chiếu theo ID ========================

export const getShowtimeById = async (id) => {
    try {
        const response = await api.get(`/showtimes/${id}`);

        return mapShowtimeFromApi(response.data);
    } catch (error) {
        if (error.response?.status === 404) {
            return null;
        }

        console.error("Không thể tải thông tin suất chiếu:", error);

        throw new Error(
            getErrorMessage(error, "Không thể tải thông tin suất chiếu.")
        );
    }
};

//=================== Lấy suất chiếu theo rạp ========================

export const getShowtimesByCinemaId = async (cinemaId) => {
    return getShowtimes({ cinemaId });
};

//=================== Lấy suất chiếu theo phim ========================

export const getShowtimesByMovieId = async (movieId) => {
    return getShowtimes({ movieId });
};

//=================== Thêm suất chiếu ========================

export const createShowtime = async (showtimeData) => {
    try {
        const payload = mapShowtimeToApi(showtimeData);

        const response = await api.post("/showtimes", payload);

        return mapShowtimeFromApi(response.data);
    } catch (error) {
        console.error("Không thể thêm suất chiếu:", error);

        throw new Error(
            getErrorMessage(error, "Không thể thêm suất chiếu.")
        );
    }
};

//=================== Cập nhật suất chiếu ========================

export const updateShowtime = async (id, showtimeData) => {
    try {
        const payload = mapShowtimeToApi(showtimeData);

        const response = await api.put(
            `/showtimes/${id}`,
            payload
        );

        return mapShowtimeFromApi(response.data);
    } catch (error) {
        console.error("Không thể cập nhật suất chiếu:", error);

        throw new Error(
            getErrorMessage(error, "Không thể cập nhật suất chiếu.")
        );
    }
};

//=================== Xóa suất chiếu ========================

export const deleteShowtime = async (id) => {
    try {
        await api.delete(`/showtimes/${id}`);

        return true;
    } catch (error) {
        console.error("Không thể xóa suất chiếu:", error);

        throw new Error(
            getErrorMessage(error, "Không thể xóa suất chiếu.")
        );
    }
};
