import api from "./api.js";

//========================= Helpers =========================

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

const mapTicketFromApi = (ticket) => {
    if (!ticket) return null;

    const normalizedStatus = String(
        ticket.ticketStatus || ""
    ).trim().toLowerCase();

    return {
        ticketId: ticket.ticketId,
        bookingSeatId: ticket.bookingSeatId,
        ticketCode: ticket.ticketCode,
        qrCode: ticket.qrCode,
        issuedAt: ticket.issuedAt,
        checkedInAt: ticket.checkedInAt,

        ticketStatus: mapTicketStatus(ticket.ticketStatus),

        // Dùng cho TicketCard.
        status:
            normalizedStatus === "valid" || normalizedStatus === "unused"
                ? "valid"
                : normalizedStatus === "used"
                    ? "used"
                    : normalizedStatus === "cancelled" ||
                        normalizedStatus === "canceled"
                        ? "cancelled"
                        : "expired",

        bookingId: ticket.bookingId,
        bookingCode: ticket.bookingCode,
        showtimeId: ticket.showtimeId,

        paymentMethod: ticket.paymentMethod || "",
        paymentStatus: ticket.paymentStatus || "",

        ticketPrice: Number(ticket.ticketPrice) || 0,

        movie: {
            movieId: ticket.movie?.movieId,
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

    if (error.response?.status === 401) {
        return "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.";
    }

    if (error.response?.status === 403) {
        return "Bạn không có quyền xem danh sách vé này.";
    }

    return error.message || fallbackMessage;
};

//========================= Ticket API =========================

// Lấy toàn bộ danh sách vé dành cho Admin.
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

// Lấy vé của tài khoản hiện tại.
// Backend tự xác định UserId từ JWT.
export const getMyTickets = async () => {
    try {
        const response = await api.get("/tickets/my");

        return Array.isArray(response.data)
            ? response.data.map(mapTicketFromApi)
            : [];
    } catch (error) {
        throw new Error(
            getErrorMessage(
                error,
                "Không thể tải lịch sử vé đã đặt."
            )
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