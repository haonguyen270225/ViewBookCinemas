
import { useState } from "react";
import "./AccountProfile.css";

const DEFAULT_AVATAR = "https://placehold.co/300x300?text=User";

function AccountProfile({
    profileData,
    isEditing,
    isSaving,
    onProfileChange,
    onEdit,
    onCancel,
    onSave
}) {
    const [isAvatarPreviewOpen, setIsAvatarPreviewOpen] = useState(false);

    const avatarSrc = profileData.avatarUrl || DEFAULT_AVATAR;

    return (
        <section className="account-profile">
            <div className="account-profile-header">
                <div>
                    <span className="account-content-label">
                        PERSONAL INFORMATION
                    </span>

                    <h2>Thông tin cá nhân</h2>

                    <p>
                        Quản lý và cập nhật thông tin cá nhân của bạn.
                    </p>
                </div>

                {!isEditing && (
                    <button
                        type="button"
                        className="account-profile-edit"
                        onClick={onEdit}
                    >
                        <i className="bi bi-pencil-square"></i>
                        Chỉnh sửa
                    </button>
                )}
            </div>

            <form onSubmit={onSave}>
                {/* Ảnh đại diện */}

                <div className="account-profile-avatar-section">
                    <div className="account-profile-avatar-wrapper">
                        <button
                            type="button"
                            className="account-profile-avatar-button"
                            onClick={() => setIsAvatarPreviewOpen(true)}
                            title="Xem ảnh đại diện"
                        >
                            <img
                                src={avatarSrc}
                                alt="Ảnh đại diện"
                                onError={(event) => {
                                    event.currentTarget.src = DEFAULT_AVATAR;
                                }}
                            />

                            <span className="account-profile-avatar-zoom">
                                <i className="bi bi-zoom-in"></i>
                            </span>
                        </button>
                    </div>

                    <div className="account-profile-avatar-info">
                        <strong>Ảnh đại diện</strong>

                        <span>
                            {profileData.avatarUrl
                                ? "Ảnh đại diện hiện tại của tài khoản."
                                : "Tài khoản chưa có ảnh đại diện."}
                        </span>

                        {isEditing && (
                            <span className="account-profile-note">
                                Chức năng tải ảnh đại diện sẽ được tích hợp
                                sau khi hoàn thiện API lưu trữ ảnh.
                            </span>
                        )}
                    </div>
                </div>

                {/* Thông tin cơ bản */}

                <div className="row g-3">
                    <div className="col-md-6">
                        <label className="form-label">
                            Họ và tên
                        </label>

                        <input
                            type="text"
                            name="fullName"
                            className="form-control account-input"
                            value={profileData.fullName}
                            onChange={onProfileChange}
                            disabled={!isEditing || isSaving}
                            maxLength={100}
                            required
                        />
                    </div>

                    <div className="col-md-6">
                        <label className="form-label">
                            Tên đăng nhập
                        </label>

                        <input
                            type="text"
                            className="form-control account-input"
                            value={profileData.username}
                            disabled
                        />

                        <small className="account-profile-note">
                            Tên đăng nhập không thể thay đổi.
                        </small>
                    </div>

                    <div className="col-md-6">
                        <label className="form-label">
                            Email
                        </label>

                        <input
                            type="email"
                            name="email"
                            className="form-control account-input"
                            value={profileData.email}
                            onChange={onProfileChange}
                            disabled={!isEditing || isSaving}
                            maxLength={150}
                            required
                        />
                    </div>

                    <div className="col-md-6">
                        <label className="form-label">
                            Số điện thoại
                        </label>

                        <input
                            type="tel"
                            name="phoneNumber"
                            className="form-control account-input"
                            value={profileData.phoneNumber}
                            onChange={onProfileChange}
                            disabled={!isEditing || isSaving}
                            maxLength={15}
                            placeholder="Nhập số điện thoại"
                        />
                    </div>

                    <div className="col-md-6">
                        <label className="form-label">
                            Ngày sinh
                        </label>

                        <input
                            type="date"
                            name="dateOfBirth"
                            className="form-control account-input"
                            value={profileData.dateOfBirth}
                            onChange={onProfileChange}
                            disabled={!isEditing || isSaving}
                            max={new Date().toISOString().split("T")[0]}
                        />
                    </div>

                    <div className="col-md-6">
                        <label className="form-label">
                            Giới tính
                        </label>

                        <select
                            name="gender"
                            className="form-select account-input"
                            value={profileData.gender}
                            onChange={onProfileChange}
                            disabled={!isEditing || isSaving}
                        >
                            <option value="">
                                Chưa cập nhật
                            </option>

                            <option value="Male">Nam</option>
                            <option value="Female">Nữ</option>
                            <option value="Other">Khác</option>
                        </select>
                    </div>

                    <div className="col-12">
                        <label className="form-label">
                            Địa chỉ
                        </label>

                        <input
                            type="text"
                            name="address"
                            className="form-control account-input"
                            value={profileData.address}
                            onChange={onProfileChange}
                            disabled={!isEditing || isSaving}
                            maxLength={500}
                            placeholder="Nhập địa chỉ của bạn"
                        />
                    </div>
                </div>

                {isEditing && (
                    <div className="account-profile-actions">
                        <button
                            type="button"
                            className="account-profile-cancel"
                            onClick={onCancel}
                            disabled={isSaving}
                        >
                            Hủy
                        </button>

                        <button
                            type="submit"
                            className="account-profile-save"
                            disabled={isSaving}
                        >
                            {isSaving
                                ? "Đang lưu..."
                                : "Lưu thay đổi"}
                        </button>
                    </div>
                )}
            </form>

            {/* Modal xem ảnh lớn */}

            {isAvatarPreviewOpen && (
                <div
                    className="account-avatar-preview-overlay"
                    onClick={() => setIsAvatarPreviewOpen(false)}
                >
                    <div
                        className="account-avatar-preview-modal"
                        onClick={(event) => event.stopPropagation()}
                    >
                        <button
                            type="button"
                            className="account-avatar-preview-close"
                            onClick={() => setIsAvatarPreviewOpen(false)}
                        >
                            <i className="bi bi-x-lg"></i>
                        </button>

                        <img
                            src={avatarSrc}
                            alt="Ảnh đại diện kích thước lớn"
                            onError={(event) => {
                                event.currentTarget.src = DEFAULT_AVATAR;
                            }}
                        />

                        <span>Ảnh đại diện</span>
                    </div>
                </div>
            )}
        </section>
    );
}

export default AccountProfile;
