
import api from "./api";

// Xử lý thông báo lỗi trả về từ Backend.
const getErrorMessage = (error, fallbackMessage) => {
    const data = error.response?.data;

    if (data?.errors) {
        const messages = Object.values(data.errors)
            .flat()
            .filter(Boolean);

        if (messages.length > 0) {
            return messages.join(" ");
        }
    }

    if (data?.message) return data.message;
    if (data?.title) return data.title;

    if (error.code === "ERR_NETWORK") {
        return "Không thể kết nối máy chủ. Vui lòng kiểm tra Backend.";
    }

    if (error.code === "ECONNABORTED") {
        return "Máy chủ phản hồi quá lâu. Vui lòng thử lại.";
    }

    return fallbackMessage;
};

// Lấy hồ sơ tài khoản hiện tại.
export const getAccountProfile = async () => {
    try {
        const response = await api.get("/account/profile");
        return response.data;
    } catch (error) {
        throw new Error(
            getErrorMessage(error, "Không thể tải thông tin tài khoản.")
        );
    }
};

// Cập nhật hồ sơ tài khoản hiện tại.
export const updateAccountProfile = async (formData) => {
    try {
        const payload = {
            fullName: formData.fullName?.trim() || "",
            email: formData.email?.trim() || "",
            phoneNumber: formData.phoneNumber?.trim() || null,
            dateOfBirth: formData.dateOfBirth || null,
            gender: formData.gender || null,
            avatarUrl: formData.avatarUrl || null,
            address: formData.address?.trim() || null
        };

        const response = await api.put(
            "/account/profile",
            payload
        );

        return response.data;
    } catch (error) {
        throw new Error(
            getErrorMessage(error, "Không thể cập nhật thông tin tài khoản.")
        );
    }
};

// Đổi mật khẩu tài khoản hiện tại.
export const updateAccountPassword = async (
    currentPassword,
    newPassword,
    confirmPassword
) => {
    try {
        const response = await api.put(
            "/account/change-password",
            {
                currentPassword,
                newPassword,
                confirmPassword
            }
        );

        return response.data;
    } catch (error) {
        throw new Error(
            getErrorMessage(error, "Không thể đổi mật khẩu.")
        );
    }
};
