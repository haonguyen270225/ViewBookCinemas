
import api from "./api.js";

const handleError = (error) => {
    const message =
        error.response?.data?.message ||
        error.response?.data?.title ||
        error.message ||
        "Đã xảy ra lỗi khi xử lý tài khoản.";

    throw new Error(message);
};

export const getAdminAccounts = async (filters = {}) => {
    try {
        const response = await api.get("/admin/accounts", {
            params: {
                keyword: filters.keyword || undefined,
                status: filters.status || undefined,
                roleId: filters.roleId || undefined
            }
        });

        return Array.isArray(response.data) ? response.data : [];
    } catch (error) {
        handleError(error);
    }
};

export const getAdminAccountStatistics = async () => {
    try {
        const response = await api.get("/admin/accounts/statistics");
        return response.data;
    } catch (error) {
        handleError(error);
    }
};

export const getAdminAccountRoles = async () => {
    try {
        const response = await api.get("/admin/accounts/roles");
        return Array.isArray(response.data) ? response.data : [];
    } catch (error) {
        handleError(error);
    }
};

export const getAdminAccountById = async (userId) => {
    try {
        const response = await api.get(`/admin/accounts/${userId}`);
        return response.data;
    } catch (error) {
        handleError(error);
    }
};

export const updateAdminAccount = async (userId, accountData) => {
    try {
        const response = await api.put(
            `/admin/accounts/${userId}`,
            accountData
        );

        return response.data;
    } catch (error) {
        handleError(error);
    }
};

export const updateAdminAccountRole = async (userId, roleId) => {
    try {
        const response = await api.patch(
            `/admin/accounts/${userId}/role`,
            { roleId: Number(roleId) }
        );

        return response.data;
    } catch (error) {
        handleError(error);
    }
};

export const updateAdminAccountStatus = async (userId, status) => {
    try {
        const response = await api.patch(
            `/admin/accounts/${userId}/status`,
            { status }
        );

        return response.data;
    } catch (error) {
        handleError(error);
    }
};

export const resetAdminAccountPassword = async (userId) => {
    try {
        const response = await api.post(
            `/admin/accounts/${userId}/reset-password`
        );

        return response.data;
    } catch (error) {
        handleError(error);
    }
};
