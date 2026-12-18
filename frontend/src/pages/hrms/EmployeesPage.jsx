import { useEffect, useState } from 'react';
import { UserPlus, Pencil, X, Save, Sparkles, Bot, Send } from 'lucide-react';
import { hrmsApi } from '../../api/client';
import { formatInr } from './hrmsUtils';

const DEPARTMENTS = ['Medical', 'Nursing', 'Pharmacy', 'Laboratory', 'Radiology', 'Admin', 'Support'];

const EMPLOYEE_PROMPTS = [
  'Add Dr. Riya Mehta as Senior Consultant in Medical, Day shift, salary 145000',
  'Register Karan Patel, Lab Technician in Laboratory, Night shift, 35k',
];

export default function EmployeesPage() {
  const [employees, setEmployees] = useState([]);
  const [settings, setSettings] = useState({ basicPercent: 50, hraPercent: 20 });
  const [editing, setEditing] = useState(null);
  const [regMode, setRegMode] = useState('manual'); // 'manual' | 'ai'
  const [agentPrompt, setAgentPrompt] = useState('');
  const [agentReply, setAgentReply] = useState('');
  const [askingAgent, setAskingAgent] = useState(false);

  const [loading, setLoading] = useState(true);
  const [toast, setToast] = useState('');
  const [error, setError] = useState('');

  const loadData = async () => {
    setLoading(true);
    setError('');
    try {
      const [empList, cfg] = await Promise.all([
        hrmsApi.getEmployees(),
        hrmsApi.getSalarySettings(),
      ]);
      setEmployees(empList);
      setSettings(cfg);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, []);

  const openAdd = (initialMode = 'manual') => {
    setRegMode(initialMode);
    setAgentPrompt('');
    setAgentReply('');
    setEditing({
      fullName: '',
      department: 'Nursing',
      roleTitle: '',
      shift: 'Day',
      monthlyGross: 30000,
    });
  };

  const openEdit = (emp) => {
    setRegMode('manual');
    setAgentReply('');
    setEditing({ ...emp });
  };

  const handleAskEmployeeAgent = async (promptOverride) => {
    const text = (promptOverride ?? agentPrompt).trim();
    if (!text) return;

    setAskingAgent(true);
    setError('');
    try {
      const currentDraft = editing
        ? {
            fullName: editing.fullName || '',
            department: editing.department || 'Nursing',
            roleTitle: editing.roleTitle || '',
            shift: editing.shift || 'Day',
            monthlyGross: Number(editing.monthlyGross) || 0,
          }
        : null;

      const res = await hrmsApi.employeeAiAgent(text, currentDraft);
      setAgentReply(res.agentReply);
      setEditing((prev) => ({
        ...prev,
        fullName: res.draft.fullName || '',
        department: res.draft.department || 'Nursing',
        roleTitle: res.draft.roleTitle || '',
        shift: res.draft.shift || 'Day',
        monthlyGross: res.draft.monthlyGross || 0,
      }));
      if (!promptOverride) setAgentPrompt('');
    } catch (err) {
      setError(err.message);
    } finally {
      setAskingAgent(false);
    }
  };

  const handleSave = async (e) => {
    e.preventDefault();
    if (!editing) return;
    setError('');
    try {
      const payload = {
        fullName: editing.fullName,
        department: editing.department,
        roleTitle: editing.roleTitle,
        shift: editing.shift,
        monthlyGross: Number(editing.monthlyGross),
      };
      if (editing.id) {
        await hrmsApi.updateEmployee(editing.id, payload);
        setToast(`Updated ${editing.fullName}.`);
      } else {
        await hrmsApi.createEmployee(payload);
        setToast(`Registered ${editing.fullName}.`);
      }
      setEditing(null);
      await loadData();
    } catch (err) {
      setError(err.message);
    }
  };

  const basicPct = Number(settings.basicPercent) || 50;
  const hraPct = Number(settings.hraPercent) || 20;
  const specialPct = 100 - basicPct - hraPct;

  return (
    <div className="page">
      <div className="page-header">
        <div>
          <h1>Employees &amp; Salary Structure</h1>
          <p>Register staff manually or with the AI Agent, and manage shifts &amp; compensation</p>
        </div>
        <div className="header-actions">
          <button type="button" className="btn btn-purple" onClick={() => openAdd('ai')}>
            <Sparkles size={16} /> Register with AI Agent
          </button>
          <button type="button" className="btn btn-primary" onClick={() => openAdd('manual')}>
            <UserPlus size={16} /> Add Employee
          </button>
        </div>
      </div>

      {toast && <div className="alert alert-success">{toast}</div>}
      {error && <div className="alert alert-error">{error}</div>}

      <div className="card">
        {loading ? (
          <p className="muted">Loading employees...</p>
        ) : (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>ID</th>
                  <th>Name</th>
                  <th>Department</th>
                  <th>Role</th>
                  <th>Shift</th>
                  <th style={{ textAlign: 'right' }}>Monthly Gross</th>
                  <th style={{ textAlign: 'right' }}>Basic</th>
                  <th style={{ textAlign: 'right' }}>HRA</th>
                  <th style={{ textAlign: 'right' }}>Special</th>
                  <th></th>
                </tr>
              </thead>
              <tbody>
                {employees.map((emp) => (
                  <tr key={emp.id}>
                    <td><code>{emp.empCode}</code></td>
                    <td><strong>{emp.fullName}</strong></td>
                    <td>{emp.department}</td>
                    <td>{emp.roleTitle}</td>
                    <td>{emp.shift}</td>
                    <td style={{ textAlign: 'right' }}>{formatInr(emp.monthlyGross)}</td>
                    <td style={{ textAlign: 'right' }}>{formatInr(emp.monthlyGross * basicPct / 100)}</td>
                    <td style={{ textAlign: 'right' }}>{formatInr(emp.monthlyGross * hraPct / 100)}</td>
                    <td style={{ textAlign: 'right' }}>{formatInr(emp.monthlyGross * specialPct / 100)}</td>
                    <td>
                      <button type="button" className="btn btn-sm btn-outline" onClick={() => openEdit(emp)}>
                        <Pencil size={14} /> Edit
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>

      {/* Add / Edit Employee Modal (supports Manual & AI Agent) */}
      {editing && (
        <div className="modal-backdrop" onClick={() => setEditing(null)}>
          <div className="modal modal-lg" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h2>{editing.id ? `Edit Employee · ${editing.empCode}` : 'Register Employee'}</h2>
              <button className="btn-icon" onClick={() => setEditing(null)}><X size={18} /></button>
            </div>

            {!editing.id && (
              <div className="tabs" style={{ marginBottom: 16 }}>
                <button
                  type="button"
                  className={`tab-btn ${regMode === 'manual' ? 'active' : ''}`}
                  onClick={() => setRegMode('manual')}
                >
                  <UserPlus size={15} /> Manual
                </button>
                <button
                  type="button"
                  className={`tab-btn ${regMode === 'ai' ? 'active' : ''}`}
                  onClick={() => setRegMode('ai')}
                >
                  <Sparkles size={15} /> AI Registration Agent
                </button>
              </div>
            )}

            {regMode === 'ai' && !editing.id && (
              <div className="card ai-panel" style={{ marginBottom: 16, padding: 14 }}>
                <div style={{ display: 'flex', alignItems: 'center', gap: 8, marginBottom: 8 }}>
                  <Bot size={18} color="#6d28d9" />
                  <strong>Tell the AI Agent who to register:</strong>
                </div>

                <div className="sample-chips" style={{ marginBottom: 8 }}>
                  {EMPLOYEE_PROMPTS.map((p) => (
                    <button
                      key={p}
                      type="button"
                      className="chip-btn"
                      onClick={() => handleAskEmployeeAgent(p)}
                      disabled={askingAgent}
                    >
                      {p}
                    </button>
                  ))}
                </div>

                <div className="agent-input-row">
                  <input
                    type="text"
                    value={agentPrompt}
                    onChange={(e) => setAgentPrompt(e.target.value)}
                    placeholder='e.g. "Add Priya Verma, Staff Nurse in Nursing, Night shift, salary 38000"'
                    onKeyDown={(e) => {
                      if (e.key === 'Enter') {
                        e.preventDefault();
                        handleAskEmployeeAgent();
                      }
                    }}
                  />
                  <button
                    type="button"
                    className="btn btn-purple"
                    onClick={() => handleAskEmployeeAgent()}
                    disabled={askingAgent}
                  >
                    <Send size={15} /> {askingAgent ? 'Parsing...' : 'Ask AI'}
                  </button>
                </div>

                {agentReply && (
                  <div className="ai-result-banner" style={{ marginTop: 10 }}>
                    <Bot size={16} />
                    <span>{agentReply}</span>
                  </div>
                )}
              </div>
            )}

            <form onSubmit={handleSave}>
              <div className="form-grid">
                <div className="form-group">
                  <label>Full Name *</label>
                  <input
                    type="text"
                    value={editing.fullName}
                    onChange={(e) => setEditing({ ...editing, fullName: e.target.value })}
                    required
                  />
                </div>
                <div className="form-group">
                  <label>Designation *</label>
                  <input
                    type="text"
                    value={editing.roleTitle}
                    onChange={(e) => setEditing({ ...editing, roleTitle: e.target.value })}
                    placeholder="e.g., Staff Nurse"
                    required
                  />
                </div>
                <div className="form-group">
                  <label>Department *</label>
                  <select
                    value={editing.department}
                    onChange={(e) => setEditing({ ...editing, department: e.target.value })}
                  >
                    {DEPARTMENTS.map((d) => <option key={d} value={d}>{d}</option>)}
                  </select>
                </div>
                <div className="form-group">
                  <label>Shift *</label>
                  <select
                    value={editing.shift}
                    onChange={(e) => setEditing({ ...editing, shift: e.target.value })}
                  >
                    <option value="Day">Day</option>
                    <option value="Night">Night</option>
                  </select>
                </div>
                <div className="form-group form-span-2">
                  <label>Monthly Gross (₹) *</label>
                  <input
                    type="number"
                    min="1"
                    value={editing.monthlyGross}
                    onChange={(e) => setEditing({ ...editing, monthlyGross: e.target.value })}
                    required
                  />
                </div>
              </div>
              <div className="modal-footer">
                <button type="button" className="btn btn-outline" onClick={() => setEditing(null)}>Cancel</button>
                <button type="submit" className="btn btn-primary"><Save size={15} /> Register / Save</button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
