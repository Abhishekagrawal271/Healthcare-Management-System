import { useEffect, useState } from 'react';
import {
  CalendarClock,
  CheckCircle2,
  FileCheck2,
  ShieldPlus,
  CalendarPlus,
  Pencil,
  X,
} from 'lucide-react';
import { appointmentsApi } from '../../api/client';
import { useAuth } from '../../context/AuthContext';

export default function PatientPortalPage() {
  const { user } = useAuth();
  const [portal, setPortal] = useState(null);
  const [bookForm, setBookForm] = useState({
    doctorName: 'Dr. Rajesh Verma',
    department: 'Medical',
    appointmentDate: new Date().toISOString().slice(0, 10),
    timeSlot: '10:30 AM',
    reason: '',
  });
  const [editingProfile, setEditingProfile] = useState(false);
  const [profileForm, setProfileForm] = useState({ phone: '', address: '', emergencyContact: '' });

  const [loading, setLoading] = useState(true);
  const [booking, setBooking] = useState(false);
  const [toast, setToast] = useState('');
  const [error, setError] = useState('');

  const loadPortal = async () => {
    setLoading(true);
    setError('');
    try {
      const data = await appointmentsApi.getPatientPortal();
      setPortal(data);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadPortal();
  }, []);

  const handleBookAppointment = async (e) => {
    e.preventDefault();
    setError('');
    setToast('');
    setBooking(true);
    try {
      const created = await appointmentsApi.create(bookForm);
      setToast(`Appointment ${created.appointmentCode} booked with ${created.doctorName}!`);
      setBookForm((prev) => ({ ...prev, reason: '' }));
      await loadPortal();
    } catch (err) {
      setError(err.message);
    } finally {
      setBooking(false);
    }
  };

  const handleCancelAppointment = async (id) => {
    setError('');
    try {
      const res = await appointmentsApi.cancel(id);
      setToast(res.message);
      await loadPortal();
    } catch (err) {
      setError(err.message);
    }
  };

  const openEditProfile = () => {
    if (!portal?.profile) return;
    setProfileForm({
      phone: portal.profile.phone || '',
      address: portal.profile.address || '',
      emergencyContact: portal.profile.emergencyContact || '',
    });
    setEditingProfile(true);
  };

  const handleSaveProfile = async (e) => {
    e.preventDefault();
    setError('');
    try {
      await appointmentsApi.updatePatientProfile(profileForm);
      setToast('Your contact details have been updated.');
      setEditingProfile(false);
      await loadPortal();
    } catch (err) {
      setError(err.message);
    }
  };

  if (loading && !portal) {
    return <div className="page"><div className="card">Loading Patient Portal...</div></div>;
  }

  const profile = portal?.profile;

  return (
    <div className="page">
      <div className="page-header">
        <div>
          <h1>Patient Portal · {profile?.fullName || user?.fullName}</h1>
          <p>View your profile, book doctor appointments, check prescriptions, and track pre-authorizations</p>
        </div>
        {profile && (
          <button type="button" className="btn btn-outline" onClick={openEditProfile}>
            <Pencil size={15} /> Update Contact Info
          </button>
        )}
      </div>

      {toast && <div className="alert alert-success">{toast}</div>}
      {error && <div className="alert alert-error">{error}</div>}

      {/* KPI Summary Cards */}
      <div className="stats-grid">
        <div className="stat-card">
          <div className="stat-icon teal"><CalendarClock size={22} /></div>
          <div>
            <div className="stat-value">{portal?.upcomingAppointmentsCount ?? 0}</div>
            <div className="stat-label">Upcoming Appointments</div>
          </div>
        </div>
        <div className="stat-card">
          <div className="stat-icon blue"><CheckCircle2 size={22} /></div>
          <div>
            <div className="stat-value">{portal?.completedVisitsCount ?? 0}</div>
            <div className="stat-label">Completed Visits</div>
          </div>
        </div>
        <div className="stat-card">
          <div className="stat-icon amber"><FileCheck2 size={22} /></div>
          <div>
            <div className="stat-value">{portal?.activePreAuthCount ?? 0}</div>
            <div className="stat-label">Pending Pre-Authorizations</div>
          </div>
        </div>
        <div className="stat-card">
          <div className="stat-icon purple"><ShieldPlus size={22} /></div>
          <div>
            <div className="stat-value" style={{ fontSize: '1.05rem' }}>
              {profile?.insuranceProvider || 'Self-Pay'}
            </div>
            <div className="stat-label">Policy: {profile?.insurancePolicyNumber || '—'}</div>
          </div>
        </div>
      </div>

      {/* My Profile + Book Appointment */}
      <div className="two-col-grid">
        <div className="card">
          <div className="card-header">
            <h2>My Demographic &amp; Insurance Profile</h2>
            {profile && <code>{profile.patientCode}</code>}
          </div>
          {profile ? (
            <div className="detail-grid">
              <div><span className="detail-label">Full Name</span><strong>{profile.fullName}</strong></div>
              <div><span className="detail-label">Age / Gender</span><span>{profile.age} yrs · {profile.gender}</span></div>
              <div><span className="detail-label">Blood Group</span><span>{profile.bloodGroup || '—'}</span></div>
              <div><span className="detail-label">Phone</span><span>{profile.phone}</span></div>
              <div><span className="detail-label">Email</span><span>{profile.email || '—'}</span></div>
              <div><span className="detail-label">Emergency Contact</span><span>{profile.emergencyContact || '—'}</span></div>
              <div className="form-span-2"><span className="detail-label">Address</span><span>{profile.address || '—'}</span></div>
            </div>
          ) : (
            <p className="muted">No patient demographic record linked yet.</p>
          )}
        </div>

        <form onSubmit={handleBookAppointment} className="card">
          <div className="card-header">
            <h2><CalendarPlus size={18} style={{ verticalAlign: 'middle', marginRight: 6 }} />Book an Appointment</h2>
          </div>
          <div className="form-grid">
            <div className="form-group">
              <label>Doctor *</label>
              <select
                value={bookForm.doctorName}
                onChange={(e) => setBookForm({ ...bookForm, doctorName: e.target.value })}
              >
                <option value="Dr. Rajesh Verma">Dr. Rajesh Verma (Medical)</option>
                <option value="Dr. Riya Mehta">Dr. Riya Mehta (Cardiology)</option>
              </select>
            </div>
            <div className="form-group">
              <label>Department</label>
              <select
                value={bookForm.department}
                onChange={(e) => setBookForm({ ...bookForm, department: e.target.value })}
              >
                <option value="Medical">Medical</option>
                <option value="Orthopedics">Orthopedics</option>
                <option value="Cardiology">Cardiology</option>
              </select>
            </div>
            <div className="form-group">
              <label>Date *</label>
              <input
                type="date"
                value={bookForm.appointmentDate}
                onChange={(e) => setBookForm({ ...bookForm, appointmentDate: e.target.value })}
                required
              />
            </div>
            <div className="form-group">
              <label>Preferred Time *</label>
              <select
                value={bookForm.timeSlot}
                onChange={(e) => setBookForm({ ...bookForm, timeSlot: e.target.value })}
              >
                {['10:00 AM', '10:30 AM', '11:30 AM', '02:00 PM', '04:30 PM'].map((t) => (
                  <option key={t} value={t}>{t}</option>
                ))}
              </select>
            </div>
            <div className="form-group form-span-2">
              <label>Reason for Visit *</label>
              <input
                type="text"
                value={bookForm.reason}
                onChange={(e) => setBookForm({ ...bookForm, reason: e.target.value })}
                placeholder="e.g., Routine health checkup or knee pain"
                required
              />
            </div>
          </div>
          <div className="form-actions">
            <button type="submit" className="btn btn-primary" disabled={booking}>
              {booking ? 'Booking...' : 'Book Appointment'}
            </button>
          </div>
        </form>
      </div>

      {/* My Appointments & Prescriptions */}
      <div className="card">
        <div className="card-header">
          <h2>My Appointments &amp; Prescriptions</h2>
        </div>
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Code</th>
                <th>Doctor &amp; Dept</th>
                <th>Date &amp; Time</th>
                <th>Reason &amp; Prescription</th>
                <th>Status</th>
                <th></th>
              </tr>
            </thead>
            <tbody>
              {(portal?.appointments || []).length === 0 ? (
                <tr><td colSpan={6} className="muted">No appointments booked yet.</td></tr>
              ) : (
                portal.appointments.map((apt) => (
                  <tr key={apt.id}>
                    <td><code>{apt.appointmentCode}</code></td>
                    <td>
                      <div className="cell-title">{apt.doctorName}</div>
                      <div className="cell-sub">{apt.department}</div>
                    </td>
                    <td>
                      <div>{apt.appointmentDate}</div>
                      <div className="cell-sub">{apt.timeSlot}</div>
                    </td>
                    <td>
                      <div className="cell-title">{apt.reason}</div>
                      {apt.doctorNotes && <div className="cell-sub">Notes: {apt.doctorNotes}</div>}
                      {apt.prescription && <div className="cell-sub"><strong>Rx:</strong> {apt.prescription}</div>}
                    </td>
                    <td>
                      <span
                        className={`pill ${
                          apt.status === 'Completed'
                            ? 'pill-status-approved'
                            : apt.status === 'Cancelled'
                            ? 'pill-status-denied'
                            : 'pill-status-pending'
                        }`}
                      >
                        {apt.status}
                      </span>
                    </td>
                    <td>
                      {apt.status === 'Scheduled' && (
                        <button
                          type="button"
                          className="btn btn-sm btn-outline"
                          style={{ color: '#b91c1c' }}
                          onClick={() => handleCancelAppointment(apt.id)}
                        >
                          Cancel
                        </button>
                      )}
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </div>

      {/* My Pre-Authorizations */}
      <div className="card">
        <div className="card-header">
          <h2>My Insurance Pre-Authorizations</h2>
        </div>
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Request</th>
                <th>Procedure &amp; Code</th>
                <th>Insurance</th>
                <th>Estimated Cost</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              {(portal?.preAuthorizations || []).length === 0 ? (
                <tr><td colSpan={5} className="muted">No pre-authorization requests on file.</td></tr>
              ) : (
                portal.preAuthorizations.map((pa) => (
                  <tr key={pa.id}>
                    <td><code>{pa.requestCode}</code></td>
                    <td>
                      <div className="cell-title">{pa.procedureName}</div>
                      <div className="cell-sub">ICD-10: {pa.diagnosisCode || '—'} · {pa.urgencyLevel}</div>
                    </td>
                    <td>{pa.insuranceProvider} ({pa.policyNumber})</td>
                    <td>₹{Number(pa.estimatedCost).toLocaleString('en-IN')}</td>
                    <td>
                      <span className={`pill pill-status-${pa.status.toLowerCase()}`}>{pa.status}</span>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </div>

      {/* Edit Contact Info Modal */}
      {editingProfile && (
        <div className="modal-backdrop" onClick={() => setEditingProfile(false)}>
          <div className="modal" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h2>Update My Contact Info</h2>
              <button className="btn-icon" onClick={() => setEditingProfile(false)}><X size={18} /></button>
            </div>
            <form onSubmit={handleSaveProfile}>
              <div className="form-grid">
                <div className="form-group form-span-2">
                  <label>Phone Number *</label>
                  <input
                    type="text"
                    value={profileForm.phone}
                    onChange={(e) => setProfileForm({ ...profileForm, phone: e.target.value })}
                    required
                  />
                </div>
                <div className="form-group form-span-2">
                  <label>Address</label>
                  <input
                    type="text"
                    value={profileForm.address}
                    onChange={(e) => setProfileForm({ ...profileForm, address: e.target.value })}
                  />
                </div>
                <div className="form-group form-span-2">
                  <label>Emergency Contact</label>
                  <input
                    type="text"
                    value={profileForm.emergencyContact}
                    onChange={(e) => setProfileForm({ ...profileForm, emergencyContact: e.target.value })}
                  />
                </div>
              </div>
              <div className="modal-footer">
                <button type="button" className="btn btn-outline" onClick={() => setEditingProfile(false)}>Cancel</button>
                <button type="submit" className="btn btn-primary">Save Changes</button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
