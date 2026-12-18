import { useEffect, useState } from 'react';
import { FileCheck2, Send } from 'lucide-react';
import { patientsApi, preAuthApi } from '../../api/client';

const INITIAL_PREAUTH_FORM = {
  patientId: '',
  insuranceProvider: '',
  policyNumber: '',
  procedureName: '',
  diagnosisCode: '',
  estimatedCost: '',
  urgencyLevel: 'Routine',
  clinicalNotes: '',
};

export default function PreAuthorizationPage() {
  const [patients, setPatients] = useState([]);
  const [requests, setRequests] = useState([]);
  const [statusFilter, setStatusFilter] = useState('All');
  const [form, setForm] = useState(INITIAL_PREAUTH_FORM);
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');

  const loadData = async (filter = statusFilter) => {
    setLoading(true);
    setError('');
    try {
      const [patientsList, preAuthList] = await Promise.all([
        patientsApi.getAll(),
        preAuthApi.getAll(filter),
      ]);
      setPatients(patientsList);
      setRequests(preAuthList);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData('All');
  }, []);

  const handlePatientSelect = (e) => {
    const selectedId = e.target.value;
    const match = patients.find((p) => String(p.id) === selectedId);
    setForm({
      ...form,
      patientId: selectedId,
      insuranceProvider: match?.insuranceProvider || '',
      policyNumber: match?.insurancePolicyNumber || '',
    });
  };

  const handleFilterChange = (nextStatus) => {
    setStatusFilter(nextStatus);
    loadData(nextStatus);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    setSubmitting(true);

    try {
      const created = await preAuthApi.create({
        patientId: Number(form.patientId),
        insuranceProvider: form.insuranceProvider,
        policyNumber: form.policyNumber,
        procedureName: form.procedureName,
        diagnosisCode: form.diagnosisCode,
        estimatedCost: Number(form.estimatedCost) || 0,
        urgencyLevel: form.urgencyLevel,
        clinicalNotes: form.clinicalNotes,
      });

      setSuccess(`Pre-Authorization ${created.requestCode} submitted for ${created.patientName}!`);
      setForm(INITIAL_PREAUTH_FORM);
      await loadData(statusFilter);
    } catch (err) {
      setError(err.message);
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="page">
      <div className="page-header">
        <div>
          <h1>Patient Pre-Authorization</h1>
          <p>Initiate insurance pre-authorization requests and track submitted cases</p>
        </div>
      </div>

      {error && <div className="alert alert-error">{error}</div>}
      {success && <div className="alert alert-success">{success}</div>}

      <div className="preauth-layout">
        {/* Initiate Pre-Auth Form */}
        <form onSubmit={handleSubmit} className="card">
          <div className="card-header">
            <h2>
              <FileCheck2 size={18} style={{ verticalAlign: 'middle', marginRight: 8 }} />
              Initiate Pre-Authorization
            </h2>
          </div>

          <div className="form-grid">
            <div className="form-group form-span-2">
              <label>Select Patient *</label>
              <select value={form.patientId} onChange={handlePatientSelect} required>
                <option value="">-- Choose a registered patient --</option>
                {patients.map((p) => (
                  <option key={p.id} value={p.id}>
                    {p.patientCode} — {p.fullName} ({p.insuranceProvider || 'No Insurance'})
                  </option>
                ))}
              </select>
            </div>

            <div className="form-group">
              <label>Insurance Provider *</label>
              <input
                type="text"
                value={form.insuranceProvider}
                onChange={(e) => setForm({ ...form, insuranceProvider: e.target.value })}
                placeholder="e.g., Star Health Insurance"
                required
              />
            </div>

            <div className="form-group">
              <label>Policy Number *</label>
              <input
                type="text"
                value={form.policyNumber}
                onChange={(e) => setForm({ ...form, policyNumber: e.target.value })}
                placeholder="e.g., STAR-884920"
                required
              />
            </div>

            <div className="form-group">
              <label>Procedure / Service Name *</label>
              <input
                type="text"
                value={form.procedureName}
                onChange={(e) => setForm({ ...form, procedureName: e.target.value })}
                placeholder="e.g., Lumbar Spine MRI"
                required
              />
            </div>

            <div className="form-group">
              <label>Diagnosis / ICD-10 Code</label>
              <input
                type="text"
                value={form.diagnosisCode}
                onChange={(e) => setForm({ ...form, diagnosisCode: e.target.value })}
                placeholder="e.g., M54.5"
              />
            </div>

            <div className="form-group">
              <label>Estimated Cost ($)</label>
              <input
                type="number"
                min="0"
                step="0.01"
                value={form.estimatedCost}
                onChange={(e) => setForm({ ...form, estimatedCost: e.target.value })}
                placeholder="e.g., 1500"
              />
            </div>

            <div className="form-group">
              <label>Urgency Level</label>
              <select
                value={form.urgencyLevel}
                onChange={(e) => setForm({ ...form, urgencyLevel: e.target.value })}
              >
                <option value="Routine">Routine</option>
                <option value="Urgent">Urgent</option>
                <option value="Emergency">Emergency</option>
              </select>
            </div>

            <div className="form-group form-span-2">
              <label>Clinical Justification / Notes</label>
              <textarea
                rows={3}
                value={form.clinicalNotes}
                onChange={(e) => setForm({ ...form, clinicalNotes: e.target.value })}
                placeholder="Briefly describe symptoms, referring physician notes, or medical necessity..."
              />
            </div>
          </div>

          <div className="form-actions">
            <button type="submit" className="btn btn-primary" disabled={submitting}>
              <Send size={16} />
              {submitting ? 'Submitting Request...' : 'Submit Pre-Authorization'}
            </button>
          </div>
        </form>

        {/* Submitted Pre-Authorizations List */}
        <div className="card">
          <div className="card-header">
            <h2>Submitted Requests</h2>
            <div className="filter-pills">
              {['All', 'Pending', 'Approved', 'Denied'].map((st) => (
                <button
                  key={st}
                  type="button"
                  className={`chip-btn ${statusFilter === st ? 'active' : ''}`}
                  onClick={() => handleFilterChange(st)}
                >
                  {st}
                </button>
              ))}
            </div>
          </div>

          {loading ? (
            <p className="muted">Loading pre-authorization requests...</p>
          ) : requests.length === 0 ? (
            <p className="muted">No pre-authorization requests found for this filter.</p>
          ) : (
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Request</th>
                    <th>Patient</th>
                    <th>Procedure & Insurance</th>
                    <th>Cost / Urgency</th>
                    <th>Status</th>
                  </tr>
                </thead>
                <tbody>
                  {requests.map((pa) => (
                    <tr key={pa.id}>
                      <td><code>{pa.requestCode}</code></td>
                      <td>
                        <div className="cell-title">{pa.patientName}</div>
                        <div className="cell-sub">{pa.patientCode}</div>
                      </td>
                      <td>
                        <div className="cell-title">{pa.procedureName}</div>
                        <div className="cell-sub">
                          {pa.insuranceProvider} ({pa.policyNumber})
                        </div>
                      </td>
                      <td>
                        <div>${Number(pa.estimatedCost).toLocaleString()}</div>
                        <div className="cell-sub">{pa.urgencyLevel}</div>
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
          )}
        </div>
      </div>
    </div>
  );
}
