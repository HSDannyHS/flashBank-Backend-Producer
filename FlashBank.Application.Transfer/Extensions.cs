
using FlashBank.Application.Transfer.Interfaces;
using FlashBank.Application.UseCases.Transfer.Account;
using Microsoft.Extensions.DependencyInjection;

namespace FlashBank.Application.Transfer
{
    public static class Extensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<ITransferService, TransferService>();
  
            //services.AddValidatorsFromAssemblies(
            //    AppDomain.CurrentDomain.GetAssemblies().Where(a => a.FullName.Contains("UsaProAcademy.Application")).ToArray()
            //);

            return services;
        }

    }
}
