import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { Users, UserPlus, Sparkles, FileCheck2, ArrowRight, RefreshCw } from 'lucide-react';
import { dashboardApi } from '../../api/client';

export default function FrontDeskDashboard() {
  const [stats, setStats] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const loadStats = async () => {
    setLoading(true);
    setError('');
    try {
      const data = await dashboardApi.getFrontDeskStats();
      setStats(data);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadStats();
  }, []);

  if (loading) {
    return <div className="page"><div className="card">Loading Front Desk dashboard...</div></div>;
  }

  if (error) {
    return (
      <div className="page">
        <div className="alert alert-error">{error}</div>
      </div>
    );
  }

  return (
    <div className="page">
      <div className="page-header">
        <div>
          <h1>Front Desk Dashboard</h1>
          <p>Overview of patient registrations, demographics, and pre-authorization activity</p>
        </div>
        <div className="header-actions">
          <button className="btn btn-outline" onClick={loadStats}>
            <RefreshCw size={16} />
            Refresh
          </button>
          <Link to="/front-desk/register" className="btn btn-primary">
            <UserPlus size={16} />
            Register Patient
          </Link>
        </div>
      </div>

      {/* Summary Stat Cards */}
      <div className="stats-grid">
        <div className="stat-card">
          <div className="stat-icon teal">
            <Users size={22} />
          </div>
          <div>
            <div className="stat-value">{stats.totalPatients}</div>
            <div className="stat-label">Total Registered Patients</div>
          </div>
        </div>

        <div className="stat-card">
          <div className="stat-icon blue">
            <UserPlus size={22} />
          </div>
          <div>
            <div className="stat-value">{stats.registeredToday}</div>
            <div className="stat-label">Registered Today</div>
          </div>
        </div>

        <div className="stat-card">
          <div className="stat-icon purple">
            <Sparkles size={22} />
          </div>
          <div>
            <div className="stat-value">
              {stats.aiRegistrations} / {stats.manualRegistrations}
            </div>
            <div className="stat-label">AI vs Manual Registrations</div>
          </div>
        </div>

        <div className="stat-card">
          <div className="stat-icon amber">
            <FileCheck2 size={22} />
          </div>
          <div>
            <div className="stat-value">{stats.pendingPreAuthorizations}</div>
            <div className="stat-label">
              Pending Pre-Auth ({stats.approvedPreAuthorizations} Approved)
            </div>
          </div>
        </div>
      </div>

      {/* Quick Actions */}
      <div className="quick-actions-row">
        <Link to="/front-desk/register" className="quick-card">
          <div>
            <h3>Manual & AI Patient Registration</h3>
            <p className="muted">Register walk-ins manually or paste intake notes for AI extraction.</p>
          </div>
          <ArrowRight size={18} />
        </Link>
        <Link to="/front-desk/patients" className="quick-card">
          <div>
            <h3>Manage Patient Demographics</h3>
            <p className="muted">Search patient records, view full profiles, and update contact details.</p>
          </div>
          <ArrowRight size={18} />
        </Link>
        <Link to="/front-desk/pre-auth" className="quick-card">
          <div>
            <h3>Submit Pre-Authorization</h3>
            <p className="muted">Initiate insurance pre-authorization requests for upcoming procedures.</p>
          </div>
          <ArrowRight size={18} />
        </Link>
      </div>

      {/* Recent Patients & Pre-Authorizations */}
      <div className="two-col-grid">
        <div className="card">
          <div className="card-header">
            <h2>Recent Patient Registrations</h2>
            <Link to="/front-desk/patients" className="text-link">View all</Link>
          </div>
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Code</th>
                  <th>Patient</th>
                  <th>Age / Gender</th>
                  <th>Method</th>
                </tr>
              </thead>
              <tbody>
                {stats.recentPatients.map((p) => (
                  <tr key={p.id}>
                    <td><code>{p.patientCode}</code></td>
                    <td>
                      <div className="cell-title">{p.fullName}</div>
                      <div className="cell-sub">{p.phone}</div>
                    </td>
                    <td>{p.age} yrs · {p.gender}</td>
                    <td>
                      <span className={`pill ${p.registrationType === 'AI' ? 'pill-purple' : 'pill-teal'}`}>
                        {p.registrationType}
                      </span>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>

        <div className="card">
          <div className="card-header">
            <h2>Recent Pre-Authorizations</h2>
            <Link to="/front-desk/pre-auth" className="text-link">View all</Link>
          </div>
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Request</th>
                  <th>Patient & Procedure</th>
                  <th>Status</th>
                </tr>
              </thead>
              <tbody>
                {stats.recentPreAuthorizations.map((pa) => (
                  <tr key={pa.id}>
                    <td><code>{pa.requestCode}</code></td>
                    <td>
                      <div className="cell-title">{pa.patientName}</div>
                      <div className="cell-sub">{pa.procedureName}</div>
                    </td>
                    <td>
                      <span className={`pill pill-status-${pa.status.toLowerCase()}`}>
                        {pa.status}
                      </span>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      </div>
    </div>
  );
}
