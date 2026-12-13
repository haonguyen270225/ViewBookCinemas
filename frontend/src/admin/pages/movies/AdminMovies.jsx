
import { useEffect, useMemo, useState } from "react";

import {
    getMovies,
    getActiveGenres,
    createMovie,
    updateMovie,
    deleteMovie
} from "../../../services/movieService.js";

import "./AdminMovies.css";

const STATUS_OPTIONS = [
    "Đang chiếu",
    "Sắp chiếu",
    "Ngừng chiếu"
];

const AGE_RATING_OPTIONS = [
    "P",
    "K",
    "T13",
    "T16",
    "T18"
];

const VERSION_TYPE_OPTIONS = [
    { value: "Original", label: "Bản gốc" },
    { value: "Subtitled", label: "Phụ đề" },
    { value: "Dubbed", label: "Lồng tiếng" }
];

const createEmptyMovieVersion = () => ({
    versionName: "2D - Bản gốc",
    audioLanguage: "Tiếng Việt",
    subtitleLanguage: "",
    versionType: "Original",
    status: true
});

const EMPTY_FORM = {
    title: "",
    posterUrl: "",
    trailerUrl: "",
    genres: "",
    duration: 120,
    ageRating: "T13",
    language: "",
    director: "",
    status: "Sắp chiếu",
    releaseDate: "",
    endDate: "",
    description: "",
    movieVersions: [createEmptyMovieVersion()]
};

// Định dạng ngày
const formatDate = (value) => {
    if (!value) return "Chưa cập nhật";

    const dateValue = String(value).substring(0, 10);
    const [year, month, day] = dateValue.split("-");

    if (!year || !month || !day) {
        return "Chưa cập nhật";
    }

    return new Date(
        Number(year),
        Number(month) - 1,
        Number(day)
    ).toLocaleDateString("vi-VN");
};

// Phân loại màu trạng thái
const getStatusClass = (status) => {
    if (status === "Đang chiếu") return "showing";
    if (status === "Sắp chiếu") return "upcoming";

    return "stopped";
};

// Chuẩn hóa ngày nhận từ API
const normalizeDate = (value) => {
    if (!value) return "";

    return String(value).substring(0, 10);
};

// Chuyển danh sách thể loại thành chuỗi
const formatGenres = (genres) => {
    if (!Array.isArray(genres)) return "";

    return genres.join(", ");
};

function AdminMovies() {
    const [movies, setMovies] = useState([]);
    const [availableGenres, setAvailableGenres] = useState([]);

    const [isLoading, setIsLoading] = useState(true);
    const [isSaving, setIsSaving] = useState(false);
    const [loadError, setLoadError] = useState("");

    const [searchTerm, setSearchTerm] = useState("");
    const [selectedStatus, setSelectedStatus] = useState("Tất cả");
    const [selectedGenre, setSelectedGenre] = useState("Tất cả");
    const [selectedLanguage, setSelectedLanguage] = useState("Tất cả");

    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingMovie, setEditingMovie] = useState(null);

    const [formData, setFormData] = useState({ ...EMPTY_FORM });

    // =====================================================
    // LOAD DATA FROM API
    // =====================================================

    const loadData = async () => {
        setIsLoading(true);
        setLoadError("");

        try {
            const [movieData, genreData] = await Promise.all([
                getMovies(),
                getActiveGenres()
            ]);

            setMovies(Array.isArray(movieData) ? movieData : []);
            setAvailableGenres(Array.isArray(genreData) ? genreData : []);
        } catch (error) {
            console.error("Không thể tải dữ liệu quản lý phim:", error);

            setLoadError(
                error.message || "Không thể tải dữ liệu từ máy chủ."
            );
        } finally {
            setIsLoading(false);
        }
    };

    useEffect(() => {
        loadData();
    }, []);

    // =====================================================
    // FILTER OPTIONS
    // =====================================================

    const genres = useMemo(() => {
        return availableGenres
            .map((genre) => genre.name)
            .filter(Boolean)
            .sort((a, b) => a.localeCompare(b, "vi"));
    }, [availableGenres]);

    const languages = useMemo(() => {
        const allLanguages = movies
            .map((movie) => movie.language)
            .filter(Boolean);

        return [...new Set(allLanguages)].sort((a, b) =>
            a.localeCompare(b, "vi")
        );
    }, [movies]);

    // =====================================================
    // STATISTICS
    // =====================================================

    const statistics = useMemo(() => {
        return {
            total: movies.length,

            showing: movies.filter(
                (movie) => movie.status === "Đang chiếu"
            ).length,

            upcoming: movies.filter(
                (movie) => movie.status === "Sắp chiếu"
            ).length,

            stopped: movies.filter(
                (movie) => movie.status === "Ngừng chiếu"
            ).length
        };
    }, [movies]);

    // =====================================================
    // SEARCH AND FILTER
    // =====================================================

    const filteredMovies = useMemo(() => {
        const keyword = searchTerm.trim().toLowerCase();

        return movies.filter((movie) => {
            const matchesSearch =
                !keyword ||
                movie.title?.toLowerCase().includes(keyword) ||
                movie.director?.toLowerCase().includes(keyword) ||
                movie.language?.toLowerCase().includes(keyword);

            const matchesStatus =
                selectedStatus === "Tất cả" ||
                movie.status === selectedStatus;

            const matchesGenre =
                selectedGenre === "Tất cả" ||
                movie.genres?.includes(selectedGenre);

            const matchesLanguage =
                selectedLanguage === "Tất cả" ||
                movie.language === selectedLanguage;

            return (
                matchesSearch &&
                matchesStatus &&
                matchesGenre &&
                matchesLanguage
            );
        });
    }, [
        movies,
        searchTerm,
        selectedStatus,
        selectedGenre,
        selectedLanguage
    ]);

    // =====================================================
    // MODAL
    // =====================================================

    // Mở form thêm phim
    const handleOpenCreate = () => {
        setEditingMovie(null);

        setFormData({
            ...EMPTY_FORM,
            movieVersions: [createEmptyMovieVersion()]
        });

        setIsModalOpen(true);
    };

    // Mở form chỉnh sửa phim
    const handleOpenEdit = (movie) => {
        setEditingMovie(movie);

        setFormData({
            ...EMPTY_FORM,
            title: movie.title || "",
            posterUrl: movie.posterUrl || movie.poster || "",
            trailerUrl: movie.trailerUrl || "",
            genres: formatGenres(movie.genres),
            duration: movie.duration || 120,
            ageRating: movie.ageRating || "T13",
            language: movie.language || "",
            director: movie.director || "",
            status: movie.status || "Sắp chiếu",
            releaseDate: normalizeDate(movie.releaseDate),
            endDate: normalizeDate(movie.endDate),
            description: movie.description || "",
            movieVersions: []
        });

        setIsModalOpen(true);
    };

    // Đóng form
    const handleCloseModal = () => {
        if (isSaving) return;

        setIsModalOpen(false);
        setEditingMovie(null);
        setFormData({
            ...EMPTY_FORM,
            movieVersions: [createEmptyMovieVersion()]
        });
    };

    // =====================================================
    // FORM HANDLING
    // =====================================================

    const handleChange = (event) => {
        const { name, value } = event.target;

        setFormData((current) => ({
            ...current,
            [name]: value
        }));
    };

    // Thay đổi thông tin phiên bản
    const handleVersionChange = (index, field, value) => {
        setFormData((current) => ({
            ...current,
            movieVersions: current.movieVersions.map((version, i) =>
                i === index
                    ? {
                        ...version,
                        [field]: value
                    }
                    : version
            )
        }));
    };

    // Thêm phiên bản
    const handleAddVersion = () => {
        setFormData((current) => ({
            ...current,
            movieVersions: [
                ...current.movieVersions,
                {
                    ...createEmptyMovieVersion(),
                    versionName: "",
                    subtitleLanguage: ""
                }
            ]
        }));
    };

    // Xóa phiên bản
    const handleRemoveVersion = (index) => {
        setFormData((current) => ({
            ...current,
            movieVersions: current.movieVersions.filter(
                (_, i) => i !== index
            )
        }));
    };

    // =====================================================
    // CREATE / UPDATE MOVIE
    // =====================================================

    const handleSubmit = async (event) => {
        event.preventDefault();

        const title = formData.title.trim();

        const movieGenres = formData.genres
            .split(",")
            .map((genre) => genre.trim())
            .filter(Boolean);

        const duration = Number(formData.duration);

        // Kiểm tra tên phim
        if (!title) {
            alert("Vui lòng nhập tên phim.");
            return;
        }

        // Kiểm tra thể loại
        if (movieGenres.length === 0) {
            alert("Vui lòng chọn ít nhất một thể loại.");
            return;
        }

        // Kiểm tra thể loại có đang hoạt động không
        const invalidGenres = movieGenres.filter(
            (genreName) =>
                !availableGenres.some(
                    (genre) =>
                        genre.name.localeCompare(
                            genreName,
                            "vi",
                            { sensitivity: "base" }
                        ) === 0
                )
        );

        if (invalidGenres.length > 0) {
            alert(
                `Thể loại không hợp lệ hoặc đã ngừng hoạt động: ${invalidGenres.join(", ")}`
            );
            return;
        }

        // Kiểm tra thời lượng
        if (!Number.isInteger(duration) || duration < 1 || duration > 1000) {
            alert("Thời lượng phim phải là số nguyên từ 1 đến 1000 phút.");
            return;
        }

        // Kiểm tra ngày khởi chiếu và kết thúc
        if (
            formData.releaseDate &&
            formData.endDate &&
            formData.endDate < formData.releaseDate
        ) {
            alert("Ngày kết thúc không được trước ngày khởi chiếu.");
            return;
        }

        // Kiểm tra trạng thái
        if (!STATUS_OPTIONS.includes(formData.status)) {
            alert("Trạng thái phim không hợp lệ.");
            return;
        }

        // Chỉ kiểm tra phiên bản khi thêm phim mới
        if (!editingMovie) {
            if (
                !Array.isArray(formData.movieVersions) ||
                formData.movieVersions.length === 0
            ) {
                alert("Vui lòng thêm ít nhất một phiên bản phim.");
                return;
            }

            const invalidVersion = formData.movieVersions.some(
                (version) =>
                    !version.versionName?.trim() ||
                    !version.audioLanguage?.trim() ||
                    !VERSION_TYPE_OPTIONS.some(
                        (option) => option.value === version.versionType
                    )
            );

            if (invalidVersion) {
                alert(
                    "Vui lòng nhập đầy đủ tên phiên bản, ngôn ngữ âm thanh và loại phiên bản."
                );
                return;
            }
        }

        // Giữ poster hiện tại nếu không nhập URL mới
        const currentPoster =
            formData.posterUrl.trim() ||
            editingMovie?.posterUrl ||
            editingMovie?.poster ||
            null;

        // Dữ liệu gửi tới movieService
        const movieData = {
            title,

            posterUrl: currentPoster,

            trailerUrl: formData.trailerUrl.trim(),

            genres: [...new Set(movieGenres)],

            duration,

            ageRating: formData.ageRating,

            language: formData.language.trim(),

            director: formData.director.trim(),

            status: formData.status,

            releaseDate: formData.releaseDate || null,

            endDate: formData.endDate || null,

            description: formData.description.trim(),

            // Phiên bản chỉ được gửi khi tạo phim mới.
            // Khi chỉnh sửa, không yêu cầu thay đổi phiên bản hiện có.
            movieVersions: editingMovie
                ? []
                : formData.movieVersions.map((version) => ({
                    versionName: version.versionName.trim(),
                    audioLanguage: version.audioLanguage.trim(),
                    subtitleLanguage:
                        version.subtitleLanguage.trim(),
                    versionType: version.versionType,
                    status: version.status
                }))
        };

        setIsSaving(true);

        try {
            if (editingMovie) {
                // Cập nhật phim
                const updatedMovie = await updateMovie(
                    editingMovie.id,
                    movieData
                );

                setMovies((currentMovies) =>
                    currentMovies.map((movie) =>
                        String(movie.id) === String(updatedMovie.id)
                            ? updatedMovie
                            : movie
                    )
                );

                alert("Cập nhật phim thành công.");
            } else {
                // Thêm phim
                const newMovie = await createMovie(movieData);

                setMovies((currentMovies) => [
                    ...currentMovies,
                    newMovie
                ]);

                alert("Thêm phim thành công.");
            }

            setIsModalOpen(false);
            setEditingMovie(null);

            setFormData({
                ...EMPTY_FORM,
                movieVersions: [createEmptyMovieVersion()]
            });
        } catch (error) {
            console.error("Không thể lưu thông tin phim:", error);

            alert(
                error.message || "Không thể lưu thông tin phim."
            );
        } finally {
            setIsSaving(false);
        }
    };

    // =====================================================
    // DELETE MOVIE
    // =====================================================

    const handleDelete = async (movie) => {
        const confirmed = window.confirm(
            `Bạn có chắc chắn muốn xóa phim "${movie.title}" không?`
        );

        if (!confirmed) return;

        try {
            await deleteMovie(movie.id);

            setMovies((currentMovies) =>
                currentMovies.filter(
                    (item) => String(item.id) !== String(movie.id)
                )
            );

            alert("Xóa phim thành công.");
        } catch (error) {
            console.error("Không thể xóa phim:", error);

            alert(
                error.message || "Không thể xóa phim."
            );
        }
    };

    // =====================================================
    // CLEAR FILTERS
    // =====================================================

    const handleClearFilters = () => {
        setSearchTerm("");
        setSelectedStatus("Tất cả");
        setSelectedGenre("Tất cả");
        setSelectedLanguage("Tất cả");
    };

    // =====================================================
    // LOADING STATE
    // =====================================================

    if (isLoading) {
        return (
            <div className="admin-movies">
                <div className="admin-movies-empty">
                    <i className="bi bi-hourglass-split"></i>
                    <h5>Đang tải danh sách phim...</h5>
                    <p>Vui lòng chờ trong giây lát.</p>
                </div>
            </div>
        );
    }

    // =====================================================
    // ERROR STATE
    // =====================================================

    if (loadError) {
        return (
            <div className="admin-movies">
                <div className="admin-movies-empty">
                    <i className="bi bi-exclamation-circle"></i>

                    <h5>Không thể tải dữ liệu phim</h5>

                    <p>{loadError}</p>

                    <button
                        type="button"
                        onClick={loadData}
                    >
                        <i className="bi bi-arrow-clockwise"></i>
                        {" "}Thử lại
                    </button>
                </div>
            </div>
        );
    }

    // =====================================================
    // RENDER
    // =====================================================

    return (
        <div className="admin-movies">

            {/* Tiêu đề trang */}
            <div className="admin-page-intro admin-movies-intro">
                <div>
                    <h3>Quản lý phim</h3>

                    <p>
                        Quản lý danh sách phim và thông tin phim trong hệ thống
                        ViewBookCinemas.
                    </p>
                </div>

                <button
                    type="button"
                    className="admin-movies-add-button"
                    onClick={handleOpenCreate}
                >
                    <i className="bi bi-plus-lg"></i>
                    Thêm phim mới
                </button>
            </div>

            {/* Thống kê */}
            <div className="admin-movies-statistics">
                <div className="admin-movie-stat-card">
                    <div className="admin-movie-stat-icon blue">
                        <i className="bi bi-film"></i>
                    </div>

                    <div>
                        <span>Tổng số phim</span>
                        <strong>{statistics.total}</strong>
                    </div>
                </div>

                <div className="admin-movie-stat-card">
                    <div className="admin-movie-stat-icon green">
                        <i className="bi bi-play-circle"></i>
                    </div>

                    <div>
                        <span>Đang chiếu</span>
                        <strong>{statistics.showing}</strong>
                    </div>
                </div>

                <div className="admin-movie-stat-card">
                    <div className="admin-movie-stat-icon orange">
                        <i className="bi bi-calendar-event"></i>
                    </div>

                    <div>
                        <span>Sắp chiếu</span>
                        <strong>{statistics.upcoming}</strong>
                    </div>
                </div>

                <div className="admin-movie-stat-card">
                    <div className="admin-movie-stat-icon gray">
                        <i className="bi bi-pause-circle"></i>
                    </div>

                    <div>
                        <span>Ngừng chiếu</span>
                        <strong>{statistics.stopped}</strong>
                    </div>
                </div>
            </div>

            {/* Bộ lọc */}
            <section className="admin-panel admin-movies-panel">
                <div className="admin-movies-toolbar">

                    {/* Tìm kiếm */}
                    <div className="admin-movies-search">
                        <i className="bi bi-search"></i>

                        <input
                            type="search"
                            placeholder="Tìm tên phim, đạo diễn hoặc ngôn ngữ..."
                            value={searchTerm}
                            onChange={(event) =>
                                setSearchTerm(event.target.value)
                            }
                        />
                    </div>

                    {/* Lọc trạng thái */}
                    <div className="admin-movies-filter">
                        <label htmlFor="adminMovieStatus">
                            Trạng thái
                        </label>

                        <select
                            id="adminMovieStatus"
                            value={selectedStatus}
                            onChange={(event) =>
                                setSelectedStatus(event.target.value)
                            }
                        >
                            <option value="Tất cả">Tất cả</option>

                            {STATUS_OPTIONS.map((status) => (
                                <option key={status} value={status}>
                                    {status}
                                </option>
                            ))}
                        </select>
                    </div>

                    {/* Lọc thể loại */}
                    <div className="admin-movies-filter">
                        <label htmlFor="adminMovieGenre">
                            Thể loại
                        </label>

                        <select
                            id="adminMovieGenre"
                            value={selectedGenre}
                            onChange={(event) =>
                                setSelectedGenre(event.target.value)
                            }
                        >
                            <option value="Tất cả">Tất cả thể loại</option>

                            {genres.map((genre) => (
                                <option key={genre} value={genre}>
                                    {genre}
                                </option>
                            ))}
                        </select>
                    </div>

                    {/* Lọc ngôn ngữ */}
                    <div className="admin-movies-filter">
                        <label htmlFor="adminMovieLanguage">
                            Ngôn ngữ
                        </label>

                        <select
                            id="adminMovieLanguage"
                            value={selectedLanguage}
                            onChange={(event) =>
                                setSelectedLanguage(event.target.value)
                            }
                        >
                            <option value="Tất cả">Tất cả ngôn ngữ</option>

                            {languages.map((language) => (
                                <option key={language} value={language}>
                                    {language}
                                </option>
                            ))}
                        </select>
                    </div>

                    {/* Xóa bộ lọc */}
                    <button
                        type="button"
                        className="admin-movies-reset-button"
                        onClick={handleClearFilters}
                        title="Xóa bộ lọc"
                    >
                        <i className="bi bi-arrow-counterclockwise"></i>
                    </button>
                </div>

                {/* Tiêu đề danh sách */}
                <div className="admin-movies-list-heading">
                    <div>
                        <h5>Danh sách phim</h5>
                        <p>Thông tin các phim trong hệ thống</p>
                    </div>

                    <span>
                        Hiển thị <strong>{filteredMovies.length}</strong> /{" "}
                        {movies.length} phim
                    </span>
                </div>

                {/* Bảng phim */}
                <div className="admin-table-wrapper">
                    <table className="admin-table admin-movies-table">
                        <thead>
                            <tr>
                                <th>PHIM</th>
                                <th>THỂ LOẠI</th>
                                <th>THỜI LƯỢNG</th>
                                <th>NGÀY KHỞI CHIẾU</th>
                                <th>ĐẠO DIỄN</th>
                                <th>TRẠNG THÁI</th>
                                <th>THAO TÁC</th>
                            </tr>
                        </thead>

                        <tbody>
                            {filteredMovies.map((movie) => (
                                <tr key={movie.id}>
                                    <td>
                                        <div className="admin-movie-info">
                                            <img
                                                src={
                                                    movie.poster ||
                                                    "https://placehold.co/80x120?text=No+Image"
                                                }
                                                alt={movie.title}
                                                onError={(event) => {
                                                    event.currentTarget.src =
                                                        "https://placehold.co/80x120?text=No+Image";
                                                }}
                                            />

                                            <div>
                                                <strong>{movie.title}</strong>

                                                <span>
                                                    {movie.language || "Chưa cập nhật"}
                                                    {" · "}
                                                    {movie.ageRating || "Chưa phân loại"}
                                                </span>
                                            </div>
                                        </div>
                                    </td>

                                    <td>
                                        <div className="admin-movie-genres">
                                            {(movie.genres || []).map((genre) => (
                                                <span key={genre}>
                                                    {genre}
                                                </span>
                                            ))}
                                        </div>
                                    </td>

                                    <td>
                                        {movie.duration
                                            ? `${movie.duration} phút`
                                            : "Chưa cập nhật"}
                                    </td>

                                    <td>{formatDate(movie.releaseDate)}</td>

                                    <td>
                                        {movie.director || "Chưa cập nhật"}
                                    </td>

                                    <td>
                                        <span
                                            className={`admin-movie-status ${getStatusClass(movie.status)}`}
                                        >
                                            {movie.status}
                                        </span>
                                    </td>

                                    <td>
                                        <div className="admin-movie-actions">
                                            <button
                                                type="button"
                                                className="edit"
                                                title="Chỉnh sửa"
                                                onClick={() =>
                                                    handleOpenEdit(movie)
                                                }
                                            >
                                                <i className="bi bi-pencil-square"></i>
                                            </button>

                                            <button
                                                type="button"
                                                className="delete"
                                                title="Xóa phim"
                                                onClick={() =>
                                                    handleDelete(movie)
                                                }
                                            >
                                                <i className="bi bi-trash3"></i>
                                            </button>
                                        </div>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>

                    {filteredMovies.length === 0 && (
                        <div className="admin-movies-empty">
                            <i className="bi bi-film"></i>

                            <h5>Không tìm thấy phim</h5>

                            <p>
                                Hãy thử thay đổi từ khóa hoặc điều kiện lọc.
                            </p>

                            <button
                                type="button"
                                onClick={handleClearFilters}
                            >
                                Xóa bộ lọc
                            </button>
                        </div>
                    )}
                </div>
            </section>

            {/* Modal thêm / chỉnh sửa phim */}
            {isModalOpen && (
                <div
                    className="admin-movie-modal-overlay"
                    onClick={handleCloseModal}
                >
                    <div
                        className="admin-movie-modal"
                        role="dialog"
                        aria-modal="true"
                        aria-labelledby="adminMovieModalTitle"
                        onClick={(event) => event.stopPropagation()}
                    >
                        <div className="admin-movie-modal-header">
                            <div>
                                <h4 id="adminMovieModalTitle">
                                    {editingMovie
                                        ? "Chỉnh sửa phim"
                                        : "Thêm phim mới"}
                                </h4>

                                <p>Nhập thông tin phim bên dưới.</p>
                            </div>

                            <button
                                type="button"
                                onClick={handleCloseModal}
                                aria-label="Đóng"
                                disabled={isSaving}
                            >
                                <i className="bi bi-x-lg"></i>
                            </button>
                        </div>

                        <form
                            className="admin-movie-form"
                            onSubmit={handleSubmit}
                        >
                            <div className="admin-movie-form-grid">

                                {/* Tên phim */}
                                <div className="admin-movie-form-group full">
                                    <label htmlFor="movieTitle">
                                        Tên phim *
                                    </label>

                                    <input
                                        id="movieTitle"
                                        name="title"
                                        type="text"
                                        maxLength="255"
                                        value={formData.title}
                                        onChange={handleChange}
                                        placeholder="Nhập tên phim..."
                                        required
                                    />
                                </div>

                                {/* Poster */}
                                <div className="admin-movie-form-group full">
                                    <label htmlFor="moviePoster">
                                        Đường dẫn Poster
                                    </label>

                                    <input
                                        id="moviePoster"
                                        name="posterUrl"
                                        type="url"
                                        maxLength="500"
                                        value={formData.posterUrl}
                                        onChange={handleChange}
                                        placeholder="Nhập URL hình ảnh poster..."
                                    />

                                    <small>
                                        Khi chỉnh sửa, để trống nếu muốn giữ poster hiện tại.
                                    </small>
                                </div>

                                {/* Trailer */}
                                <div className="admin-movie-form-group full">
                                    <label htmlFor="movieTrailer">
                                        Đường dẫn Trailer
                                    </label>

                                    <input
                                        id="movieTrailer"
                                        name="trailerUrl"
                                        type="url"
                                        maxLength="500"
                                        value={formData.trailerUrl}
                                        onChange={handleChange}
                                        placeholder="Nhập URL video trailer..."
                                    />

                                    <small>
                                        Có thể sử dụng đường dẫn video YouTube.
                                    </small>
                                </div>

                                {/* Thể loại */}
                                <div className="admin-movie-form-group full">
                                    <label htmlFor="movieGenres">
                                        Thể loại *
                                    </label>

                                    <input
                                        id="movieGenres"
                                        name="genres"
                                        type="text"
                                        list="movieGenreOptions"
                                        value={formData.genres}
                                        onChange={handleChange}
                                        placeholder="Ví dụ: Hành động, Phiêu lưu"
                                        required
                                    />

                                    <datalist id="movieGenreOptions">
                                        {genres.map((genre) => (
                                            <option
                                                key={genre}
                                                value={genre}
                                            />
                                        ))}
                                    </datalist>

                                    <small>
                                        Chọn thể loại đang hoạt động từ danh sách gợi ý.
                                        Nếu có nhiều thể loại, phân cách bằng dấu phẩy.
                                    </small>
                                </div>

                                {/* Phiên bản phim */}
                                {!editingMovie && (
                                    <div className="admin-movie-form-group full">
                                        <div className="admin-movie-version-heading">
                                            <div>
                                                <label>
                                                    Phiên bản phim *
                                                </label>

                                                <small>
                                                    Thêm các phiên bản mà khách hàng có thể lựa chọn khi đặt vé.
                                                </small>
                                            </div>

                                            <button
                                                type="button"
                                                className="admin-movie-version-add"
                                                onClick={handleAddVersion}
                                            >
                                                <i className="bi bi-plus-lg"></i>
                                                Thêm phiên bản
                                            </button>
                                        </div>

                                        <div className="admin-movie-version-list">
                                            {formData.movieVersions.map(
                                                (version, index) => (
                                                    <div
                                                        className="admin-movie-version-card"
                                                        key={index}
                                                    >
                                                        <div className="admin-movie-version-card-header">
                                                            <strong>
                                                                Phiên bản {index + 1}
                                                            </strong>

                                                            {formData.movieVersions.length > 1 && (
                                                                <button
                                                                    type="button"
                                                                    className="admin-movie-version-remove"
                                                                    onClick={() =>
                                                                        handleRemoveVersion(index)
                                                                    }
                                                                    title="Xóa phiên bản"
                                                                >
                                                                    <i className="bi bi-trash3"></i>
                                                                    Xóa
                                                                </button>
                                                            )}
                                                        </div>

                                                        <div className="admin-movie-version-grid">
                                                            <div className="admin-movie-form-group">
                                                                <label>
                                                                    Tên phiên bản *
                                                                </label>

                                                                <input
                                                                    type="text"
                                                                    maxLength="100"
                                                                    value={version.versionName}
                                                                    onChange={(event) =>
                                                                        handleVersionChange(
                                                                            index,
                                                                            "versionName",
                                                                            event.target.value
                                                                        )
                                                                    }
                                                                    placeholder="Ví dụ: 2D - Bản gốc"
                                                                />
                                                            </div>

                                                            <div className="admin-movie-form-group">
                                                                <label>
                                                                    Ngôn ngữ âm thanh *
                                                                </label>

                                                                <input
                                                                    type="text"
                                                                    maxLength="50"
                                                                    value={version.audioLanguage}
                                                                    onChange={(event) =>
                                                                        handleVersionChange(
                                                                            index,
                                                                            "audioLanguage",
                                                                            event.target.value
                                                                        )
                                                                    }
                                                                    placeholder="Ví dụ: Tiếng Việt"
                                                                />
                                                            </div>

                                                            <div className="admin-movie-form-group">
                                                                <label>
                                                                    Ngôn ngữ phụ đề
                                                                </label>

                                                                <input
                                                                    type="text"
                                                                    maxLength="50"
                                                                    value={version.subtitleLanguage}
                                                                    onChange={(event) =>
                                                                        handleVersionChange(
                                                                            index,
                                                                            "subtitleLanguage",
                                                                            event.target.value
                                                                        )
                                                                    }
                                                                    placeholder="Ví dụ: Tiếng Việt"
                                                                />
                                                            </div>

                                                            <div className="admin-movie-form-group">
                                                                <label>
                                                                    Loại phiên bản *
                                                                </label>

                                                                <select
                                                                    value={version.versionType}
                                                                    onChange={(event) =>
                                                                        handleVersionChange(
                                                                            index,
                                                                            "versionType",
                                                                            event.target.value
                                                                        )
                                                                    }
                                                                >
                                                                    {VERSION_TYPE_OPTIONS.map(
                                                                        (option) => (
                                                                            <option
                                                                                key={option.value}
                                                                                value={option.value}
                                                                            >
                                                                                {option.label}
                                                                            </option>
                                                                        )
                                                                    )}
                                                                </select>
                                                            </div>
                                                        </div>

                                                        <label className="admin-movie-version-status">
                                                            <input
                                                                type="checkbox"
                                                                checked={version.status}
                                                                onChange={(event) =>
                                                                    handleVersionChange(
                                                                        index,
                                                                        "status",
                                                                        event.target.checked
                                                                    )
                                                                }
                                                            />

                                                            <span>
                                                                Phiên bản đang hoạt động
                                                            </span>
                                                        </label>
                                                    </div>
                                                )
                                            )}
                                        </div>
                                    </div>
                                )}

                                {/* Thời lượng */}
                                <div className="admin-movie-form-group">
                                    <label htmlFor="movieDuration">
                                        Thời lượng (phút) *
                                    </label>

                                    <input
                                        id="movieDuration"
                                        name="duration"
                                        type="number"
                                        min="1"
                                        max="1000"
                                        step="1"
                                        value={formData.duration}
                                        onChange={handleChange}
                                        required
                                    />
                                </div>

                                {/* Độ tuổi */}
                                <div className="admin-movie-form-group">
                                    <label htmlFor="movieAge">
                                        Độ tuổi
                                    </label>

                                    <select
                                        id="movieAge"
                                        name="ageRating"
                                        value={formData.ageRating}
                                        onChange={handleChange}
                                    >
                                        {AGE_RATING_OPTIONS.map((age) => (
                                            <option key={age} value={age}>
                                                {age}
                                            </option>
                                        ))}
                                    </select>
                                </div>

                                {/* Ngôn ngữ */}
                                <div className="admin-movie-form-group">
                                    <label htmlFor="movieLanguage">
                                        Ngôn ngữ
                                    </label>

                                    <input
                                        id="movieLanguage"
                                        name="language"
                                        type="text"
                                        maxLength="50"
                                        list="movieLanguageOptions"
                                        value={formData.language}
                                        onChange={handleChange}
                                        placeholder="Ví dụ: Tiếng Việt"
                                    />

                                    <datalist id="movieLanguageOptions">
                                        {languages.map((language) => (
                                            <option
                                                key={language}
                                                value={language}
                                            />
                                        ))}
                                    </datalist>
                                </div>

                                {/* Đạo diễn */}
                                <div className="admin-movie-form-group">
                                    <label htmlFor="movieDirector">
                                        Đạo diễn
                                    </label>

                                    <input
                                        id="movieDirector"
                                        name="director"
                                        type="text"
                                        maxLength="150"
                                        value={formData.director}
                                        onChange={handleChange}
                                        placeholder="Nhập tên đạo diễn..."
                                    />
                                </div>

                                {/* Trạng thái */}
                                <div className="admin-movie-form-group">
                                    <label htmlFor="movieStatus">
                                        Trạng thái
                                    </label>

                                    <select
                                        id="movieStatus"
                                        name="status"
                                        value={formData.status}
                                        onChange={handleChange}
                                    >
                                        {STATUS_OPTIONS.map((status) => (
                                            <option
                                                key={status}
                                                value={status}
                                            >
                                                {status}
                                            </option>
                                        ))}
                                    </select>
                                </div>

                                {/* Ngày khởi chiếu */}
                                <div className="admin-movie-form-group">
                                    <label htmlFor="movieReleaseDate">
                                        Ngày khởi chiếu
                                    </label>

                                    <input
                                        id="movieReleaseDate"
                                        name="releaseDate"
                                        type="date"
                                        value={formData.releaseDate}
                                        max={formData.endDate || undefined}
                                        onChange={handleChange}
                                    />
                                </div>

                                {/* Ngày kết thúc */}
                                <div className="admin-movie-form-group">
                                    <label htmlFor="movieEndDate">
                                        Ngày kết thúc
                                    </label>

                                    <input
                                        id="movieEndDate"
                                        name="endDate"
                                        type="date"
                                        value={formData.endDate}
                                        min={formData.releaseDate || undefined}
                                        onChange={handleChange}
                                    />
                                </div>

                                {/* Mô tả */}
                                <div className="admin-movie-form-group full">
                                    <label htmlFor="movieDescription">
                                        Mô tả phim
                                    </label>

                                    <textarea
                                        id="movieDescription"
                                        name="description"
                                        rows="4"
                                        value={formData.description}
                                        onChange={handleChange}
                                        placeholder="Nhập nội dung giới thiệu phim..."
                                    />
                                </div>
                            </div>

                            {/* Nút thao tác */}
                            <div className="admin-movie-form-footer">
                                <button
                                    type="button"
                                    className="cancel"
                                    onClick={handleCloseModal}
                                    disabled={isSaving}
                                >
                                    Hủy
                                </button>

                                <button
                                    type="submit"
                                    className="submit"
                                    disabled={isSaving}
                                >
                                    <i className="bi bi-check-lg"></i>

                                    {isSaving
                                        ? "Đang lưu..."
                                        : editingMovie
                                            ? "Lưu thay đổi"
                                            : "Thêm phim"}
                                </button>
                            </div>
                        </form>
                    </div>
                </div>
            )}
        </div>
    );
}

export default AdminMovies;
