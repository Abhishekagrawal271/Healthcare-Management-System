import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { HeartPulse, Lock, Mail, ArrowRight } from 'lucide-react';
import { authApi } from '../api/client';
import { useAuth } from '../context/AuthContext';

export default function LoginPage() {
  const [email, setEmail] = useState('frontdesk@healthcare.local');
  const [password, setPassword] = useState('FrontDesk@123');
  const [demoUsers, setDemoUsers] = useState([]);
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  const { login } = useAuth();
  const navigate = useNavigate();

  useEffect(() => {
    authApi
      .getDemoUsers()
      .then(setDemoUsers)
      .catch(() => {
        // Fallback list if backend is still starting up
        setDemoUsers([
          { role: 'FrontDesk', fullName: 'Sarah Jenkins', email: 'frontdesk@healthcare.local', password: 'FrontDesk@123', title: 'Front Desk Coordinator' },
          { role: 'Doctor', fullName: 'Dr. Michael Chen', email: 'doctor@healthcare.local', password: 'Doctor@123', title: 'Chief Medical Officer' },
          { role: 'Patient', fullName: 'Emily Carter', email: 'patient@healthcare.local', password: 'Patient@123', title: 'Registered Patient' },
          { role: 'Admin', fullName: 'David Miller', email: 'admin@healthcare.local', password: 'Admin@123', title: 'System Administrator' },
        ]);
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
      const user = await login(email, password);
      redirectByRole(user.role);
    } catch (err) {
      setError(err.message || 'Login failed. Please check your credentials.');
    } finally {
      setLoading(false);
    }
  };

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
              <label>Email Address</label>
              <div className="input-with-icon">
                <Mail size={16} />
                <input
                  type="email"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  placeholder="Enter your email"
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
            <div className="demo-title">Quick Role Login (Demo Accounts)</div>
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
                  <div className="demo-role-sub">{demo.title}</div>
                </button>
              ))}
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
