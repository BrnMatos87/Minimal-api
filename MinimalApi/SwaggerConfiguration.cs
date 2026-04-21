using Microsoft.OpenApi.Models;

namespace MinimalApi
{
    public static class SwaggerConfiguration
    {
        public static void AddSwaggerDocumentation(this IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Stocks API",
                    Version = "v1",
                    Description = "API para gerenciamento de operações de ativos financeiros (compra e venda de ações).",
                    Contact = new OpenApiContact
                    {
                        Name = "Bruno Campos",
                        Email = "brn_matos@hotmail.com"
                    }
                });
            });
        }
    }
}
