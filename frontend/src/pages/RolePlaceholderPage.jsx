import { useAuth } from '../context/AuthContext';
import { Shield, Stethoscope, User, CheckCircle2 } from 'lucide-react';

const ROLE_INFO = {
  Doctor: {
    icon: Stethoscope,
    heading: 'Doctor Workspace',
    subtitle: 'Clinical portal for physicians and medical staff.',
    planned: [
      'View assigned patients and daily appointment schedule',
      'Review patient demographics and clinical intake notes',
      'Approve or review insurance pre-authorization clinical justifications',
    ],
  },
  Patient: {
    icon: User,
    heading: 'Patient Portal',
    subtitle: 'Personal healthcare portal for registered patients.',
    planned: [
      'View personal demographic and insurance details',
      'Track submitted pre-authorization request statuses',
      'Book and view upcoming appointments',
    ],
  },
  Admin: {
    icon: Shield,
    heading: 'Admin Console',
    subtitle: 'System administration, user management, and oversight.',
    planned: [
      'Manage Doctor, Front Desk, and Patient role permissions',
      'Audit registrations and pre-authorization workflows',
      'Use the sidebar links to inspect Front Desk modules right now',
    ],
  },
};

export default function RolePlaceholderPage({ role }) {
  const { user } = useAuth();
  const info = ROLE_INFO[role] || ROLE_INFO.Patient;
  const Icon = info.icon;

  return (
    <div className="page">
      <div className="page-header">
        <div>
          <h1>{info.heading}</h1>
          <p>{info.subtitle}</p>
        </div>
        <span className={`role-badge role-${role.toLowerCase()}`}>{role} Role</span>
      </div>

      <div className="card">
        <div className="placeholder-hero">
          <div className="placeholder-icon">
            <Icon size={32} />
          </div>
          <div>
            <h2>Welcome, {user?.fullName}</h2>
            <p className="muted">
              You are signed in as <strong>{user?.email}</strong> ({user?.role}). Role-based access
              control is active—this workspace is ready for your {role} modules as we define more
              requirements.
            </p>
          </div>
        </div>

        <div className="divider" />

        <h3>Upcoming {role} Capabilities</h3>
        <ul className="planned-list">
          {info.planned.map((item) => (
            <li key={item}>
              <CheckCircle2 size={16} />
              <span>{item}</span>
            </li>
          ))}
        </ul>
      </div>
    </div>
  );
}
