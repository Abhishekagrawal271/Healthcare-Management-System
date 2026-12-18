import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { AuthProvider, useAuth } from './context/AuthContext';
import Layout from './components/Layout';
import LoginPage from './pages/LoginPage';
import FrontDeskDashboard from './pages/frontdesk/FrontDeskDashboard';
import PatientRegistrationPage from './pages/frontdesk/PatientRegistrationPage';
import PatientDemographicsPage from './pages/frontdesk/PatientDemographicsPage';
import PreAuthorizationPage from './pages/frontdesk/PreAuthorizationPage';
import DoctorDashboardPage from './pages/doctor/DoctorDashboardPage';
import PatientPortalPage from './pages/patient/PatientPortalPage';
import HrmsDashboardPage from './pages/hrms/HrmsDashboardPage';
import AttendancePage from './pages/hrms/AttendancePage';
import LeaveRequestsPage from './pages/hrms/LeaveRequestsPage';
import PayrollPage from './pages/hrms/PayrollPage';
import SalarySetupPage from './pages/hrms/SalarySetupPage';
import EmployeesPage from './pages/hrms/EmployeesPage';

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

            {/* Admin HRMS Suite */}
            <Route
              path="/admin/dashboard"
              element={
                <ProtectedRoute allowedRoles={['Admin']}>
                  <HrmsDashboardPage />
                </ProtectedRoute>
              }
            />
            <Route
              path="/admin/hrms/attendance"
              element={
                <ProtectedRoute allowedRoles={['Admin']}>
                  <AttendancePage />
                </ProtectedRoute>
              }
            />
            <Route
              path="/admin/hrms/leaves"
              element={
                <ProtectedRoute allowedRoles={['Admin']}>
                  <LeaveRequestsPage />
                </ProtectedRoute>
              }
            />
            <Route
              path="/admin/hrms/payroll"
              element={
                <ProtectedRoute allowedRoles={['Admin']}>
                  <PayrollPage />
                </ProtectedRoute>
              }
            />
            <Route
              path="/admin/hrms/salary-setup"
              element={
                <ProtectedRoute allowedRoles={['Admin']}>
                  <SalarySetupPage />
                </ProtectedRoute>
              }
            />
            <Route
              path="/admin/hrms/employees"
              element={
                <ProtectedRoute allowedRoles={['Admin']}>
                  <EmployeesPage />
                </ProtectedRoute>
              }
            />

            {/* Shared Leave Requests for Staff (Doctor & FrontDesk) */}
            <Route
              path="/hrms/leaves"
              element={
                <ProtectedRoute allowedRoles={['Admin', 'Doctor', 'FrontDesk']}>
                  <LeaveRequestsPage />
                </ProtectedRoute>
              }
            />

            {/* Workspaces for Doctor and Patient */}
            <Route
              path="/doctor/dashboard"
              element={
                <ProtectedRoute allowedRoles={['Doctor']}>
                  <DoctorDashboardPage />
                </ProtectedRoute>
              }
            />
            <Route
              path="/patient/dashboard"
              element={
                <ProtectedRoute allowedRoles={['Patient']}>
                  <PatientPortalPage />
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
