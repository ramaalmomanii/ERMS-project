using ERMS.Core.DTOs.Users;
using FluentValidation;
namespace ERMS.API.Validators.User
{
    public class UpdateUserDtoValidator : AbstractValidator<UpdateUserDto>
    {
        public UpdateUserDtoValidator() 
        {
            RuleFor(x => x.Id)
            .GreaterThan(0);

            RuleFor(x => x.FullName)
                .NotEmpty()
                .MinimumLength(3)
                .MaximumLength(100);

            RuleFor(x => x.Role)
                .IsInEnum()
                .WithMessage("Invalid user role");

        }
    }
}
