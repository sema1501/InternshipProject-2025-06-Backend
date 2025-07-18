import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import './Profile.css';

const Profile = () => {
    const [userProfile, setUserProfile] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [isEditing, setIsEditing] = useState(false);
    const [editForm, setEditForm] = useState({
        name: '',
        username: ''
    });
    const navigate = useNavigate();

    useEffect(() => {
        fetchUserProfile();
    }, []);

    const fetchUserProfile = async () => {
        try {
            const token = localStorage.getItem('authToken');
            if (!token) {
                navigate('/signin');
                return;
            }

            const response = await fetch('http://localhost:5002/api/Auth/me', {
                method: 'GET',
                headers: {
                    'Authorization': `Bearer ${token}`,
                    'Content-Type': 'application/json'
                }
            });

            if (response.ok) {
                const data = await response.json();
                setUserProfile(data.user);
                setEditForm({
                    name: data.user.name,
                    username: data.user.username
                });
            } else if (response.status === 401) {
                localStorage.removeItem('authToken');
                navigate('/signin');
            } else {
                setError('Profil bilgileri alınamadı');
            }
        } catch (err) {
            setError('Bir hata oluştu: ' + err.message);
        } finally {
            setLoading(false);
        }
    };

    const handleEditSubmit = async (e) => {
        e.preventDefault();
        
        try {
            const token = localStorage.getItem('authToken');
            const response = await fetch('http://localhost:5002/api/Auth/me', {
                method: 'PUT',
                headers: {
                    'Authorization': `Bearer ${token}`,
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(editForm)
            });

            if (response.ok) {
                await fetchUserProfile(); // Profili yenile
                setIsEditing(false);
                alert('Profil başarıyla güncellendi!');
            } else {
                const errorData = await response.json();
                setError(errorData.message || 'Profil güncellenirken hata oluştu');
            }
        } catch (err) {
            setError('Bir hata oluştu: ' + err.message);
        }
    };

    const handleLogout = () => {
        localStorage.removeItem('authToken');
        navigate('/signin');
    };

    const formatDate = (dateString) => {
        return new Date(dateString).toLocaleDateString('tr-TR', {
            year: 'numeric',
            month: 'long',
            day: 'numeric',
            hour: '2-digit',
            minute: '2-digit'
        });
    };

    if (loading) {
        return (
            <div className="profile-container">
                <div className="loading">Profil yükleniyor...</div>
            </div>
        );
    }

    if (error) {
        return (
            <div className="profile-container">
                <div className="error">{error}</div>
                <button onClick={() => navigate('/signin')} className="btn btn-primary">
                    Giriş Sayfasına Dön
                </button>
            </div>
        );
    }

    return (
        <div className="profile-container">
            <div className="profile-card">
                <div className="profile-header">
                    <h1>Profil Bilgileri</h1>
                    <button onClick={handleLogout} className="btn btn-logout">
                        Çıkış Yap
                    </button>
                </div>

                {!isEditing ? (
                    <div className="profile-info">
                        <div className="info-group">
                            <label>Ad Soyad:</label>
                            <span className="info-value">{userProfile?.name}</span>
                        </div>

                        <div className="info-group">
                            <label>Kullanıcı Adı:</label>
                            <span className="info-value">@{userProfile?.username}</span>
                        </div>

                        <div className="info-group">
                            <label>Email:</label>
                            <span className="info-value">{userProfile?.email}</span>
                        </div>

                        <div className="info-group">
                            <label>Roller:</label>
                            <div className="roles-container">
                                {userProfile?.roles?.map((role, index) => (
                                    <span key={index} className="role-badge">
                                        {role}
                                    </span>
                                ))}
                            </div>
                        </div>

                        <div className="info-group">
                            <label>Kayıt Tarihi:</label>
                            <span className="info-value">{formatDate(userProfile?.createdAt)}</span>
                        </div>

                        <div className="action-buttons">
                            <button 
                                onClick={() => setIsEditing(true)} 
                                className="btn btn-primary"
                            >
                                Profili Düzenle
                            </button>
                            <button 
                                onClick={() => navigate('/change-password')} 
                                className="btn btn-secondary"
                            >
                                Şifre Değiştir
                            </button>
                        </div>
                    </div>
                ) : (
                    <form onSubmit={handleEditSubmit} className="edit-form">
                        <div className="form-group">
                            <label htmlFor="name">Ad Soyad:</label>
                            <input
                                type="text"
                                id="name"
                                value={editForm.name}
                                onChange={(e) => setEditForm({ ...editForm, name: e.target.value })}
                                required
                                className="form-input"
                            />
                        </div>

                        <div className="form-group">
                            <label htmlFor="username">Kullanıcı Adı:</label>
                            <input
                                type="text"
                                id="username"
                                value={editForm.username}
                                onChange={(e) => setEditForm({ ...editForm, username: e.target.value })}
                                required
                                className="form-input"
                            />
                        </div>

                        <div className="form-buttons">
                            <button type="submit" className="btn btn-primary">
                                Kaydet
                            </button>
                            <button 
                                type="button" 
                                onClick={() => {
                                    setIsEditing(false);
                                    setEditForm({
                                        name: userProfile.name,
                                        username: userProfile.username
                                    });
                                }}
                                className="btn btn-secondary"
                            >
                                İptal
                            </button>
                        </div>
                    </form>
                )}
            </div>
        </div>
    );
};

export default Profile;
