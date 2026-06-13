using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using WebApi_OrderHeader.ApplicationServices.Dtos.OrderDtos;
using WebApi_OrderHeader.ApplicationServices.Dtos.OrderDtos.Validators;
using WebApi_OrderHeader.ApplicationServices.Services;
using WebApi_OrderHeader.ApplicationServices.Services.Contract;
using WebApi_OrderHeader.Models.DBContext;
using WebApi_OrderHeader.Models.Services.Contracts;
using WebApi_OrderHeader.Models.Services.Repositories;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
// بعد از ثبت Repository
builder.Services.AddScoped<IOrderService, OrderServices>();
//builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();  // ✅ این رو اضافه کن
builder.Services.AddSwaggerGen();
//builder.Services.AddControllers()
//    .AddFluentValidation(fv =>
//    {
//        // ثبت خودکار همه Validatorها
//        fv.RegisterValidatorsFromAssemblyContaining<CreateOrderDtoValidator>();
//        // غیرفعال کردن اعتبارسنجی پیش‌فرض MVC
//        fv.DisableDataAnnotationsValidation = true;
//    });

// همچنین می‌توانید به صورت دستی ثبت کنید:
builder.Services.AddScoped<IValidator<CreateOrderDto>, CreateOrderDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateOrderDto>, UpdateOrderDtoValidator>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();      // ✅ این رو اضافه کن
    app.UseSwaggerUI();    // ✅ این رو اضافه کن
    //app.UseSwaggerUI(options => // این خط Swagger UI را فعال می‌کند
    //{
    //    options.SwaggerEndpoint("/openapi/v1.json", "Order API V1");
    //});
    //app.UseSwaggerUI(); // بعد از نصب پکیج کار می‌کند
    // app.UseScalarApiReference(); // رابط کاربری مدرن
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
