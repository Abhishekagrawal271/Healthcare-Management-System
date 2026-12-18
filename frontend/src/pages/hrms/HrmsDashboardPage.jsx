import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { Users, CalendarCheck, AlertCircle, Banknote, Clock } from 'lucide-react';
import { hrmsApi } from '../../api/client';
import { PAYROLL_LABELS, formatDecimalTime, getMonthLabel } from './hrmsUtils';

export default function HrmsDashboardPage() {
  const [data, setData] = useState(null);
  const [clock, setClock] = useState(() => new Date().toLocaleTimeString('en-IN', { hour12: false }));
  const [loading, setLoading] = useState(true);
  const [toast, setToast] = useState('');
  const [error, setError] = useState('');

  const loadDashboard = async () => {
    setLoading(true);
    setError('');
    try {
      const res = await hrmsApi.getDashboard('2026-11');
      setData(res);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadDashboard();
    const timer = setInterval(() => {
      setClock(new Date().toLocaleTimeString('en-IN', { hour12: false }));
    }, 1000);
    return () => clearInterval(timer);
  }, []);

  const handlePunch = async (action) => {
    try {
      const res = await hrmsApi.punch(action);
      setToast(res.message);
      await loadDashboard();
    } catch (err) {
      setError(err.message);
    }
  };

  if (loading && !data) {
    return <div className="page"><div className="card">Loading HRMS Dashboard...</div></div>;
  }

  if (error && !data) {
    return <div className="page"><div className="alert alert-error">{error}</div></div>;
  }

  const myAtt = data?.myTodayAttendance;
  const punchedIn = myAtt && myAtt.inTime != null;
  const punchedOut = myAtt && myAtt.isManual && myAtt.outTime != null && myAtt.hoursWorked !== 9;

  return (
    <div className="page">
      <div className="page-header">
        <div>
          <h1>
            HRMS Dashboard{' '}
            <span className="muted" style={{ fontWeight: 400, fontSize: '0.95rem' }}>
              · {new Date(`${data.referenceDate}T00:00:00`).toDateString()}
            </span>
          </h1>
          <p>Workforce attendance, leave approvals, and monthly payroll overview</p>
        </div>
      </div>

      {toast && <div className="alert alert-success">{toast}</div>}
      {error && <div className="alert alert-error">{error}</div>}

      {/* KPI Cards */}
      <div className="stats-grid">
        <div className="stat-card">
          <div className="stat-icon teal"><Users size={22} /></div>
          <div>
            <div className="stat-value">{data.presentToday}/{data.totalEmployees}</div>
            <div className="stat-label">Present today · {data.lateToday} late arrivals</div>
          </div>
        </div>

        <div className="stat-card">
          <div className="stat-icon blue"><CalendarCheck size={22} /></div>
          <div>
            <div className="stat-value">{data.onLeaveToday}</div>
            <div className="stat-label">On leave · {data.pendingLeaves} requests pending</div>
          </div>
        </div>

        <div className="stat-card">
          <div className="stat-icon amber"><AlertCircle size={22} /></div>
          <div>
            <div className="stat-value" style={{ color: '#b42323' }}>{data.absentToday}</div>
            <div className="stat-label">Absent (uninformed)</div>
          </div>
        </div>

        <div className="stat-card">
          <div className="stat-icon purple"><Banknote size={22} /></div>
          <div>
            <div className="stat-value" style={{ fontSize: '1.15rem' }}>
              {PAYROLL_LABELS[data.payrollStatus] || data.payrollStatus}
            </div>
            <div className="stat-label">
              Payroll – {getMonthLabel(data.payrollMonth)} ·{' '}
              <Link to="/admin/hrms/payroll" className="text-link">Open payroll →</Link>
            </div>
          </div>
        </div>
      </div>

      {/* Department Attendance & Punch Clock */}
      <div className="two-col-grid">
        <div className="card">
          <div className="card-header">
            <h2>Department Attendance Today</h2>
          </div>
          <div className="dept-bars">
            {data.departmentStats.map((d) => {
              const pct = d.totalCount > 0 ? (d.presentCount / d.totalCount) * 100 : 0;
              return (
                <div key={d.department} className="dept-bar-item">
                  <div className="dept-bar-top">
                    <span>{d.department}</span>
                    <span className="muted">{d.presentCount}/{d.totalCount}</span>
                  </div>
                  <div className="progress-track">
                    <div className="progress-fill" style={{ width: `${pct}%` }} />
                  </div>
                </div>
              );
            })}
          </div>
        </div>

        <div className="card punch-card">
          <div className="card-header">
            <h2>My Attendance · {data.myEmployee?.fullName || 'Staff'}</h2>
            <Clock size={18} className="muted" />
          </div>
          <div className="punch-clock">{clock}</div>
          <p className="muted" style={{ marginBottom: 14 }}>
            {punchedIn
              ? `In ${formatDecimalTime(myAtt.inTime)}${punchedOut ? ` · Out ${formatDecimalTime(myAtt.outTime)}` : ''}`
              : 'Not punched in yet'}
          </p>
          <div className="punch-actions">
            <button type="button" className="btn btn-primary" onClick={() => handlePunch('in')}>
              Punch In
            </button>
            <button type="button" className="btn btn-outline" onClick={() => handlePunch('out')}>
              Punch Out
            </button>
          </div>
          <p className="muted" style={{ fontSize: '0.78rem', marginTop: 12 }}>
            Updates today&apos;s attendance record directly in SQL Server.
          </p>
        </div>
      </div>

      {/* Needs Attention Today */}
      <div className="card">
        <div className="card-header">
          <h2>Needs Attention Today</h2>
          <Link to="/admin/hrms/attendance" className="text-link">Open attendance grid</Link>
        </div>
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Employee</th>
                <th>Department</th>
                <th>Shift</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              {data.attentionList.length === 0 ? (
                <tr><td colSpan={4} className="muted">All clear today.</td></tr>
              ) : (
                data.attentionList.map((item) => (
                  <tr key={item.empCode}>
                    <td><strong>{item.employeeName}</strong> <span className="muted">({item.empCode})</span></td>
                    <td>{item.department}</td>
                    <td>{item.shift}</td>
                    <td>
                      <span className={`pill ${item.severity === 'bad' ? 'pill-status-denied' : 'pill-status-pending'}`}>
                        {item.statusLabel}
                      </span>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}
