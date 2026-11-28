
import { useNavigate } from "react-router-dom";
import { useAuth } from "../../contexts/AuthContext";

function StaffComingSoon() {
    const navigate = useNavigate();
    const { user, logout } = useAuth();

    const handleLogout = () => {
        logout();
        navigate("/login", { replace: true });
    };

    return (
        <main
            style={{
                minHeight: "100vh",
                display: "flex",
                alignItems: "center",
                justifyContent: "center",
                padding: "24px",
                background: "#f5f6fa"
            }}
        >
            <section
                style={{
                    width: "100%",
                    maxWidth: "520px",
                    padding: "40px",
                    textAlign: "center",
                    background: "#ffffff",
                    borderRadius: "16px",
                    boxShadow: "0 8px 30px rgba(0,0,0,0.08)"
                }}
            >
                <h1>Khu vực nhân viên</h1>

                <p>
                    Xin chào {user?.fullName || user?.username}!
                </p>

                <p>
                    Giao diện dành cho nhân viên đang được phát triển.
                    Vui lòng quay lại sau.
                </p>

                <button
                    type="button"
                    onClick={() => navigate("/")}
                    style={{ marginRight: "12px" }}
                >
                    Về trang chủ
                </button>

                <button
                    type="button"
                    onClick={handleLogout}
                >
                    Đăng xuất
                </button>
            </section>
        </main>
    );
}

export default StaffComingSoon;
