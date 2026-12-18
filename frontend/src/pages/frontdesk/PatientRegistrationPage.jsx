import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { UserPlus, Sparkles, Upload, Bot, Send, RotateCcw } from 'lucide-react';
import { patientsApi } from '../../api/client';
import PatientFormFields, { EMPTY_PATIENT_FORM } from '../../components/PatientFormFields';

const SAMPLE_NOTES = [
  {
    label: 'Referral Note Sample',
    text: `Patient Name: Kavita Joshi
DOB: 1994-08-19
Gender: Female
Phone: +91 98260 44801
Email: kavita.joshi@email.com
Address: 42 Saket Nagar, Indore, MP 452018
Blood Group: A+
Emergency Contact: Suresh Joshi - +91 98260 11220
Insurance Provider: Star Health Insurance
Policy Number: STAR-784512`,
  },
  {
    label: 'Quick Chat Registration',
    text: `Register Aarav Sharma, 34 years old, Male, phone +91 98765 43210, email aarav.sharma@mail.com, living at 18 MG Road, Bengaluru, KA 560001. Blood type O+. Insured with HDFC ERGO Health, Policy # HDFC-903411.`,
  },
];

const WELCOME_MSG = {
  sender: 'agent',
  text: 'Hi! Describe the patient details in plain English (or paste a referral note / upload a .txt file). I will extract the fields and tell you if anything required is missing.',
};

export default function PatientRegistrationPage() {
  const [mode, setMode] = useState('manual'); // 'manual' | 'ai'
  const [form, setForm] = useState(EMPTY_PATIENT_FORM);
  const [agentInput, setAgentInput] = useState('');
  const [messages, setMessages] = useState([WELCOME_MSG]);
  const [agentDraft, setAgentDraft] = useState(null);
  const [readyToRegister, setReadyToRegister] = useState(false);
  const [rawNotesHistory, setRawNotesHistory] = useState([]);

  const [asking, setAsking] = useState(false);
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
      setAgentInput(String(event.target?.result || ''));
    };
    reader.readAsText(file);
  };

  const handleResetAgent = () => {
    setMessages([WELCOME_MSG]);
    setAgentDraft(null);
    setReadyToRegister(false);
    setRawNotesHistory([]);
    setForm(EMPTY_PATIENT_FORM);
    setAgentInput('');
    setError('');
  };

  const handleSendToAgent = async (textOverride) => {
    const messageText = (textOverride ?? agentInput).trim();
    if (!messageText) {
      setError('Please enter patient details or paste an intake note for the AI Agent.');
      return;
    }

    setError('');
    setSuccess('');
    setAsking(true);
    setMessages((prev) => [...prev, { sender: 'user', text: messageText }]);
    if (!textOverride) setAgentInput('');

    try {
      const res = await patientsApi.aiAgent(messageText, agentDraft);
      const d = res.draft;

      setAgentDraft(d);
      setReadyToRegister(res.isReadyToRegister);
      setRawNotesHistory((prev) => [...prev, messageText]);

      setForm({
        fullName: d.fullName || '',
        dateOfBirth: d.dateOfBirth ? d.dateOfBirth.slice(0, 10) : '',
        age: d.age ? String(d.age) : '',
        gender: d.gender || 'Female',
        phone: d.phone || '',
        email: d.email || '',
        address: d.address || '',
        emergencyContact: d.emergencyContact || '',
        bloodGroup: d.bloodGroup || '',
        insuranceProvider: d.insuranceProvider || '',
        insurancePolicyNumber: d.insurancePolicyNumber || '',
      });

      setMessages((prev) => [
        ...prev,
        { sender: 'agent', text: res.agentReply, mode: d.extractionMode },
      ]);
    } catch (err) {
      setError(err.message);
    } finally {
      setAsking(false);
    }
  };

  const savePatientRecord = async () => {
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
        aiRawNotes: mode === 'ai' ? rawNotesHistory.join('\n---\n') : null,
      };

      const created = await patientsApi.create(payload);
      setSuccess(`Patient ${created.fullName} (${created.patientCode}) registered successfully!`);
      handleResetAgent();
    } catch (err) {
      setError(err.message);
    } finally {
      setSaving(false);
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    await savePatientRecord();
  };

  return (
    <div className="page">
      <div className="page-header">
        <div>
          <h1>Patient Registration</h1>
          <p>Register new patients manually or chat with the AI Registration Agent</p>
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
          AI Registration Agent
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

      {/* AI Registration Agent Panel */}
      {mode === 'ai' && (
        <div className="card ai-panel">
          <div className="ai-panel-header">
            <div style={{ display: 'flex', alignItems: 'center', gap: 10 }}>
              <div className="agent-avatar"><Bot size={20} /></div>
              <div>
                <h2>AI Registration Agent</h2>
                <p className="muted">
                  Send patient info in one message or across multiple replies—the agent auto-fills and verifies the form below.
                </p>
              </div>
            </div>
            <div className="header-actions">
              <label className="btn btn-outline btn-sm" style={{ cursor: 'pointer' }}>
                <Upload size={15} /> Upload .txt
                <input type="file" accept=".txt" onChange={handleFileUpload} hidden />
              </label>
              <button type="button" className="btn btn-outline btn-sm" onClick={handleResetAgent}>
                <RotateCcw size={15} /> New Chat
              </button>
            </div>
          </div>

          <div className="sample-chips">
            <span className="muted">Try a prompt:</span>
            {SAMPLE_NOTES.map((sample) => (
              <button
                key={sample.label}
                type="button"
                className="chip-btn"
                onClick={() => handleSendToAgent(sample.text)}
                disabled={asking}
              >
                {sample.label}
              </button>
            ))}
          </div>

          <div className="agent-chat-box">
            {messages.map((m, idx) => (
              <div key={idx} className={`agent-msg ${m.sender}`}>
                <div className="agent-bubble">
                  {m.mode && <div className="agent-mode-tag">{m.mode}</div>}
                  <div>{m.text}</div>
                </div>
              </div>
            ))}
          </div>

          <div className="agent-input-row">
            <textarea
              rows={2}
              value={agentInput}
              onChange={(e) => setAgentInput(e.target.value)}
              placeholder='Type e.g. "Register Rahul Sharma, 34 Male, phone 555-234-5678, blood group O+"...'
              onKeyDown={(e) => {
                if (e.key === 'Enter' && !e.shiftKey) {
                  e.preventDefault();
                  handleSendToAgent();
                }
              }}
            />
            <button
              type="button"
              className="btn btn-purple"
              onClick={() => handleSendToAgent()}
              disabled={asking}
            >
              <Send size={16} />
              {asking ? 'Thinking...' : 'Send to Agent'}
            </button>
            {readyToRegister && (
              <button
                type="button"
                className="btn btn-primary"
                onClick={savePatientRecord}
                disabled={saving}
              >
                <UserPlus size={16} />
                {saving ? 'Saving...' : 'Quick Register'}
              </button>
            )}
          </div>
        </div>
      )}

      {/* Registration Form (Shared for Manual & AI Agent Review) */}
      <form onSubmit={handleSubmit} className="card">
        <div className="card-header">
          <h2>
            {mode === 'ai'
              ? 'Review AI-Extracted Patient Details'
              : 'Enter Patient Demographics'}
          </h2>
          <span className={`pill ${mode === 'ai' ? 'pill-purple' : 'pill-teal'}`}>
            {mode === 'ai' ? 'AI Agent Assisted' : 'Manual Entry'}
          </span>
        </div>

        <PatientFormFields form={form} onChange={setForm} />

        <div className="form-actions">
          <button
            type="button"
            className="btn btn-outline"
            onClick={handleResetAgent}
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
