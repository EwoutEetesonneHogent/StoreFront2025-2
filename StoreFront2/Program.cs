using Microsoft.EntityFrameworkCore;
using StoreFront2.Data;
using StoreFront2.Service;

namespace StoreFront2.API
{
	public class Program
	{
		public static void Main(string[] args)
		{
			WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

			string? connectionString = builder.Configuration.GetConnectionString("StoreFrontPostgreSQL");
			builder.Services.AddDbContext<PostgresContext>(options => options.UseNpgsql(connectionString));

			builder.Services.AddTransient<CustomerService>();
			// Add services to the container.
			builder.Services.AddControllers();
			// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
			builder.Services.AddOpenApi();

			WebApplication app = builder.Build();

			// Configure the HTTP request pipeline.
			if (app.Environment.IsDevelopment())
			{
				app.MapOpenApi();
			}

			app.UseHttpsRedirection();

			app.UseAuthorization();

			app.MapGet("test", () => "hello world");
			app.MapControllers();

			app.Run();
		}
	}
}
