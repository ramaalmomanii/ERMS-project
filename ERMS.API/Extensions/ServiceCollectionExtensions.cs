using ERMS.Core.Interfaces.Services;
using ERMS.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ERMS.API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Here you can add more application services as needed
            services.AddScoped<IExpenseRequestService, ExpenseRequestService>();
            services.AddScoped<IApprovalHistoryService, ApprovalHistoryService>();
            services.AddScoped<IExpenseApprovalService, ExpenseApprovalService>();
            services.AddScoped<IUserService, UserService>();
            return services;
        }
    }
}
