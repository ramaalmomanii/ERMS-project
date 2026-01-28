using ERMS.Core.DTOs.ExpenseRequest;
using FluentValidation;

namespace ERMS.API.Validators.ExpenseRequests
{
    public class UpdateExpenseRequestDtoValidator : AbstractValidator<UpdateExpenseRequestDto>
    {
        public UpdateExpenseRequestDtoValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Expense Request Id must be greater than 0.");
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.");
            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Description cannot exceed 0100 characters.");
            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Amount must be greater than 0.");
            RuleFor(x => x.Category)
               .NotEmpty().WithMessage("Please select a category.");

        }
    }
}
