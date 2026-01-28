using ERMS.Core.DTOs.ExpenseRequest;
using FluentValidation;
namespace ERMS.API.Validators.ExpenseRequests
{
    public class CreateExpenseRequestDtoValidator : AbstractValidator<CreateExpenseRequestDto>
    {
        public CreateExpenseRequestDtoValidator()
        { 
            RuleFor(x => x.Amount)
                .GreaterThan(0)
                .WithMessage("Amount must be greater than zero.");
            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("Description is required.")
                .MaximumLength(1000);
            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Title is required.")
                .MaximumLength(100);
            RuleFor(x => x.Category)
              .NotEmpty().WithMessage("Please select a category.");

            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("User ID is required.")
                .GreaterThan(0).WithMessage("Invalid User ID.");
        }
    }
}
