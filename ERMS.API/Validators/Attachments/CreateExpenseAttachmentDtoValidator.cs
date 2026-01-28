using ERMS.Core.DTOs.ExpenseAttachment;
using FluentValidation;

namespace ERMS.API.Validators.Attachments
{
    public class CreateExpenseAttachmentDtoValidator : AbstractValidator<CreateExpenseAttachmentDto>
    {
        public CreateExpenseAttachmentDtoValidator() 
        {
             RuleFor(x=> x.ExpenseRequestId)
                .GreaterThan(0).WithMessage("ExpenseRequestId required and must be greater than 0.");

            RuleFor(x=>x.FilePath)
                .NotEmpty().WithMessage("FilePath is required.")
                .MaximumLength(500).WithMessage("FilePath must not exceed 500 characters.");
        }
    }
}
