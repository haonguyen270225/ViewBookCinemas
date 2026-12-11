
import { useEffect, useState } from "react";
import { Navigate } from "react-router-dom";

import Navbar from "../../components/layout/Navbar.jsx";
import Footer from "../../components/layout/Footer.jsx";

import AccountSidebar from "../../components/account/AccountSidebar/AccountSidebar.jsx";
import AccountOverview from "../../components/account/AccountOverview/AccountOverview.jsx";
import AccountProfile from "../../components/account/AccountProfile/AccountProfile.jsx";
import AccountPassword from "../../components/account/AccountPassword/AccountPassword.jsx";
import TicketHistory from "../../components/account/TicketHistory/TicketHistory.jsx";

import { useAuth } from "../../contexts/AuthContext.jsx";

import "./Account.css";

const getProfileData = (user) => ({
    fullName: user?.fullName || "",
    username: user?.username || "",
    email: user?.email || "",
    phoneNumber: user?.phoneNumber || "",
    dateOfBirth: user?.dateOfBirth || "",
    gender: user?.gender || "",
    avatarUrl: user?.avatarUrl || "",
    address: user?.address || ""
});

const initialPasswordData = {
    oldPassword: "",
    newPassword: "",
    confirmPassword: ""
};

function Account() {
    const {
        user,
        isAuthenticated,
        refreshAccountProfile,
        updateProfile,
        updatePassword,
        showNotification
    } = useAuth();

    const [activeTab, setActiveTab] = useState("overview");

    const [profileData, setProfileData] = useState(
        () => getProfileData(user)
    );

    const [isEditing, setIsEditing] = useState(false);
    const [isSaving, setIsSaving] = useState(false);
    const [isLoadingProfile, setIsLoadingProfile] = useState(true);

    const [passwordData, setPasswordData] = useState(
        initialPasswordData
    );

    const [isChangingPassword, setIsChangingPassword] = useState(false);

    // Tải hồ sơ mới nhất từ Backend khi mở trang.
    useEffect(() => {
        let isMounted = true;

        const loadProfile = async () => {
            try {
                const profile = await refreshAccountProfile();

                if (isMounted) {
                    setProfileData(getProfileData(profile));
                }
            } catch (error) {
                if (isMounted) {
                    showNotification(
                        error.message || "Không thể tải thông tin tài khoản.",
                        "error"
                    );
                }
            } finally {
                if (isMounted) {
                    setIsLoadingProfile(false);
                }
            }
        };

        if (isAuthenticated) {
            loadProfile();
        }

        return () => {
            isMounted = false;
        };
    }, []);

    // Đồng bộ hồ sơ khi thông tin user thay đổi.
    useEffect(() => {
        if (user) {
            setProfileData(getProfileData(user));
        }
    }, [user]);

    if (!isAuthenticated) {
        return <Navigate to="/login" replace />;
    }

    const handleProfileChange = (event) => {
        const { name, value } = event.target;

        setProfileData(previous => ({
            ...previous,
            [name]: value
        }));
    };

    const handleCancelEdit = () => {
        setProfileData(getProfileData(user));
        setIsEditing(false);
    };

    const handleSaveProfile = async (event) => {
        event.preventDefault();

        if (!profileData.fullName.trim()) {
            showNotification("Vui lòng nhập họ và tên.", "error");
            return;
        }

        if (!profileData.email.trim()) {
            showNotification("Vui lòng nhập email.", "error");
            return;
        }

        // Backend hiện chưa có API upload ảnh.
        if (profileData.avatarUrl?.startsWith("data:image/")) {
            showNotification(
                "Chức năng lưu ảnh đại diện chưa được tích hợp. Vui lòng sử dụng ảnh đại diện hiện tại.",
                "error"
            );
            return;
        }

        try {
            setIsSaving(true);

            const updatedProfile = await updateProfile({
                fullName: profileData.fullName,
                email: profileData.email,
                phoneNumber: profileData.phoneNumber,
                dateOfBirth: profileData.dateOfBirth,
                gender: profileData.gender,
                avatarUrl: profileData.avatarUrl,
                address: profileData.address
            });

            setProfileData(getProfileData(updatedProfile));
            setIsEditing(false);

            showNotification(
                "Cập nhật thông tin cá nhân thành công!",
                "success"
            );
        } catch (error) {
            showNotification(
                error.message || "Không thể cập nhật thông tin.",
                "error"
            );
        } finally {
            setIsSaving(false);
        }
    };

    const handlePasswordChange = (event) => {
        const { name, value } = event.target;

        setPasswordData(previous => ({
            ...previous,
            [name]: value
        }));
    };

    const handleChangePassword = async (event) => {
        event.preventDefault();

        if (!passwordData.oldPassword) {
            showNotification(
                "Vui lòng nhập mật khẩu hiện tại.",
                "error"
            );
            return;
        }

        if (passwordData.newPassword.length < 8) {
            showNotification(
                "Mật khẩu mới phải có ít nhất 8 ký tự.",
                "error"
            );
            return;
        }

        if (
            passwordData.newPassword !==
            passwordData.confirmPassword
        ) {
            showNotification(
                "Mật khẩu xác nhận không khớp.",
                "error"
            );
            return;
        }

        try {
            setIsChangingPassword(true);

            const result = await updatePassword(
                passwordData.oldPassword,
                passwordData.newPassword,
                passwordData.confirmPassword
            );

            setPasswordData(initialPasswordData);

            showNotification(
                result?.message || "Đổi mật khẩu thành công!",
                "success"
            );
        } catch (error) {
            showNotification(
                error.message || "Không thể đổi mật khẩu.",
                "error"
            );
        } finally {
            setIsChangingPassword(false);
        }
    };

    const handleTabChange = (tab) => {
        setActiveTab(tab);
        setIsEditing(false);
        setProfileData(getProfileData(user));
    };

    const renderAccountContent = () => {
        if (isLoadingProfile) {
            return (
                <div className="account-content">
                    <div className="text-center py-5">
                        <div
                            className="spinner-border text-danger"
                            role="status"
                        >
                            <span className="visually-hidden">
                                Đang tải...
                            </span>
                        </div>

                        <p className="mt-3">
                            Đang tải thông tin tài khoản...
                        </p>
                    </div>
                </div>
            );
        }

        switch (activeTab) {
            case "profile":
                return (
                    <AccountProfile
                        profileData={profileData}
                        isEditing={isEditing}
                        isSaving={isSaving}
                        onProfileChange={handleProfileChange}
                        onEdit={() => setIsEditing(true)}
                        onCancel={handleCancelEdit}
                        onSave={handleSaveProfile}
                    />
                );

            case "password":
                return (
                    <AccountPassword
                        passwordData={passwordData}
                        isChangingPassword={isChangingPassword}
                        onPasswordChange={handlePasswordChange}
                        onChangePassword={handleChangePassword}
                    />
                );

            case "tickets":
                return <TicketHistory />;

            case "overview":
            default:
                return <AccountOverview user={user} />;
        }
    };

    return (
        <>
            <Navbar />

            <main className="account-page">
                <div className="container account-container">
                    <div className="account-header">
                        <div>
                            <span className="account-subtitle">
                                VIEWBOOKCINEMAS
                            </span>

                            <h1>Tài khoản của tôi</h1>

                            <p>
                                Quản lý thông tin cá nhân và bảo mật
                                tài khoản của bạn.
                            </p>
                        </div>
                    </div>

                    <div className="row g-4">
                        <div className="col-lg-3">
                            <AccountSidebar
                                user={user}
                                activeTab={activeTab}
                                onTabChange={handleTabChange}
                            />
                        </div>

                        <div className="col-lg-9">
                            <div className="account-content">
                                {renderAccountContent()}
                            </div>
                        </div>
                    </div>
                </div>
            </main>

            <Footer />
        </>
    );
}

export default Account;
