
using Microsoft.AspNetCore.Http.Json;
using MiniValidation;
using System.Text.Json.Serialization;
using Validation.Models;

namespace Validation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Controller API
            //// Adding JSON options to serialize enums as strings instead of numbers
            //builder.Services.AddControllers().AddJsonOptions(options =>
            //{
            //    // This makes ASP.NET Core return enums as string values in JSON responses
            //    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            //}); 
            #endregion

            #region Minimal API
            builder.Services.Configure<JsonOptions>(options =>
            {
                options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

            #endregion

            builder.Services.AddProblemDetails();
            var app = builder.Build();

            app.UseExceptionHandler();
            app.UseStatusCodePages();

            //app.MapControllers();

            //Install bakage for Minimal API bec the minimal api dont make validation automaticly
            //bakage MiniValidation
            app.MapPost("/api/Products-minimal-api", async (CreateProductRequest request) =>
            {
                // 1) Validate the model manually using MiniValidator
                if (!MiniValidator.TryValidate(request, out var errors))
                {
                    // 2) If validation failed → return 400 (BadRequest) with errors
                    return Results.ValidationProblem(errors);
                }

                // 3) If validation passed → return 201 (Created) + the created object
                return Results.Created($"/api/Products/{Guid.NewGuid()}", request);
            });


            app.Run();
        }
    }
}
