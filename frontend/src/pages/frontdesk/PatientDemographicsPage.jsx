import { useEffect, useState } from 'react';
import { Search, Eye, Pencil, X, Save } from 'lucide-react';
import { patientsApi } from '../../api/client';
import PatientFormFields from '../../components/PatientFormFields';

export default function PatientDemographicsPage() {
  const [patients, setPatients] = useState([]);
  const [search, setSearch] = useState('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');

  const [viewingPatient, setViewingPatient] = useState(null);
  const [editingPatient, setEditingPatient] = useState(null);
  const [editForm, setEditForm] = useState(null);
  const [saving, setSaving] = useState(false);

  const loadPatients = async (term = '') => {
    setLoading(true);
    setError('');
    try {
      const data = await patientsApi.getAll(term);
      setPatients(data);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadPatients();
  }, []);

  const handleSearch = (e) => {
    e.preventDefault();
    loadPatients(search);
  };

  const openEditModal = (patient) => {
    setEditingPatient(patient);
    setEditForm({
      fullName: patient.fullName || '',
      dateOfBirth: patient.dateOfBirth ? patient.dateOfBirth.slice(0, 10) : '',
      age: String(patient.age ?? ''),
      gender: patient.gender || 'Female',
      phone: patient.phone || '',
      email: patient.email || '',
      address: patient.address || '',
      emergencyContact: patient.emergencyContact || '',
      bloodGroup: patient.bloodGroup || '',
      insuranceProvider: patient.insuranceProvider || '',
      insurancePolicyNumber: patient.insurancePolicyNumber || '',
    });
    setSuccess('');
  };

  const handleUpdate = async (e) => {
    e.preventDefault();
    if (!editingPatient) return;

    setSaving(true);
    setError('');
    try {
      await patientsApi.update(editingPatient.id, {
        ...editForm,
        dateOfBirth: editForm.dateOfBirth ? editForm.dateOfBirth : null,
        age: Number(editForm.age) || 0,
      });
      setSuccess(`Updated demographics for ${editForm.fullName}.`);
      setEditingPatient(null);
      setEditForm(null);
      await loadPatients(search);
    } catch (err) {
      setError(err.message);
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="page">
      <div className="page-header">
        <div>
          <h1>Patient Demographics</h1>
          <p>View, search, and manage demographic records for registered patients</p>
        </div>
      </div>

      {error && <div className="alert alert-error">{error}</div>}
      {success && <div className="alert alert-success">{success}</div>}

      <div className="card">
        <form onSubmit={handleSearch} className="search-bar">
          <div className="input-with-icon search-input-wrap">
            <Search size={16} />
            <input
              type="text"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              placeholder="Search by patient name, code (PAT-1001), phone, or email..."
            />
          </div>
          <button type="submit" className="btn btn-primary">Search</button>
          {search && (
            <button
              type="button"
              className="btn btn-outline"
              onClick={() => {
                setSearch('');
                loadPatients('');
              }}
            >
              Reset
            </button>
          )}
        </form>

        {loading ? (
          <p className="muted">Loading patients...</p>
        ) : patients.length === 0 ? (
          <p className="muted">No patients matched your search.</p>
        ) : (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Code</th>
                  <th>Patient Name</th>
                  <th>Age / Gender</th>
                  <th>Contact Details</th>
                  <th>Insurance</th>
                  <th>Source</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                {patients.map((p) => (
                  <tr key={p.id}>
                    <td><code>{p.patientCode}</code></td>
                    <td>
                      <div className="cell-title">{p.fullName}</div>
                      <div className="cell-sub">{p.address || 'No address on file'}</div>
                    </td>
                    <td>
                      {p.age} yrs · {p.gender}
                      {p.bloodGroup ? <div className="cell-sub">Blood: {p.bloodGroup}</div> : null}
                    </td>
                    <td>
                      <div>{p.phone}</div>
                      <div className="cell-sub">{p.email || '—'}</div>
                    </td>
                    <td>
                      <div>{p.insuranceProvider || 'Self-Pay'}</div>
                      <div className="cell-sub">{p.insurancePolicyNumber || '—'}</div>
                    </td>
                    <td>
                      <span className={`pill ${p.registrationType === 'AI' ? 'pill-purple' : 'pill-teal'}`}>
                        {p.registrationType}
                      </span>
                    </td>
                    <td>
                      <div className="row-actions">
                        <button
                          type="button"
                          className="btn-icon"
                          title="View Details"
                          onClick={() => setViewingPatient(p)}
                        >
                          <Eye size={16} />
                        </button>
                        <button
                          type="button"
                          className="btn-icon"
                          title="Edit Demographics"
                          onClick={() => openEditModal(p)}
                        >
                          <Pencil size={16} />
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>

      {/* View Demographics Modal */}
      {viewingPatient && (
        <div className="modal-backdrop" onClick={() => setViewingPatient(null)}>
          <div className="modal" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h2>Patient Demographic Profile</h2>
              <button className="btn-icon" onClick={() => setViewingPatient(null)}>
                <X size={18} />
              </button>
            </div>
            <div className="detail-grid">
              <div><span className="detail-label">Patient Code</span><strong>{viewingPatient.patientCode}</strong></div>
              <div><span className="detail-label">Full Name</span><strong>{viewingPatient.fullName}</strong></div>
              <div><span className="detail-label">Age / Gender</span><span>{viewingPatient.age} yrs · {viewingPatient.gender}</span></div>
              <div><span className="detail-label">Date of Birth</span><span>{viewingPatient.dateOfBirth ? viewingPatient.dateOfBirth.slice(0, 10) : '—'}</span></div>
              <div><span className="detail-label">Phone</span><span>{viewingPatient.phone}</span></div>
              <div><span className="detail-label">Email</span><span>{viewingPatient.email || '—'}</span></div>
              <div><span className="detail-label">Blood Group</span><span>{viewingPatient.bloodGroup || '—'}</span></div>
              <div><span className="detail-label">Emergency Contact</span><span>{viewingPatient.emergencyContact || '—'}</span></div>
              <div className="form-span-2"><span className="detail-label">Address</span><span>{viewingPatient.address || '—'}</span></div>
              <div><span className="detail-label">Insurance Provider</span><span>{viewingPatient.insuranceProvider || '—'}</span></div>
              <div><span className="detail-label">Policy Number</span><span>{viewingPatient.insurancePolicyNumber || '—'}</span></div>
            </div>
            <div className="modal-footer">
              <button
                type="button"
                className="btn btn-primary"
                onClick={() => {
                  const target = viewingPatient;
                  setViewingPatient(null);
                  openEditModal(target);
                }}
              >
                <Pencil size={16} />
                Edit Demographics
              </button>
            </div>
          </div>
        </div>
      )}

      {/* Edit Demographics Modal */}
      {editingPatient && editForm && (
        <div className="modal-backdrop" onClick={() => setEditingPatient(null)}>
          <div className="modal modal-lg" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h2>Edit Demographics — {editingPatient.patientCode}</h2>
              <button className="btn-icon" onClick={() => setEditingPatient(null)}>
                <X size={18} />
              </button>
            </div>
            <form onSubmit={handleUpdate}>
              <PatientFormFields form={editForm} onChange={setEditForm} />
              <div className="modal-footer">
                <button
                  type="button"
                  className="btn btn-outline"
                  onClick={() => setEditingPatient(null)}
                >
                  Cancel
                </button>
                <button type="submit" className="btn btn-primary" disabled={saving}>
                  <Save size={16} />
                  {saving ? 'Saving...' : 'Save Changes'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
