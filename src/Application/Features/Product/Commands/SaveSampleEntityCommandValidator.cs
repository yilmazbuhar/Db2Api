using FluentValidation;

namespace Db2Api.Application
{
    public class SaveSampleEntityCommandValidator : AbstractValidator<AddProductCommand>
    {
        public SaveSampleEntityCommandValidator()
        {
            RuleFor(x => x.ProductName)
                .NotNull()
                .Length(0, 20)
                .NotEmpty().WithMessage("SaveSampleEntityCommand_Name_NotNull");
            
            RuleFor(x => x.Tags)
                .NotNull()
                .Length(0, 5)
                .NotEmpty().WithMessage("SaveSampleEntityCommand_Type_NotNull");
                
        }
    }
}