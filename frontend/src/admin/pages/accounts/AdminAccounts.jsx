
import { useCallback, useEffect, useMemo, useState } from "react";

import {
    getAdminAccounts,
    getAdminAccountStatistics,
    getAdminAccountRoles,
    updateAdminAccountRole,
    updateAdminAccountStatus
} from "../../../services/adminAccountService.js";

import "./AdminAccounts.css";

const INITIAL_STATISTICS = {
    total: 0,
    active: 0,
    inactive: 0,
    newToday: 0,
    roles: []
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

            setAccounts((current) =>
                current.map((item) =>
                    item.userId === account.userId
                        ? updatedAccount
                        : item
                )
            );

            if (
                selectedAccount?.userId === account.userId
            ) {
                setSelectedAccount(updatedAccount);
            }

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

            setAccounts((current) =>
                current.map((item) =>
                    item.userId === account.userId
                        ? updatedAccount
                        : item
                )
            );

            if (
                selectedAccount?.userId === account.userId
            ) {
                setSelectedAccount(updatedAccount);
            }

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

    const refreshStatistics = async () => {
        try {
            const result = await getAdminAccountStatistics();
            setStatistics(result || INITIAL_STATISTICS);
        } catch (error) {
            console.error("Không thể cập nhật thống kê:", error);
        }
    };

    const handleOpenDetail = (account) => {
        setSelectedAccount(account);
    };

    const handleCloseDetail = () => {
        setSelectedAccount(null);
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
                        Quản lý tài khoản người dùng, phân quyền và kiểm soát
                        quyền truy cập hệ thống ViewBookCinemas.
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

            {/* Statistics */}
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

            {/* Role statistics */}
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

            {/* Account list */}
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
                                <option
                                    key={role.roleId}
                                    value={role.roleId}
                                >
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
                                            <div className="admin-account-avatar">
                                                {account.avatarUrl ? (
                                                    <img
                                                        src={account.avatarUrl}
                                                        alt={account.fullName}
                                                    />
                                                ) : (
                                                    <i className="bi bi-person-fill"></i>
                                                )}
                                            </div>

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
                                                    handleOpenDetail(account)
                                                }
                                            >
                                                <i className="bi bi-eye"></i>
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

            {/* Account detail */}
            {selectedAccount && (
                <div
                    className="admin-account-detail-overlay"
                    onMouseDown={(event) => {
                        if (event.target === event.currentTarget) {
                            handleCloseDetail();
                        }
                    }}
                >
                    <section className="admin-account-detail-modal">
                        <div className="admin-account-detail-header">
                            <div>
                                <h4>Thông tin tài khoản</h4>
                                <p>Chi tiết tài khoản trong hệ thống</p>
                            </div>

                            <button
                                type="button"
                                onClick={handleCloseDetail}
                                aria-label="Đóng"
                            >
                                <i className="bi bi-x-lg"></i>
                            </button>
                        </div>

                        <div className="admin-account-detail-body">
                            <div className="admin-account-detail-profile">
                                <div className="admin-account-detail-avatar">
                                    {selectedAccount.avatarUrl ? (
                                        <img
                                            src={selectedAccount.avatarUrl}
                                            alt={selectedAccount.fullName}
                                        />
                                    ) : (
                                        <i className="bi bi-person-fill"></i>
                                    )}
                                </div>

                                <div>
                                    <h5>{selectedAccount.fullName || "Chưa cập nhật"}</h5>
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
                                    <strong>{formatDate(selectedAccount.dateOfBirth)}</strong>
                                </div>
                                <div>
                                    <span>Giới tính</span>
                                    <strong>{getGenderLabel(selectedAccount.gender)}</strong>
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
                                    <strong>{selectedAccount.address || "Chưa cập nhật"}</strong>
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

                        <div className="admin-account-detail-footer">
                            <button
                                type="button"
                                onClick={handleCloseDetail}
                            >
                                Đóng
                            </button>
                        </div>
                    </section>
                </div>
            )}
        </div>
    );
}

export default AdminAccounts;
