
import {
    createContext,
    useContext,
    useState
} from "react";

import {
    getCurrentUser,
    loginUser,
    logoutUser,
    registerUser
} from "../services/authService";

import {
    getAccountProfile,
    updateAccountProfile,
    updateAccountPassword
} from "../services/accountService";

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
    const [user, setUser] = useState(() => getCurrentUser());
    const [notification, setNotification] = useState(null);

    // Đăng ký
    const register = async (formData) => {
        return await registerUser(formData);
    };

    // Đăng nhập
    const login = async (account, password, rememberMe = false) => {
        const loggedInUser = await loginUser(
            account,
            password,
            rememberMe
        );

        setUser(loggedInUser);

        return loggedInUser;
    };

    // Đăng xuất
    const logout = () => {
        logoutUser();
        setUser(null);
    };

    // Tải hồ sơ mới nhất từ Backend.
    const refreshAccountProfile = async () => {
        const profile = await getAccountProfile();

        setUser(previousUser => ({
            ...previousUser,
            ...profile,
            role: profile.roleName || previousUser?.role || ""
        }));

        return profile;
    };

    // Cập nhật hồ sơ qua Backend.
    const updateProfile = async (formData) => {
        const updatedProfile = await updateAccountProfile(formData);

        setUser(previousUser => ({
            ...previousUser,
            ...updatedProfile,
            role: updatedProfile.roleName || previousUser?.role || ""
        }));

        return updatedProfile;
    };

    // Đổi mật khẩu qua Backend.
    const updatePassword = async (
        currentPassword,
        newPassword,
        confirmPassword
    ) => {
        return await updateAccountPassword(
            currentPassword,
            newPassword,
            confirmPassword
        );
    };

    // Thông báo
    const showNotification = (message, type = "success") => {
        setNotification({
            message,
            type
        });
    };

    const clearNotification = () => {
        setNotification(null);
    };

    const value = {
        user,
        isAuthenticated: Boolean(user),
        register,
        login,
        logout,
        refreshAccountProfile,
        updateProfile,
        updatePassword,
        notification,
        showNotification,
        clearNotification
    };

    return (
        <AuthContext.Provider value={value}>
            {children}
        </AuthContext.Provider>
    );
}

export function useAuth() {
    const context = useContext(AuthContext);

    if (!context) {
        throw new Error(
            "useAuth phải được sử dụng bên trong AuthProvider."
        );
    }

    return context;
}
