
import api from "./api.js";

//====================================================
// Chuẩn hóa lỗi từ Backend
//====================================================

const getErrorMessage = (error, fallbackMessage) => {
    const status = error.response?.status;
    const data = error.response?.data;

    if (status === 401) {
        return "Phiên đăng nhập không hợp lệ hoặc đã hết hạn. Vui lòng đăng nhập lại.";
    }

    if (status === 403) {
        return "Bạn không có quyền thực hiện thao tác này.";
    }

    if (data?.message) {
        return data.message;
    }

    if (data?.errors) {
        return Object.values(data.errors).flat().join("\n");
    }

    if (data?.title) {
        return data.title;
    }

    return error.message || fallbackMessage;
};

//====================================================
// Chuẩn hóa dữ liệu ghế từ Backend
//====================================================

const mapSeatFromApi = (seat) => {
    if (!seat) return null;

    return {
        seatId: Number(seat.seatId),
        roomId: Number(seat.roomId),

        seatTypeId: Number(seat.seatTypeId),
        seatTypeName: seat.seatTypeName || "",
        additionalPrice: Number(seat.additionalPrice) || 0,

        seatRow: seat.seatRow || "",
        seatNumber: Number(seat.seatNumber) || 0,
        seatCode: seat.seatCode || "",

        status: seat.status || "Active",

        createdAt: seat.createdAt,
        updatedAt: seat.updatedAt
    };
};

//====================================================
// Chuẩn hóa dữ liệu loại ghế từ Backend
//====================================================

const mapSeatTypeFromApi = (seatType) => {
    if (!seatType) return null;

    return {
        seatTypeId: Number(seatType.seatTypeId),
        seatTypeName: seatType.seatTypeName || "",
        description: seatType.description || "",
        additionalPrice: Number(seatType.additionalPrice) || 0,
        status: Boolean(seatType.status)
    };
};

//====================================================
// Lấy danh sách ghế từ SQL Server
//====================================================

export const getSeats = async (params = {}) => {
    try {
        const response = await api.get("/seats", {
            params: {
                roomId: params.roomId || undefined
            }
        });

        return Array.isArray(response.data)
            ? response.data.map(mapSeatFromApi)
            : [];
    } catch (error) {
        console.error("Không thể tải danh sách ghế:", error);

        throw new Error(
            getErrorMessage(error, "Không thể tải danh sách ghế.")
        );
    }
};

//====================================================
// Lấy ghế theo phòng
//====================================================

export const getSeatsByRoomId = async (roomId) => {
    if (!Number.isInteger(Number(roomId)) || Number(roomId) <= 0) {
        throw new Error("Mã phòng chiếu không hợp lệ.");
    }

    return getSeats({
        roomId: Number(roomId)
    });
};

//====================================================
// Lấy ghế theo ID
//====================================================

export const getSeatById = async (seatId) => {
    if (!Number.isInteger(Number(seatId)) || Number(seatId) <= 0) {
        throw new Error("Mã ghế không hợp lệ.");
    }

    try {
        const response = await api.get(`/seats/${seatId}`);

        return mapSeatFromApi(response.data);
    } catch (error) {
        if (error.response?.status === 404) {
            return null;
        }

        console.error("Không thể tải thông tin ghế:", error);

        throw new Error(
            getErrorMessage(error, "Không thể tải thông tin ghế.")
        );
    }
};

//====================================================
// Cập nhật loại ghế và trạng thái ghế
//====================================================

export const updateSeat = async (seatId, seatData) => {
    if (!Number.isInteger(Number(seatId)) || Number(seatId) <= 0) {
        throw new Error("Mã ghế không hợp lệ.");
    }

    const seatTypeId = Number(seatData?.seatTypeId);
    const status = seatData?.status;

    if (!Number.isInteger(seatTypeId) || seatTypeId <= 0) {
        throw new Error("Loại ghế không hợp lệ.");
    }

    if (!["Active", "Inactive"].includes(status)) {
        throw new Error("Trạng thái ghế không hợp lệ.");
    }

    try {
        const response = await api.put(
            `/seats/${seatId}`,
            {
                seatTypeId,
                status
            }
        );

        return mapSeatFromApi(response.data);
    } catch (error) {
        console.error("Không thể cập nhật ghế:", error);

        throw new Error(
            getErrorMessage(error, "Không thể cập nhật thông tin ghế.")
        );
    }
};

//====================================================
// Lấy danh sách loại ghế từ SQL Server
//====================================================

export const getSeatTypes = async () => {
    try {
        const response = await api.get("/seat-types");

        return Array.isArray(response.data)
            ? response.data.map(mapSeatTypeFromApi)
            : [];
    } catch (error) {
        console.error("Không thể tải danh sách loại ghế:", error);

        throw new Error(
            getErrorMessage(error, "Không thể tải danh sách loại ghế.")
        );
    }
};
