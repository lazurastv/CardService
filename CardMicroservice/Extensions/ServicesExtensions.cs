using CardMicroservice.Services;

namespace CardMicroservice.Extensions
{
    public static class ServicesExtensions
    {
        public static void AddCardServices(this IServiceCollection services)
        {
            services.AddSingleton<ICardService, CardService>();
        }
    }
}
