
import api from "./api.js";

//========================= Helpers =========================

// Backend: Valid -> Frontend: Unused
const mapTicketStatus = (status) => {
    const normalizedStatus = String(status || "").trim().toLowerCase();

    switch (normalizedStatus) {
        case "valid":
        case "unused":
            return "Unused";

        case "used":
            return "Used";

        case "cancelled":
        case "canceled":
            return "Cancelled";

        default:
            return status || "Unused";
    }
};

// Chuyển dữ liệu vé từ Backend sang cấu trúc Frontend.
const mapTicketFromApi = (ticket) => {
    if (!ticket) return null;

    return {
        ticketId: ticket.ticketId,
        bookingSeatId: ticket.bookingSeatId,
        ticketCode: ticket.ticketCode,
        qrCode: ticket.qrCode,
        issuedAt: ticket.issuedAt,
        checkedInAt: ticket.checkedInAt,

        ticketStatus: mapTicketStatus(ticket.ticketStatus),

        bookingId: ticket.bookingId,
        bookingCode: ticket.bookingCode,
        showtimeId: ticket.showtimeId,

        paymentMethod: ticket.paymentMethod || "",
        paymentStatus: ticket.paymentStatus || "",

        ticketPrice: Number(ticket.ticketPrice) || 0,

        movie: {
            title: ticket.movie?.title || ""
        },

        cinema: {
            cinemaId: ticket.cinema?.cinemaId,
            name: ticket.cinema?.name || ""
        },

        room: {
            roomName: ticket.room?.roomName || ""
        },

        showtime: {
            startTime: ticket.showtime?.startTime || null,
            endTime: ticket.showtime?.endTime || null,
            movieVersion: ticket.showtime?.movieVersion || ""
        },

        seat: {
            seatId: ticket.seat?.seatId,
            seatCode: ticket.seat?.seatCode || "",
            seatTypeName: ticket.seat?.seatTypeName || ""
        }
    };
};

// Chuẩn hóa thông báo lỗi từ Backend.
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

//========================= Ticket API =========================

// Lấy danh sách vé.
export const getTickets = async () => {
    try {
        const response = await api.get("/tickets");

        return Array.isArray(response.data)
            ? response.data.map(mapTicketFromApi)
            : [];
    } catch (error) {
        throw new Error(
            getErrorMessage(error, "Không thể tải danh sách vé.")
        );
    }
};

// Lấy chi tiết vé theo ID.
export const getTicketById = async (id) => {
    try {
        const response = await api.get(`/tickets/${id}`);

        return mapTicketFromApi(response.data);
    } catch (error) {
        if (error.response?.status === 404) {
            return null;
        }

        throw new Error(
            getErrorMessage(error, "Không thể tải thông tin vé.")
        );
    }
};

// Lấy vé theo mã vé.
export const getTicketByCode = async (ticketCode) => {
    const tickets = await getTickets();

    return tickets.find(
        (ticket) => ticket.ticketCode === ticketCode
    ) || null;
};

// Lấy vé theo đơn đặt vé.
export const getTicketsByBookingId = async (bookingId) => {
    const tickets = await getTickets();

    return tickets.filter(
        (ticket) => String(ticket.bookingId) === String(bookingId)
    );
};

// Lấy vé theo suất chiếu.
export const getTicketsByShowtimeId = async (showtimeId) => {
    const tickets = await getTickets();

    return tickets.filter(
        (ticket) => String(ticket.showtimeId) === String(showtimeId)
    );
};

// Cập nhật trạng thái vé.
// Backend hiện chỉ hỗ trợ chuyển sang Used.
export const updateTicketStatus = async (id, status) => {
    if (status !== "Used") {
        throw new Error(
            "Hiện tại chỉ hỗ trợ chuyển vé sang trạng thái Đã sử dụng."
        );
    }

    try {
        const response = await api.patch(
            `/tickets/${id}/status`,
            {
                ticketStatus: "Used"
            }
        );

        return mapTicketFromApi(response.data);
    } catch (error) {
        throw new Error(
            getErrorMessage(error, "Không thể cập nhật trạng thái vé.")
        );
    }
};

// Lấy thống kê vé trực tiếp từ Backend.
export const getTicketStatistics = async () => {
    try {
        const response = await api.get("/tickets/statistics");
        const statistics = response.data || {};

        return {
            total: Number(statistics.total) || 0,
            unused: Number(statistics.valid) || 0,
            used: Number(statistics.used) || 0,
            cancelled: Number(statistics.cancelled) || 0
        };
    } catch (error) {
        throw new Error(
            getErrorMessage(error, "Không thể tải thống kê vé.")
        );
    }
};
