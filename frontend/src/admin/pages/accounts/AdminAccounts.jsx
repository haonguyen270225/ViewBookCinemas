
import { useCallback, useEffect, useMemo, useState } from "react";

import {
    getAdminAccounts,
    getAdminAccountStatistics,
    getAdminAccountRoles,
    updateAdminAccount,
    updateAdminAccountRole,
    updateAdminAccountStatus,
    resetAdminAccountPassword
} from "../../../services/adminAccountService.js";

import "./AdminAccounts.css";

const INITIAL_STATISTICS = {
    total: 0,
    active: 0,
    inactive: 0,
    newToday: 0,
    roles: []
};

const EMPTY_FORM = {
    username: "",
    fullName: "",
    email: "",
    phoneNumber: "",
    dateOfBirth: "",
    gender: "",
    avatarUrl: "",
    address: ""
};

const formatDate = (value) => {
    if (!value) return "—";

    const date = new Date(value);

    if (Number.isNaN(date.getTime())) return "—";

    return new Intl.DateTimeFormat("vi-VN", {
        day: "2-digit",
        month: "2-digit",
        year: "numeric"
    }).format(date);
};

const getRoleLabel = (roleName) => {
    const labels = {
        Admin: "Quản trị viên",
        Staff: "Nhân viên",
        Manager: "Quản lý",
        Customer: "Khách hàng"
    };

    return labels[roleName] || roleName || "Chưa xác định";
};

const getStatusLabel = (status) =>
    status === "Active" ? "Đang hoạt động" : "Đã khóa";

const getGenderLabel = (gender) => {
    if (gender === "Male") return "Nam";
    if (gender === "Female") return "Nữ";
    if (gender === "Other") return "Khác";
    return "Chưa cập nhật";
};

const isValidImageUrl = (value) => {
    if (!value?.trim()) return true;

    try {
        const url = new URL(value.trim());
        return url.protocol === "http:" || url.protocol === "https:";
    } catch {
        return false;
    }
};

function Avatar({ account, onClick, large = false }) {
    return (
        <button
            type="button"
            className={`admin-account-avatar-button ${large ? "large" : ""}`}
            onClick={onClick}
            title="Xem ảnh đại diện"
            aria-label={`Xem ảnh đại diện của ${account.fullName || account.username}`}
        >
            <span className="admin-account-avatar">
                {account.avatarUrl ? (
                    <img
                        src={account.avatarUrl}
                        alt={account.fullName || account.username}
                        onError={(event) => {
                            event.currentTarget.style.display = "none";
                        }}
                    />
                ) : (
                    <i className="bi bi-person-fill"></i>
                )}
            </span>
            <span className="admin-account-avatar-zoom">
                <i className="bi bi-zoom-in"></i>
            </span>
        </button>
    );
}

function AdminAccounts() {
    const [accounts, setAccounts] = useState([]);
    const [statistics, setStatistics] = useState(INITIAL_STATISTICS);
    const [roles, setRoles] = useState([]);

    const [isLoading, setIsLoading] = useState(true);
    const [errorMessage, setErrorMessage] = useState("");
    const [updatingId, setUpdatingId] = useState(null);

    const [searchTerm, setSearchTerm] = useState("");
    const [selectedStatus, setSelectedStatus] = useState("");
    const [selectedRole, setSelectedRole] = useState("");

    const [selectedAccount, setSelectedAccount] = useState(null);
    const [editingAccount, setEditingAccount] = useState(null);
    const [editForm, setEditForm] = useState(EMPTY_FORM);
    const [isSaving, setIsSaving] = useState(false);

    const [previewImage, setPreviewImage] = useState("");
    const [imagePreviewError, setImagePreviewError] = useState(false);

    const [temporaryPassword, setTemporaryPassword] = useState("");
    const [resetAccount, setResetAccount] = useState(null);
    const [isResetting, setIsResetting] = useState(false);

    const loadData = useCallback(async () => {
        setIsLoading(true);
        setErrorMessage("");

        try {
            const [accountData, statisticData, roleData] =
                await Promise.all([
                    getAdminAccounts(),
                    getAdminAccountStatistics(),
                    getAdminAccountRoles()
                ]);

            setAccounts(accountData);
            setStatistics(statisticData || INITIAL_STATISTICS);
            setRoles(roleData);
        } catch (error) {
            console.error("Không thể tải dữ liệu tài khoản:", error);
            setErrorMessage(
                error.message || "Không thể tải danh sách tài khoản."
            );
        } finally {
            setIsLoading(false);
        }
    }, []);

    useEffect(() => {
        loadData();
    }, [loadData]);

    useEffect(() => {
        const handleKeyDown = (event) => {
            if (event.key === "Escape") {
                setPreviewImage("");
                setEditingAccount(null);
                setSelectedAccount(null);
                setTemporaryPassword("");
                setResetAccount(null);
            }
        };

        window.addEventListener("keydown", handleKeyDown);
        return () => window.removeEventListener("keydown", handleKeyDown);
    }, []);

    const filteredAccounts = useMemo(() => {
        const keyword = searchTerm.trim().toLocaleLowerCase("vi");

        return accounts.filter((account) => {
            const matchesKeyword =
                !keyword ||
                account.fullName?.toLocaleLowerCase("vi").includes(keyword) ||
                account.username?.toLocaleLowerCase("vi").includes(keyword) ||
                account.email?.toLocaleLowerCase("vi").includes(keyword) ||
                account.phoneNumber?.toLocaleLowerCase("vi").includes(keyword);

            const matchesStatus =
                !selectedStatus || account.status === selectedStatus;

            const matchesRole =
                !selectedRole ||
                String(account.roleId) === String(selectedRole);

            return matchesKeyword && matchesStatus && matchesRole;
        });
    }, [accounts, searchTerm, selectedStatus, selectedRole]);

    const refreshStatistics = async () => {
        try {
            const result = await getAdminAccountStatistics();
            setStatistics(result || INITIAL_STATISTICS);
        } catch (error) {
            console.error("Không thể cập nhật thống kê:", error);
        }
    };

    const replaceAccount = (updatedAccount) => {
        setAccounts((current) =>
            current.map((item) =>
                item.userId === updatedAccount.userId
                    ? updatedAccount
                    : item
            )
        );

        setSelectedAccount((current) =>
            current?.userId === updatedAccount.userId
                ? updatedAccount
                : current
        );
    };

    const handleClearFilters = () => {
        setSearchTerm("");
        setSelectedStatus("");
        setSelectedRole("");
    };

    const handleChangeRole = async (account, nextRoleId) => {
        const roleId = Number(nextRoleId);

        if (!roleId || roleId === account.roleId) return;

        const nextRole = roles.find(
            (role) => role.roleId === roleId
        );

        if (!nextRole) return;

        const confirmed = window.confirm(
            `Bạn có chắc muốn thay đổi vai trò của tài khoản "${account.username}" thành "${getRoleLabel(nextRole.roleName)}" không?`
        );

        if (!confirmed) return;

        setUpdatingId(account.userId);

        try {
            const updatedAccount = await updateAdminAccountRole(
                account.userId,
                roleId
            );

            replaceAccount(updatedAccount);
            await refreshStatistics();

            alert("Cập nhật vai trò tài khoản thành công.");
        } catch (error) {
            alert(error.message || "Không thể cập nhật vai trò.");
        } finally {
            setUpdatingId(null);
        }
    };

    const handleToggleStatus = async (account) => {
        const nextStatus =
            account.status === "Active" ? "Inactive" : "Active";

        const actionText =
            nextStatus === "Inactive" ? "khóa" : "mở khóa";

        const confirmed = window.confirm(
            `Bạn có chắc muốn ${actionText} tài khoản "${account.username}" không?`
        );

        if (!confirmed) return;

        setUpdatingId(account.userId);

        try {
            const updatedAccount = await updateAdminAccountStatus(
                account.userId,
                nextStatus
            );

            replaceAccount(updatedAccount);
            await refreshStatistics();

            alert(
                nextStatus === "Inactive"
                    ? "Đã khóa tài khoản."
                    : "Đã mở khóa tài khoản."
            );
        } catch (error) {
            alert(error.message || "Không thể cập nhật trạng thái.");
        } finally {
            setUpdatingId(null);
        }
    };

    const handleOpenEdit = (account) => {
        setEditingAccount(account);

        setEditForm({
            username: account.username || "",
            fullName: account.fullName || "",
            email: account.email || "",
            phoneNumber: account.phoneNumber || "",
            dateOfBirth: account.dateOfBirth || "",
            gender: account.gender || "",
            avatarUrl: account.avatarUrl || "",
            address: account.address || ""
        });

        setImagePreviewError(false);
    };

    const handleFormChange = (event) => {
        const { name, value } = event.target;

        setEditForm((current) => ({
            ...current,
            [name]: value
        }));

        if (name === "avatarUrl") {
            setImagePreviewError(false);
        }
    };

    const handleSaveAccount = async (event) => {
        event.preventDefault();

        if (!editingAccount) return;

        if (!isValidImageUrl(editForm.avatarUrl)) {
            alert("URL ảnh phải bắt đầu bằng http:// hoặc https://.");
            return;
        }

        if (editForm.avatarUrl.length > 500) {
            alert("URL ảnh không được vượt quá 500 ký tự.");
            return;
        }

        setIsSaving(true);

        try {
            const payload = {
                username: editForm.username.trim(),
                fullName: editForm.fullName.trim(),
                email: editForm.email.trim(),
                phoneNumber: editForm.phoneNumber.trim() || null,
                dateOfBirth: editForm.dateOfBirth || null,
                gender: editForm.gender || null,
                avatarUrl: editForm.avatarUrl.trim() || null,
                address: editForm.address.trim() || null
            };

            const updatedAccount = await updateAdminAccount(
                editingAccount.userId,
                payload
            );

            replaceAccount(updatedAccount);
            setEditingAccount(null);

            alert(
                "Cập nhật tài khoản thành công. Ảnh đại diện đã được lưu vào hồ sơ tài khoản."
            );
        } catch (error) {
            alert(error.message || "Không thể cập nhật tài khoản.");
        } finally {
            setIsSaving(false);
        }
    };

    const handleResetPassword = async (account) => {
        const confirmed = window.confirm(
            `Bạn có chắc muốn đặt lại mật khẩu cho tài khoản "${account.username}"?\n\nMật khẩu hiện tại sẽ không còn sử dụng được.`
        );

        if (!confirmed) return;

        setIsResetting(true);
        setResetAccount(account);
        setTemporaryPassword("");

        try {
            const result = await resetAdminAccountPassword(account.userId);

            setTemporaryPassword(result.temporaryPassword || "");

            if (result.account) {
                replaceAccount(result.account);
            }
        } catch (error) {
            setResetAccount(null);
            alert(error.message || "Không thể đặt lại mật khẩu.");
        } finally {
            setIsResetting(false);
        }
    };

    const handleCopyPassword = async () => {
        try {
            await navigator.clipboard.writeText(temporaryPassword);
            alert("Đã sao chép mật khẩu tạm thời.");
        } catch {
            alert("Không thể sao chép tự động. Vui lòng chọn và sao chép mật khẩu.");
        }
    };

    const handleOpenImage = (url) => {
        if (!url) return;

        setPreviewImage(url);
    };

    if (isLoading) {
        return (
            <div className="admin-accounts">
                <div className="admin-accounts-state">
                    <span className="spinner-border"></span>
                    <p>Đang tải danh sách tài khoản...</p>
                </div>
            </div>
        );
    }

    if (errorMessage) {
        return (
            <div className="admin-accounts">
                <div className="admin-accounts-state">
                    <i className="bi bi-exclamation-circle"></i>
                    <h5>Không thể tải dữ liệu</h5>
                    <p>{errorMessage}</p>

                    <button type="button" onClick={loadData}>
                        <i className="bi bi-arrow-clockwise"></i>
                        Thử lại
                    </button>
                </div>
            </div>
        );
    }

    return (
        <div className="admin-accounts">
            <div className="admin-page-intro admin-accounts-intro">
                <div>
                    <h3>Quản lý tài khoản</h3>
                    <p>
                        Quản lý thông tin, ảnh đại diện, phân quyền và mật khẩu
                        tài khoản ViewBookCinemas.
                    </p>
                </div>

                <button
                    type="button"
                    className="admin-accounts-refresh"
                    onClick={loadData}
                >
                    <i className="bi bi-arrow-clockwise"></i>
                    Làm mới
                </button>
            </div>

            <div className="admin-accounts-statistics">
                <div className="admin-account-stat-card">
                    <div className="admin-account-stat-icon blue">
                        <i className="bi bi-people"></i>
                    </div>
                    <div>
                        <span>Tổng tài khoản</span>
                        <strong>{statistics.total ?? 0}</strong>
                    </div>
                </div>

                <div className="admin-account-stat-card">
                    <div className="admin-account-stat-icon green">
                        <i className="bi bi-person-check"></i>
                    </div>
                    <div>
                        <span>Đang hoạt động</span>
                        <strong>{statistics.active ?? 0}</strong>
                    </div>
                </div>

                <div className="admin-account-stat-card">
                    <div className="admin-account-stat-icon orange">
                        <i className="bi bi-person-lock"></i>
                    </div>
                    <div>
                        <span>Đã khóa</span>
                        <strong>{statistics.inactive ?? 0}</strong>
                    </div>
                </div>

                <div className="admin-account-stat-card">
                    <div className="admin-account-stat-icon purple">
                        <i className="bi bi-person-plus"></i>
                    </div>
                    <div>
                        <span>Đăng ký hôm nay</span>
                        <strong>{statistics.newToday ?? 0}</strong>
                    </div>
                </div>
            </div>

            <section className="admin-accounts-role-section">
                <div className="admin-accounts-section-heading">
                    <div>
                        <h5>Phân bổ tài khoản theo vai trò</h5>
                        <p>Số lượng tài khoản thuộc từng nhóm quyền</p>
                    </div>
                </div>

                <div className="admin-accounts-role-list">
                    {roles.map((role) => (
                        <button
                            type="button"
                            className={`admin-account-role-card ${
                                String(selectedRole) === String(role.roleId)
                                    ? "selected"
                                    : ""
                            }`}
                            key={role.roleId}
                            onClick={() =>
                                setSelectedRole((current) =>
                                    String(current) === String(role.roleId)
                                        ? ""
                                        : String(role.roleId)
                                )
                            }
                        >
                            <span>{getRoleLabel(role.roleName)}</span>
                            <strong>{role.userCount ?? 0}</strong>
                            <small>
                                {role.status ? "Đang sử dụng" : "Không hoạt động"}
                            </small>
                        </button>
                    ))}
                </div>
            </section>

            <section className="admin-panel admin-accounts-panel">
                <div className="admin-accounts-toolbar">
                    <div className="admin-accounts-search">
                        <i className="bi bi-search"></i>
                        <input
                            type="search"
                            placeholder="Tìm tên, username, email hoặc số điện thoại..."
                            value={searchTerm}
                            onChange={(event) =>
                                setSearchTerm(event.target.value)
                            }
                        />
                    </div>

                    <div className="admin-accounts-filter">
                        <label htmlFor="adminAccountStatus">
                            Trạng thái
                        </label>
                        <select
                            id="adminAccountStatus"
                            value={selectedStatus}
                            onChange={(event) =>
                                setSelectedStatus(event.target.value)
                            }
                        >
                            <option value="">Tất cả trạng thái</option>
                            <option value="Active">Đang hoạt động</option>
                            <option value="Inactive">Đã khóa</option>
                        </select>
                    </div>

                    <div className="admin-accounts-filter">
                        <label htmlFor="adminAccountRole">
                            Vai trò
                        </label>
                        <select
                            id="adminAccountRole"
                            value={selectedRole}
                            onChange={(event) =>
                                setSelectedRole(event.target.value)
                            }
                        >
                            <option value="">Tất cả vai trò</option>
                            {roles.map((role) => (
                                <option key={role.roleId} value={role.roleId}>
                                    {getRoleLabel(role.roleName)}
                                </option>
                            ))}
                        </select>
                    </div>

                    <button
                        type="button"
                        className="admin-accounts-reset"
                        onClick={handleClearFilters}
                        title="Xóa bộ lọc"
                    >
                        <i className="bi bi-arrow-counterclockwise"></i>
                    </button>
                </div>

                <div className="admin-accounts-list-heading">
                    <div>
                        <h5>Danh sách tài khoản</h5>
                        <p>Thông tin và quyền truy cập người dùng</p>
                    </div>

                    <span>
                        Hiển thị <strong>{filteredAccounts.length}</strong> /{" "}
                        <strong>{accounts.length}</strong> tài khoản
                    </span>
                </div>

                <div className="admin-accounts-table-wrapper">
                    <table className="admin-accounts-table">
                        <thead>
                            <tr>
                                <th>Tài khoản</th>
                                <th>Thông tin liên hệ</th>
                                <th>Vai trò</th>
                                <th>Trạng thái</th>
                                <th>Ngày tạo</th>
                                <th>Thao tác</th>
                            </tr>
                        </thead>

                        <tbody>
                            {filteredAccounts.map((account) => (
                                <tr key={account.userId}>
                                    <td>
                                        <div className="admin-account-user">
                                            <Avatar
                                                account={account}
                                                onClick={() =>
                                                    handleOpenImage(account.avatarUrl)
                                                }
                                            />

                                            <div>
                                                <strong>
                                                    {account.fullName || "Chưa cập nhật"}
                                                </strong>
                                                <span>@{account.username}</span>
                                                <small>ID: {account.userId}</small>
                                            </div>
                                        </div>
                                    </td>

                                    <td>
                                        <div className="admin-account-contact">
                                            <span>
                                                <i className="bi bi-envelope"></i>
                                                {account.email || "—"}
                                            </span>
                                            <span>
                                                <i className="bi bi-telephone"></i>
                                                {account.phoneNumber || "—"}
                                            </span>
                                        </div>
                                    </td>

                                    <td>
                                        <select
                                            className="admin-account-role-select"
                                            value={account.roleId}
                                            disabled={updatingId === account.userId}
                                            onChange={(event) =>
                                                handleChangeRole(
                                                    account,
                                                    event.target.value
                                                )
                                            }
                                            aria-label={`Vai trò của ${account.username}`}
                                        >
                                            {roles.map((role) => (
                                                <option
                                                    key={role.roleId}
                                                    value={role.roleId}
                                                >
                                                    {getRoleLabel(role.roleName)}
                                                </option>
                                            ))}
                                        </select>
                                    </td>

                                    <td>
                                        <span
                                            className={`admin-account-status ${
                                                account.status === "Active"
                                                    ? "active"
                                                    : "inactive"
                                            }`}
                                        >
                                            <i className="bi bi-circle-fill"></i>
                                            {getStatusLabel(account.status)}
                                        </span>
                                    </td>

                                    <td>
                                        <span className="admin-account-date">
                                            {formatDate(account.createdAt)}
                                        </span>
                                    </td>

                                    <td>
                                        <div className="admin-account-actions">
                                            <button
                                                type="button"
                                                className="view"
                                                title="Xem chi tiết"
                                                onClick={() =>
                                                    setSelectedAccount(account)
                                                }
                                            >
                                                <i className="bi bi-eye"></i>
                                            </button>

                                            <button
                                                type="button"
                                                className="edit"
                                                title="Chỉnh sửa tài khoản"
                                                onClick={() =>
                                                    handleOpenEdit(account)
                                                }
                                            >
                                                <i className="bi bi-pencil-square"></i>
                                            </button>

                                            <button
                                                type="button"
                                                className="password"
                                                title="Reset mật khẩu"
                                                disabled={
                                                    updatingId === account.userId ||
                                                    account.status !== "Active"
                                                }
                                                onClick={() =>
                                                    handleResetPassword(account)
                                                }
                                            >
                                                <i className="bi bi-key"></i>
                                            </button>

                                            <button
                                                type="button"
                                                className={
                                                    account.status === "Active"
                                                        ? "lock"
                                                        : "unlock"
                                                }
                                                title={
                                                    account.status === "Active"
                                                        ? "Khóa tài khoản"
                                                        : "Mở khóa tài khoản"
                                                }
                                                disabled={
                                                    updatingId === account.userId
                                                }
                                                onClick={() =>
                                                    handleToggleStatus(account)
                                                }
                                            >
                                                <i
                                                    className={`bi ${
                                                        account.status === "Active"
                                                            ? "bi-lock"
                                                            : "bi-unlock"
                                                    }`}
                                                ></i>
                                            </button>
                                        </div>
                                    </td>
                                </tr>
                            ))}

                            {filteredAccounts.length === 0 && (
                                <tr>
                                    <td colSpan="6">
                                        <div className="admin-accounts-empty">
                                            <i className="bi bi-search"></i>
                                            <strong>Không tìm thấy tài khoản</strong>
                                            <span>
                                                Thử thay đổi từ khóa hoặc bộ lọc.
                                            </span>
                                        </div>
                                    </td>
                                </tr>
                            )}
                        </tbody>
                    </table>
                </div>
            </section>

            {selectedAccount && (
                <div
                    className="admin-account-overlay"
                    onMouseDown={(event) => {
                        if (event.target === event.currentTarget) {
                            setSelectedAccount(null);
                        }
                    }}
                >
                    <section className="admin-account-modal">
                        <div className="admin-account-modal-header">
                            <div>
                                <h4>Thông tin tài khoản</h4>
                                <p>Chi tiết tài khoản trong hệ thống</p>
                            </div>
                            <button
                                type="button"
                                onClick={() => setSelectedAccount(null)}
                                aria-label="Đóng"
                            >
                                <i className="bi bi-x-lg"></i>
                            </button>
                        </div>

                        <div className="admin-account-modal-body">
                            <div className="admin-account-profile">
                                <Avatar
                                    account={selectedAccount}
                                    large
                                    onClick={() =>
                                        handleOpenImage(selectedAccount.avatarUrl)
                                    }
                                />

                                <div>
                                    <h5>
                                        {selectedAccount.fullName || "Chưa cập nhật"}
                                    </h5>
                                    <span>@{selectedAccount.username}</span>
                                    <span
                                        className={`admin-account-status ${
                                            selectedAccount.status === "Active"
                                                ? "active"
                                                : "inactive"
                                        }`}
                                    >
                                        <i className="bi bi-circle-fill"></i>
                                        {getStatusLabel(selectedAccount.status)}
                                    </span>
                                </div>
                            </div>

                            <div className="admin-account-detail-grid">
                                <div>
                                    <span>Mã tài khoản</span>
                                    <strong>{selectedAccount.userId}</strong>
                                </div>
                                <div>
                                    <span>Vai trò</span>
                                    <strong>
                                        {getRoleLabel(selectedAccount.roleName)}
                                    </strong>
                                </div>
                                <div>
                                    <span>Email</span>
                                    <strong>{selectedAccount.email || "—"}</strong>
                                </div>
                                <div>
                                    <span>Số điện thoại</span>
                                    <strong>{selectedAccount.phoneNumber || "—"}</strong>
                                </div>
                                <div>
                                    <span>Ngày sinh</span>
                                    <strong>
                                        {formatDate(selectedAccount.dateOfBirth)}
                                    </strong>
                                </div>
                                <div>
                                    <span>Giới tính</span>
                                    <strong>
                                        {getGenderLabel(selectedAccount.gender)}
                                    </strong>
                                </div>
                                <div>
                                    <span>Ngày tạo</span>
                                    <strong>{formatDate(selectedAccount.createdAt)}</strong>
                                </div>
                                <div>
                                    <span>Cập nhật gần nhất</span>
                                    <strong>{formatDate(selectedAccount.updatedAt)}</strong>
                                </div>
                                <div className="full">
                                    <span>Địa chỉ</span>
                                    <strong>
                                        {selectedAccount.address || "Chưa cập nhật"}
                                    </strong>
                                </div>
                                <div>
                                    <span>Xác thực email</span>
                                    <strong>
                                        {selectedAccount.isEmailVerified
                                            ? "Đã xác thực"
                                            : "Chưa xác thực"}
                                    </strong>
                                </div>
                            </div>
                        </div>

                        <div className="admin-account-modal-footer">
                            <button
                                type="button"
                                className="secondary"
                                onClick={() => setSelectedAccount(null)}
                            >
                                Đóng
                            </button>
                            <button
                                type="button"
                                className="primary"
                                onClick={() => handleOpenEdit(selectedAccount)}
                            >
                                <i className="bi bi-pencil-square"></i>
                                Chỉnh sửa
                            </button>
                        </div>
                    </section>
                </div>
            )}

            {editingAccount && (
                <div
                    className="admin-account-overlay"
                    onMouseDown={(event) => {
                        if (event.target === event.currentTarget && !isSaving) {
                            setEditingAccount(null);
                        }
                    }}
                >
                    <section className="admin-account-modal admin-account-edit-modal">
                        <div className="admin-account-modal-header">
                            <div>
                                <h4>Chỉnh sửa tài khoản</h4>
                                <p>
                                    Cập nhật thông tin và ảnh đại diện tài khoản
                                    #{editingAccount.userId}
                                </p>
                            </div>
                            <button
                                type="button"
                                onClick={() => setEditingAccount(null)}
                                disabled={isSaving}
                                aria-label="Đóng"
                            >
                                <i className="bi bi-x-lg"></i>
                            </button>
                        </div>

                        <form onSubmit={handleSaveAccount}>
                            <div className="admin-account-modal-body">
                                <div className="admin-account-edit-avatar">
                                    <div className="admin-account-edit-avatar-preview">
                                        {editForm.avatarUrl && !imagePreviewError ? (
                                            <img
                                                src={editForm.avatarUrl}
                                                alt="Xem trước ảnh đại diện"
                                                onError={() =>
                                                    setImagePreviewError(true)
                                                }
                                            />
                                        ) : (
                                            <i className="bi bi-person-fill"></i>
                                        )}
                                    </div>

                                    <div className="admin-account-edit-avatar-info">
                                        <strong>Ảnh đại diện</strong>
                                        <span>
                                            Nhập URL ảnh để xem trước trước khi lưu.
                                        </span>
                                        <button
                                            type="button"
                                            className="admin-account-image-edit-button"
                                            onClick={() =>
                                                document
                                                    .getElementById("adminAvatarUrl")
                                                    ?.focus()
                                            }
                                        >
                                            <i className="bi bi-pencil-square"></i>
                                            Chỉnh sửa ảnh
                                        </button>
                                    </div>
                                </div>

                                <div className="admin-account-form-grid">
                                    <label>
                                        <span>Tên đăng nhập *</span>
                                        <input
                                            name="username"
                                            value={editForm.username}
                                            onChange={handleFormChange}
                                            minLength={4}
                                            maxLength={50}
                                            required
                                        />
                                    </label>

                                    <label>
                                        <span>Họ và tên *</span>
                                        <input
                                            name="fullName"
                                            value={editForm.fullName}
                                            onChange={handleFormChange}
                                            maxLength={100}
                                            required
                                        />
                                    </label>

                                    <label>
                                        <span>Email *</span>
                                        <input
                                            type="email"
                                            name="email"
                                            value={editForm.email}
                                            onChange={handleFormChange}
                                            maxLength={150}
                                            required
                                        />
                                    </label>

                                    <label>
                                        <span>Số điện thoại</span>
                                        <input
                                            name="phoneNumber"
                                            value={editForm.phoneNumber}
                                            onChange={handleFormChange}
                                            maxLength={15}
                                        />
                                    </label>

                                    <label>
                                        <span>Ngày sinh</span>
                                        <input
                                            type="date"
                                            name="dateOfBirth"
                                            value={editForm.dateOfBirth}
                                            onChange={handleFormChange}
                                        />
                                    </label>

                                    <label>
                                        <span>Giới tính</span>
                                        <select
                                            name="gender"
                                            value={editForm.gender}
                                            onChange={handleFormChange}
                                        >
                                            <option value="">Chưa cập nhật</option>
                                            <option value="Male">Nam</option>
                                            <option value="Female">Nữ</option>
                                            <option value="Other">Khác</option>
                                        </select>
                                    </label>

                                    <label className="full">
                                        <span>URL ảnh đại diện</span>
                                        <input
                                            id="adminAvatarUrl"
                                            name="avatarUrl"
                                            type="url"
                                            value={editForm.avatarUrl}
                                            onChange={handleFormChange}
                                            maxLength={500}
                                            placeholder="https://example.com/avatar.jpg"
                                        />
                                        <small>
                                            Chỉ hỗ trợ URL HTTP/HTTPS, tối đa 500 ký tự.
                                        </small>
                                        {editForm.avatarUrl && imagePreviewError && (
                                            <small className="error">
                                                Không tải được ảnh. Hãy kiểm tra lại URL.
                                            </small>
                                        )}
                                    </label>

                                    <label className="full">
                                        <span>Địa chỉ</span>
                                        <textarea
                                            name="address"
                                            value={editForm.address}
                                            onChange={handleFormChange}
                                            maxLength={500}
                                            rows={3}
                                        />
                                    </label>
                                </div>
                            </div>

                            <div className="admin-account-modal-footer">
                                <button
                                    type="button"
                                    className="secondary"
                                    disabled={isSaving}
                                    onClick={() => setEditingAccount(null)}
                                >
                                    Hủy
                                </button>
                                <button
                                    type="submit"
                                    className="primary"
                                    disabled={isSaving}
                                >
                                    {isSaving ? (
                                        <>
                                            <span className="spinner-border spinner-border-sm"></span>
                                            Đang lưu...
                                        </>
                                    ) : (
                                        <>
                                            <i className="bi bi-check-lg"></i>
                                            Lưu thay đổi
                                        </>
                                    )}
                                </button>
                            </div>
                        </form>
                    </section>
                </div>
            )}

            {previewImage && (
                <div
                    className="admin-account-image-overlay"
                    onMouseDown={(event) => {
                        if (event.target === event.currentTarget) {
                            setPreviewImage("");
                        }
                    }}
                >
                    <button
                        type="button"
                        className="admin-account-image-close"
                        onClick={() => setPreviewImage("")}
                        aria-label="Đóng ảnh"
                    >
                        <i className="bi bi-x-lg"></i>
                    </button>
                    <img src={previewImage} alt="Ảnh đại diện kích thước lớn" />
                </div>
            )}

            {resetAccount && (
                <div className="admin-account-overlay">
                    <section className="admin-account-modal admin-account-password-modal">
                        <div className="admin-account-modal-header">
                            <div>
                                <h4>Reset mật khẩu thành công</h4>
                                <p>
                                    Tài khoản: {resetAccount.username}
                                </p>
                            </div>
                            <button
                                type="button"
                                onClick={() => {
                                    setResetAccount(null);
                                    setTemporaryPassword("");
                                }}
                                aria-label="Đóng"
                            >
                                <i className="bi bi-x-lg"></i>
                            </button>
                        </div>

                        <div className="admin-account-modal-body">
                            {isResetting ? (
                                <p>Đang tạo mật khẩu tạm thời...</p>
                            ) : (
                                <>
                                    <div className="admin-account-password-notice">
                                        <i className="bi bi-shield-lock"></i>
                                        <span>
                                            Mật khẩu cũ đã bị thay thế. Hãy sao chép
                                            và gửi mật khẩu tạm thời cho người dùng
                                            qua kênh an toàn.
                                        </span>
                                    </div>

                                    <label className="admin-account-password-field">
                                        <span>Mật khẩu tạm thời</span>
                                        <input
                                            type="text"
                                            readOnly
                                            value={temporaryPassword}
                                        />
                                    </label>
                                </>
                            )}
                        </div>

                        <div className="admin-account-modal-footer">
                            <button
                                type="button"
                                className="secondary"
                                onClick={() => {
                                    setResetAccount(null);
                                    setTemporaryPassword("");
                                }}
                            >
                                Đóng
                            </button>
                            <button
                                type="button"
                                className="primary"
                                disabled={!temporaryPassword}
                                onClick={handleCopyPassword}
                            >
                                <i className="bi bi-clipboard"></i>
                                Sao chép mật khẩu
                            </button>
                        </div>
                    </section>
                </div>
            )}
        </div>
    );
}

export default AdminAccounts;
