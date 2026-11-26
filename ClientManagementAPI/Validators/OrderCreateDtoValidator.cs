using ClientManagementAPI.DTO.OrderDTO;
using ClientManagementAPI.DTOs;
using ClientManagementAPI.Interfaces;
using FluentValidation;

namespace ClientManagementAPI.Validators
{
    public class OrderCreateDtoValidator : AbstractValidator<CreateOrderDto>
    {
        private readonly IOrdersService _ordersService;

        public OrderCreateDtoValidator(IOrdersService ordersService)
        { 
            _ordersService = ordersService;

            RuleFor(x => x.ClientId)
                .NotNull()
                .NotEmpty()
                .WithMessage("id is required.");


            RuleFor(x => x.TotalAmount)
                .GreaterThan(0)
                .WithMessage("Need > 0.");
        }
    }

}

