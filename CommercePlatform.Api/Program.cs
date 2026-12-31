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
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    // Used to conifigure behavior of types who use [ApiController] attribut
    .ConfigureApiBehaviorOptions(options =>
    {
        /*
         InvalidModelStateResponseFactory is delegate trigerred each time ModelState object is Invalid, 
         so here we are going to configure the response of invalid model state by default it wraps 
         model binding and validation errors into InvalidProbelemDetails and return  400 status code, 
         but in REST rules we need to return 422 status code for validation model errors and wrap 
         the errors in problem details
        */
        options.InvalidModelStateResponseFactory = context =>
        {
            /*
             The majority of model binding errors throw an exception so wa are going to use this rule 
             to dinstinct between binding and validation errors
             ModelState.Values is a collection who contains all values of dictionnary so basically a 
             ModelState object is type ModelStateDictionary a dictionnary that contains the attribut as key 
             and ModelStateEntry as value and the value contains ModelErrorCollections and this collection
             is a collection of ModelError who contain Exception
             */

            var hasBindingError = context.ModelState.Values
            .SelectMany(entry => entry.Errors)
            .Any(err => err.Exception is not null);

            var statusCode = hasBindingError ? StatusCodes.Status400BadRequest
            : StatusCodes.Status422UnprocessableEntity;

            // Here we create a problemDetails object 
            var problemDetails = new ValidationProblemDetails(context.ModelState)
            {
                Status = statusCode,
                Title = hasBindingError ? "Request binding failed" : "Request validation failed",
                Detail = hasBindingError ? "One or more request values could not be bound." :
                "One or more validation rules were violated."
            };

            problemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
            return new ObjectResult(problemDetails)
            {
                StatusCode = statusCode
            };
        };
    });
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
