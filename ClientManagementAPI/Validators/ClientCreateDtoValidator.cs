using ClientManagementAPI.DTO.ClientDTO;
using ClientManagementAPI.Interfaces;
using FluentValidation;

public class ClientCreateDtoValidator : AbstractValidator<ClientCreateDto>
{
    private readonly IClientsService _clientsService;
    public ClientCreateDtoValidator(IClientsService clientsService)
    {


        RuleFor(x => x.FullName)
            .NotEmpty()            
            .WithMessage("FullName is required.")
            .MinimumLength(2)
            .WithMessage("FullName must contain at least 2 characters.")
            .MaximumLength(100)
            .WithMessage("FullName cannot exceed 100 characters.");

        _clientsService = clientsService;

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MustAsync(async (email, cancellation) =>
            {
                return !await _clientsService.EmailExistsAsync(email);
            })
            .WithMessage("A client with this Email already exists.");


        RuleFor(x => x.Phone)
            .NotEmpty()
            .WithMessage("Phone is required.")
            .Matches(@"^\+?[0-9\s\-\(\)]{7,20}$")
            .WithMessage("Phone must contain a valid phone number.");
    }
}
