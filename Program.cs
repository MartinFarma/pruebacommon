using Farmacity.Apis.Sys.ApiUtils.Reference.V1;
using Farmacity.NetCore.Common.Apis.Extensions;
using Farmacity.NetCore.Common.Apis.Implementations;
using Farmacity.Apis.Be.Catalog.Brand.V1;
using Farmacity.Apis.Be.Catalog.Product.V2;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//builder.Services.AddControllers();
//builder.Services.AddMvc();
builder
    .AddFarmacityApiCommon()
    .AddReferenceClient()
    .AddBrandApiClient()
    .AddProductApiClient()
    .Services
    .AddSwaggerGen()
   // 
    //.AddConnections()
                           //.AddHostedService<StartupService>()
                           //.AddSingleton<IAdapterOptions, AdapterApplicationOptions>()
                           //.AddTargetAdapters()
    ;

var app = builder
    .Build()
    .UseFarmacityApiCommon();

FarmacityApiUtils.LogProgramInformation(builder);






// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();
//builder.Services.AddConnections();
//var app = builder.Build();

//// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

//app.UseAuthorization();

//app.MapControllers();

//app.Run();
app.Run();