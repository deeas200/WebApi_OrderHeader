using FluentValidation;
namespace WebApi_OrderHeader.ApplicationServices.Dtos.OrderDtos.Validators
{
        public class UpdateOrderDtoValidator : AbstractValidator<UpdateOrderDto>
        {
            public UpdateOrderDtoValidator()
            {
                RuleFor(x => x.CustomerName)
                    .NotEmpty().WithMessage("نام مشتری الزامی است")
                    .MaximumLength(200).WithMessage("نام مشتری حداکثر 200 کاراکتر می‌تواند باشد");

                RuleFor(x => x.OrderDate)
                    .NotEmpty().WithMessage("تاریخ سفارش الزامی است")
                    .LessThanOrEqualTo(DateTime.Now).WithMessage("تاریخ سفارش نمی‌تواند در آینده باشد");

                RuleFor(x => x.OrderItems)
                    .NotEmpty().WithMessage("حداقل یک آیتم برای سفارش الزامی است");

                RuleForEach(x => x.OrderItems)
                    .SetValidator(new UpdateOrderItemDtoValidator());
            }
        }

        public class UpdateOrderItemDtoValidator : AbstractValidator<UpdateOrderItemDto>
        {
            public UpdateOrderItemDtoValidator()
            {
                RuleFor(x => x.Id)
                    .GreaterThan(0).WithMessage("شناسه آیتم نامعتبر است");

                RuleFor(x => x.ProductName)
                    .NotEmpty().WithMessage("نام محصول الزامی است")
                    .MaximumLength(200).WithMessage("نام محصول حداکثر 200 کاراکتر می‌تواند باشد");

                RuleFor(x => x.Quantity)
                    .GreaterThan(0).WithMessage("تعداد باید بیشتر از 0 باشد")
                    .LessThanOrEqualTo(1000).WithMessage("تعداد حداکثر 1000 واحد می‌تواند باشد");

                RuleFor(x => x.UnitPrice)
                    .GreaterThan(0).WithMessage("قیمت واحد باید بیشتر از 0 باشد")
                    .LessThanOrEqualTo(100000000).WithMessage("قیمت واحد حداکثر 100,000,000 می‌تواند باشد");
            }
        }
    
}
