using FluentValidation;
using Sanad.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.Core.Validators
{
    public class UpdateUserProfileValidator
    : AbstractValidator<UpdateUserProfileDto>
    {
        public UpdateUserProfileValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("الاسم مطلوب")
                .MinimumLength(3).WithMessage("الاسم قصير جدًا");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("رقم الهاتف مطلوب")
                .Matches(@"^01[0-2,5]{1}[0-9]{8}$")
                .WithMessage("رقم الهاتف غير صحيح");

            RuleFor(x => x.Age)
                .InclusiveBetween(12, 100)
                .WithMessage("السن غير منطقي");
        }
    }

}
