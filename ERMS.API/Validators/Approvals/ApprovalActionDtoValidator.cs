using ERMS.Core.DTOs;
using FluentValidation;
namespace ERMS.API.Validators.Approvals
{
    public class ApprovalActionDtoValidator : AbstractValidator<ApprovalActionDto>
    {
        public ApprovalActionDtoValidator()
        {
            RuleFor(x => x.ActionByUserId)
                .GreaterThan(0)
                .WithMessage("ActionByUserId is required");

            RuleFor(x => x.Comment)
                .MaximumLength(500)
                .WithMessage("Comment cannot exceed 500 characters");
        }
    }
}
