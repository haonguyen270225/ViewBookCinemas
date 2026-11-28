
import { Navigate, useLocation } from "react-router-dom";
import { useAuth } from "../../contexts/AuthContext";

function RoleProtectedRoute({ allowedRoles, children }) {
    const { user, isAuthenticated } = useAuth();
    const location = useLocation();

    // Chưa đăng nhập thì chuyển đến trang Login.
    if (!isAuthenticated) {
        return (
            <Navigate
                to="/login"
                state={{ from: location }}
                replace
            />
        );
    }

    // Lấy Role từ dữ liệu Backend.
    const currentRole = String(
        user?.roleName || user?.role || ""
    ).trim().toLowerCase();

    const permittedRoles = allowedRoles.map(
        role => role.toLowerCase()
    );

    // Không có quyền truy cập thì chuyển về trang chủ.
    if (!permittedRoles.includes(currentRole)) {
        return <Navigate to="/" replace />;
    }

    return children;
}

export default RoleProtectedRoute;
