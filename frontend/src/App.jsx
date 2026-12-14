import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { AuthProvider, useAuth } from './context/AuthContext';
import Layout from './components/Layout';
import LoginPage from './pages/LoginPage';
import FrontDeskDashboard from './pages/frontdesk/FrontDeskDashboard';
import PatientRegistrationPage from './pages/frontdesk/PatientRegistrationPage';
import PatientDemographicsPage from './pages/frontdesk/PatientDemographicsPage';
import PreAuthorizationPage from './pages/frontdesk/PreAuthorizationPage';
import RolePlaceholderPage from './pages/RolePlaceholderPage';

function getHomePathForRole(role) {
  switch (role) {
    case 'FrontDesk':
      return '/front-desk/dashboard';
    case 'Doctor':
      return '/doctor/dashboard';
    case 'Patient':
      return '/patient/dashboard';
    case 'Admin':
      return '/admin/dashboard';
    default:
      return '/login';
  }
}

function ProtectedRoute({ allowedRoles, children }) {
  const { isAuthenticated, user } = useAuth();

  if (!isAuthenticated || !user) {
    return <Navigate to="/login" replace />;
  }

  if (allowedRoles && !allowedRoles.includes(user.role)) {
    return <Navigate to={getHomePathForRole(user.role)} replace />;
  }

  return children;
}

function HomeRedirect() {
  const { isAuthenticated, user } = useAuth();
  if (!isAuthenticated || !user) {
    return <Navigate to="/login" replace />;
  }
  return <Navigate to={getHomePathForRole(user.role)} replace />;
}

export default function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Routes>
          <Route path="/login" element={<LoginPage />} />
          <Route path="/" element={<HomeRedirect />} />

          <Route
            element={
              <ProtectedRoute>
                <Layout />
              </ProtectedRoute>
            }
          >
            {/* Front Desk Routes (also accessible by Admin) */}
            <Route
              path="/front-desk/dashboard"
              element={
                <ProtectedRoute allowedRoles={['FrontDesk', 'Admin']}>
                  <FrontDeskDashboard />
                </ProtectedRoute>
              }
            />
            <Route
              path="/front-desk/register"
              element={
                <ProtectedRoute allowedRoles={['FrontDesk', 'Admin']}>
                  <PatientRegistrationPage />
                </ProtectedRoute>
              }
            />
            <Route
              path="/front-desk/patients"
              element={
                <ProtectedRoute allowedRoles={['FrontDesk', 'Admin']}>
                  <PatientDemographicsPage />
                </ProtectedRoute>
              }
            />
            <Route
              path="/front-desk/pre-auth"
              element={
                <ProtectedRoute allowedRoles={['FrontDesk', 'Admin']}>
                  <PreAuthorizationPage />
                </ProtectedRoute>
              }
            />

            {/* Starter Workspaces for Doctor, Patient, and Admin */}
            <Route
              path="/doctor/dashboard"
              element={
                <ProtectedRoute allowedRoles={['Doctor']}>
                  <RolePlaceholderPage role="Doctor" />
                </ProtectedRoute>
              }
            />
            <Route
              path="/patient/dashboard"
              element={
                <ProtectedRoute allowedRoles={['Patient']}>
                  <RolePlaceholderPage role="Patient" />
                </ProtectedRoute>
              }
            />
            <Route
              path="/admin/dashboard"
              element={
                <ProtectedRoute allowedRoles={['Admin']}>
                  <RolePlaceholderPage role="Admin" />
                </ProtectedRoute>
              }
            />
          </Route>

          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  );
}
