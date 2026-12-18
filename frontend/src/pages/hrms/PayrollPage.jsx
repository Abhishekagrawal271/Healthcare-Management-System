import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { Download, FileText, Printer, X } from 'lucide-react';
import { hrmsApi } from '../../api/client';
import { HRMS_MONTHS, PAYROLL_LABELS, formatInr, getMonthLabel } from './hrmsUtils';

const STEPS = ['draft', 'locked', 'approved', 'paid'];
const STEP_LABELS = [
  '1. Attendance review',
  '2. Attendance locked & computed',
  '3. Approved',
  '4. Disbursed',
];

const NEXT_TRANSITION = {
  draft: { label: 'Lock attendance & compute', next: 'locked' },
  locked: { label: 'Approve payroll', next: 'approved' },
  approved: { label: 'Mark as disbursed', next: 'paid' },
};

export default function PayrollPage() {
  const [month, setMonth] = useState('2026-11');
  const [payroll, setPayroll] = useState(null);
  const [selectedSlip, setSelectedSlip] = useState(null);
  const [loading, setLoading] = useState(true);
  const [toast, setToast] = useState('');
  const [error, setError] = useState('');

  const loadPayroll = async (m = month) => {
    setLoading(true);
    setError('');
    try {
      const data = await hrmsApi.getPayroll(m);
      setPayroll(data);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadPayroll(month);
  }, [month]);

  const handleStatusChange = async (nextStatus) => {
    setError('');
    try {
      const res = await hrmsApi.updatePayrollStatus(month, nextStatus);
      setToast(`Payroll status: ${PAYROLL_LABELS[res.status] || res.status}`);
      await loadPayroll(month);
    } catch (err) {
      setError(err.message);
    }
  };

  const handleExportCsv = () => {
    if (!payroll) return;
    const rows = [
      ['Emp ID', 'Name', 'Paid days', 'LOP', 'Earnings', 'Deductions', 'Net pay'],
      ...payroll.rows.map((r) => [
        r.empCode,
        r.employeeName,
        r.paidDays,
        r.lopDays,
        Math.round(r.grossEarnings),
        Math.round(r.totalDeductions),
        Math.round(r.netPay),
      ]),
    ];
    const csv = rows.map((r) => r.join(',')).join('\n');
    const blob = new Blob([csv], { type: 'text/csv' });
    const link = document.createElement('a');
    link.href = URL.createObjectURL(blob);
    link.download = `payroll-${month}.csv`;
    link.click();
  };

  const stepIndex = payroll ? STEPS.indexOf(payroll.status) : 0;
  const nextAction = payroll ? NEXT_TRANSITION[payroll.status] : null;

  return (
    <div className="page">
      <div className="page-header">
        <div>
          <h1>Monthly Salary Processing</h1>
          <p>Review attendance-linked earnings, statutory deductions (PF, ESI, PT, TDS), and payslips</p>
        </div>
        <div className="header-actions" style={{ flexWrap: 'wrap' }}>
          <select value={month} onChange={(e) => setMonth(e.target.value)} style={{ width: 'auto' }}>
            {HRMS_MONTHS.map((m) => (
              <option key={m.key} value={m.key}>{m.label}</option>
            ))}
          </select>

          <button type="button" className="btn btn-outline" onClick={handleExportCsv} disabled={!payroll}>
            <Download size={15} /> Export Bank CSV
          </button>

          {payroll && stepIndex > 0 && payroll.status !== 'paid' && (
            <button type="button" className="btn btn-outline" onClick={() => handleStatusChange('draft')}>
              Unlock
            </button>
          )}

          {nextAction ? (
            <button
              type="button"
              className="btn btn-primary"
              disabled={payroll?.isCurrentOrFutureMonth && payroll?.status === 'draft'}
              title={payroll?.isCurrentOrFutureMonth && payroll?.status === 'draft' ? 'Month not closed yet' : ''}
              onClick={() => handleStatusChange(nextAction.next)}
            >
              {nextAction.label}
            </button>
          ) : payroll ? (
            <span className="pill pill-status-approved">✔ Salaries disbursed</span>
          ) : null}
        </div>
      </div>

      {toast && <div className="alert alert-success">{toast}</div>}
      {error && <div className="alert alert-error">{error}</div>}

      {/* 4-Step Workflow Bar */}
      <div className="payroll-steps">
        {STEP_LABELS.map((label, i) => (
          <div
            key={label}
            className={`payroll-step ${i < stepIndex ? 'done' : i === stepIndex ? 'cur' : ''}`}
          >
            {label}
          </div>
        ))}
      </div>

      {payroll?.isCurrentOrFutureMonth && (
        <div className="alert" style={{ background: '#fff8e6', color: '#8a6100', border: '1px solid #f3dc9a' }}>
          ⚠ {getMonthLabel(month)} is still open — figures below are a live projection and payroll cannot be locked until the month ends.
        </div>
      )}

      {loading && !payroll ? (
        <div className="card">Computing monthly payroll...</div>
      ) : payroll ? (
        <>
          <div className="stats-grid">
            <div className="stat-card">
              <div>
                <div className="stat-label">Gross Earnings</div>
                <div className="stat-value">{formatInr(payroll.totalGrossEarnings)}</div>
              </div>
            </div>
            <div className="stat-card">
              <div>
                <div className="stat-label">Deductions</div>
                <div className="stat-value">{formatInr(payroll.totalDeductions)}</div>
                <div className="cell-sub">PF {formatInr(payroll.totalPf)} · TDS {formatInr(payroll.totalTds)}</div>
              </div>
            </div>
            <div className="stat-card">
              <div>
                <div className="stat-label">Net Payable</div>
                <div className="stat-value" style={{ color: 'var(--primary)' }}>{formatInr(payroll.totalNetPay)}</div>
              </div>
            </div>
            <div className="stat-card">
              <div>
                <div className="stat-label">Loss of Pay</div>
                <div className="stat-value">{formatInr(payroll.totalLopAmount)}</div>
                <div className="cell-sub">{payroll.totalLopDays} LOP days</div>
              </div>
            </div>
          </div>

          <div className="card">
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Employee</th>
                    <th style={{ textAlign: 'right' }}>Paid Days</th>
                    <th style={{ textAlign: 'right' }}>LOP</th>
                    <th style={{ textAlign: 'right' }}>OT h</th>
                    <th style={{ textAlign: 'right' }}>Earnings</th>
                    <th style={{ textAlign: 'right' }}>PF</th>
                    <th style={{ textAlign: 'right' }}>ESI</th>
                    <th style={{ textAlign: 'right' }}>PT</th>
                    <th style={{ textAlign: 'right' }}>TDS</th>
                    <th style={{ textAlign: 'right' }}>Net Pay</th>
                    <th>Flag</th>
                    <th></th>
                  </tr>
                </thead>
                <tbody>
                  {payroll.rows.map((r) => (
                    <tr key={r.employeeId} style={r.flag ? { background: '#fffaf0' } : undefined}>
                      <td>
                        <div className="cell-title">{r.employeeName}</div>
                        <div className="cell-sub">{r.empCode} · {r.roleTitle}</div>
                      </td>
                      <td style={{ textAlign: 'right' }}>{r.paidDays}/{r.totalDays}</td>
                      <td style={{ textAlign: 'right' }}>{r.lopDays}</td>
                      <td style={{ textAlign: 'right' }}>{r.overtimeHours}</td>
                      <td style={{ textAlign: 'right' }}>{formatInr(r.grossEarnings)}</td>
                      <td style={{ textAlign: 'right' }}>{formatInr(r.pf)}</td>
                      <td style={{ textAlign: 'right' }}>{formatInr(r.esi)}</td>
                      <td style={{ textAlign: 'right' }}>{formatInr(r.pt)}</td>
                      <td style={{ textAlign: 'right' }}>{formatInr(r.tds)}</td>
                      <td style={{ textAlign: 'right' }}><strong>{formatInr(r.netPay)}</strong></td>
                      <td>
                        {r.flag && <span className="pill pill-status-pending">{r.flag}</span>}
                      </td>
                      <td>
                        <button
                          type="button"
                          className="btn btn-sm btn-outline"
                          onClick={() => setSelectedSlip(r)}
                        >
                          <FileText size={14} /> Payslip
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <p className="muted" style={{ marginTop: 12, fontSize: '0.84rem' }}>
              Rules come from <Link to="/admin/hrms/salary-setup" className="text-link">Salary setup</Link>. Loss of pay = absent days + ½ per half-day; earnings are pro-rated by paid days.
            </p>
          </div>
        </>
      ) : null}

      {/* Printable Payslip Modal */}
      {selectedSlip && (
        <div className="modal-backdrop" onClick={() => setSelectedSlip(null)}>
          <div className="modal modal-lg printable-slip" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <div>
                <h2 style={{ margin: 0 }}>CareFlow Smart Hospital Pvt. Ltd.</h2>
                <div className="muted">Payslip — {getMonthLabel(month)}</div>
              </div>
              <span className={`pill ${payroll?.status === 'paid' ? 'pill-status-approved' : 'pill-status-pending'}`}>
                {PAYROLL_LABELS[payroll?.status] || payroll?.status}
              </span>
            </div>

            <div style={{ marginBottom: 16 }}>
              <strong>{selectedSlip.employeeName}</strong> · {selectedSlip.empCode}
              <div className="muted">
                {selectedSlip.roleTitle}, {selectedSlip.department} · Paid days {selectedSlip.paidDays}/{selectedSlip.totalDays} (LOP {selectedSlip.lopDays})
              </div>
            </div>

            <div className="two-col-grid">
              <div>
                <table>
                  <thead>
                    <tr><th colSpan={2}>Earnings</th></tr>
                  </thead>
                  <tbody>
                    <tr><td>Basic</td><td style={{ textAlign: 'right' }}>{formatInr(selectedSlip.basic)}</td></tr>
                    <tr><td>HRA</td><td style={{ textAlign: 'right' }}>{formatInr(selectedSlip.hra)}</td></tr>
                    <tr><td>Special allowance</td><td style={{ textAlign: 'right' }}>{formatInr(selectedSlip.specialAllowance)}</td></tr>
                    <tr><td>Overtime ({selectedSlip.overtimeHours} h)</td><td style={{ textAlign: 'right' }}>{formatInr(selectedSlip.overtimePay)}</td></tr>
                    <tr><td>Night allowance ({selectedSlip.nightShifts})</td><td style={{ textAlign: 'right' }}>{formatInr(selectedSlip.nightAllowancePay)}</td></tr>
                    {selectedSlip.extraEarnings.map((x) => (
                      <tr key={x.name}><td>{x.name}</td><td style={{ textAlign: 'right' }}>{formatInr(x.amount)}</td></tr>
                    ))}
                    <tr><th>Total</th><th style={{ textAlign: 'right' }}>{formatInr(selectedSlip.grossEarnings)}</th></tr>
                  </tbody>
                </table>
              </div>

              <div>
                <table>
                  <thead>
                    <tr><th colSpan={2}>Deductions</th></tr>
                  </thead>
                  <tbody>
                    <tr><td>Provident fund</td><td style={{ textAlign: 'right' }}>{formatInr(selectedSlip.pf)}</td></tr>
                    <tr><td>ESI</td><td style={{ textAlign: 'right' }}>{formatInr(selectedSlip.esi)}</td></tr>
                    <tr><td>Professional tax</td><td style={{ textAlign: 'right' }}>{formatInr(selectedSlip.pt)}</td></tr>
                    <tr><td>Income tax (TDS)</td><td style={{ textAlign: 'right' }}>{formatInr(selectedSlip.tds)}</td></tr>
                    {selectedSlip.extraDeductions.map((x) => (
                      <tr key={x.name}><td>{x.name}</td><td style={{ textAlign: 'right' }}>{formatInr(x.amount)}</td></tr>
                    ))}
                    <tr><th>Total</th><th style={{ textAlign: 'right' }}>{formatInr(selectedSlip.totalDeductions)}</th></tr>
                  </tbody>
                </table>
              </div>
            </div>

            <div className="card" style={{ marginTop: 16, background: '#e8f6f3', textAlign: 'center', borderColor: '#99f6e4' }}>
              <div className="muted">Net Pay</div>
              <div style={{ fontSize: '1.65rem', fontWeight: 700, color: 'var(--primary)' }}>
                {formatInr(selectedSlip.netPay)}
              </div>
            </div>

            <div className="modal-footer noprint">
              <button type="button" className="btn btn-outline" onClick={() => window.print()}>
                <Printer size={15} /> Print
              </button>
              <button type="button" className="btn btn-primary" onClick={() => setSelectedSlip(null)}>
                <X size={15} /> Close
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
