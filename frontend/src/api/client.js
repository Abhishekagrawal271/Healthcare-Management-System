import axios from 'axios';

const api = axios.create({
  baseURL: '/api',
  headers: {
    'Content-Type': 'application/json',
  },
});

// Automatically attach JWT token to every outgoing request
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('healthcare_token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Unwrap response.data and surface exact backend or network errors
api.interceptors.response.use(
  (response) => response.data,
  (error) => {
    const status = error.response?.status;
    const data = error.response?.data;

    // Extract ASP.NET Core message, validation errors, or ProblemDetails
    let serverMessage = data?.message;
    if (!serverMessage && data?.errors && typeof data.errors === 'object') {
      const firstKey = Object.keys(data.errors)[0];
      if (firstKey && Array.isArray(data.errors[firstKey])) {
        serverMessage = data.errors[firstKey][0];
      }
    }
    if (!serverMessage && data?.detail) {
      serverMessage = data.detail;
    }
    if (!serverMessage && data?.title) {
      serverMessage = data.title;
    }

    // Vite proxy returns empty 500/502/504 when backend port 5289 is down
    if (!error.response || (status >= 500 && !data)) {
      return Promise.reject(
        new Error(
          'Cannot reach the backend API (http://localhost:5289). Please start the .NET backend server and try again.'
        )
      );
    }

    return Promise.reject(
      new Error(serverMessage || `Request failed (${status || 'Network Error'}). Please try again.`)
    );
  }
);

export const authApi = {
  login: (email, password) => api.post('/auth/login', { email, password }),
  getDemoUsers: () => api.get('/auth/demo-users'),
};

export const dashboardApi = {
  getFrontDeskStats: () => api.get('/dashboard/frontdesk'),
};

export const patientsApi = {
  getAll: (search = '') =>
    api.get('/patients', { params: search ? { search } : {} }),
  create: (patient) => api.post('/patients', patient),
  update: (id, patient) => api.put(`/patients/${id}`, patient),
  aiExtract: (rawText) => api.post('/patients/ai-extract', { rawText }),
  aiAgent: (message, currentDraft = null) =>
    api.post('/patients/ai-agent', { message, currentDraft }),
};

export const preAuthApi = {
  getAll: (status = 'All') =>
    api.get('/preauthorizations', {
      params: status && status !== 'All' ? { status } : {},
    }),
  create: (payload) => api.post('/preauthorizations', payload),
  decide: (id, approve) => api.patch(`/preauthorizations/${id}/decision`, { approve }),
};

export const appointmentsApi = {
  getDoctorDashboard: () => api.get('/appointments/doctor-dashboard'),
  getPatientPortal: () => api.get('/appointments/patient-portal'),
  updatePatientProfile: (payload) => api.put('/appointments/patient-profile', payload),
  create: (payload) => api.post('/appointments', payload),
  consult: (id, payload) => api.patch(`/appointments/${id}/consult`, payload),
  cancel: (id) => api.patch(`/appointments/${id}/cancel`),
};

export const hrmsApi = {
  getDashboard: (payMonth = '2026-11') =>
    api.get('/hrms/dashboard', { params: { payMonth } }),
  punch: (action) => api.post('/hrms/punch', { action }),

  getEmployees: () => api.get('/employees'),
  createEmployee: (payload) => api.post('/employees', payload),
  updateEmployee: (id, payload) => api.put(`/employees/${id}`, payload),
  employeeAiAgent: (message, currentDraft = null) =>
    api.post('/employees/ai-agent', { message, currentDraft }),

  getAttendance: (month = '2026-12', dept = 'All', search = '') =>
    api.get('/attendance', {
      params: { month, dept, ...(search ? { search } : {}) },
    }),
  updateAttendanceCell: (payload) => api.put('/attendance/cell', payload),
  uploadAttendance: (records) => api.post('/attendance/upload', { records }),

  getLeaves: () => api.get('/leaverequests'),
  createLeave: (payload) => api.post('/leaverequests', payload),
  decideLeave: (id, approve) => api.patch(`/leaverequests/${id}/decision`, { approve }),

  getPayroll: (month = '2026-11') =>
    api.get('/payroll', { params: { month } }),
  updatePayrollStatus: (month, status) =>
    api.patch(`/payroll/${encodeURIComponent(month)}/status`, { status }),

  getSalarySettings: () => api.get('/payroll/settings'),
  saveSalarySettings: (payload) => api.put('/payroll/settings', payload),
  resetSalarySettings: () => api.post('/payroll/settings/reset'),
  addSalaryComponent: (payload) => api.post('/payroll/components', payload),
  deleteSalaryComponent: (id) => api.delete(`/payroll/components/${id}`),
};
