using HealthCare.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HealthCare.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        services.AddScoped<PatientService>();
        services.AddScoped<PreAuthorizationService>();
        services.AddScoped<DashboardService>();
        services.AddScoped<EmployeeService>();
        services.AddScoped<AttendanceService>();
        services.AddScoped<LeaveService>();
        services.AddScoped<PayrollService>();
        services.AddScoped<AppointmentService>();

        return services;
    }
}
