
import { useLocation, useNavigate } from "react-router-dom";
import { useAuth } from "../../contexts/AuthContext";

//========================= Tiêu đề trang ========================

const pageTitles = {
    "/admin": "Dashboard",
    "/admin/dashboard": "Dashboard",
    "/admin/movies": "Quản lý phim",
    "/admin/genres": "Quản lý thể loại",
    "/admin/cinemas": "Quản lý rạp chiếu",
    "/admin/rooms": "Quản lý phòng chiếu",
    "/admin/seats": "Quản lý ghế ngồi",
    "/admin/showtimes": "Quản lý lịch chiếu",
    "/admin/bookings": "Quản lý đặt vé",
    "/admin/tickets": "Quản lý vé",
    "/admin/payments": "Quản lý thanh toán",
    "/admin/customers": "Quản lý khách hàng",
    "/admin/products": "Quản lý sản phẩm",
    "/admin/categories": "Quản lý danh mục",
    "/admin/combos": "Quản lý combo",
    "/admin/promotions": "Quản lý khuyến mãi",
    "/admin/reports": "Báo cáo thống kê",
    "/admin/settings": "Cài đặt hệ thống"
};

//========================= Component AdminHeader ========================

function AdminHeader({ onMenuClick, theme, onToggleTheme }) {
    const location = useLocation();
    const navigate = useNavigate();

    const { user, logout } = useAuth();

    const pageTitle =
        pageTitles[location.pathname] || "Quản trị hệ thống";

    const isDarkMode = theme === "dark";

    //========================= Thông tin người dùng ========================

    const displayName =
        user?.fullName ||
        user?.username ||
        user?.email ||
        "Administrator";

    const role = String(
        user?.roleName || user?.role || "Admin"
    ).toLowerCase();

    const roleLabel = role === "admin"
        ? "Quản trị viên"
        : role === "staff"
            ? "Nhân viên"
            : role;

    //========================= Đăng xuất ========================

    const handleLogout = () => {
        logout();

        navigate("/login", {
            replace: true
        });
    };

    //========================= Giao diện ========================

    return (
        <header className="admin-header">

            {/*========================= Header Left ========================*/}

            <div className="admin-header-left">
                <button
                    type="button"
                    className="admin-menu-toggle"
                    onClick={onMenuClick}
                    aria-label="Mở menu"
                >
                    <i className="bi bi-list"></i>
                </button>

                <div className="admin-header-heading">
                    <h5>{pageTitle}</h5>
                    <span>ViewBookCinemas / Admin</span>
                </div>
            </div>

            {/*========================= Header Right ========================*/}

            <div className="admin-header-right">

                {/* Chuyển đổi giao diện */}

                <button
                    type="button"
                    className="admin-theme-toggle"
                    onClick={onToggleTheme}
                    aria-label={
                        isDarkMode
                            ? "Chuyển sang giao diện sáng"
                            : "Chuyển sang giao diện tối"
                    }
                    title={
                        isDarkMode
                            ? "Light Mode"
                            : "Dark Mode"
                    }
                >
                    <i
                        className={`bi ${
                            isDarkMode
                                ? "bi-sun-fill"
                                : "bi-moon-stars-fill"
                        }`}
                    ></i>
                </button>

                {/* Thông báo */}

                <button
                    type="button"
                    className="admin-header-icon"
                    aria-label="Thông báo"
                    title="Thông báo"
                >
                    <i className="bi bi-bell"></i>
                </button>

                {/* Thông tin tài khoản */}

                <div className="admin-profile">
                    <div className="admin-profile-avatar">
                        <i className="bi bi-person-fill"></i>
                    </div>

                    <div className="admin-profile-info">
                        <strong>{displayName}</strong>
                        <span>{roleLabel}</span>
                    </div>
                </div>

                {/* Đăng xuất */}

                <button
                    type="button"
                    className="admin-logout-button"
                    onClick={handleLogout}
                    title="Đăng xuất"
                >
                    <i className="bi bi-box-arrow-right"></i>
                    <span>Đăng xuất</span>
                </button>

            </div>
        </header>
    );
}

export default AdminHeader;
