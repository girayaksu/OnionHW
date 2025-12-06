using Microsoft.Extensions.DependencyInjection;
using OnionHW.Application.CqrsAndMediatr.CQRS.Handlers.Read;

namespace OnionHW.Application.DependencyResolvers
{

    public static class HandlerResolver
    {
        public static void AddHandlerService(this IServiceCollection services)
        {


            services.AddMediatR(x => x.RegisterServicesFromAssembly(typeof(GetCategoryQueryHandler).Assembly));
        }
    }
}
