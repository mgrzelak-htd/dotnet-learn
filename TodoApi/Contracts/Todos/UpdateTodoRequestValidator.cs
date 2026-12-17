using FluentValidation;

namespace TodoApi.Contracts.Todos;

public class UpdateTodoRequestValidator : AbstractValidator<UpdateTodoRequest>
{
    public UpdateTodoRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200).When(x => x.Title is not null);

        RuleFor(x => x.Title).NotNull()
            .When(x => x.Completed is null)
            .WithMessage("At least one of Title or Completed must be provided.");
    }
}
