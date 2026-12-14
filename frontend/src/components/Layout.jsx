import { NavLink, Outlet, useNavigate } from 'react-router-dom';
import {
  LayoutDashboard,
  UserPlus,
  Users,
  FileCheck2,
  LogOut,
  HeartPulse,
  ShieldCheck,
  Stethoscope,
  User,
} from 'lucide-react';
import { useAuth } from '../context/AuthContext';

export default function Layout() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  const getNavItems = () => {
    if (!user) return [];

    if (user.role === 'FrontDesk') {
      return [
        { to: '/front-desk/dashboard', label: 'Dashboard', icon: LayoutDashboard },
        { to: '/front-desk/register', label: 'Patient Registration', icon: UserPlus },
        { to: '/front-desk/patients', label: 'Patient Demographics', icon: Users },
        { to: '/front-desk/pre-auth', label: 'Pre-Authorization', icon: FileCheck2 },
      ];
    }

    if (user.role === 'Doctor') {
      return [{ to: '/doctor/dashboard', label: 'Doctor Dashboard', icon: Stethoscope }];
    }

    if (user.role === 'Patient') {
      return [{ to: '/patient/dashboard', label: 'Patient Portal', icon: User }];
    }

    if (user.role === 'Admin') {
      return [
        { to: '/admin/dashboard', label: 'Admin Console', icon: ShieldCheck },
        { to: '/front-desk/dashboard', label: 'Front Desk Overview', icon: LayoutDashboard },
        { to: '/front-desk/patients', label: 'Patient Directory', icon: Users },
        { to: '/front-desk/pre-auth', label: 'Pre-Authorizations', icon: FileCheck2 },
      ];
    }

    return [];
  };

  const navItems = getNavItems();

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="brand">
          <div className="brand-icon">
            <HeartPulse size={22} />
          </div>
          <div>
            <div className="brand-title">CareFlow</div>
            <div className="brand-sub">Healthcare System</div>
          </div>
        </div>

        <div className="role-pill-box">
          <span className="role-label">Active Role</span>
          <span className={`role-badge role-${user?.role?.toLowerCase()}`}>{user?.role}</span>
        </div>

        <nav className="sidebar-nav">
          {navItems.map((item) => {
            const Icon = item.icon;
            return (
              <NavLink
                key={item.to}
                to={item.to}
                className={({ isActive }) => `nav-link ${isActive ? 'active' : ''}`}
              >
                <Icon size={18} />
                <span>{item.label}</span>
              </NavLink>
            );
          })}
        </nav>

        <div className="sidebar-footer">
          <div className="user-card">
            <div className="user-avatar">{user?.fullName?.charAt(0) || 'U'}</div>
            <div className="user-meta">
              <div className="user-name">{user?.fullName}</div>
              <div className="user-email">{user?.email}</div>
            </div>
          </div>
          <button className="btn-logout" onClick={handleLogout}>
            <LogOut size={16} />
            <span>Sign Out</span>
          </button>
        </div>
      </aside>

      <main className="main-content">
        <Outlet />
      </main>
    </div>
  );
}
