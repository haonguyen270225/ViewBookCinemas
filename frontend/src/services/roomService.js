
import api from "./api.js";

//========================= Helpers =========================

// Chuyển dữ liệu Backend sang cấu trúc frontend.
const mapRoomFromApi = (room) => {
    if (!room) return null;

    return {
        roomId: room.roomId,
        cinemaId: room.cinemaId,
        roomName: room.roomName || "",
        roomType: room.roomType || "Standard",
        capacity: Number(room.capacity) || 0,
        status: room.status || "Active",
        createdAt: room.createdAt,
        updatedAt: room.updatedAt
    };
};

// Chuyển dữ liệu frontend sang RoomRequestDto.
const mapRoomToApi = (room) => ({
    cinemaId: Number(room.cinemaId),
    roomName: room.roomName?.trim() || "",
    roomType: room.roomType || "Standard",
    capacity: Number(room.capacity),
    status: room.status || "Active"
});

// Chuẩn hóa thông báo lỗi từ Backend hoặc Axios.
const getErrorMessage = (error, fallbackMessage) => {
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

    if (responseData?.title) {
        return responseData.title;
    }

    return error.message || fallbackMessage;
};

//========================= ROOM API =========================

// Lấy danh sách phòng chiếu.
// Có thể lọc theo cinemaId hoặc keyword.
export const getRooms = async (params = {}) => {
    try {
        const response = await api.get("/rooms", {
            params: {
                cinemaId: params.cinemaId || undefined,
                keyword: params.keyword?.trim() || undefined
            }
        });

        return Array.isArray(response.data)
            ? response.data.map(mapRoomFromApi)
            : [];
    } catch (error) {
        console.error("Không thể tải danh sách phòng chiếu:", error);

        throw new Error(
            getErrorMessage(
                error,
                "Không thể tải danh sách phòng chiếu."
            )
        );
    }
};

// Lấy thông tin phòng theo ID.
export const getRoomById = async (roomId) => {
    try {
        const response = await api.get(`/rooms/${roomId}`);

        return mapRoomFromApi(response.data);
    } catch (error) {
        if (error.response?.status === 404) {
            return null;
        }

        console.error("Không thể tải thông tin phòng chiếu:", error);

        throw new Error(
            getErrorMessage(
                error,
                "Không thể tải thông tin phòng chiếu."
            )
        );
    }
};

// Thêm phòng chiếu mới.
export const createRoom = async (roomData) => {
    try {
        const payload = mapRoomToApi(roomData);

        const response = await api.post("/rooms", payload);

        return mapRoomFromApi(response.data);
    } catch (error) {
        console.error("Không thể tạo phòng chiếu:", error);

        throw new Error(
            getErrorMessage(
                error,
                "Không thể tạo phòng chiếu."
            )
        );
    }
};

// Cập nhật thông tin phòng chiếu.
export const updateRoom = async (roomId, roomData) => {
    try {
        const payload = mapRoomToApi(roomData);

        const response = await api.put(
            `/rooms/${roomId}`,
            payload
        );

        return mapRoomFromApi(response.data);
    } catch (error) {
        console.error("Không thể cập nhật phòng chiếu:", error);

        throw new Error(
            getErrorMessage(
                error,
                "Không thể cập nhật phòng chiếu."
            )
        );
    }
};

// Xóa phòng chiếu.
export const deleteRoom = async (roomId) => {
    try {
        await api.delete(`/rooms/${roomId}`);

        return true;
    } catch (error) {
        console.error("Không thể xóa phòng chiếu:", error);

        throw new Error(
            getErrorMessage(
                error,
                "Không thể xóa phòng chiếu."
            )
        );
    }
};
