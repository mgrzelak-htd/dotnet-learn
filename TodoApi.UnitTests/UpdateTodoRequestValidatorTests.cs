using FluentValidation.TestHelper;
using TodoApi.Contracts.Todos;

namespace TodoApi.UnitTests;

public class UpdateTodoRequestValidatorTests
{
    private readonly UpdateTodoRequestValidator _validator = new();

    [Fact]
    public void Validate_OnlyTitle_PassesValidation()
    {
        var result = _validator.TestValidate(new UpdateTodoRequest { Title = "x" });

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_OnlyCompleted_PassesValidation()
    {
        var result = _validator.TestValidate(new UpdateTodoRequest { Completed = true });

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_EmptyRequest_FailsValidation()
    {
        var result = _validator.TestValidate(new UpdateTodoRequest());

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Validate_BlankTitle_FailsValidation()
    {
        var result = _validator.TestValidate(new UpdateTodoRequest { Title = "" });

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }
}
