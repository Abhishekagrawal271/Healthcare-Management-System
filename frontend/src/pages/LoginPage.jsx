import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { HeartPulse, Lock, User, ArrowRight } from 'lucide-react';
import { authApi } from '../api/client';
import { useAuth } from '../context/AuthContext';

const FALLBACK_DEMO_USERS = [
  { role: 'Admin', fullName: 'Abhishek Agrawal', email: 'abhi@123', password: 'abhi@123', title: 'HR & System Administrator' },
  { role: 'FrontDesk', fullName: 'Priya Sharma', email: 'frontdesk@healthcare.local', password: 'FrontDesk@123', title: 'Front Desk Coordinator' },
  { role: 'Doctor', fullName: 'Dr. Rajesh Verma', email: 'doctor@healthcare.local', password: 'Doctor@123', title: 'Chief Medical Officer' },
  { role: 'Patient', fullName: 'Ananya Gupta', email: 'patient@healthcare.local', password: 'Patient@123', title: 'Registered Patient' },
];

export default function LoginPage() {
  const [email, setEmail] = useState('abhi@123');
  const [password, setPassword] = useState('abhi@123');
  const [demoUsers, setDemoUsers] = useState(FALLBACK_DEMO_USERS);
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  const { login } = useAuth();
  const navigate = useNavigate();

  useEffect(() => {
    authApi
      .getDemoUsers()
      .then((list) => {
        if (Array.isArray(list) && list.length > 0) {
          setDemoUsers(list);
        }
      })
      .catch(() => {
        setDemoUsers(FALLBACK_DEMO_USERS);
      });
  }, []);

  const redirectByRole = (role) => {
    switch (role) {
      case 'FrontDesk':
        navigate('/front-desk/dashboard');
        break;
      case 'Doctor':
        navigate('/doctor/dashboard');
        break;
      case 'Patient':
        navigate('/patient/dashboard');
        break;
      case 'Admin':
        navigate('/admin/dashboard');
        break;
      default:
        navigate('/');
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setLoading(true);
    try {
      const user = await login(email.trim(), password);
      redirectByRole(user.role);
    } catch (err) {
      setError(err.message || 'Login failed. Please check your credentials.');
    } finally {
      setLoading(false);
    }
  };

  // Auto-login directly when a demo role card is clicked (no Sign In button needed)
  const handleQuickLogin = async (demo) => {
    setEmail(demo.email);
    setPassword(demo.password);
    setError('');
    setLoading(true);
    try {
      const user = await login(demo.email, demo.password);
      redirectByRole(user.role);
    } catch (err) {
      setError(err.message || 'Could not sign in.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="login-page">
      <div className="login-container">
        <div className="login-card">
          <div className="login-header">
            <div className="brand-icon large">
              <HeartPulse size={28} />
            </div>
            <h1>CareFlow Portal</h1>
            <p>Sign in with your role credentials to continue</p>
          </div>

          {error && <div className="alert alert-error">{error}</div>}

          <form onSubmit={handleSubmit} className="login-form">
            <div className="form-group">
              <label>Username / Email</label>
              <div className="input-with-icon">
                <User size={16} />
                <input
                  type="text"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  placeholder="Enter username or email (e.g. abhi@123)"
                  required
                />
              </div>
            </div>

            <div className="form-group">
              <label>Password</label>
              <div className="input-with-icon">
                <Lock size={16} />
                <input
                  type="password"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  placeholder="Enter your password"
                  required
                />
              </div>
            </div>

            <button type="submit" className="btn btn-primary btn-full" disabled={loading}>
              {loading ? 'Signing in...' : 'Sign In'}
              <ArrowRight size={16} />
            </button>
          </form>

          <div className="demo-section">
            <div className="demo-title">Quick Role Login (Click any card to auto-login)</div>
            <div className="demo-grid">
              {demoUsers.map((demo) => (
                <button
                  key={demo.role}
                  type="button"
                  className="demo-card"
                  onClick={() => handleQuickLogin(demo)}
                  disabled={loading}
                >
                  <div className="demo-card-top">
                    <span className={`role-badge role-${demo.role.toLowerCase()}`}>{demo.role}</span>
                  </div>
                  <div className="demo-name">{demo.fullName}</div>
                  <div className="demo-role-sub">{demo.email}</div>
                </button>
              ))}
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
