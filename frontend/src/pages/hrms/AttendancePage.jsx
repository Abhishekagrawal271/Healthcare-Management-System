import { useEffect, useState } from 'react';
import { Download, Upload, Lock, X } from 'lucide-react';
import { hrmsApi } from '../../api/client';
import { HRMS_MONTHS, formatDecimalTime } from './hrmsUtils';

const CYCLE_NEXT = { P: 'H', H: 'L', L: 'A', A: 'P' };

export default function AttendancePage() {
  const [month, setMonth] = useState('2026-12');
  const [dept, setDept] = useState('All');
  const [search, setSearch] = useState('');
  const [grid, setGrid] = useState(null);
  const [loading, setLoading] = useState(true);
  const [toast, setToast] = useState('');
  const [error, setError] = useState('');
  const [uploadResult, setUploadResult] = useState(null);

  const loadGrid = async (m = month, d = dept, q = search) => {
    setLoading(true);
    setError('');
    try {
      const data = await hrmsApi.getAttendance(m, d, q);
      setGrid(data);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadGrid(month, dept, search);
  }, [month, dept]);

  const handleCycleDay = async (empId, day) => {
    if (!['P', 'H', 'L', 'A'].includes(day.status)) return;
    const nextStatus = CYCLE_NEXT[day.status] || 'P';
    setError('');
    try {
      const res = await hrmsApi.updateAttendanceCell({
        employeeId: empId,
        date: day.date,
        status: nextStatus,
      });
      setToast(res.message);
      await loadGrid(month, dept, search);
    } catch (err) {
      setError(err.message);
    }
  };

  const handleDownloadTemplate = () => {
    const csvRows = [
      ['Emp ID', 'Date', 'Status'],
      ['E101', `${month}-02`, 'P'],
      ['E101', `${month}-05`, 'L'],
      ['E102', `${month}-03`, 'P'],
      ['E102', `${month}-05`, 'A'],
    ];
    const csv = csvRows.map((r) => r.join(',')).join('\n');
    const blob = new Blob([csv], { type: 'text/csv' });
    const link = document.createElement('a');
    link.href = URL.createObjectURL(blob);
    link.download = `attendance-template-${month}.csv`;
    link.click();
  };

  const handleCsvUpload = (e) => {
    const file = e.target.files?.[0];
    e.target.value = '';
    if (!file) return;

    const reader = new FileReader();
    reader.onload = async (ev) => {
      const text = String(ev.target?.result || '');
      const lines = text.split(/\r?\n/).map((l) => l.trim()).filter(Boolean);
      if (lines.length < 2) {
        setError('CSV file has no data rows.');
        return;
      }

      const records = lines.slice(1).map((line) => {
        const [empCode = '', date = '', status = ''] = line.split(',').map((s) => s.trim());
        return { empCode, date, status };
      }).filter((r) => r.empCode && r.date);

      try {
        const res = await hrmsApi.uploadAttendance(records);
        setUploadResult({ fileName: file.name, ...res });
        await loadGrid(month, dept, search);
      } catch (err) {
        setError(err.message);
      }
    };
    reader.readAsText(file);
  };

  const isLocked = grid && grid.payrollStatus !== 'draft';
  const dayNumbers = grid ? Array.from({ length: grid.daysInMonth }, (_, i) => i + 1) : [];

  return (
    <div className="page">
      <div className="page-header">
        <div>
          <h1>Attendance Register</h1>
          <p>Review monthly shifts, regularize daily records, or import CSV attendance</p>
        </div>
        <div className="header-actions" style={{ flexWrap: 'wrap' }}>
          <select value={month} onChange={(e) => setMonth(e.target.value)} style={{ width: 'auto' }}>
            {HRMS_MONTHS.map((m) => (
              <option key={m.key} value={m.key}>{m.label}</option>
            ))}
          </select>

          <select value={dept} onChange={(e) => setDept(e.target.value)} style={{ width: 'auto' }}>
            {['All', 'Medical', 'Nursing', 'Pharmacy', 'Laboratory', 'Radiology', 'Admin', 'Support'].map((d) => (
              <option key={d} value={d}>{d}</option>
            ))}
          </select>

          <input
            type="search"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            onKeyDown={(e) => e.key === 'Enter' && loadGrid(month, dept, search)}
            placeholder="Search employee..."
            style={{ width: 180 }}
          />
          <button type="button" className="btn btn-outline" onClick={() => loadGrid(month, dept, search)}>
            Filter
          </button>

          <button type="button" className="btn btn-outline" onClick={handleDownloadTemplate}>
            <Download size={15} /> Template CSV
          </button>

          <label className="btn btn-primary" style={{ cursor: 'pointer' }}>
            <Upload size={15} /> Upload CSV
            <input type="file" accept=".csv" onChange={handleCsvUpload} hidden />
          </label>
        </div>
      </div>

      {isLocked && (
        <div className="alert" style={{ background: '#e0f2fe', color: '#0369a1' }}>
          <span><Lock size={15} style={{ verticalAlign: 'middle', marginRight: 6 }} />Locked for payroll — unlock payroll to edit attendance.</span>
        </div>
      )}
      {toast && <div className="alert alert-success">{toast}</div>}
      {error && <div className="alert alert-error">{error}</div>}

      <div className="att-legend">
        {[
          ['P', 'Present'],
          ['H', 'Half day'],
          ['L', 'Paid leave'],
          ['A', 'Absent (LOP)'],
          ['WO', 'Weekly off'],
          ['HO', 'Holiday'],
        ].map(([code, label]) => (
          <span key={code} className="att-legend-item">
            <span className={`att-cell ${code}`}>{code}</span>
            {label}
          </span>
        ))}
        <span className="muted">Tip: Click any workday badge to cycle (P → H → L → A)</span>
      </div>

      <div className="card" style={{ padding: 0, overflow: 'hidden' }}>
        {loading && !grid ? (
          <div style={{ padding: 20 }}>Loading attendance grid...</div>
        ) : (
          <div className="att-scroll">
            <table className="att-table">
              <thead>
                <tr>
                  <th className="att-sticky-col">Employee</th>
                  {dayNumbers.map((d) => {
                    const dt = new Date(`${month}-${String(d).padStart(2, '0')}T00:00:00`);
                    const letter = 'SMTWTFS'[dt.getDay()];
                    return (
                      <th key={d} style={dt.getDay() === 0 ? { color: '#b42323' } : undefined}>
                        {d}<br />{letter}
                      </th>
                    );
                  })}
                  <th>P</th>
                  <th>L</th>
                  <th>A</th>
                  <th>LOP</th>
                  <th>OT h</th>
                </tr>
              </thead>
              <tbody>
                {grid?.employees.map((row) => (
                  <tr key={row.employee.id}>
                    <td className="att-sticky-col">
                      <div className="cell-title">{row.employee.fullName}</div>
                      <div className="cell-sub">{row.employee.empCode} · {row.employee.department} · {row.employee.shift}</div>
                    </td>
                    {row.days.map((day) => {
                      const clickable = ['P', 'H', 'L', 'A'].includes(day.status);
                      const tooltip = day.status === 'P' && day.inTime != null
                        ? `In ${formatDecimalTime(day.inTime)} Out ${formatDecimalTime(day.outTime)} (${day.hoursWorked.toFixed(1)}h)${day.isLate ? ' – late' : ''}`
                        : day.holidayName || '';
                      return (
                        <td key={day.date}>
                          <span
                            className={`att-cell ${day.status} ${clickable ? 'clickable' : ''}`}
                            title={tooltip}
                            onClick={() => clickable && handleCycleDay(row.employee.id, day)}
                          >
                            {day.status === 'F' ? '·' : day.status}
                          </span>
                        </td>
                      );
                    })}
                    <td><strong>{row.presentCount}</strong></td>
                    <td>{row.leaveCount}</td>
                    <td>{row.absentCount}</td>
                    <td><strong>{row.lopDays}</strong></td>
                    <td>{row.overtimeHours}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>

      {/* CSV Upload Summary Modal */}
      {uploadResult && (
        <div className="modal-backdrop" onClick={() => setUploadResult(null)}>
          <div className="modal" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h2>Attendance Import Summary — {uploadResult.fileName}</h2>
              <button className="btn-icon" onClick={() => setUploadResult(null)}><X size={18} /></button>
            </div>
            <div className="detail-grid" style={{ marginBottom: 16 }}>
              <div><span className="detail-label">Applied Records</span><strong style={{ color: '#15803d' }}>{uploadResult.appliedCount}</strong></div>
              <div><span className="detail-label">Skipped Rows</span><strong style={{ color: uploadResult.skippedCount ? '#b91c1c' : undefined }}>{uploadResult.skippedCount}</strong></div>
            </div>
            {uploadResult.errors?.length > 0 && (
              <div className="alert alert-error" style={{ flexDirection: 'column', alignItems: 'flex-start' }}>
                {uploadResult.errors.slice(0, 8).map((msg, idx) => <div key={idx}>{msg}</div>)}
              </div>
            )}
            <div className="modal-footer">
              <button className="btn btn-primary" onClick={() => setUploadResult(null)}>Done</button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
