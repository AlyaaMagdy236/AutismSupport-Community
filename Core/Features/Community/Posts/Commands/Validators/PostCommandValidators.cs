using Core.Features.Community.Posts.Commands.Models;
using FluentValidation;

namespace Core.Features.Community.Posts.Commands.Validators
{
    public class CreatePostValidator : AbstractValidator<CreatePostCommand>
    {
        public CreatePostValidator()
        {
            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("محتوى البوست مطلوب")
                .MaximumLength(2000).WithMessage("المحتوى يجب ألا يتجاوز 2000 حرف");

            RuleFor(x => x.PhotoUrl)
                .MaximumLength(500).WithMessage("رابط الصورة طويل جداً")
                .When(x => !string.IsNullOrEmpty(x.PhotoUrl));
        }
    }

    public class ModeratePostValidator : AbstractValidator<ModeratePostCommand>
    {
        public ModeratePostValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id غير صحيح");
            RuleFor(x => x.Note).MaximumLength(500).WithMessage("الملاحظة طويلة جداً");
        }
    }
}
