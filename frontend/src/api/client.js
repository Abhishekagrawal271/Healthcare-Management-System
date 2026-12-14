const API_BASE = '/api';

export async function apiRequest(path, options = {}) {
  const token = localStorage.getItem('healthcare_token');

  const headers = {
    'Content-Type': 'application/json',
    ...(token ? { Authorization: `Bearer ${token}` } : {}),
    ...options.headers,
  };

  const response = await fetch(`${API_BASE}${path}`, {
    ...options,
    headers,
  });

  if (response.status === 204) {
    return null;
  }

  const text = await response.text();
  let data = {};
  try {
    data = text ? JSON.parse(text) : {};
  } catch {
    data = {};
  }

  if (!response.ok) {
    if (response.status >= 500 && !data.message) {
      throw new Error(
        'Cannot reach the backend API (http://localhost:5289). Please start the .NET backend server and try again.'
      );
    }
    throw new Error(data.message || 'Something went wrong. Please try again.');
  }

  return data;
}

export const authApi = {
  login: (email, password) =>
    apiRequest('/auth/login', {
      method: 'POST',
      body: JSON.stringify({ email, password }),
    }),
  getDemoUsers: () => apiRequest('/auth/demo-users'),
};

export const dashboardApi = {
  getFrontDeskStats: () => apiRequest('/dashboard/frontdesk'),
};

export const patientsApi = {
  getAll: (search = '') =>
    apiRequest(`/patients${search ? `?search=${encodeURIComponent(search)}` : ''}`),
  create: (patient) =>
    apiRequest('/patients', {
      method: 'POST',
      body: JSON.stringify(patient),
    }),
  update: (id, patient) =>
    apiRequest(`/patients/${id}`, {
      method: 'PUT',
      body: JSON.stringify(patient),
    }),
  aiExtract: (rawText) =>
    apiRequest('/patients/ai-extract', {
      method: 'POST',
      body: JSON.stringify({ rawText }),
    }),
};

export const preAuthApi = {
  getAll: (status = 'All') =>
    apiRequest(`/preauthorizations${status && status !== 'All' ? `?status=${encodeURIComponent(status)}` : ''}`),
  create: (payload) =>
    apiRequest('/preauthorizations', {
      method: 'POST',
      body: JSON.stringify(payload),
    }),
};
