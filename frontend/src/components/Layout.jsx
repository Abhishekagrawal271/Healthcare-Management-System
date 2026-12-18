import { NavLink, Outlet, useNavigate } from 'react-router-dom';
import {
  LayoutDashboard,
  UserPlus,
  Users,
  FileCheck2,
  LogOut,
  HeartPulse,
  Stethoscope,
  User,
  CalendarCheck,
  CalendarOff,
  Banknote,
  SlidersHorizontal,
  IdCard,
} from 'lucide-react';
import { useAuth } from '../context/AuthContext';

export default function Layout() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  const getNavSections = () => {
    if (!user) return [];

    if (user.role === 'FrontDesk') {
      return [
        {
          label: 'Front Desk',
          items: [
            { to: '/front-desk/dashboard', label: 'Dashboard', icon: LayoutDashboard },
            { to: '/front-desk/register', label: 'Patient Registration', icon: UserPlus },
            { to: '/front-desk/patients', label: 'Patient Demographics', icon: Users },
            { to: '/front-desk/pre-auth', label: 'Pre-Authorization', icon: FileCheck2 },
          ],
        },
        {
          label: 'Staff',
          items: [{ to: '/hrms/leaves', label: 'Leave Requests', icon: CalendarOff }],
        },
      ];
    }

    if (user.role === 'Doctor') {
      return [
        {
          label: 'Clinical',
          items: [
            { to: '/doctor/dashboard', label: 'Doctor Dashboard', icon: Stethoscope },
            { to: '/hrms/leaves', label: 'Leave Requests', icon: CalendarOff },
          ],
        },
      ];
    }

    if (user.role === 'Patient') {
      return [
        {
          label: 'Portal',
          items: [{ to: '/patient/dashboard', label: 'Patient Portal', icon: User }],
        },
      ];
    }

    if (user.role === 'Admin') {
      return [
        {
          label: 'HRMS · Workforce',
          items: [
            { to: '/admin/dashboard', label: 'HR Dashboard', icon: LayoutDashboard },
            { to: '/admin/hrms/attendance', label: 'Attendance', icon: CalendarCheck },
            { to: '/admin/hrms/leaves', label: 'Leave Requests', icon: CalendarOff },
          ],
        },
        {
          label: 'HRMS · Finance',
          items: [
            { to: '/admin/hrms/payroll', label: 'Payroll', icon: Banknote },
            { to: '/admin/hrms/salary-setup', label: 'Salary Setup', icon: SlidersHorizontal },
          ],
        },
        {
          label: 'HRMS · Directory',
          items: [{ to: '/admin/hrms/employees', label: 'Employees', icon: IdCard }],
        },
        {
          label: 'Hospital Desk',
          items: [
            { to: '/front-desk/dashboard', label: 'Front Desk Overview', icon: LayoutDashboard },
            { to: '/front-desk/patients', label: 'Patient Directory', icon: Users },
            { to: '/front-desk/pre-auth', label: 'Pre-Authorizations', icon: FileCheck2 },
          ],
        },
      ];
    }

    return [];
  };

  const sections = getNavSections();

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="brand">
          <div className="brand-icon">
            <HeartPulse size={22} />
          </div>
          <div>
            <div className="brand-title">CareFlow</div>
            <div className="brand-sub">Hospital &amp; HRMS</div>
          </div>
        </div>

        <div className="role-pill-box">
          <span className="role-label">Active Role</span>
          <span className={`role-badge role-${user?.role?.toLowerCase()}`}>{user?.role}</span>
        </div>

        <nav className="sidebar-nav">
          {sections.map((section) => (
            <div key={section.label} className="nav-section">
              <div className="nav-section-label">{section.label}</div>
              {section.items.map((item) => {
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
            </div>
          ))}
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
