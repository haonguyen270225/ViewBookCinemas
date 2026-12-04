import { useEffect, useMemo, useState } from "react";

import {
    getShowtimes,
    createShowtime,
    updateShowtime,
    deleteShowtime
} from "../../../services/showtimeService.js";
import { getMovies } from "../../../services/movieService.js";
import { getCinemas } from "../../../services/cinemaService.js";
import { getRooms } from "../../../services/roomService.js";
import { getMovieVersions } from "../../../services/movieVersionService.js";
import "./AdminShowtimes.css";

const STATUS_OPTIONS = [
    { value: "Scheduled", label: "Đang lên lịch" },
    { value: "Completed", label: "Đã hoàn thành" },
    { value: "Cancelled", label: "Đã hủy" }
];

const EMPTY_FORM = {
    movieId: "",
    cinemaId: "",
    roomId: "",
    movieVersionId: "",
    startTime: "",
    endTime: "",
    basePrice: 75000,
    status: "Scheduled"
};

const isActive = (value) =>
    value === true || value === "true" || value === 1 || value === "1";

const isActiveMovieVersion = (version) => isActive(version?.status);

const getLocalDateTime = (date) => {
    const pad = (value) => String(value).padStart(2, "0");
    return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}`;
};

const getDefaultStartTime = () => {
    const date = new Date();
    date.setHours(date.getHours() + 1, 0, 0, 0);
    return getLocalDateTime(date);
};

const calculateEndTime = (startTime, duration) => {
    if (!startTime || !Number.isFinite(Number(duration)) || Number(duration) <= 0) return "";
    const start = new Date(startTime);
    if (Number.isNaN(start.getTime())) return "";
    return getLocalDateTime(new Date(start.getTime() + Number(duration) * 60000));
};

const getMovieDuration = (movie) => {
    const duration = Number(movie?.duration);
    return Number.isFinite(duration) && duration > 0 ? duration : 0;
};

const getTimeValue = (value) => value ? new Date(value).getTime() : NaN;

const formatDateTime = (value) => {
    if (!value) return "Chưa cập nhật";
    return new Date(value).toLocaleString("vi-VN", {
        day: "2-digit",
        month: "2-digit",
        year: "numeric",
        hour: "2-digit",
        minute: "2-digit",
        hour12: false
    });
};

const formatPrice = (price) =>
    new Intl.NumberFormat("vi-VN").format(Number(price) || 0) + "đ";

/*
 * Trạng thái lưu trong DB:
 * - Scheduled: suất chiếu đã được lên lịch.
 * - Completed: quản trị viên xác nhận suất chiếu đã hoàn tất.
 * - Cancelled: suất chiếu bị hủy.
 *
 * Trạng thái hiển thị ở bảng được tính thêm theo thời gian thực.
 */
const getShowtimeDisplayStatus = (showtime) => {
    if (showtime.status === "Cancelled") {
        return {
            label: "Đã hủy",
            className: "cancelled",
            icon: "bi-x-circle-fill",
            description: "Suất chiếu đã bị hủy."
        };
    }

    const now = Date.now();
    const start = getTimeValue(showtime.startTime);
    const end = getTimeValue(showtime.endTime);

    if (showtime.status === "Completed" || (Number.isFinite(end) && end <= now)) {
        return {
            label: "Đã chiếu",
            className: "shown",
            icon: "bi-check-circle-fill",
            description: "Suất chiếu đã kết thúc."
        };
    }

    if (Number.isFinite(start) && start <= now && Number.isFinite(end) && now < end) {
        return {
            label: "Đang chiếu",
            className: "playing",
            icon: "bi-play-circle-fill",
            description: "Suất chiếu đang diễn ra."
        };
    }

    return {
        label: "Đã lên lịch",
        className: "upcoming",
        icon: "bi-calendar-event-fill",
        description: "Suất chiếu chưa bắt đầu."
    };
};

function AdminShowtimes() {
    const [showtimes, setShowtimes] = useState([]);
    const [movies, setMovies] = useState([]);
    const [cinemas, setCinemas] = useState([]);
    const [rooms, setRooms] = useState([]);
    const [movieVersions, setMovieVersions] = useState([]);

    const [isLoading, setIsLoading] = useState(true);
    const [isSaving, setIsSaving] = useState(false);
    const [error, setError] = useState("");

    const [searchTerm, setSearchTerm] = useState("");
    const [selectedCinema, setSelectedCinema] = useState("Tất cả");
    const [selectedStatus, setSelectedStatus] = useState("Tất cả");
    const [selectedDate, setSelectedDate] = useState("");

    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingShowtime, setEditingShowtime] = useState(null);
    const [formData, setFormData] = useState({ ...EMPTY_FORM });

    const loadData = async () => {
        try {
            setIsLoading(true);
            setError("");

            const [showtimesData, moviesData, cinemasData, roomsData, versionsData] =
                await Promise.all([
                    getShowtimes(),
                    getMovies(),
                    getCinemas(),
                    getRooms(),
                    getMovieVersions()
                ]);

            setShowtimes(showtimesData);
            setMovies(moviesData);
            setCinemas(cinemasData);
            setRooms(roomsData);
            setMovieVersions(versionsData);
        } catch (loadError) {
            console.error("Không thể tải dữ liệu lịch chiếu:", loadError);
            setError(loadError.message || "Không thể tải dữ liệu lịch chiếu.");
        } finally {
            setIsLoading(false);
        }
    };

    useEffect(() => {
        loadData();
    }, []);

    const activeCinemas = useMemo(
        () => cinemas.filter((cinema) => cinema.status === "Active"),
        [cinemas]
    );

    const selectedMovie = useMemo(
        () => movies.find((movie) => String(movie.id) === String(formData.movieId)) || null,
        [movies, formData.movieId]
    );

    const movieDuration = getMovieDuration(selectedMovie);

    const availableMovieVersions = useMemo(
        () => movieVersions.filter((version) =>
            String(version.movieId) === String(formData.movieId) &&
            isActiveMovieVersion(version)
        ),
        [movieVersions, formData.movieId]
    );

    const availableRooms = useMemo(
        () => rooms.filter((room) =>
            String(room.cinemaId) === String(formData.cinemaId) &&
            (room.status === "Active" ||
                String(room.roomId) === String(editingShowtime?.roomId))
        ),
        [rooms, formData.cinemaId, editingShowtime]
    );

    const statistics = useMemo(() => ({
        total: showtimes.length,
        scheduled: showtimes.filter((item) => item.status === "Scheduled").length,
        completed: showtimes.filter((item) => item.status === "Completed").length,
        cancelled: showtimes.filter((item) => item.status === "Cancelled").length
    }), [showtimes]);

    const filteredShowtimes = useMemo(() => {
        const keyword = searchTerm.trim().toLocaleLowerCase("vi");

        return showtimes.filter((showtime) => {
            const movie = movies.find((item) => String(item.id) === String(showtime.movieId));
            const cinema = cinemas.find((item) => String(item.id) === String(showtime.cinemaId));
            const room = rooms.find((item) => String(item.roomId) === String(showtime.roomId));

            const matchesSearch = !keyword ||
                (movie?.title || "").toLocaleLowerCase("vi").includes(keyword) ||
                (cinema?.name || "").toLocaleLowerCase("vi").includes(keyword) ||
                (room?.roomName || "").toLocaleLowerCase("vi").includes(keyword);

            const matchesCinema = selectedCinema === "Tất cả" ||
                String(showtime.cinemaId) === selectedCinema;

            const matchesStatus = selectedStatus === "Tất cả" ||
                showtime.status === selectedStatus;

            const matchesDate = !selectedDate ||
                showtime.startTime?.substring(0, 10) === selectedDate;

            return matchesSearch && matchesCinema && matchesStatus && matchesDate;
        }).sort((a, b) => (a.startTime || "").localeCompare(b.startTime || ""));
    }, [showtimes, movies, cinemas, rooms, searchTerm, selectedCinema, selectedStatus, selectedDate]);

    const handleOpenCreate = () => {
        const firstCinema = activeCinemas[0];
        const firstRoom = rooms.find((room) =>
            String(room.cinemaId) === String(firstCinema?.id) && room.status === "Active"
        );
        const firstMovie = movies.find((movie) =>
            movieVersions.some((version) =>
                String(version.movieId) === String(movie.id) && isActiveMovieVersion(version)
            )
        );
        const firstVersion = movieVersions.find((version) =>
            String(version.movieId) === String(firstMovie?.id) && isActiveMovieVersion(version)
        );
        const startTime = getDefaultStartTime();

        setEditingShowtime(null);
        setFormData({
            ...EMPTY_FORM,
            movieId: firstMovie ? String(firstMovie.id) : "",
            cinemaId: firstCinema ? String(firstCinema.id) : "",
            roomId: firstRoom ? String(firstRoom.roomId) : "",
            movieVersionId: firstVersion ? String(firstVersion.movieVersionId) : "",
            startTime,
            endTime: calculateEndTime(startTime, getMovieDuration(firstMovie))
        });
        setIsModalOpen(true);
    };

    const handleOpenEdit = (showtime) => {
        setEditingShowtime(showtime);
        setFormData({
            movieId: String(showtime.movieId),
            cinemaId: String(showtime.cinemaId),
            roomId: String(showtime.roomId),
            movieVersionId: String(showtime.movieVersionId),
            startTime: showtime.startTime?.slice(0, 16) || "",
            endTime: showtime.endTime?.slice(0, 16) || "",
            basePrice: showtime.basePrice,
            status: showtime.status || "Scheduled"
        });
        setIsModalOpen(true);
    };

    const handleCloseModal = () => {
        if (isSaving) return;
        setIsModalOpen(false);
        setEditingShowtime(null);
        setFormData({ ...EMPTY_FORM });
    };

    const handleChange = (event) => {
        const { name, value } = event.target;

        setFormData((current) => {
            if (name === "cinemaId") {
                const firstRoom = rooms.find((room) =>
                    String(room.cinemaId) === String(value) && room.status === "Active"
                );
                return {
                    ...current,
                    cinemaId: value,
                    roomId: firstRoom ? String(firstRoom.roomId) : ""
                };
            }

            if (name === "movieId") {
                const movie = movies.find((item) => String(item.id) === String(value));
                const firstVersion = movieVersions.find((version) =>
                    String(version.movieId) === String(value) && isActiveMovieVersion(version)
                );
                return {
                    ...current,
                    movieId: value,
                    movieVersionId: firstVersion ? String(firstVersion.movieVersionId) : "",
                    endTime: calculateEndTime(current.startTime, getMovieDuration(movie))
                };
            }

            if (name === "startTime") {
                return {
                    ...current,
                    startTime: value,
                    endTime: calculateEndTime(value, movieDuration)
                };
            }

            return { ...current, [name]: value };
        });
    };

    const handleSubmit = async (event) => {
        event.preventDefault();

        const requiredFields = {
            movieId: formData.movieId,
            cinemaId: formData.cinemaId,
            roomId: formData.roomId,
            movieVersionId: formData.movieVersionId,
            startTime: formData.startTime,
            endTime: formData.endTime
        };

        const missingFields = Object.entries(requiredFields)
            .filter(([, value]) => value === "" || value === null || value === undefined)
            .map(([field]) => field);

        if (missingFields.length > 0) {
            alert(`Thông tin chưa đầy đủ. Trường còn thiếu: ${missingFields.join(", ")}`);
            return;
        }

        const startTimestamp = getTimeValue(formData.startTime);
        const endTimestamp = getTimeValue(formData.endTime);

        if (Number.isNaN(startTimestamp) || Number.isNaN(endTimestamp)) {
            alert("Thời gian bắt đầu hoặc kết thúc không hợp lệ.");
            return;
        }

        if (!editingShowtime && startTimestamp < Date.now()) {
            alert("Thời gian bắt đầu không được nhỏ hơn thời điểm hiện tại.");
            return;
        }

        if (endTimestamp <= startTimestamp) {
            alert("Thời gian kết thúc phải sau thời gian bắt đầu.");
            return;
        }

        const price = Number(formData.basePrice);
        if (!Number.isInteger(price) || price <= 0) {
            alert("Giá vé phải là số nguyên dương.");
            return;
        }

        const selectedVersion = movieVersions.find((version) =>
            String(version.movieVersionId) === String(formData.movieVersionId) &&
            String(version.movieId) === String(formData.movieId) &&
            isActiveMovieVersion(version)
        );

        if (!selectedVersion) {
            alert("Phiên bản phim không hợp lệ hoặc không còn hoạt động. Vui lòng chọn lại phiên bản phim.");
            return;
        }

        if (formData.status === "Completed" && endTimestamp > Date.now()) {
            alert("Chỉ chọn 'Đã hoàn thành' khi suất chiếu đã kết thúc.");
            return;
        }

        const showtimeData = {
            movieVersionId: Number(formData.movieVersionId),
            roomId: Number(formData.roomId),
            startTime: formData.startTime.length === 16
                ? `${formData.startTime}:00`
                : formData.startTime,
            endTime: formData.endTime.length === 16
                ? `${formData.endTime}:00`
                : formData.endTime,
            basePrice: price,
            status: formData.status
        };

        setIsSaving(true);
        try {
            if (editingShowtime) {
                const updatedShowtime = await updateShowtime(editingShowtime.id, showtimeData);
                setShowtimes((current) => current.map((item) =>
                    String(item.id) === String(updatedShowtime.id) ? updatedShowtime : item
                ));
            } else {
                const newShowtime = await createShowtime(showtimeData);
                setShowtimes((current) => [...current, newShowtime]);
            }

            setIsModalOpen(false);
            setEditingShowtime(null);
            setFormData({ ...EMPTY_FORM });
        } catch (saveError) {
            console.error("Không thể lưu suất chiếu:", saveError);
            alert(saveError.message || "Không thể lưu thông tin suất chiếu.");
        } finally {
            setIsSaving(false);
        }
    };

    const handleDelete = async (showtime) => {
        const movie = movies.find((item) => String(item.id) === String(showtime.movieId));
        const confirmed = window.confirm(
            `Bạn có chắc chắn muốn xóa suất chiếu "${movie?.title || "Không xác định"}" không?`
        );
        if (!confirmed) return;

        try {
            await deleteShowtime(showtime.id);
            setShowtimes((current) => current.filter((item) =>
                String(item.id) !== String(showtime.id)
            ));
        } catch (deleteError) {
            console.error("Không thể xóa suất chiếu:", deleteError);
            alert(deleteError.message || "Không thể xóa suất chiếu.");
        }
    };

    const handleClearFilters = () => {
        setSearchTerm("");
        setSelectedCinema("Tất cả");
        setSelectedStatus("Tất cả");
        setSelectedDate("");
    };

    if (isLoading) {
        return (
            <div className="admin-showtimes">
                <div className="admin-showtimes-empty">
                    <i className="bi bi-hourglass-split"></i>
                    <h5>Đang tải danh sách suất chiếu...</h5>
                </div>
            </div>
        );
    }

    if (error) {
        return (
            <div className="admin-showtimes">
                <div className="admin-showtimes-empty">
                    <i className="bi bi-exclamation-circle"></i>
                    <h5>Không thể tải dữ liệu</h5>
                    <p>{error}</p>
                    <button type="button" onClick={loadData}>Thử tải lại</button>
                </div>
            </div>
        );
    }

    return (
        <div className="admin-showtimes">
            <div className="admin-page-intro admin-showtimes-intro">
                <div>
                    <h3>Quản lý lịch chiếu</h3>
                    <p>Quản lý các suất chiếu, phòng chiếu và thời gian chiếu phim.</p>
                </div>
                <button
                    type="button"
                    className="admin-showtimes-add-button"
                    onClick={handleOpenCreate}
                    disabled={movies.length === 0 || activeCinemas.length === 0 || movieVersions.length === 0}
                >
                    <i className="bi bi-plus-lg"></i>
                    Thêm suất chiếu
                </button>
            </div>

            <div className="admin-showtimes-statistics">
                <div className="admin-showtime-stat-card">
                    <div className="admin-showtime-stat-icon blue"><i className="bi bi-calendar-event"></i></div>
                    <div><span>Tổng suất chiếu</span><strong>{statistics.total}</strong></div>
                </div>
                <div className="admin-showtime-stat-card">
                    <div className="admin-showtime-stat-icon purple"><i className="bi bi-calendar-check"></i></div>
                    <div><span>Đang lên lịch (dữ liệu)</span><strong>{statistics.scheduled}</strong></div>
                </div>
                <div className="admin-showtime-stat-card">
                    <div className="admin-showtime-stat-icon gray"><i className="bi bi-check-circle"></i></div>
                    <div><span>Đã hoàn thành (dữ liệu)</span><strong>{statistics.completed}</strong></div>
                </div>
                <div className="admin-showtime-stat-card">
                    <div className="admin-showtime-stat-icon red"><i className="bi bi-x-circle"></i></div>
                    <div><span>Đã hủy</span><strong>{statistics.cancelled}</strong></div>
                </div>
            </div>

            <section className="admin-panel admin-showtimes-panel">
                <div className="admin-showtimes-toolbar">
                    <div className="admin-showtimes-search">
                        <i className="bi bi-search"></i>
                        <input
                            type="search"
                            placeholder="Tìm phim, rạp hoặc phòng chiếu..."
                            value={searchTerm}
                            onChange={(event) => setSearchTerm(event.target.value)}
                        />
                    </div>

                    <select value={selectedCinema} onChange={(event) => setSelectedCinema(event.target.value)} aria-label="Lọc theo rạp">
                        <option value="Tất cả">Tất cả rạp</option>
                        {cinemas.map((cinema) => (
                            <option key={cinema.id} value={String(cinema.id)}>{cinema.name}</option>
                        ))}
                    </select>

                    <select value={selectedStatus} onChange={(event) => setSelectedStatus(event.target.value)} aria-label="Lọc theo trạng thái dữ liệu">
                        <option value="Tất cả">Tất cả trạng thái</option>
                        {STATUS_OPTIONS.map((item) => (
                            <option key={item.value} value={item.value}>{item.label}</option>
                        ))}
                    </select>

                    <input type="date" value={selectedDate} onChange={(event) => setSelectedDate(event.target.value)} aria-label="Lọc theo ngày chiếu" />

                    <button type="button" className="admin-showtimes-reset-button" onClick={handleClearFilters} title="Xóa bộ lọc">
                        <i className="bi bi-arrow-counterclockwise"></i>
                    </button>
                </div>

                <div className="admin-showtimes-list-heading">
                    <div>
                        <h5>Danh sách suất chiếu</h5>
                        <p>Trạng thái hiển thị được xác định theo thời gian thực của suất chiếu.</p>
                    </div>
                    <span>Hiển thị <strong>{filteredShowtimes.length}</strong> / {showtimes.length} suất</span>
                </div>

                <div className="admin-table-wrapper">
                    <table className="admin-table admin-showtimes-table">
                        <thead>
                            <tr>
                                <th>PHIM</th>
                                <th>RẠP / PHÒNG</th>
                                <th>THỜI GIAN</th>
                                <th>PHIÊN BẢN</th>
                                <th>GIÁ VÉ</th>
                                <th>TRẠNG THÁI</th>
                                <th>THAO TÁC</th>
                            </tr>
                        </thead>
                        <tbody>
                            {filteredShowtimes.map((showtime) => {
                                const movie = movies.find((item) => String(item.id) === String(showtime.movieId));
                                const cinema = cinemas.find((item) => String(item.id) === String(showtime.cinemaId));
                                const room = rooms.find((item) => String(item.roomId) === String(showtime.roomId));
                                const displayStatus = getShowtimeDisplayStatus(showtime);

                                return (
                                    <tr key={showtime.id}>
                                        <td>
                                            <div className="admin-showtime-movie">
                                                <img src={movie?.poster || "https://placehold.co/60x85?text=Movie"} alt={movie?.title || "Phim"} />
                                                <strong>{movie?.title || "Phim không tồn tại"}</strong>
                                            </div>
                                        </td>
                                        <td>
                                            <div className="admin-showtime-location">
                                                <strong>{cinema?.name || "Không xác định"}</strong>
                                                <span>{room?.roomName || "Không xác định"}</span>
                                            </div>
                                        </td>
                                        <td>
                                            <div className="admin-showtime-time">
                                                <strong>{formatDateTime(showtime.startTime)}</strong>
                                                <span>đến {showtime.endTime ? new Date(showtime.endTime).toLocaleTimeString("vi-VN", { hour: "2-digit", minute: "2-digit", hour12: false }) : "--:--"}</span>
                                            </div>
                                        </td>
                                        <td>{showtime.movieVersion || "—"}</td>
                                        <td><strong className="admin-showtime-price">{formatPrice(showtime.basePrice)}</strong></td>
                                        <td>
                                            <span className={`admin-showtime-status ${displayStatus.className}`} title={displayStatus.description}>
                                                <i className={`bi ${displayStatus.icon}`}></i>
                                                {displayStatus.label}
                                            </span>
                                        </td>
                                        <td>
                                            <div className="admin-showtime-actions">
                                                <button type="button" className="edit" title="Chỉnh sửa" onClick={() => handleOpenEdit(showtime)}>
                                                    <i className="bi bi-pencil-square"></i>
                                                </button>
                                                <button type="button" className="delete" title="Xóa" onClick={() => handleDelete(showtime)}>
                                                    <i className="bi bi-trash3"></i>
                                                </button>
                                            </div>
                                        </td>
                                    </tr>
                                );
                            })}
                        </tbody>
                    </table>

                    {filteredShowtimes.length === 0 && (
                        <div className="admin-showtimes-empty">
                            <i className="bi bi-calendar-x"></i>
                            <h5>Không tìm thấy suất chiếu</h5>
                            <p>Thử thay đổi từ khóa hoặc bộ lọc của bạn.</p>
                        </div>
                    )}
                </div>
            </section>

            {isModalOpen && (
                <div
                    className="admin-showtime-modal-overlay"
                    onMouseDown={(event) => {
                        if (event.target === event.currentTarget) handleCloseModal();
                    }}
                >
                    <div className="admin-showtime-modal">
                        <div className="admin-showtime-modal-header">
                            <div>
                                <h4>{editingShowtime ? "Cập nhật suất chiếu" : "Thêm suất chiếu"}</h4>
                                <p>Nhập thông tin lịch chiếu phim</p>
                            </div>
                            <button type="button" onClick={handleCloseModal} disabled={isSaving} aria-label="Đóng">
                                <i className="bi bi-x-lg"></i>
                            </button>
                        </div>

                        <form className="admin-showtime-form" onSubmit={handleSubmit}>
                            <div className="admin-showtime-form-grid">
                                <div className="admin-showtime-form-group full">
                                    <label htmlFor="showtimeMovie">Phim</label>
                                    <select id="showtimeMovie" name="movieId" value={formData.movieId} onChange={handleChange} required>
                                        <option value="">Chọn phim</option>
                                        {movies.map((movie) => <option key={movie.id} value={String(movie.id)}>{movie.title}</option>)}
                                    </select>
                                </div>

                                <div className="admin-showtime-form-group">
                                    <label htmlFor="showtimeCinema">Rạp chiếu</label>
                                    <select id="showtimeCinema" name="cinemaId" value={formData.cinemaId} onChange={handleChange} required>
                                        <option value="">Chọn rạp</option>
                                        {activeCinemas.map((cinema) => <option key={cinema.id} value={String(cinema.id)}>{cinema.name}</option>)}
                                        {editingShowtime && !activeCinemas.some((item) => String(item.id) === String(editingShowtime.cinemaId)) && (
                                            <option value={String(editingShowtime.cinemaId)}>Rạp hiện tại (ngừng hoạt động)</option>
                                        )}
                                    </select>
                                </div>

                                <div className="admin-showtime-form-group">
                                    <label htmlFor="showtimeRoom">Phòng chiếu</label>
                                    <select id="showtimeRoom" name="roomId" value={formData.roomId} onChange={handleChange} required>
                                        <option value="">Chọn phòng</option>
                                        {availableRooms.map((room) => <option key={room.roomId} value={String(room.roomId)}>{room.roomName} - {room.roomType}</option>)}
                                    </select>
                                </div>

                                <div className="admin-showtime-form-group full">
                                    <label htmlFor="showtimeVersion">Phiên bản phim</label>
                                    <select
                                        id="showtimeVersion"
                                        name="movieVersionId"
                                        value={formData.movieVersionId}
                                        onChange={handleChange}
                                        required
                                        disabled={!formData.movieId || availableMovieVersions.length === 0}
                                    >
                                        <option value="">Chọn phiên bản phim</option>
                                        {availableMovieVersions.map((version) => (
                                            <option key={version.movieVersionId} value={String(version.movieVersionId)}>
                                                {version.versionName} - {version.audioLanguage}
                                                {version.subtitleLanguage ? ` - Phụ đề: ${version.subtitleLanguage}` : ""}
                                            </option>
                                        ))}
                                    </select>
                                    {formData.movieId && availableMovieVersions.length === 0 && <small>Phim này chưa có phiên bản đang hoạt động.</small>}
                                </div>

                                <div className="admin-showtime-form-group">
                                    <label htmlFor="showtimeStart">Thời gian bắt đầu</label>
                                    <input id="showtimeStart" type="datetime-local" name="startTime" value={formData.startTime} min={!editingShowtime ? getLocalDateTime(new Date()) : undefined} onChange={handleChange} required />
                                </div>

                                <div className="admin-showtime-form-group">
                                    <label htmlFor="showtimeEnd">Thời gian kết thúc</label>
                                    <input id="showtimeEnd" type="datetime-local" name="endTime" value={formData.endTime} min={formData.startTime || undefined} onChange={handleChange} required />
                                </div>

                                <div className="admin-showtime-form-group full">
                                    <p className="admin-showtime-duration-note">
                                        {movieDuration > 0
                                            ? `Thời lượng phim: ${movieDuration} phút. Thời gian kết thúc được tự động tính theo thời lượng phim; bạn vẫn có thể điều chỉnh thủ công.`
                                            : "Phim chưa có thời lượng hợp lệ. Vui lòng nhập thời gian kết thúc thủ công."}
                                    </p>
                                </div>

                                <div className="admin-showtime-form-group">
                                    <label htmlFor="showtimePrice">Giá vé (VNĐ)</label>
                                    <input id="showtimePrice" type="number" name="basePrice" min="1" step="1" value={formData.basePrice} onChange={handleChange} required />
                                    <small>Nhập giá vé là số nguyên dương, ví dụ: 75.000đ hoặc 95.000đ.</small>
                                </div>

                                <div className="admin-showtime-form-group">
                                    <label htmlFor="showtimeStatus">Trạng thái lưu trong hệ thống</label>
                                    <select id="showtimeStatus" name="status" value={formData.status} onChange={handleChange}>
                                        {STATUS_OPTIONS.map((item) => <option key={item.value} value={item.value}>{item.label}</option>)}
                                    </select>
                                </div>

                                <div className="admin-showtime-form-group full">
                                    <div className="admin-showtime-status-note">
                                        <strong><i className="bi bi-info-circle-fill"></i> Hướng dẫn trạng thái</strong>
                                        <ul>
                                            <li><i className="bi bi-calendar-event-fill upcoming-icon"></i><span><b>Đang lên lịch:</b> Suất chiếu đã được tạo và chưa đến giờ bắt đầu.</span></li>
                                            <li><i className="bi bi-play-circle-fill playing-icon"></i><span><b>Đang chiếu:</b> Tự động hiển thị khi thời điểm hiện tại nằm giữa giờ bắt đầu và kết thúc.</span></li>
                                            <li><i className="bi bi-check-circle-fill shown-icon"></i><span><b>Đã chiếu:</b> Chỉ chọn “Đã hoàn thành” sau khi suất chiếu kết thúc.</span></li>
                                            <li><i className="bi bi-x-circle-fill cancelled-icon"></i><span><b>Đã hủy:</b> Suất chiếu không được tổ chức.</span></li>
                                        </ul>
                                        <p><i className="bi bi-lightbulb-fill"></i><span><b>Lưu ý:</b> Trạng thái suất chiếu không phải trạng thái của phim. Phim ngừng phát hành không có nghĩa là các suất chiếu của phim đã hoàn thành.</span></p>
                                    </div>
                                </div>
                            </div>

                            <div className="admin-showtime-form-footer">
                                <button type="button" className="cancel" onClick={handleCloseModal} disabled={isSaving}>Hủy</button>
                                <button type="submit" className="submit" disabled={isSaving}>
                                    <i className="bi bi-check-lg"></i>
                                    {isSaving ? "Đang lưu..." : editingShowtime ? "Lưu thay đổi" : "Thêm suất chiếu"}
                                </button>
                            </div>
                        </form>
                    </div>
                </div>
            )}
        </div>
    );
}

export default AdminShowtimes;
