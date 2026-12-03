using ClientManagementAPI.DTOs;
using ClientManagementAPI.Interfaces;
using FluentValidation;
using ClientManagementAPI.DTO.ProductDTO;

namespace ClientManagementAPI.Validators
{

    public class ProductCreateDtoValidator : AbstractValidator<ProductCreateDto>
    {
        private readonly IProductService _productService;

        public ProductCreateDtoValidator(IProductService productService)
        {
            _productService = productService;

            RuleFor(x => x.Name)
                .NotNull()
                .NotEmpty()
                .WithMessage("Name is required.");

            RuleFor(x => x.Price)
                .NotNull()
                .NotEmpty()
                .WithMessage("Price is null, or not create.")
                .GreaterThan(0)
                .WithMessage("Price must be greater than 0.");

            RuleFor(x => x.Quantity)
                .NotNull()
                .NotEmpty()
                .WithMessage("Quantity is null, or not create.")
                .GreaterThanOrEqualTo(0)
                .WithMessage("Quantity must be greater than or equal to 0.");

        }
    }
 }
