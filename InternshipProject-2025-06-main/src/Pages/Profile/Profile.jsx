import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import './Profile.css';

const Profile = () => {
    const [userProfile, setUserProfile] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [isEditing, setIsEditing] = useState(false);
    const [editForm, setEditForm] = useState({ name: '', username: '' });
    const [favorites, setFavorites] = useState([]);
    const [favoritesLoading, setFavoritesLoading] = useState(false);
    const [favoritesError, setFavoritesError] = useState(null);
    const [dashboardStats, setDashboardStats] = useState(null);
    const [allCoins, setAllCoins] = useState([]);
    const [allCoinsLoading, setAllCoinsLoading] = useState(false); // Add this line
    const [allCoinsError, setAllCoinsError] = useState(null);
    const [selectedCoin, setSelectedCoin] = useState('');
      const [newCoin, setNewCoin] = useState({ // Added this state
        name: '',
        symbol: '',
        currentPrice: 0,
        marketCap: 0
    });

    const navigate = useNavigate();

    useEffect(() => {
        fetchUserProfile();
        fetchAllCoins();
    }, []);

    useEffect(() => {
        if (userProfile) {
            fetchFavorites();
            fetchAllCoins();
            if (userProfile.roles?.includes('Admin')) {
                fetchDashboardStats();
            }
        }
    }, [userProfile]);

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
                setEditForm({ name: data.user.name, username: data.user.username });
            } else if (response.status === 401) {
                localStorage.removeItem('authToken');
                navigate('/signin');
            } else {
                const errorText = await response.text();
                setError('Profile information could not be retrieved: ' + errorText);
            }
        } catch (err) {
            setError('An error occurred: ' + err.message);
        } finally {
            setLoading(false);
        }
    };

    const fetchDashboardStats = async () => {
        try {
            const token = localStorage.getItem('authToken');
            const response = await fetch('http://localhost:5000/api/dashboard/daily-new-users', {
                method: 'GET',
                headers: {
                    'Authorization': `Bearer ${token}`,
                    'Content-Type': 'application/json'
                }
            });

            if (response.ok) {
                const data = await response.json();
                setDashboardStats(data);
            }
        } catch (err) {
            console.error('Dashboard statistics could not be retrieved:', err);
        }
    };

    const fetchFavorites = async () => {
  try {
    setFavoritesLoading(true);
    const token = localStorage.getItem('authToken');
    const userId = userProfile?.id;

    if (!userId) return;

    // Add cache-busting parameter
    const response = await fetch(`http://localhost:5002/api/favorites?userId=${userId}&timestamp=${Date.now()}`, {
      method: 'GET',
      headers: {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json',
        'Cache-Control': 'no-cache'
      }
    });

    if (response.ok) {
      const data = await response.json();
      console.log('Favorites data:', data); // Log the received data
      setFavorites(data);
    } else {
      setFavoritesError('Could not retrieve favorites');
    }
  } catch (err) {
    setFavoritesError('An error occurred: ' + err.message);
  } finally {
    setFavoritesLoading(false);
  }
};

      const fetchAllCoins = async () => {
        try {
            setAllCoinsLoading(true);
            setAllCoinsError(null);
            const token = localStorage.getItem('authToken');
            
            const response = await fetch('http://localhost:5002/api/coin', {
        method: 'GET',
        headers: {
            'Authorization': `Bearer ${token}`,
            'Content-Type': 'application/json'
        }
    });


            if (response.ok) {
                const data = await response.json();
                setAllCoins(data);
            } else {
                const errorText = await response.text();
                setAllCoinsError('Failed to load coins: ' + errorText);
                console.error('Coin fetch error:', errorText);
            }
        } catch (err) {
            setAllCoinsError('Network error: ' + err.message);
            console.error('Coin fetch exception:', err);
        } finally {
            setAllCoinsLoading(false);
        }
    };

 const handleAddFavorite = async () => {
  if (!selectedCoin) {
    alert('Please select a coin');
    return;
  }

  try {
    const token = localStorage.getItem('authToken');
    const userId = userProfile?.id;

    // Debug: Log values before sending
    console.log('Sending:', {
      userId: Number(userId),
      coinId: Number(selectedCoin)
    });

    const response = await fetch('http://localhost:5002/api/favorites', {
      method: 'POST',
       headers: {
    'Content-Type': 'application/json'
  },
 body: JSON.stringify({
  userId: Number(userProfile?.id),
  coinId: Number(selectedCoin)
})
});

    if (!response.ok) {
      const errorText = await response.text();
      throw new Error(errorText || 'Failed to add favorite');
    }

    // Success
    await fetchFavorites();
    setSelectedCoin('');
    alert('Added to favorites!');
  } catch (error) {
    console.error('Error:', error);
    alert(`Error: ${error.message}`);
  }


};

const updatePrices = async () => {
  const token = localStorage.getItem('authToken');
  try {
    const response = await fetch('http://localhost:5002/api/coin/update-prices', {
      method: 'POST',
      headers: {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json'
      }
    });
    if (response.ok) {
      const updatedData = await response.json(); // Add this line
      console.log('Updated prices:', updatedData); // Log the response
      alert('Prices updated!');
      await fetchFavorites();
      await fetchAllCoins();
    } else {
      const err = await response.json();
      alert('Error updating prices: ' + err.message);
    }
  } catch (error) {
    alert('Network error: ' + error.message);
  }
};


    const handleRemoveFavorite = async (coinId) => {
        try {
            const token = localStorage.getItem('authToken');
            const userId = userProfile?.id;

            if (!userId) return;

            const response = await fetch(`http://localhost:5002/api/favorites/${coinId}?userId=${userId}`, {
                method: 'DELETE',
                headers: {
                    'Authorization': `Bearer ${token}`,
                    'Content-Type': 'application/json'
                }
            });

            if (response.ok) {
                await fetchFavorites();
            } else {
                const errorData = await response.json();
                setFavoritesError(errorData.message || 'Error removing favorite');
            }
        } catch (err) {
            setFavoritesError('An error occurred: ' + err.message);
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
                await fetchUserProfile();
                setIsEditing(false);
                alert('Profile updated successfully!');
            } else {
                const errorData = await response.json();
                setError(errorData.message || 'Error updating profile');
            }
        } catch (err) {
            setError('An error occurred: ' + err.message);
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
        return <div className="profile-container"><div className="loading">Loading profile...</div></div>;
    }

    if (error) {
        return (
            <div className="profile-container">
                <div className="error">{error}</div>
                <button onClick={() => navigate('/signin')} className="btn btn-primary">Return to Login</button>
            </div>
        );
    }

    return (
        <div className="profile-container">
            <div className="profile-card">
                <div className="profile-header">
                    <h1>Profile Information</h1>
                    <button onClick={handleLogout} className="btn btn-logout">Logout</button>
                </div>

                {!isEditing ? (
                    <div className="profile-content">
                        <div className="profile-info">
                            <div className="info-group"><label>Name:</label><span className="info-value">{userProfile?.name}</span></div>
                            <div className="info-group"><label>Username:</label><span className="info-value">@{userProfile?.username}</span></div>
                            <div className="info-group"><label>Email:</label><span className="info-value">{userProfile?.email}</span></div>
                            <div className="info-group"><label>Roles:</label><div className="roles-container">{userProfile?.roles?.map((role, i) => (<span key={i} className="role-badge">{role}</span>))}</div></div>
                            <div className="info-group"><label>Registration Date:</label><span className="info-value">{formatDate(userProfile?.createdAt)}</span></div>
                            <div className="action-buttons">
                                <button onClick={() => setIsEditing(true)} className="btn btn-primary">Edit Profile</button>
                                <button onClick={() => navigate('/change-password')} className="btn btn-secondary">Change Password</button>
                            </div>
                        </div>

                        <div className="favorites-section">
    <h2>My Favorite Coins</h2>
    <div className="add-favorite">
        {allCoinsLoading ? (
            <div className="loading">Loading coins...</div>
        ) : allCoinsError ? (
            <div className="error">
                {allCoinsError}
                <button onClick={fetchAllCoins} className="btn btn-small">
                    Retry
                </button>
            </div>
        ) : (
            <>
                <select 
    value={selectedCoin}
    onChange={(e) => setSelectedCoin(e.target.value)}
    className="form-input"
>
    <option value="">Select a coin</option>
    {allCoins.map(coin => (
        <option key={coin.id} value={coin.id}>
            {coin.name} ({coin.symbol})
        </option>
    ))}
</select>

                <button 
                    onClick={handleAddFavorite} 
                    className="btn btn-primary"
                    disabled={!selectedCoin || favoritesLoading}
                >
                    {favoritesLoading ? 'Adding...' : 'Add to Favorites'}
                </button>
            </>
        )}
    </div>

                            
                            {favoritesLoading ? (
                                <div className="loading">Loading favorites...</div>
                            ) : favoritesError ? (
                                <div className="error">{favoritesError}</div>
                            ) : (
                                <div className="favorites-grid">
                                    {favorites.length > 0 ? favorites.map(coin => (
                                        <div key={coin.id} className="coin-card">
                                            <div className="coin-info">
                                                <h3>{coin.name} ({coin.symbol})</h3>
                                                <p>Price: ${(coin.currentPrice)?.toLocaleString()}</p>
                                                <p>Market Cap: ${(coin.marketCap)?.toLocaleString()}</p>
                                            </div>
                                            <button 
                                            
                                                onClick={() => handleRemoveFavorite(coin.id)} 
                                                className="btn btn-small btn-danger"
                                            >
                                                Remove
                                            </button>
                                        </div>
                                    )) : <p className="no-favorites">You haven't added any favorite coins yet.</p>}
                                </div>
                            )}
                        </div>

                        {userProfile?.roles?.includes('Admin') && dashboardStats && (
                            <div className="dashboard-section">
                                <h2>Admin Dashboard</h2>
                                <div className="stats-grid">
                                    <div className="stat-card">
                                        <h3>Daily New Users</h3>
                                        <p className="stat-value">{dashboardStats.newUsers}</p>
                                    </div>
                                </div>
                            </div>
                        )}
                    </div>
                ) : (
                    <form onSubmit={handleEditSubmit} className="edit-form">
                        <div className="form-group">
                            <label htmlFor="name">Name:</label>
                            <input type="text" id="name" value={editForm.name} onChange={(e) => setEditForm({ ...editForm, name: e.target.value })} required className="form-input" />
                        </div>
                        <div className="form-group">
                            <label htmlFor="username">Username:</label>
                            <input type="text" id="username" value={editForm.username} onChange={(e) => setEditForm({ ...editForm, username: e.target.value })} required className="form-input" />
                        </div>
                        <div className="form-buttons">
                            <button type="submit" className="btn btn-primary">Save</button>
                            <button type="button" onClick={() => { setIsEditing(false); setEditForm({ name: userProfile.name, username: userProfile.username }); }} className="btn btn-secondary">Cancel</button>
                        </div>
                    </form>
                )}
            </div>
        </div>
    );
};

export default Profile;