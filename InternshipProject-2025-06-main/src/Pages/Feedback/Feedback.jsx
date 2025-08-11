import React, { useState } from 'react';
import axios from 'axios';

const Feedback = () => {
  const [form, setForm] = useState({ name: '', email: '', message: '' });
  const [success, setSuccess] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  const handleChange = (e) => {
    setForm({ ...form, [e.target.name]: e.target.value });
  };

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
      await axios.post(
        'http://localhost:5000/api/feedback',
        form,
        { headers: { 'Content-Type': 'application/json' } }
      );
      setSuccess('Thank you for your feedback!');
      setForm({ name: '', email: '', message: '' });
    } catch (err) {
      setError(
        err.response?.data?.message || 'An error occurred. Please try again.'
      );
    } finally {
      setLoading(false);
    }
  };

  return (
    <div style={{ maxWidth: 500, margin: '40px auto', padding: 24, background: '#fff', borderRadius: 8, boxShadow: '0 2px 8px #eee' }}>
      <h2>Feedback</h2>
      <form onSubmit={handleSubmit}>
        <input
          type="text"
          name="name"
          value={form.name}
          onChange={handleChange}
          placeholder="Name (optional)"
          style={{ width: '100%', padding: 8, marginBottom: 12 }}
        />
        <input
          type="email"
          name="email"
          value={form.email}
          onChange={handleChange}
          placeholder="Email (optional)"
          style={{ width: '100%', padding: 8, marginBottom: 12 }}
        />
        <textarea
          name="message"
          value={form.message}
          onChange={handleChange}
          rows={5}
          placeholder="Your feedback (required)"
          style={{ width: '100%', padding: 8, marginBottom: 12 }}
          required
        />
        <button type="submit" disabled={loading || !form.message.trim()} style={{ padding: '8px 24px' }}>
          {loading ? 'Sending...' : 'Send Feedback'}
        </button>
      </form>
      {success && <div style={{ color: 'green', marginTop: 12 }}>{success}</div>}
      {error && <div style={{ color: 'red', marginTop: 12 }}>{error}</div>}
    </div>
  );
};

export default Feedback;
