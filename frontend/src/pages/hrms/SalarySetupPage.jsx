import { useEffect, useState } from 'react';
import { RotateCcw, Plus, Trash2, Save } from 'lucide-react';
import { hrmsApi } from '../../api/client';
import { formatInr } from './hrmsUtils';

export default function SalarySetupPage() {
  const [settings, setSettings] = useState(null);
  const [previewRow, setPreviewRow] = useState(null);
  const [newComp, setNewComp] = useState({ name: '', componentType: 'E', calcMode: 'fix', value: '' });
  const [loading, setLoading] = useState(true);
  const [toast, setToast] = useState('');
  const [error, setError] = useState('');

  const loadAll = async () => {
    setLoading(true);
    setError('');
    try {
      const [cfg, pay] = await Promise.all([
        hrmsApi.getSalarySettings(),
        hrmsApi.getPayroll('2026-11'),
      ]);
      setSettings(cfg);
      setPreviewRow(pay.rows.find((r) => r.empCode === 'E104') || pay.rows[0] || null);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadAll();
  }, []);

  const handleSave = async (nextSettings) => {
    setError('');
    try {
      await hrmsApi.saveSalarySettings(nextSettings);
      setToast('Salary rules saved.');
      await loadAll();
    } catch (err) {
      setError(err.message);
    }
  };

  const handleReset = async () => {
    setError('');
    try {
      await hrmsApi.resetSalarySettings();
      setToast('Reset to default salary rules.');
      await loadAll();
    } catch (err) {
      setError(err.message);
    }
  };

  const handleAddComponent = async (e) => {
    e.preventDefault();
    if (!newComp.name.trim() || !(Number(newComp.value) > 0)) {
      setError('Enter a component name and a value above 0.');
      return;
    }

    setError('');
    try {
      await hrmsApi.addSalaryComponent({
        name: newComp.name.trim(),
        componentType: newComp.componentType,
        calcMode: newComp.calcMode,
        value: Number(newComp.value),
      });
      setNewComp({ name: '', componentType: 'E', calcMode: 'fix', value: '' });
      setToast('Custom component added.');
      await loadAll();
    } catch (err) {
      setError(err.message);
    }
  };

  const handleDeleteComponent = async (id) => {
    try {
      await hrmsApi.deleteSalaryComponent(id);
      setToast('Component removed.');
      await loadAll();
    } catch (err) {
      setError(err.message);
    }
  };

  if (loading && !settings) {
    return <div className="page"><div className="card">Loading salary rules...</div></div>;
  }

  const specialPct = settings ? +(100 - Number(settings.basicPercent) - Number(settings.hraPercent)).toFixed(2) : 0;

  return (
    <div className="page">
      <div className="page-header">
        <div>
          <h1>Salary Setup</h1>
          <p>Configure earnings percentages, overtime/night shift allowances, statutory rules, and custom components</p>
        </div>
        <div className="header-actions">
          <button type="button" className="btn btn-outline" onClick={handleReset}>
            <RotateCcw size={15} /> Reset to Defaults
          </button>
          <button type="button" className="btn btn-primary" onClick={() => handleSave(settings)}>
            <Save size={15} /> Save Rules
          </button>
        </div>
      </div>

      {toast && <div className="alert alert-success">{toast}</div>}
      {error && <div className="alert alert-error">{error}</div>}

      {settings && (
        <>
          <div className="two-col-grid">
            {/* Earnings Structure */}
            <div className="card">
              <div className="card-header">
                <h2>Earnings Structure <span className="muted" style={{ fontWeight: 400 }}>(% of monthly gross)</span></h2>
              </div>
              <div className="form-grid">
                <div className="form-group">
                  <label>Basic (%)</label>
                  <input
                    type="number"
                    min="0"
                    value={settings.basicPercent}
                    onChange={(e) => setSettings({ ...settings, basicPercent: Number(e.target.value) })}
                  />
                </div>
                <div className="form-group">
                  <label>HRA (%)</label>
                  <input
                    type="number"
                    min="0"
                    value={settings.hraPercent}
                    onChange={(e) => setSettings({ ...settings, hraPercent: Number(e.target.value) })}
                  />
                </div>
                <div className="form-group form-span-2">
                  <label>Special Allowance (Balance %)</label>
                  <input type="text" value={`${specialPct}%`} disabled />
                </div>
              </div>

              {specialPct < 0 && (
                <div className="alert alert-error" style={{ marginTop: 12 }}>
                  Basic + HRA exceed 100% — special allowance would be negative.
                </div>
              )}

              <div className="divider" />
              <h3 style={{ marginBottom: 12 }}>Overtime &amp; Night Shift</h3>
              <div className="form-grid">
                <div className="form-group">
                  <label>OT starts after (h / day)</label>
                  <input
                    type="number"
                    step="0.5"
                    min="0"
                    value={settings.otAfterHours}
                    onChange={(e) => setSettings({ ...settings, otAfterHours: Number(e.target.value) })}
                  />
                </div>
                <div className="form-group">
                  <label>OT rate (× hourly)</label>
                  <input
                    type="number"
                    step="0.25"
                    min="0"
                    value={settings.otMultiplier}
                    onChange={(e) => setSettings({ ...settings, otMultiplier: Number(e.target.value) })}
                  />
                </div>
                <div className="form-group form-span-2">
                  <label>Night allowance (₹ / night)</label>
                  <input
                    type="number"
                    min="0"
                    value={settings.nightAllowance}
                    onChange={(e) => setSettings({ ...settings, nightAllowance: Number(e.target.value) })}
                  />
                </div>
              </div>
            </div>

            {/* Statutory Deductions */}
            <div className="card">
              <div className="card-header"><h2>Statutory Deductions</h2></div>

              <label className="check-toggle">
                <input
                  type="checkbox"
                  checked={settings.pfEnabled}
                  onChange={(e) => setSettings({ ...settings, pfEnabled: e.target.checked })}
                />
                <span>Provident Fund (PF)</span>
              </label>
              <div className="form-grid">
                <div className="form-group">
                  <label>PF rate (% of basic)</label>
                  <input type="number" min="0" value={settings.pfPercent} onChange={(e) => setSettings({ ...settings, pfPercent: Number(e.target.value) })} />
                </div>
                <div className="form-group">
                  <label>PF cap (₹ / month)</label>
                  <input type="number" min="0" value={settings.pfCap} onChange={(e) => setSettings({ ...settings, pfCap: Number(e.target.value) })} />
                </div>
              </div>

              <div className="divider" />
              <label className="check-toggle">
                <input
                  type="checkbox"
                  checked={settings.esiEnabled}
                  onChange={(e) => setSettings({ ...settings, esiEnabled: e.target.checked })}
                />
                <span>ESI</span>
              </label>
              <div className="form-grid">
                <div className="form-group">
                  <label>ESI rate (%)</label>
                  <input type="number" step="0.05" min="0" value={settings.esiPercent} onChange={(e) => setSettings({ ...settings, esiPercent: Number(e.target.value) })} />
                </div>
                <div className="form-group">
                  <label>Applies if gross ≤ (₹)</label>
                  <input type="number" min="0" value={settings.esiLimit} onChange={(e) => setSettings({ ...settings, esiLimit: Number(e.target.value) })} />
                </div>
              </div>

              <div className="divider" />
              <label className="check-toggle">
                <input
                  type="checkbox"
                  checked={settings.ptEnabled}
                  onChange={(e) => setSettings({ ...settings, ptEnabled: e.target.checked })}
                />
                <span>Professional Tax</span>
              </label>
              <div className="form-grid">
                <div className="form-group">
                  <label>PT amount (₹ / month)</label>
                  <input type="number" min="0" value={settings.ptAmount} onChange={(e) => setSettings({ ...settings, ptAmount: Number(e.target.value) })} />
                </div>
                <div className="form-group">
                  <label>Applies if earnings &gt; (₹)</label>
                  <input type="number" min="0" value={settings.ptMinEarnings} onChange={(e) => setSettings({ ...settings, ptMinEarnings: Number(e.target.value) })} />
                </div>
              </div>

              <div className="divider" />
              <label className="check-toggle">
                <input
                  type="checkbox"
                  checked={settings.tdsEnabled}
                  onChange={(e) => setSettings({ ...settings, tdsEnabled: e.target.checked })}
                />
                <span>Income Tax (TDS)</span>
              </label>
              <div className="form-grid">
                <div className="form-group">
                  <label>Standard deduction (₹ / year)</label>
                  <input type="number" min="0" value={settings.stdDeduction} onChange={(e) => setSettings({ ...settings, stdDeduction: Number(e.target.value) })} />
                </div>
                <div className="form-group">
                  <label>Cess (%)</label>
                  <input type="number" min="0" value={settings.cessPercent} onChange={(e) => setSettings({ ...settings, cessPercent: Number(e.target.value) })} />
                </div>
              </div>
            </div>
          </div>

          {/* Custom Components */}
          <div className="card">
            <div className="card-header"><h2>Additional Earnings &amp; Deductions</h2></div>
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Component</th>
                    <th>Type</th>
                    <th>Calculation</th>
                    <th style={{ textAlign: 'right' }}>Value</th>
                    <th></th>
                  </tr>
                </thead>
                <tbody>
                  {settings.customComponents.length === 0 ? (
                    <tr><td colSpan={5} className="muted">None yet — add e.g. Medical allowance, Uniform allowance, or Canteen recovery.</td></tr>
                  ) : (
                    settings.customComponents.map((c) => (
                      <tr key={c.id}>
                        <td>{c.name}</td>
                        <td>
                          <span className={`pill ${c.componentType === 'E' ? 'pill-status-approved' : 'pill-status-denied'}`}>
                            {c.componentType === 'E' ? 'Earning' : 'Deduction'}
                          </span>
                        </td>
                        <td>{c.calcMode === 'pct' ? '% of gross (pro-rated)' : 'Fixed per month'}</td>
                        <td style={{ textAlign: 'right' }}>{c.calcMode === 'pct' ? `${c.value}%` : formatInr(c.value)}</td>
                        <td style={{ textAlign: 'right' }}>
                          <button type="button" className="btn-icon" onClick={() => handleDeleteComponent(c.id)}>
                            <Trash2 size={15} />
                          </button>
                        </td>
                      </tr>
                    ))
                  )}
                </tbody>
              </table>
            </div>

            <form onSubmit={handleAddComponent} className="custom-comp-form">
              <div className="form-group">
                <label>Component Name</label>
                <input
                  type="text"
                  value={newComp.name}
                  onChange={(e) => setNewComp({ ...newComp, name: e.target.value })}
                  placeholder="e.g. Medical allowance"
                />
              </div>
              <div className="form-group">
                <label>Type</label>
                <select value={newComp.componentType} onChange={(e) => setNewComp({ ...newComp, componentType: e.target.value })}>
                  <option value="E">Earning</option>
                  <option value="D">Deduction</option>
                </select>
              </div>
              <div className="form-group">
                <label>Calculation</label>
                <select value={newComp.calcMode} onChange={(e) => setNewComp({ ...newComp, calcMode: e.target.value })}>
                  <option value="fix">Fixed ₹ / month</option>
                  <option value="pct">% of gross</option>
                </select>
              </div>
              <div className="form-group">
                <label>Value</label>
                <input
                  type="number"
                  min="0"
                  step="0.01"
                  value={newComp.value}
                  onChange={(e) => setNewComp({ ...newComp, value: e.target.value })}
                  placeholder="0"
                />
              </div>
              <button type="submit" className="btn btn-primary" style={{ alignSelf: 'end' }}>
                <Plus size={15} /> Add Component
              </button>
            </form>
          </div>

          {/* Live Preview */}
          {previewRow && (
            <div className="card">
              <div className="card-header">
                <h2>Live Preview · {previewRow.employeeName} (November 2026)</h2>
              </div>
              <div className="stats-grid">
                <div>
                  <div className="muted">Gross Earnings</div>
                  <strong style={{ fontSize: '1.2rem' }}>{formatInr(previewRow.grossEarnings)}</strong>
                </div>
                <div>
                  <div className="muted">Deductions</div>
                  <strong style={{ fontSize: '1.2rem' }}>{formatInr(previewRow.totalDeductions)}</strong>
                </div>
                <div>
                  <div className="muted">Net Pay</div>
                  <strong style={{ fontSize: '1.2rem', color: 'var(--primary)' }}>{formatInr(previewRow.netPay)}</strong>
                </div>
              </div>
            </div>
          )}
        </>
      )}
    </div>
  );
}
