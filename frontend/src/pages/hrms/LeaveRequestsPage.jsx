import { useEffect, useState } from 'react';
import { CalendarPlus, Check, X } from 'lucide-react';
import { hrmsApi } from '../../api/client';
import { useAuth } from '../../context/AuthContext';

export default function LeaveRequestsPage() {
  const { user } = useAuth();
  const isAdmin = user?.role === 'Admin';

  const [leaves, setLeaves] = useState([]);
  const [employees, setEmployees] = useState([]);
  const [showModal, setShowModal] = useState(false);
  const [form, setForm] = useState({
    employeeId: '',
    leaveType: 'Casual',
    fromDate: '2026-12-10',
    toDate: '2026-12-10',
    reason: '',
  });
  const [loading, setLoading] = useState(true);
  const [toast, setToast] = useState('');
  const [error, setError] = useState('');

  const loadData = async () => {
    setLoading(true);
    setError('');
    try {
      const [leaveList, empList] = await Promise.all([
        hrmsApi.getLeaves(),
        hrmsApi.getEmployees(),
      ]);
      setLeaves(leaveList);
      setEmployees(empList);
      if (empList.length && !form.employeeId) {
        setForm((prev) => ({ ...prev, employeeId: String(empList[0].id) }));
      }
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, []);

  const handleDecision = async (id, approve) => {
    setError('');
    try {
      const updated = await hrmsApi.decideLeave(id, approve);
      setToast(`Leave ${updated.status.toLowerCase()} for ${updated.employeeName}.`);
      await loadData();
    } catch (err) {
      setError(err.message);
    }
  };

  const handleApplyLeave = async (e) => {
    e.preventDefault();
    setError('');
    try {
      const created = await hrmsApi.createLeave({
        employeeId: Number(form.employeeId),
        leaveType: form.leaveType,
        fromDate: form.fromDate,
        toDate: form.toDate,
        reason: form.reason,
      });
      setToast(`Leave request submitted for ${created.employeeName}.`);
      setShowModal(false);
      setForm((prev) => ({ ...prev, reason: '' }));
      await loadData();
    } catch (err) {
      setError(err.message);
    }
  };

  return (
    <div className="page">
      <div className="page-header">
        <div>
          <h1>Leave Requests</h1>
          <p>Review, apply, and approve staff leave requests synced directly with attendance &amp; payroll</p>
        </div>
        <button type="button" className="btn btn-primary" onClick={() => setShowModal(true)}>
          <CalendarPlus size={16} /> Apply Leave
        </button>
      </div>

      {toast && <div className="alert alert-success">{toast}</div>}
      {error && <div className="alert alert-error">{error}</div>}

      <div className="card">
        {loading ? (
          <p className="muted">Loading leave requests...</p>
        ) : (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Employee</th>
                  <th>Leave Type</th>
                  <th>From</th>
                  <th>To</th>
                  <th>Reason</th>
                  <th>Status</th>
                  {isAdmin && <th>Actions</th>}
                </tr>
              </thead>
              <tbody>
                {leaves.map((l) => (
                  <tr key={l.id}>
                    <td>
                      <div className="cell-title">{l.employeeName}</div>
                      <div className="cell-sub">{l.empCode} · {l.department}</div>
                    </td>
                    <td>{l.leaveType}</td>
                    <td>{l.fromDate}</td>
                    <td>{l.toDate}</td>
                    <td>{l.reason}</td>
                    <td>
                      <span
                        className={`pill ${
                          l.status === 'Approved'
                            ? 'pill-status-approved'
                            : l.status === 'Rejected'
                            ? 'pill-status-denied'
                            : 'pill-status-pending'
                        }`}
                      >
                        {l.status}
                      </span>
                    </td>
                    {isAdmin && (
                      <td>
                        {l.status === 'Pending' && (
                          <div className="row-actions">
                            <button
                              type="button"
                              className="btn btn-sm btn-primary"
                              onClick={() => handleDecision(l.id, true)}
                            >
                              <Check size={14} /> Approve
                            </button>
                            <button
                              type="button"
                              className="btn btn-sm btn-outline"
                              style={{ color: '#b91c1c' }}
                              onClick={() => handleDecision(l.id, false)}
                            >
                              <X size={14} /> Reject
                            </button>
                          </div>
                        )}
                      </td>
                    )}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}

        <p className="muted" style={{ marginTop: 14, fontSize: '0.84rem' }}>
          Approving writes <strong>L</strong> (paid leave) or <strong>A</strong> (unpaid → loss of pay) onto the attendance grid, which flows straight into monthly payroll.
        </p>
      </div>

      {/* Apply Leave Modal */}
      {showModal && (
        <div className="modal-backdrop" onClick={() => setShowModal(false)}>
          <div className="modal" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h2>Apply for Leave</h2>
              <button className="btn-icon" onClick={() => setShowModal(false)}><X size={18} /></button>
            </div>
            <form onSubmit={handleApplyLeave}>
              <div className="form-grid">
                <div className="form-group form-span-2">
                  <label>Employee *</label>
                  <select
                    value={form.employeeId}
                    onChange={(e) => setForm({ ...form, employeeId: e.target.value })}
                    required
                  >
                    {employees.map((emp) => (
                      <option key={emp.id} value={emp.id}>
                        {emp.empCode} — {emp.fullName} ({emp.department})
                      </option>
                    ))}
                  </select>
                </div>

                <div className="form-group">
                  <label>Leave Type *</label>
                  <select
                    value={form.leaveType}
                    onChange={(e) => setForm({ ...form, leaveType: e.target.value })}
                  >
                    <option value="Casual">Casual</option>
                    <option value="Sick">Sick</option>
                    <option value="Earned">Earned</option>
                    <option value="Unpaid">Unpaid</option>
                  </select>
                </div>

                <div className="form-group">
                  <label>From Date *</label>
                  <input
                    type="date"
                    value={form.fromDate}
                    onChange={(e) => setForm({ ...form, fromDate: e.target.value })}
                    required
                  />
                </div>

                <div className="form-group">
                  <label>To Date *</label>
                  <input
                    type="date"
                    value={form.toDate}
                    onChange={(e) => setForm({ ...form, toDate: e.target.value })}
                    required
                  />
                </div>

                <div className="form-group form-span-2">
                  <label>Reason *</label>
                  <input
                    type="text"
                    value={form.reason}
                    onChange={(e) => setForm({ ...form, reason: e.target.value })}
                    placeholder="e.g., Medical checkup or family event"
                    required
                  />
                </div>
              </div>
              <div className="modal-footer">
                <button type="button" className="btn btn-outline" onClick={() => setShowModal(false)}>Cancel</button>
                <button type="submit" className="btn btn-primary">Submit Request</button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
