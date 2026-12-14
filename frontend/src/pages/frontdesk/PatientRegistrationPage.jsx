import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { UserPlus, Sparkles, Upload, CheckCircle2, Wand2 } from 'lucide-react';
import { patientsApi } from '../../api/client';
import PatientFormFields, { EMPTY_PATIENT_FORM } from '../../components/PatientFormFields';

const SAMPLE_NOTES = [
  {
    label: 'Referral Note Sample',
    text: `Patient Name: Sophia Martinez
DOB: 1994-08-19
Gender: Female
Phone: (555) 912-4480
Email: sophia.martinez@email.com
Address: 742 Evergreen Terrace, Austin, TX 78702
Blood Group: A+
Emergency Contact: Carlos Martinez - (555) 912-0011
Insurance Provider: Cigna HealthCare
Policy Number: CIG-784512`,
  },
  {
    label: 'Freeform Intake Message',
    text: `Intake for Daniel Brooks, 52 years old, Male, reachable at (555) 334-7789 or dbrooks@mail.com. Living at 218 Riverside Pkwy, Round Rock, TX 78681. Blood type O-. Emergency contact: Hannah Brooks (555) 334-9901. Insured with UnitedHealthcare, Policy # UHC-903411.`,
  },
];

export default function PatientRegistrationPage() {
  const [mode, setMode] = useState('manual'); // 'manual' | 'ai'
  const [form, setForm] = useState(EMPTY_PATIENT_FORM);
  const [rawText, setRawText] = useState('');
  const [aiSummary, setAiSummary] = useState(null);
  const [extracting, setExtracting] = useState(false);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');

  const navigate = useNavigate();

  const handleModeSwitch = (nextMode) => {
    setMode(nextMode);
    setError('');
    setSuccess('');
  };

  const handleFileUpload = (e) => {
    const file = e.target.files?.[0];
    if (!file) return;
    const reader = new FileReader();
    reader.onload = (event) => {
      setRawText(String(event.target?.result || ''));
    };
    reader.readAsText(file);
  };

  const handleAiExtract = async () => {
    if (!rawText.trim()) {
      setError('Please paste patient intake text or upload a text note first.');
      return;
    }

    setError('');
    setSuccess('');
    setExtracting(true);

    try {
      const extracted = await patientsApi.aiExtract(rawText);
      setForm({
        fullName: extracted.fullName || '',
        dateOfBirth: extracted.dateOfBirth ? extracted.dateOfBirth.slice(0, 10) : '',
        age: extracted.age ? String(extracted.age) : '',
        gender: extracted.gender || 'Female',
        phone: extracted.phone || '',
        email: extracted.email || '',
        address: extracted.address || '',
        emergencyContact: extracted.emergencyContact || '',
        bloodGroup: extracted.bloodGroup || '',
        insuranceProvider: extracted.insuranceProvider || '',
        insurancePolicyNumber: extracted.insurancePolicyNumber || '',
      });
      setAiSummary({
        mode: extracted.extractionMode,
        count: extracted.detectedFieldsCount,
        fields: extracted.detectedFields || [],
      });
    } catch (err) {
      setError(err.message);
    } finally {
      setExtracting(false);
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    setSaving(true);

    try {
      const payload = {
        fullName: form.fullName,
        dateOfBirth: form.dateOfBirth ? form.dateOfBirth : null,
        age: Number(form.age) || 0,
        gender: form.gender,
        phone: form.phone,
        email: form.email,
        address: form.address,
        emergencyContact: form.emergencyContact,
        bloodGroup: form.bloodGroup,
        insuranceProvider: form.insuranceProvider,
        insurancePolicyNumber: form.insurancePolicyNumber,
        registrationType: mode === 'ai' ? 'AI' : 'Manual',
        aiRawNotes: mode === 'ai' ? rawText : null,
      };

      const created = await patientsApi.create(payload);
      setSuccess(`Patient ${created.fullName} (${created.patientCode}) registered successfully!`);
      setForm(EMPTY_PATIENT_FORM);
      setRawText('');
      setAiSummary(null);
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
          <h1>Patient Registration</h1>
          <p>Register new patients manually or use AI extraction from intake notes</p>
        </div>
      </div>

      {/* Mode Tabs */}
      <div className="tabs">
        <button
          type="button"
          className={`tab-btn ${mode === 'manual' ? 'active' : ''}`}
          onClick={() => handleModeSwitch('manual')}
        >
          <UserPlus size={17} />
          Manual Registration
        </button>
        <button
          type="button"
          className={`tab-btn ${mode === 'ai' ? 'active' : ''}`}
          onClick={() => handleModeSwitch('ai')}
        >
          <Sparkles size={17} />
          AI-Powered Registration
        </button>
      </div>

      {error && <div className="alert alert-error">{error}</div>}
      {success && (
        <div className="alert alert-success">
          <span>{success}</span>
          <button
            type="button"
            className="btn btn-sm btn-outline"
            onClick={() => navigate('/front-desk/patients')}
          >
            View Patient Directory
          </button>
        </div>
      )}

      {/* AI Extraction Input Panel */}
      {mode === 'ai' && (
        <div className="card ai-panel">
          <div className="ai-panel-header">
            <div>
              <h2>AI Intake Note Extractor</h2>
              <p className="muted">
                Paste referral notes, patient messages, or upload a `.txt` intake document to
                auto-fill demographics below.
              </p>
            </div>
            <label className="btn btn-outline btn-upload">
              <Upload size={16} />
              Upload .txt File
              <input type="file" accept=".txt" onChange={handleFileUpload} hidden />
            </label>
          </div>

          <div className="sample-chips">
            <span className="muted">Try a sample:</span>
            {SAMPLE_NOTES.map((sample) => (
              <button
                key={sample.label}
                type="button"
                className="chip-btn"
                onClick={() => setRawText(sample.text)}
              >
                {sample.label}
              </button>
            ))}
          </div>

          <textarea
            className="ai-textarea"
            rows={5}
            value={rawText}
            onChange={(e) => setRawText(e.target.value)}
            placeholder="Paste unstructured patient details here (name, age/DOB, gender, phone, email, address, blood group, insurance)..."
          />

          <div className="ai-actions">
            <button
              type="button"
              className="btn btn-purple"
              onClick={handleAiExtract}
              disabled={extracting}
            >
              <Wand2 size={16} />
              {extracting ? 'Extracting Fields...' : 'Extract Patient Info with AI'}
            </button>
          </div>

          {aiSummary && (
            <div className="ai-result-banner">
              <CheckCircle2 size={18} />
              <div>
                <strong>{aiSummary.mode}:</strong> Detected {aiSummary.count} fields (
                {aiSummary.fields.join(', ') || 'none'}). Review and edit below before saving.
              </div>
            </div>
          )}
        </div>
      )}

      {/* Registration Form (Shared for Manual & AI Review) */}
      <form onSubmit={handleSubmit} className="card">
        <div className="card-header">
          <h2>
            {mode === 'ai'
              ? 'Review Extracted Patient Information'
              : 'Enter Patient Demographics'}
          </h2>
          <span className={`pill ${mode === 'ai' ? 'pill-purple' : 'pill-teal'}`}>
            {mode === 'ai' ? 'AI Assisted' : 'Manual Entry'}
          </span>
        </div>

        <PatientFormFields form={form} onChange={setForm} />

        <div className="form-actions">
          <button
            type="button"
            className="btn btn-outline"
            onClick={() => {
              setForm(EMPTY_PATIENT_FORM);
              setAiSummary(null);
            }}
          >
            Clear Form
          </button>
          <button type="submit" className="btn btn-primary" disabled={saving}>
            <UserPlus size={16} />
            {saving ? 'Registering Patient...' : 'Confirm & Register Patient'}
          </button>
        </div>
      </form>
    </div>
  );
}
