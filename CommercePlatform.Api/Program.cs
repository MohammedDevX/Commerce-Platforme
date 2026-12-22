using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Queries;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Application.Common.Abstractions.Storage;
using Catalogue.Application.Common.Options;
using Catalogue.Application.Companies.Command.Create;
using Catalogue.Application.Companies.Commands.Activate;
using Catalogue.Application.Companies.Commands.Deactivate;
using Catalogue.Application.Companies.Commands.Delete;
using Catalogue.Application.Companies.Commands.Update;
using Catalogue.Application.Companies.Queries.GetCompanies;
using Catalogue.Application.Companies.Queries.GetCompanyById;
using Catalogue.Application.Products.Commands.Activate;
using Catalogue.Application.Products.Commands.Create;
using Catalogue.Application.Products.Commands.Desactivate;
using Catalogue.Application.Products.Commands.ProductImage.AddImage;
using Catalogue.Application.Products.Commands.ProductImage.SetPrimaryImage;
using Catalogue.Application.Products.Commands.Update;
using Catalogue.Application.Products.Queries.GetProductById;
using Catalogue.Application.Products.Queries.GetProducts;
using Catalogue.Application.ProductVariants.Commands.Create;
using Catalogue.Infrastructure.Options;
using Catalogue.Infrastructure.Persistence;
using Catalogue.Infrastructure.Persistence.Queries;
using Catalogue.Infrastructure.Persistence.Repositories;
using Catalogue.Infrastructure.Persistence.Storage;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Catalogue.Application.Products.Commands.ProductImage.DeleteImage;
using Catalogue.Application.Common.Files;
using Minio;
using Catalogue.Application.Products.Queries.ProductImage.GetProductImage;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

string connectionString = builder.Configuration.GetConnectionString("catalogueConnectionString") ??
        throw new InvalidOperationException("Catalogue Connection String is missing!");
builder.Services.AddDbContext<CatalogueDbContext>(opt =>
{
    opt.UseSqlServer(connectionString);
});

// Repositories & Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IProductVariantRepository, ProductVariantRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();

// Queries
builder.Services.AddScoped<IProductQueries, ProductQueries>();
builder.Services.AddScoped<ICompanyQueries, CompanyQueries>();
builder.Services.AddScoped<IProductImageQuery, ProductImageQuery>();

// Storage
builder.Services.AddKeyedScoped<IFileStorage, LocalFileStorage>("Local");
builder.Services.AddKeyedScoped<IFileStorage, MinioFileStorage>("Minio");
builder.Services.AddScoped<IFileStorageResolver, FileStorageResolver>();
builder.Services.AddScoped<FileMetadataValidator>();
builder.Services.AddScoped<FileSignatureValidator>();
builder.Services.AddSingleton<FileSignatureDefinitions>();
builder.Services.AddScoped<IReadable, MinioFileStorage>();

// Minio
var minioOptions = builder.Configuration
    .GetSection(MinioStorageOptions.SectionName)
    .Get<MinioStorageOptions>()
    ?? throw new InvalidOperationException("Minio configuration is missing");

builder.Services.AddMinio(configureClient =>
{
    configureClient.WithEndpoint(minioOptions.Endpoint)
    .WithCredentials(minioOptions.AccessKey, minioOptions.SecretKey)
    .WithSSL(minioOptions.UseSSL)
    .Build();
});

// Handlers - Company
builder.Services.AddScoped<CreateCompanyHandler>();
builder.Services.AddScoped<GetCompanyByIdHandler>();
builder.Services.AddScoped<GetCompaniesHandler>();
builder.Services.AddScoped<UpdateCompanyHandler>();
builder.Services.AddScoped<DeleteCompanyHandler>();
builder.Services.AddScoped<DeactivateCompanyHandler>();
builder.Services.AddScoped<ActivateCompanyHandler>();

// Handlers - Product
builder.Services.AddScoped<CreateProductHandler>();
builder.Services.AddScoped<GetProductByIdHandler>();
builder.Services.AddScoped<GetProductsHandler>();
builder.Services.AddScoped<UpdateProductHandler>();
builder.Services.AddScoped<ActivateProductHandler>();
builder.Services.AddScoped<DesactivateProductHandler>();
builder.Services.AddScoped<AddProductImageHandler>();
builder.Services.AddScoped<DeleteProductImageHandler>();
builder.Services.AddScoped<SetPrimaryImageHandler>();
builder.Services.AddScoped<GetProductImageByIdHandler>();

// Handlers - ProductVariant
builder.Services.AddScoped<CreateProductVariantHandler>();

// Options
builder.Services.AddOptions<ImageStorageOptions>()
    .Bind(builder.Configuration.GetSection(ImageStorageOptions.SectionName))
    .ValidateOnStart();

builder.Services.AddOptions<ImageStorageRulesOptions>()
    .Bind(builder.Configuration.GetSection(ImageStorageRulesOptions.SectionName))
    .ValidateOnStart();

builder.Services.AddOptions<MinioStorageOptions>()
    .Bind(builder.Configuration.GetSection(MinioStorageOptions.SectionName))
    .ValidateOnStart();


builder.Services.AddOptions<DefaultStorageStrategyOption>()
    .Bind(builder.Configuration.GetSection(DefaultStorageStrategyOption.SectionName))
    .Validate(o => o.Strategy is "Local" or "Minio", "Strategy is invalid")
    .ValidateOnStart();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
