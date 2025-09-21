import React, { useEffect, useState } from 'react';
import axios from 'axios';

const AdminDashboard = () => {
  const [feedbacks, setFeedbacks] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  useEffect(() => {
    const fetchFeedbacks = async () => {
      setLoading(true);
      setError('');
      try {
        const token = localStorage.getItem('authToken');
        const response = await axios.get('http://localhost:5002/api/feedback', {
          headers: { Authorization: `Bearer ${token}` }
        });
        setFeedbacks(response.data);
      } catch (err) {
        setError('Could not load feedbacks.');
      } finally {
        setLoading(false);
      }
    };
    fetchFeedbacks();
  }, []);

  const getIsDarkMode = () => {
    return window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches;
  };
  const isDarkMode = getIsDarkMode();

  return (
    <div style={{ maxWidth: 900, margin: '40px auto', padding: 24, background: isDarkMode ? '#181a1b' : '#fff', borderRadius: 8, boxShadow: isDarkMode ? '0 2px 8px #222' : '0 2px 8px #eee', color: isDarkMode ? '#f1f1f1' : '#222' }}>
      <h2>Admin Dashboard - All Feedbacks</h2>
      {loading ? (
        <div>Loading...</div>
      ) : error ? (
        <div style={{ color: 'red' }}>{error}</div>
      ) : (
        <table style={{ width: '100%', borderCollapse: 'collapse', marginTop: 24 }}>
          <thead>
            <tr style={{ background: isDarkMode ? '#222' : '#f8f9fa', color: isDarkMode ? '#f1f1f1' : '#222' }}>
              <th style={{ padding: 8, border: '1px solid #444' }}>Date</th>
              <th style={{ padding: 8, border: '1px solid #444' }}>User</th>
              <th style={{ padding: 8, border: '1px solid #444' }}>Email</th>
              <th style={{ padding: 8, border: '1px solid #444' }}>Message</th>
            </tr>
          </thead>
          <tbody>
            {Array.isArray(feedbacks) && feedbacks.length > 0 ? feedbacks.map(fb => (
              <tr key={fb.id} style={{ background: isDarkMode ? '#181a1b' : '#fff', color: isDarkMode ? '#f1f1f1' : '#222' }}>
                <td style={{ padding: 8, border: '1px solid #444' }}>{fb.createdAt ? new Date(fb.createdAt).toLocaleString() : ''}</td>
                <td style={{ padding: 8, border: '1px solid #444' }}>{fb.username || fb.name || 'Anonymous'}</td>
                <td style={{ padding: 8, border: '1px solid #444' }}>{fb.email || '-'}</td>
                <td style={{ padding: 8, border: '1px solid #444' }}>{fb.message}</td>
              </tr>
            )) : (
              <tr><td colSpan={4} style={{ textAlign: 'center', padding: 16 }}>No feedbacks found.</td></tr>
            )}
          </tbody>
        </table>
      )}
    </div>
  );
};

export default AdminDashboard;

