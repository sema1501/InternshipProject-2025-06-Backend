import React, { useState, useEffect } from 'react';
import axios from 'axios';

const Feedback = () => {
  const [form, setForm] = useState({ name: '', email: '', message: '' });
  const [success, setSuccess] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const [myFeedbacks, setMyFeedbacks] = useState([]);
  const [feedbackLoading, setFeedbackLoading] = useState(false);
  const [feedbackError, setFeedbackError] = useState('');

  const handleChange = (e) => {
    setForm({ ...form, [e.target.name]: e.target.value });
  };

  // Kullanıcının kendi feedbacklerini çek
  const fetchMyFeedbacks = async () => {
    setFeedbackLoading(true);
    setFeedbackError('');
    try {
      const token = localStorage.getItem('authToken');
      let userId = null;
      const userStr = localStorage.getItem('user');
      if (userStr) {
        try {
          const user = JSON.parse(userStr);
          userId = user.id;
        } catch {}
      }
      if (!userId) return;
      const response = await axios.get(`http://localhost:5002/api/users/${userId}/feedback`, {
        headers: { Authorization: `Bearer ${token}` }
      });
      setMyFeedbacks(response.data);
    } catch (err) {
      setFeedbackError('Could not load your feedbacks.');
    } finally {
      setFeedbackLoading(false);
    }
  };

  useEffect(() => {
    fetchMyFeedbacks();
  }, []);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setSuccess('');
    setError('');
    if (!form.message.trim()) {
      setError('Message is required.');
      return;
    }
    setLoading(true);
    try {
      // Kullanıcı bilgisi varsa ekle
      let userId = null;
      let username = null;
      const userStr = localStorage.getItem('user');
      if (userStr) {
        try {
          const user = JSON.parse(userStr);
          userId = user.id;
          username = user.username;
        } catch {}
      }
      // Feedback objesini oluştur
      const feedbackData = {
        ...form,
        userId,
        username
      };
      await axios.post(
        'http://localhost:5002/api/feedback',
        feedbackData,
        { headers: { 'Content-Type': 'application/json' } }
      );
      setSuccess('Thank you for your feedback!');
      setForm({ name: '', email: '', message: '' });
      fetchMyFeedbacks();
    } catch (err) {
      setError(
        err.response?.data?.message || 'An error occurred. Please try again.'
      );
    } finally {
      setLoading(false);
    }
  };

  const getIsDarkMode = () => {
    // Tarayıcıda karanlık mod algısı
    return window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches;
  };
  const isDarkMode = getIsDarkMode();

  return (
    <div style={{ maxWidth: 600, margin: '40px auto', padding: 24, background: isDarkMode ? '#181a1b' : '#fff', borderRadius: 8, boxShadow: isDarkMode ? '0 2px 8px #222' : '0 2px 8px #eee', color: isDarkMode ? '#f1f1f1' : '#222' }}>
      <h2>Send Feedback</h2>
      <form onSubmit={handleSubmit}>
        <input
          type="text"
          name="name"
          value={form.name}
          onChange={handleChange}
          placeholder="Name (optional)"
          style={{ width: '100%', padding: 8, marginBottom: 12, background: isDarkMode ? '#222' : '#fff', color: isDarkMode ? '#f1f1f1' : '#222', border: isDarkMode ? '1px solid #444' : '1px solid #ccc' }}
        />
        <input
          type="email"
          name="email"
          value={form.email}
          onChange={handleChange}
          placeholder="Email (optional)"
          style={{ width: '100%', padding: 8, marginBottom: 12, background: isDarkMode ? '#222' : '#fff', color: isDarkMode ? '#f1f1f1' : '#222', border: isDarkMode ? '1px solid #444' : '1px solid #ccc' }}
        />
        <textarea
          name="message"
          value={form.message}
          onChange={handleChange}
          rows={5}
          placeholder="Your feedback (required)"
          style={{ width: '100%', padding: 8, marginBottom: 12, background: isDarkMode ? '#222' : '#fff', color: isDarkMode ? '#f1f1f1' : '#222', border: isDarkMode ? '1px solid #444' : '1px solid #ccc' }}
          required
        />
        <button type="submit" disabled={loading || !form.message.trim()} style={{ padding: '8px 24px', background: isDarkMode ? '#333' : '#007bff', color: isDarkMode ? '#f1f1f1' : '#fff', border: 'none', borderRadius: 4 }}>
          {loading ? 'Sending...' : 'Send Feedback'}
        </button>
      </form>
      {success && <div style={{ color: 'green', marginTop: 12 }}>{success}</div>}
      {error && <div style={{ color: 'red', marginTop: 12 }}>{error}</div>}

      {/* Kullanıcının kendi feedbackleri */}
      <div style={{ marginTop: 40, background: isDarkMode ? '#222' : '#f8f9fa', padding: 20, borderRadius: 8, color: isDarkMode ? '#f1f1f1' : '#222' }}>
        <h3 style={{ marginBottom: 16 }}>My Feedbacks</h3>
        {feedbackLoading ? (
          <div>Loading...</div>
        ) : feedbackError ? (
          <div style={{ color: 'red' }}>{feedbackError}</div>
        ) : (
          <ul style={{ paddingLeft: 20 }}>
            {Array.isArray(myFeedbacks) && myFeedbacks.length > 0 ? myFeedbacks.map(fb => (
              <li key={fb.id} style={{ marginBottom: 10, background: isDarkMode ? '#181a1b' : '#fff', color: isDarkMode ? '#f1f1f1' : '#222', padding: 8, borderRadius: 4 }}>
                <strong>{fb.createdAt ? new Date(fb.createdAt).toLocaleString() : ''}:</strong> {fb.message}
              </li>
            )) : <p>You haven't submitted any feedback yet.</p>}
          </ul>
        )}
      </div>
    </div>
  );
};

export default Feedback;

