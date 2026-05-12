using Farmacity.Apis.Sys.ApiUtils.Reference.V1;
using Farmacity.NetCore.Common.Apis.Extensions;
using Farmacity.Apis.Be.Catalog.Brand.V1;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder
    .AddFarmacityApiCommon()           // ← Extensión base
    .AddReferenceClient()               // ← Cliente de referencias
    .AddBrandApiClient()                // ← Cliente de marcas
    .Services
    .AddSwaggerGen();


//builder.Services.AddControllers();
//// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

var app = builder
    .Build()
    .UseFarmacityApiCommon(); ;

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
