using MovieApi.Application.Features.MediatorDesingPattern.Handlers.ReviewHandlers;
using MovieApi.Application.Features.MediatorDesingPattern.Handlers.TagHandlers;

namespace MovieApi.WebApi.Extensions
{
    public static class MediatRExtensions
    {
        public static IServiceCollection AddMediatorServices(this IServiceCollection services) 
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(GetTagQueryHandler).Assembly));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(GetReviewQueryHandler).Assembly));


            return services;
        }
    }
}
