import { useEffect, useMemo, useState } from "react";
import { Ticket, Film } from "lucide-react";

import { useAuth } from "../../../contexts/AuthContext.jsx";

import {
    getMyTickets
} from "../../../services/ticketService.js";

import {
    getMovieById
} from "../../../services/movieService.js";

import TicketCard from "./TicketCard";
import TicketPagination from "./TicketPagination";

import "./TicketHistory.css";

const ITEMS_PER_PAGE = 5;

const FILTERS = [
    { value: "all", label: "Tất cả" },
    { value: "valid", label: "Còn hiệu lực" },
    { value: "used", label: "Đã sử dụng" },
    { value: "expired", label: "Đã hết hạn" },
    { value: "cancelled", label: "Đã hủy" }
];

// Định dạng ngày.
const formatDate = (value) => {
    if (!value) return "--";

    const date = new Date(value);

    if (Number.isNaN(date.getTime())) {
        return "--";
    }

    return date.toLocaleDateString("vi-VN");
};

// Định dạng giờ.
const formatTime = (value) => {
    if (!value) return "--";

    const date = new Date(value);

    if (Number.isNaN(date.getTime())) {
        return "--";
    }

    return date.toLocaleTimeString("vi-VN", {
        hour: "2-digit",
        minute: "2-digit",
        hour12: false
    });
};

// Xác định trạng thái hiển thị.
const getDisplayStatus = (ticket) => {
    if (ticket.status === "used") {
        return "used";
    }

    if (ticket.status === "cancelled") {
        return "cancelled";
    }

    const endTime = ticket.showtime?.endTime;

    if (endTime) {
        const endDate = new Date(endTime);

        if (
            !Number.isNaN(endDate.getTime()) &&
            endDate.getTime() < Date.now()
        ) {
            return "expired";
        }
    }

    return "valid";
};

// Chuyển dữ liệu Ticket API thành dữ liệu TicketCard.
const mapApiTicketToCard = (ticket, movieDetail) => {
    const movie = movieDetail || {};
    const showtime = ticket.showtime || {};

    const ticketPrice = Number(ticket.ticketPrice) || 0;

    return {
        ticketId: ticket.ticketId,
        movieId: ticket.movie?.movieId || null,

        ticketCode: ticket.ticketCode,
        qrCode: ticket.qrCode,

        status: getDisplayStatus(ticket),

        movieTitle:
            ticket.movie?.title ||
            movie.title ||
            "Phim không xác định",

        genre: Array.isArray(movie.genres)
            ? movie.genres.join(", ")
            : "Chưa cập nhật thể loại",

        duration: Number(movie.duration) || 0,

        showDate: formatDate(showtime.startTime),
        showTime: formatTime(showtime.startTime),

        cinema:
            ticket.cinema?.name ||
            "Chưa xác định rạp",

        room:
            ticket.room?.roomName ||
            "Chưa xác định phòng",

        seat: ticket.seat?.seatCode || "--",

        // Giá vé của từng ghế.
        price: ticketPrice,
        originalPrice: ticketPrice,
        discountAmount: 0,
        paidAmount: ticketPrice,

        promotionCode: null,

        purchaseDate: formatDate(ticket.issuedAt),

        posterUrl: movie.poster || "",

        paymentMethod: ticket.paymentMethod || "--"
    };
};

// Ticket History.
function TicketHistory() {
    const { user } = useAuth();

    const [tickets, setTickets] = useState([]);
    const [activeFilter, setActiveFilter] = useState("all");
    const [currentPage, setCurrentPage] = useState(1);
    const [isLoading, setIsLoading] = useState(true);
    const [errorMessage, setErrorMessage] = useState("");

    // Tải vé của tài khoản hiện tại từ Backend.
    useEffect(() => {
        let isMounted = true;

        const loadTicketHistory = async () => {
            if (!user?.userId) {
                setTickets([]);
                setErrorMessage("");
                setIsLoading(false);
                return;
            }

            try {
                setIsLoading(true);
                setErrorMessage("");

                // API tự lấy UserId từ JWT.
                const apiTickets = await getMyTickets();

                // Lấy danh sách MovieId không trùng nhau.
                const movieIds = [
                    ...new Set(
                        apiTickets
                            .map(ticket => ticket.movie?.movieId)
                            .filter(Boolean)
                            .map(String)
                    )
                ];

                // Lấy thông tin bổ sung của phim.
                const movieResults = await Promise.all(
                    movieIds.map(async (movieId) => {
                        try {
                            const movie = await getMovieById(movieId);

                            return [
                                String(movieId),
                                movie || null
                            ];
                        } catch (error) {
                            console.error(
                                `Không thể tải thông tin phim ${movieId}:`,
                                error
                            );

                            return [
                                String(movieId),
                                null
                            ];
                        }
                    })
                );

                const movieMap = new Map(movieResults);

                // Chuyển dữ liệu API thành dữ liệu giao diện.
                const mappedTickets = apiTickets.map(ticket => {
                    const movieId = ticket.movie?.movieId;

                    const movieDetail = movieId
                        ? movieMap.get(String(movieId))
                        : null;

                    return mapApiTicketToCard(
                        ticket,
                        movieDetail
                    );
                });

                // Sắp xếp vé mới nhất lên đầu.
                mappedTickets.sort((ticketA, ticketB) => {
                    const dateA = new Date(
                        ticketA.purchaseDate === "--"
                            ? 0
                            : ticketA.purchaseDate
                    ).getTime();

                    const dateB = new Date(
                        ticketB.purchaseDate === "--"
                            ? 0
                            : ticketB.purchaseDate
                    ).getTime();

                    return dateB - dateA;
                });

                if (isMounted) {
                    setTickets(mappedTickets);
                    setCurrentPage(1);
                }

            } catch (error) {
                console.error(
                    "Không thể tải lịch sử vé:",
                    error
                );

                if (isMounted) {
                    setTickets([]);

                    setErrorMessage(
                        error.message ||
                        "Không thể tải lịch sử vé."
                    );
                }

            } finally {
                if (isMounted) {
                    setIsLoading(false);
                }
            }
        };

        loadTicketHistory();

        return () => {
            isMounted = false;
        };
    }, [user?.userId]);

    // Lọc vé.
    const filteredTickets = useMemo(() => {
        if (activeFilter === "all") {
            return tickets;
        }

        return tickets.filter(
            ticket => ticket.status === activeFilter
        );
    }, [tickets, activeFilter]);

    // Phân trang.
    const totalPages = Math.ceil(
        filteredTickets.length / ITEMS_PER_PAGE
    );

    const startIndex =
        (currentPage - 1) * ITEMS_PER_PAGE;

    const currentTickets = filteredTickets.slice(
        startIndex,
        startIndex + ITEMS_PER_PAGE
    );

    // Thay đổi bộ lọc.
    const handleFilterChange = (filter) => {
        setActiveFilter(filter);
        setCurrentPage(1);
    };

    // Thay đổi trang.
    const handlePageChange = (page) => {
        setCurrentPage(page);

        document
            .querySelector(".ticket-history-section")
            ?.scrollIntoView({
                behavior: "smooth",
                block: "start"
            });
    };

    return (
        <section className="ticket-history-section">

            {/* Header */}
            <div className="ticket-history-header">

                <div className="ticket-history-title">

                    <div className="ticket-history-icon">
                        <Ticket size={22} />
                    </div>

                    <div>
                        <h2>Lịch sử đặt vé</h2>

                        <p>
                            Quản lý và xem lại các vé xem phim của bạn.
                        </p>
                    </div>

                </div>

                <span className="ticket-total">
                    {filteredTickets.length} vé
                </span>

            </div>

            {/* Filters */}
            <div className="ticket-history-filters">

                {FILTERS.map(filter => (
                    <button
                        key={filter.value}
                        type="button"
                        className={`ticket-filter-btn ${
                            activeFilter === filter.value
                                ? "active"
                                : ""
                        }`}
                        onClick={() =>
                            handleFilterChange(filter.value)
                        }
                    >
                        {filter.label}
                    </button>
                ))}

            </div>

            {/* Ticket List */}
            <div className="ticket-history-list">

                {isLoading ? (

                    <div className="ticket-history-empty">
                        <div
                            className="spinner-border text-danger"
                            role="status"
                        />

                        <p>Đang tải lịch sử đặt vé...</p>
                    </div>

                ) : errorMessage ? (

                    <div className="ticket-history-empty">
                        <Film size={42} />

                        <h3>Không thể tải dữ liệu</h3>

                        <p>{errorMessage}</p>
                    </div>

                ) : currentTickets.length > 0 ? (

                    currentTickets.map(ticket => (
                        <TicketCard
                            key={ticket.ticketId}
                            ticket={ticket}
                        />
                    ))

                ) : (

                    <div className="ticket-history-empty">
                        <Film size={42} />

                        <h3>Chưa có vé nào</h3>

                        <p>
                            Không tìm thấy vé phù hợp với bộ lọc hiện tại.
                        </p>
                    </div>

                )}

            </div>

            {/* Pagination */}
            {!isLoading &&
                !errorMessage &&
                totalPages > 1 && (
                    <TicketPagination
                        currentPage={currentPage}
                        totalPages={totalPages}
                        onPageChange={handlePageChange}
                    />
                )}

        </section>
    );
}

export default TicketHistory;