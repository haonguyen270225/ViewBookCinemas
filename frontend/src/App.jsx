
import { BrowserRouter, Routes, Route } from "react-router-dom";

import { AuthProvider } from "./contexts/AuthContext";

//========================= Các trang ========================

import Home from "./pages/home/Home.jsx";
import Movies from "./pages/movies/Movies.jsx";
import Showtimes from "./pages/showtimes/Showtimes.jsx";
import Cinemas from "./pages/cinemas/Cinemas.jsx";
import Promotions from "./pages/promotions/Promotions.jsx";
import Register from "./pages/register/Register.jsx";
import Login from "./pages/login/Login.jsx";
import ForgotPassword from "./pages/forgot-password/ForgotPassword.jsx";
import MovieDetail from "./pages/movie-detail/MovieDetail.jsx";
import Account from "./pages/account/Account.jsx";
import Booking from "./pages/booking/Booking.jsx";
import StaffComingSoon from "./pages/staff/StaffComingSoon.jsx";

//========================= Admin ========================

import AdminRoutes from "./admin/routes/AdminRoutes.jsx";

//========================= Components ========================

import AuthNotification from "./components/common/AuthNotification.jsx";
import RoleProtectedRoute from "./components/common/RoleProtectedRoute.jsx";

function App() {
    return (
        <AuthProvider>
            <BrowserRouter>
                <AuthNotification />

                <Routes>
                    {/*========================= Trang chủ ========================*/}

                    <Route path="/" element={<Home />} />

                    {/*========================= Phim ========================*/}

                    <Route path="/movies" element={<Movies />} />
                    <Route path="/movies/:id" element={<MovieDetail />} />

                    {/*========================= Lịch chiếu ========================*/}

                    <Route path="/showtimes" element={<Showtimes />} />

                    {/*========================= Rạp chiếu ========================*/}

                    <Route path="/cinemas" element={<Cinemas />} />

                    {/*========================= Khuyến mãi ========================*/}

                    <Route path="/promotions" element={<Promotions />} />

                    {/*========================= Tài khoản ========================*/}

                    <Route path="/account" element={<Account />} />

                    {/*========================= Đặt vé ========================*/}

                    <Route path="/booking/:id" element={<Booking />} />

                    {/*========================= Khu vực Admin ========================*/}

                    <Route
                        path="/admin/*"
                        element={
                            <RoleProtectedRoute allowedRoles={["Admin"]}>
                                <AdminRoutes />
                            </RoleProtectedRoute>
                        }
                    />

                    {/*========================= Khu vực Staff ========================*/}

                    <Route
                        path="/staff/*"
                        element={
                            <RoleProtectedRoute allowedRoles={["Staff"]}>
                                <StaffComingSoon />
                            </RoleProtectedRoute>
                        }
                    />

                    {/*========================= Xác thực ========================*/}

                    <Route path="/register" element={<Register />} />
                    <Route path="/login" element={<Login />} />
                    <Route
                        path="/forgot-password"
                        element={<ForgotPassword />}
                    />
                </Routes>
            </BrowserRouter>
        </AuthProvider>
    );
}

export default App;
