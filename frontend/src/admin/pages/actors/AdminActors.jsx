
import { useCallback, useEffect, useMemo, useState } from "react";

import {
    getActors,
    getMoviesByActor,
    createActor,
    updateActor,
    deleteActor
} from "../../../services/actorService.js";

import "./AdminActors.css";

const EMPTY_FORM = {
    fullName: "",
    biography: "",
    dateOfBirth: "",
    gender: "",
    nationality: "",
    avatarUrl: "",
    status: "Active"
};

const STATUS_OPTIONS = [
    { value: "Active", label: "Đang hoạt động" },
    { value: "Inactive", label: "Ngừng hoạt động" }
];

const formatDate = (value) => {
    if (!value) return "Chưa cập nhật";

    return new Date(value).toLocaleDateString("vi-VN");
};

function AdminActors() {
    const [actors, setActors] = useState([]);
    const [searchTerm, setSearchTerm] = useState("");

    const [isLoading, setIsLoading] = useState(true);
    const [isSaving, setIsSaving] = useState(false);
    const [error, setError] = useState("");

    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingActor, setEditingActor] = useState(null);
    const [formData, setFormData] = useState(EMPTY_FORM);

    const [selectedActor, setSelectedActor] = useState(null);
    const [actorMovies, setActorMovies] = useState([]);
    const [isMoviesLoading, setIsMoviesLoading] = useState(false);

    const [deletingActorId, setDeletingActorId] = useState(null);

    const loadActors = useCallback(async (keyword = "") => {
        setIsLoading(true);
        setError("");

        try {
            const data = await getActors(keyword);
            setActors(Array.isArray(data) ? data : []);
        } catch (err) {
            setError(err.message || "Không thể tải danh sách diễn viên.");
        } finally {
            setIsLoading(false);
        }
    }, []);

    useEffect(() => {
        loadActors();
    }, [loadActors]);

    const statistics = useMemo(() => ({
        total: actors.length,
        active: actors.filter(
            (actor) => actor.status === "Active"
        ).length,
        inactive: actors.filter(
            (actor) => actor.status === "Inactive"
        ).length
    }), [actors]);

    const filteredActors = useMemo(() => {
        const keyword = searchTerm.trim().toLocaleLowerCase("vi");

        if (!keyword) return actors;

        return actors.filter((actor) =>
            actor.fullName?.toLocaleLowerCase("vi").includes(keyword) ||
            actor.nationality?.toLocaleLowerCase("vi").includes(keyword)
        );
    }, [actors, searchTerm]);

    const handleSearch = (event) => {
        event.preventDefault();
        loadActors(searchTerm.trim());
    };

    const handleOpenCreate = () => {
        setEditingActor(null);
        setFormData({ ...EMPTY_FORM });
        setIsModalOpen(true);
    };

    const handleOpenEdit = (actor) => {
        setEditingActor(actor);

        setFormData({
            fullName: actor.fullName || "",
            biography: actor.biography || "",
            dateOfBirth: actor.dateOfBirth || "",
            gender: actor.gender || "",
            nationality: actor.nationality || "",
            avatarUrl: actor.avatarUrl || "",
            status: actor.status || "Active"
        });

        setIsModalOpen(true);
    };

    const handleCloseModal = () => {
        if (isSaving) return;

        setIsModalOpen(false);
        setEditingActor(null);
        setFormData({ ...EMPTY_FORM });
    };

    const handleChange = (event) => {
        const { name, value } = event.target;

        setFormData((current) => ({
            ...current,
            [name]: value
        }));
    };

    const handleSubmit = async (event) => {
        event.preventDefault();

        const fullName = formData.fullName.trim();

        if (!fullName) {
            alert("Vui lòng nhập họ tên diễn viên.");
            return;
        }

        const requestData = {
            fullName,
            biography: formData.biography.trim() || null,
            dateOfBirth: formData.dateOfBirth || null,
            gender: formData.gender || null,
            nationality: formData.nationality.trim() || null,
            avatarUrl: formData.avatarUrl.trim() || null,
            status: formData.status
        };

        setIsSaving(true);

        try {
            if (editingActor) {
                await updateActor(editingActor.actorId, requestData);
            } else {
                await createActor(requestData);
            }

            setIsModalOpen(false);
            setEditingActor(null);
            setFormData({ ...EMPTY_FORM });

            await loadActors(searchTerm.trim());

            alert(
                editingActor
                    ? "Cập nhật diễn viên thành công."
                    : "Thêm diễn viên thành công."
            );
        } catch (err) {
            alert(err.message || "Không thể lưu thông tin diễn viên.");
        } finally {
            setIsSaving(false);
        }
    };

    const handleDelete = async (actor) => {
        const confirmed = window.confirm(
            `Bạn có chắc chắn muốn xóa diễn viên "${actor.fullName}" không?`
        );

        if (!confirmed) return;

        setDeletingActorId(actor.actorId);

        try {
            await deleteActor(actor.actorId);

            await loadActors(searchTerm.trim());

            alert("Xóa diễn viên thành công.");
        } catch (err) {
            alert(err.message || "Không thể xóa diễn viên.");
        } finally {
            setDeletingActorId(null);
        }
    };

    const handleViewMovies = async (actor) => {
        setSelectedActor(actor);
        setActorMovies([]);
        setIsMoviesLoading(true);

        try {
            const data = await getMoviesByActor(actor.actorId);
            setActorMovies(Array.isArray(data) ? data : []);
        } catch (err) {
            alert(err.message || "Không thể tải danh sách phim.");
            setSelectedActor(null);
        } finally {
            setIsMoviesLoading(false);
        }
    };

    const handleCloseMovies = () => {
        setSelectedActor(null);
        setActorMovies([]);
    };

    const handleClearSearch = () => {
        setSearchTerm("");
        loadActors();
    };

    return (
        <div className="admin-actors">

            {/* Page heading */}
            <div className="admin-page-intro admin-actors-intro">
                <div>
                    <h3>Quản lý diễn viên</h3>
                    <p>
                        Quản lý thông tin diễn viên và các bộ phim
                        tham gia trong hệ thống ViewBookCinemas.
                    </p>
                </div>

                <button
                    type="button"
                    className="admin-actors-add-button"
                    onClick={handleOpenCreate}
                >
                    <i className="bi bi-plus-lg"></i>
                    Thêm diễn viên
                </button>
            </div>

            {/* Statistics */}
            <div className="admin-actors-statistics">
                <div className="admin-actor-stat-card">
                    <div className="admin-actor-stat-icon blue">
                        <i className="bi bi-people"></i>
                    </div>
                    <div>
                        <span>Tổng diễn viên</span>
                        <strong>{statistics.total}</strong>
                    </div>
                </div>

                <div className="admin-actor-stat-card">
                    <div className="admin-actor-stat-icon green">
                        <i className="bi bi-check-circle"></i>
                    </div>
                    <div>
                        <span>Đang hoạt động</span>
                        <strong>{statistics.active}</strong>
                    </div>
                </div>

                <div className="admin-actor-stat-card">
                    <div className="admin-actor-stat-icon gray">
                        <i className="bi bi-pause-circle"></i>
                    </div>
                    <div>
                        <span>Ngừng hoạt động</span>
                        <strong>{statistics.inactive}</strong>
                    </div>
                </div>
            </div>

            {/* Actor list */}
            <section className="admin-panel admin-actors-panel">

                <form
                    className="admin-actors-toolbar"
                    onSubmit={handleSearch}
                >
                    <div className="admin-actors-search">
                        <i className="bi bi-search"></i>
                        <input
                            type="search"
                            placeholder="Tìm tên diễn viên..."
                            value={searchTerm}
                            onChange={(event) =>
                                setSearchTerm(event.target.value)
                            }
                        />
                    </div>

                    <button
                        type="submit"
                        className="admin-actors-search-button"
                    >
                        Tìm kiếm
                    </button>

                    <button
                        type="button"
                        className="admin-actors-reset-button"
                        onClick={handleClearSearch}
                        title="Tải lại danh sách"
                    >
                        <i className="bi bi-arrow-counterclockwise"></i>
                    </button>
                </form>

                <div className="admin-actors-list-heading">
                    <div>
                        <h5>Danh sách diễn viên</h5>
                        <p>Thông tin diễn viên hiện có trong hệ thống</p>
                    </div>

                    <span>
                        Hiển thị <strong>{filteredActors.length}</strong>
                        {" / "}{actors.length} diễn viên
                    </span>
                </div>

                {error && (
                    <div className="admin-actors-error">
                        <i className="bi bi-exclamation-triangle"></i>
                        <span>{error}</span>
                        <button
                            type="button"
                            onClick={() => loadActors(searchTerm.trim())}
                        >
                            Thử lại
                        </button>
                    </div>
                )}

                <div className="admin-table-wrapper">
                    <table className="admin-table admin-actors-table">
                        <thead>
                            <tr>
                                <th>STT</th>
                                <th>DIỄN VIÊN</th>
                                <th>NGÀY SINH</th>
                                <th>GIỚI TÍNH</th>
                                <th>QUỐC TỊCH</th>
                                <th>TRẠNG THÁI</th>
                                <th>THAO TÁC</th>
                            </tr>
                        </thead>

                        <tbody>
                            {!isLoading && filteredActors.map((actor, index) => (
                                <tr key={actor.actorId}>
                                    <td>{index + 1}</td>

                                    <td>
                                        <div className="admin-actor-info">
                                            {actor.avatarUrl ? (
                                                <img
                                                    src={actor.avatarUrl}
                                                    alt={actor.fullName}
                                                    onError={(event) => {
                                                        event.currentTarget.style.display = "none";
                                                    }}
                                                />
                                            ) : (
                                                <div className="admin-actor-avatar">
                                                    <i className="bi bi-person-fill"></i>
                                                </div>
                                            )}

                                            <div>
                                                <strong>{actor.fullName}</strong>
                                                <span>
                                                    ID: {actor.actorId}
                                                </span>
                                            </div>
                                        </div>
                                    </td>

                                    <td>{formatDate(actor.dateOfBirth)}</td>

                                    <td>
                                        {actor.gender === "Male"
                                            ? "Nam"
                                            : actor.gender === "Female"
                                                ? "Nữ"
                                                : "Khác"}
                                    </td>

                                    <td>{actor.nationality || "—"}</td>

                                    <td>
                                        <span
                                            className={`admin-actor-status ${
                                                actor.status === "Active"
                                                    ? "active"
                                                    : "inactive"
                                            }`}
                                        >
                                            {actor.status === "Active"
                                                ? "Đang hoạt động"
                                                : "Ngừng hoạt động"}
                                        </span>
                                    </td>

                                    <td>
                                        <div className="admin-actor-actions">
                                            <button
                                                type="button"
                                                className="movies"
                                                title="Xem phim tham gia"
                                                onClick={() =>
                                                    handleViewMovies(actor)
                                                }
                                            >
                                                <i className="bi bi-film"></i>
                                            </button>

                                            <button
                                                type="button"
                                                className="edit"
                                                title="Chỉnh sửa"
                                                onClick={() =>
                                                    handleOpenEdit(actor)
                                                }
                                            >
                                                <i className="bi bi-pencil-square"></i>
                                            </button>

                                            <button
                                                type="button"
                                                className="delete"
                                                title="Xóa diễn viên"
                                                disabled={
                                                    deletingActorId === actor.actorId
                                                }
                                                onClick={() =>
                                                    handleDelete(actor)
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

                    {isLoading && (
                        <div className="admin-actors-state">
                            <div className="admin-actors-spinner"></div>
                            <p>Đang tải danh sách diễn viên...</p>
                        </div>
                    )}

                    {!isLoading && !error && filteredActors.length === 0 && (
                        <div className="admin-actors-state">
                            <i className="bi bi-person-x"></i>
                            <h5>Không tìm thấy diễn viên</h5>
                            <p>Thử thay đổi từ khóa tìm kiếm.</p>
                        </div>
                    )}
                </div>
            </section>

            {/* Create / Edit modal */}
            {isModalOpen && (
                <div
                    className="admin-actor-modal-overlay"
                    onMouseDown={(event) => {
                        if (event.target === event.currentTarget) {
                            handleCloseModal();
                        }
                    }}
                >
                    <div className="admin-actor-modal">
                        <div className="admin-actor-modal-header">
                            <div>
                                <h4>
                                    {editingActor
                                        ? "Cập nhật diễn viên"
                                        : "Thêm diễn viên"}
                                </h4>
                                <p>
                                    Nhập thông tin diễn viên bên dưới
                                </p>
                            </div>

                            <button
                                type="button"
                                onClick={handleCloseModal}
                                disabled={isSaving}
                            >
                                <i className="bi bi-x-lg"></i>
                            </button>
                        </div>

                        <form
                            className="admin-actor-form"
                            onSubmit={handleSubmit}
                        >
                            <div className="admin-actor-form-grid">

                                <div className="admin-actor-form-group full">
                                    <label htmlFor="actorFullName">
                                        Họ và tên <span>*</span>
                                    </label>
                                    <input
                                        id="actorFullName"
                                        name="fullName"
                                        value={formData.fullName}
                                        onChange={handleChange}
                                        maxLength={150}
                                        placeholder="Nhập họ và tên diễn viên"
                                        required
                                    />
                                </div>

                                <div className="admin-actor-form-group">
                                    <label htmlFor="actorDateOfBirth">
                                        Ngày sinh
                                    </label>
                                    <input
                                        id="actorDateOfBirth"
                                        type="date"
                                        name="dateOfBirth"
                                        value={formData.dateOfBirth}
                                        onChange={handleChange}
                                        max={new Date().toISOString().slice(0, 10)}
                                    />
                                </div>

                                <div className="admin-actor-form-group">
                                    <label htmlFor="actorGender">
                                        Giới tính
                                    </label>
                                    <select
                                        id="actorGender"
                                        name="gender"
                                        value={formData.gender}
                                        onChange={handleChange}
                                    >
                                        <option value="">Chưa cập nhật</option>
                                        <option value="Male">Nam</option>
                                        <option value="Female">Nữ</option>
                                        <option value="Other">Khác</option>
                                    </select>
                                </div>

                                <div className="admin-actor-form-group">
                                    <label htmlFor="actorNationality">
                                        Quốc tịch
                                    </label>
                                    <input
                                        id="actorNationality"
                                        name="nationality"
                                        value={formData.nationality}
                                        onChange={handleChange}
                                        maxLength={100}
                                        placeholder="Ví dụ: Việt Nam"
                                    />
                                </div>

                                <div className="admin-actor-form-group">
                                    <label htmlFor="actorStatus">
                                        Trạng thái
                                    </label>
                                    <select
                                        id="actorStatus"
                                        name="status"
                                        value={formData.status}
                                        onChange={handleChange}
                                    >
                                        {STATUS_OPTIONS.map((option) => (
                                            <option
                                                key={option.value}
                                                value={option.value}
                                            >
                                                {option.label}
                                            </option>
                                        ))}
                                    </select>
                                </div>

                                <div className="admin-actor-form-group full">
                                    <label htmlFor="actorAvatarUrl">
                                        Đường dẫn ảnh đại diện
                                    </label>
                                    <input
                                        id="actorAvatarUrl"
                                        type="url"
                                        name="avatarUrl"
                                        value={formData.avatarUrl}
                                        onChange={handleChange}
                                        maxLength={500}
                                        placeholder="https://example.com/avatar.jpg"
                                    />
                                </div>

                                <div className="admin-actor-form-group full">
                                    <label htmlFor="actorBiography">
                                        Tiểu sử
                                    </label>
                                    <textarea
                                        id="actorBiography"
                                        name="biography"
                                        value={formData.biography}
                                        onChange={handleChange}
                                        rows={4}
                                        placeholder="Thông tin giới thiệu về diễn viên..."
                                    />
                                </div>
                            </div>

                            <div className="admin-actor-form-footer">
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
                                        : editingActor
                                            ? "Lưu thay đổi"
                                            : "Thêm diễn viên"}
                                </button>
                            </div>
                        </form>
                    </div>
                </div>
            )}

            {/* Actor movies modal */}
            {selectedActor && (
                <div
                    className="admin-actor-modal-overlay"
                    onMouseDown={(event) => {
                        if (event.target === event.currentTarget) {
                            handleCloseMovies();
                        }
                    }}
                >
                    <div className="admin-actor-modal admin-actor-movies-modal">
                        <div className="admin-actor-modal-header">
                            <div>
                                <h4>Phim tham gia</h4>
                                <p>{selectedActor.fullName}</p>
                            </div>

                            <button
                                type="button"
                                onClick={handleCloseMovies}
                            >
                                <i className="bi bi-x-lg"></i>
                            </button>
                        </div>

                        <div className="admin-actor-movies-content">
                            {isMoviesLoading ? (
                                <div className="admin-actors-state">
                                    <div className="admin-actors-spinner"></div>
                                    <p>Đang tải danh sách phim...</p>
                                </div>
                            ) : actorMovies.length > 0 ? (
                                <div className="admin-actor-movies-list">
                                    {actorMovies.map((movie) => (
                                        <div
                                            className="admin-actor-movie-item"
                                            key={`${movie.movieId}-${movie.displayOrder}`}
                                        >
                                            <div className="admin-actor-movie-poster">
                                                {movie.posterUrl ? (
                                                    <img
                                                        src={movie.posterUrl}
                                                        alt={movie.title}
                                                    />
                                                ) : (
                                                    <i className="bi bi-film"></i>
                                                )}
                                            </div>

                                            <div className="admin-actor-movie-info">
                                                <strong>{movie.title}</strong>
                                                <span>
                                                    Nhân vật: {movie.characterName || "Chưa cập nhật"}
                                                </span>
                                                <span>
                                                    Vai trò: {movie.roleType || "Chưa cập nhật"}
                                                </span>
                                            </div>

                                            <span className="admin-actor-movie-order">
                                                #{movie.displayOrder}
                                            </span>
                                        </div>
                                    ))}
                                </div>
                            ) : (
                                <div className="admin-actors-state">
                                    <i className="bi bi-film"></i>
                                    <h5>Chưa có phim tham gia</h5>
                                    <p>Diễn viên này chưa được liên kết với bộ phim nào.</p>
                                </div>
                            )}
                        </div>
                    </div>
                </div>
            )}
        </div>
    );
}

export default AdminActors;
