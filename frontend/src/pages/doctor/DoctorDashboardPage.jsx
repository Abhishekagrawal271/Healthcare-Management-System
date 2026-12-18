import { useEffect, useState } from 'react';
import {
  CalendarClock,
  CheckCircle2,
  FileCheck2,
  Users,
  Stethoscope,
  Check,
  X,
  Search,
  Eye,
  CalendarPlus,
} from 'lucide-react';
import { appointmentsApi, patientsApi, preAuthApi } from '../../api/client';
import { useAuth } from '../../context/AuthContext';

export default function DoctorDashboardPage() {
  const { user } = useAuth();
  const [data, setData] = useState(null);
  const [patients, setPatients] = useState([]);
  const [search, setSearch] = useState('');
  const [aptFilter, setAptFilter] = useState('All');

  const [consulting, setConsulting] = useState(null);
  const [consultForm, setConsultForm] = useState({ status: 'Completed', doctorNotes: '', prescription: '' });
  const [viewingPatient, setViewingPatient] = useState(null);
  const [showBookModal, setShowBookModal] = useState(false);
  const [bookForm, setBookForm] = useState({
    patientId: '',
    doctorName: user?.fullName || 'Dr. Rajesh Verma',
    department: 'Medical',
    appointmentDate: new Date().toISOString().slice(0, 10),
    timeSlot: '11:00 AM',
    reason: '',
  });

  const [loading, setLoading] = useState(true);
  const [toast, setToast] = useState('');
  const [error, setError] = useState('');

  const loadAll = async (term = search) => {
    setLoading(true);
    setError('');
    try {
      const [dash, patientList] = await Promise.all([
        appointmentsApi.getDoctorDashboard(),
        patientsApi.getAll(term),
      ]);
      setData(dash);
      setPatients(patientList);
      if (patientList.length && !bookForm.patientId) {
        setBookForm((prev) => ({ ...prev, patientId: String(patientList[0].id) }));
      }
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadAll('');
  }, []);

  const openConsultModal = (apt) => {
    setConsulting(apt);
    setConsultForm({
      status: apt.status === 'Scheduled' ? 'Completed' : apt.status,
      doctorNotes: apt.doctorNotes || '',
      prescription: apt.prescription || '',
    });
  };

  const handleSaveConsult = async (e) => {
    e.preventDefault();
    if (!consulting) return;
    setError('');
    try {
      await appointmentsApi.consult(consulting.id, consultForm);
      setToast(`Consultation updated for ${consulting.patientName} (${consulting.appointmentCode}).`);
      setConsulting(null);
      await loadAll();
    } catch (err) {
      setError(err.message);
    }
  };

  const handlePreAuthDecision = async (id, approve) => {
    setError('');
    try {
      const res = await preAuthApi.decide(id, approve);
      setToast(`Pre-Authorization ${res.requestCode} marked as ${res.status}.`);
      await loadAll();
    } catch (err) {
      setError(err.message);
    }
  };

  const handleScheduleFollowUp = async (e) => {
    e.preventDefault();
    setError('');
    setToast('');
    const selectedPatientId = Number(bookForm.patientId || patients[0]?.id);
    if (!selectedPatientId) {
      setError('Please select a patient first.');
      return;
    }
    try {
      const created = await appointmentsApi.create({
        ...bookForm,
        patientId: selectedPatientId,
      });
      setToast(`Appointment ${created.appointmentCode} scheduled for ${created.patientName}.`);
      setShowBookModal(false);
      setBookForm((prev) => ({ ...prev, reason: '' }));
      await loadAll();
    } catch (err) {
      setError(err.message);
    }
  };

  if (loading && !data) {
    return <div className="page"><div className="card">Loading Doctor Dashboard...</div></div>;
  }

  const filteredAppointments = (data?.appointments || []).filter(
    (a) => aptFilter === 'All' || a.status === aptFilter
  );

  return (
    <div className="page">
      <div className="page-header">
        <div>
          <h1>Doctor Dashboard · {user?.fullName}</h1>
          <p>Manage patient consultations, prescriptions, and pre-authorization clinical reviews</p>
        </div>
        <button type="button" className="btn btn-primary" onClick={() => setShowBookModal(true)}>
          <CalendarPlus size={16} /> Schedule Follow-Up
        </button>
      </div>

      {toast && <div className="alert alert-success">{toast}</div>}
      {error && <div className="alert alert-error">{error}</div>}

      {/* KPI Cards */}
      <div className="stats-grid">
        <div className="stat-card">
          <div className="stat-icon teal"><CalendarClock size={22} /></div>
          <div>
            <div className="stat-value">{data?.scheduledCount ?? 0}</div>
            <div className="stat-label">Scheduled Appointments</div>
          </div>
        </div>
        <div className="stat-card">
          <div className="stat-icon blue"><CheckCircle2 size={22} /></div>
          <div>
            <div className="stat-value">{data?.completedCount ?? 0}</div>
            <div className="stat-label">Completed Consultations</div>
          </div>
        </div>
        <div className="stat-card">
          <div className="stat-icon amber"><FileCheck2 size={22} /></div>
          <div>
            <div className="stat-value">{data?.pendingPreAuthCount ?? 0}</div>
            <div className="stat-label">Pending Pre-Auth Reviews</div>
          </div>
        </div>
        <div className="stat-card">
          <div className="stat-icon purple"><Users size={22} /></div>
          <div>
            <div className="stat-value">{data?.totalPatientsCount ?? 0}</div>
            <div className="stat-label">Registered Patients</div>
          </div>
        </div>
      </div>

      {/* Appointments & Consultation Queue */}
      <div className="card">
        <div className="card-header">
          <h2>Appointments &amp; Consultation Queue</h2>
          <div className="filter-pills">
            {['All', 'Scheduled', 'Completed', 'Cancelled'].map((st) => (
              <button
                key={st}
                type="button"
                className={`chip-btn ${aptFilter === st ? 'active' : ''}`}
                onClick={() => setAptFilter(st)}
              >
                {st}
              </button>
            ))}
          </div>
        </div>

        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Code</th>
                <th>Patient</th>
                <th>Date &amp; Slot</th>
                <th>Reason &amp; Notes</th>
                <th>Status</th>
                <th>Action</th>
              </tr>
            </thead>
            <tbody>
              {filteredAppointments.length === 0 ? (
                <tr><td colSpan={6} className="muted">No appointments found.</td></tr>
              ) : (
                filteredAppointments.map((apt) => (
                  <tr key={apt.id}>
                    <td><code>{apt.appointmentCode}</code></td>
                    <td>
                      <div className="cell-title">{apt.patientName}</div>
                      <div className="cell-sub">{apt.patientCode} · {apt.patientAge} yrs · {apt.patientGender}</div>
                    </td>
                    <td>
                      <div>{apt.appointmentDate}</div>
                      <div className="cell-sub">{apt.timeSlot}</div>
                    </td>
                    <td>
                      <div className="cell-title">{apt.reason}</div>
                      {apt.prescription && <div className="cell-sub">Rx: {apt.prescription}</div>}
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
                      <button
                        type="button"
                        className="btn btn-sm btn-primary"
                        onClick={() => openConsultModal(apt)}
                      >
                        <Stethoscope size={14} /> Consult
                      </button>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </div>

      {/* Pre-Authorization Review + Patient Directory */}
      <div className="two-col-grid">
        <div className="card">
          <div className="card-header">
            <h2>Pre-Authorization Clinical Review</h2>
          </div>
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Request</th>
                  <th>Patient &amp; Procedure</th>
                  <th>Status</th>
                  <th>Review</th>
                </tr>
              </thead>
              <tbody>
                {(data?.preAuthorizations || []).map((pa) => (
                  <tr key={pa.id}>
                    <td><code>{pa.requestCode}</code></td>
                    <td>
                      <div className="cell-title">{pa.patientName}</div>
                      <div className="cell-sub">{pa.procedureName} · {pa.urgencyLevel}</div>
                    </td>
                    <td>
                      <span className={`pill pill-status-${pa.status.toLowerCase()}`}>{pa.status}</span>
                    </td>
                    <td>
                      {pa.status === 'Pending' && (
                        <div className="row-actions">
                          <button
                            type="button"
                            className="btn btn-sm btn-primary"
                            onClick={() => handlePreAuthDecision(pa.id, true)}
                          >
                            <Check size={14} /> Approve
                          </button>
                          <button
                            type="button"
                            className="btn btn-sm btn-outline"
                            style={{ color: '#b91c1c' }}
                            onClick={() => handlePreAuthDecision(pa.id, false)}
                          >
                            <X size={14} /> Deny
                          </button>
                        </div>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>

        <div className="card">
          <div className="card-header">
            <h2>Patient Records</h2>
          </div>
          <form
            onSubmit={(e) => {
              e.preventDefault();
              loadAll(search);
            }}
            className="search-bar"
          >
            <div className="input-with-icon search-input-wrap">
              <Search size={16} />
              <input
                type="text"
                value={search}
                onChange={(e) => setSearch(e.target.value)}
                placeholder="Search patient name or code..."
              />
            </div>
            <button type="submit" className="btn btn-outline">Search</button>
          </form>

          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Code</th>
                  <th>Patient</th>
                  <th>Blood</th>
                  <th></th>
                </tr>
              </thead>
              <tbody>
                {patients.map((p) => (
                  <tr key={p.id}>
                    <td><code>{p.patientCode}</code></td>
                    <td>
                      <div className="cell-title">{p.fullName}</div>
                      <div className="cell-sub">{p.age} yrs · {p.gender} · {p.phone}</div>
                    </td>
                    <td>{p.bloodGroup || '—'}</td>
                    <td>
                      <button type="button" className="btn-icon" onClick={() => setViewingPatient(p)}>
                        <Eye size={15} />
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      </div>

      {/* Consult / Prescription Modal */}
      {consulting && (
        <div className="modal-backdrop" onClick={() => setConsulting(null)}>
          <div className="modal" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h2>Consultation · {consulting.patientName} ({consulting.appointmentCode})</h2>
              <button className="btn-icon" onClick={() => setConsulting(null)}><X size={18} /></button>
            </div>
            <form onSubmit={handleSaveConsult}>
              <div className="form-grid">
                <div className="form-group form-span-2">
                  <label>Visit Status</label>
                  <select
                    value={consultForm.status}
                    onChange={(e) => setConsultForm({ ...consultForm, status: e.target.value })}
                  >
                    <option value="Completed">Completed</option>
                    <option value="Scheduled">Scheduled</option>
                    <option value="Cancelled">Cancelled</option>
                  </select>
                </div>
                <div className="form-group form-span-2">
                  <label>Clinical Notes / Diagnosis</label>
                  <textarea
                    rows={3}
                    value={consultForm.doctorNotes}
                    onChange={(e) => setConsultForm({ ...consultForm, doctorNotes: e.target.value })}
                    placeholder="Observations, diagnosis, and follow-up advice..."
                  />
                </div>
                <div className="form-group form-span-2">
                  <label>Prescription (Rx)</label>
                  <textarea
                    rows={3}
                    value={consultForm.prescription}
                    onChange={(e) => setConsultForm({ ...consultForm, prescription: e.target.value })}
                    placeholder="e.g., Tab. Paracetamol 500mg BD x 5 days"
                  />
                </div>
              </div>
              <div className="modal-footer">
                <button type="button" className="btn btn-outline" onClick={() => setConsulting(null)}>Cancel</button>
                <button type="submit" className="btn btn-primary">Save Consultation</button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* Schedule Follow-up Modal */}
      {showBookModal && (
        <div className="modal-backdrop" onClick={() => setShowBookModal(false)}>
          <div className="modal" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h2>Schedule Appointment</h2>
              <button className="btn-icon" onClick={() => setShowBookModal(false)}><X size={18} /></button>
            </div>
            <form onSubmit={handleScheduleFollowUp}>
              <div className="form-grid">
                <div className="form-group form-span-2">
                  <label>Patient *</label>
                  <select
                    value={bookForm.patientId}
                    onChange={(e) => setBookForm({ ...bookForm, patientId: e.target.value })}
                    required
                  >
                    {patients.map((p) => (
                      <option key={p.id} value={p.id}>{p.patientCode} — {p.fullName}</option>
                    ))}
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
                  <label>Time Slot *</label>
                  <select
                    value={bookForm.timeSlot}
                    onChange={(e) => setBookForm({ ...bookForm, timeSlot: e.target.value })}
                  >
                    {['10:00 AM', '11:00 AM', '12:30 PM', '03:00 PM', '04:30 PM'].map((t) => (
                      <option key={t} value={t}>{t}</option>
                    ))}
                  </select>
                </div>
                <div className="form-group form-span-2">
                  <label>Reason *</label>
                  <input
                    type="text"
                    value={bookForm.reason}
                    onChange={(e) => setBookForm({ ...bookForm, reason: e.target.value })}
                    placeholder="e.g., Follow-up checkup"
                    required
                  />
                </div>
              </div>
              <div className="modal-footer">
                <button type="button" className="btn btn-outline" onClick={() => setShowBookModal(false)}>Cancel</button>
                <button type="submit" className="btn btn-primary">Schedule</button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* Patient Profile Modal */}
      {viewingPatient && (
        <div className="modal-backdrop" onClick={() => setViewingPatient(null)}>
          <div className="modal" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h2>Patient Record — {viewingPatient.patientCode}</h2>
              <button className="btn-icon" onClick={() => setViewingPatient(null)}><X size={18} /></button>
            </div>
            <div className="detail-grid">
              <div><span className="detail-label">Name</span><strong>{viewingPatient.fullName}</strong></div>
              <div><span className="detail-label">Age / Gender</span><span>{viewingPatient.age} yrs · {viewingPatient.gender}</span></div>
              <div><span className="detail-label">Blood Group</span><span>{viewingPatient.bloodGroup || '—'}</span></div>
              <div><span className="detail-label">Phone</span><span>{viewingPatient.phone}</span></div>
              <div className="form-span-2"><span className="detail-label">Emergency Contact</span><span>{viewingPatient.emergencyContact || '—'}</span></div>
              <div className="form-span-2"><span className="detail-label">Address</span><span>{viewingPatient.address || '—'}</span></div>
              <div><span className="detail-label">Insurance</span><span>{viewingPatient.insuranceProvider || '—'}</span></div>
              <div><span className="detail-label">Policy #</span><span>{viewingPatient.insurancePolicyNumber || '—'}</span></div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
