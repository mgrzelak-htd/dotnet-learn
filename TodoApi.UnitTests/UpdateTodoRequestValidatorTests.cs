using FluentValidation.TestHelper;
using TodoApi.Contracts.Todos;

namespace TodoApi.UnitTests;

public class UpdateTodoRequestValidatorTests
{
    private readonly UpdateTodoRequestValidator _validator = new();

    [Fact]
    public void Only_title_passes()
    {
        _validator.TestValidate(new UpdateTodoRequest { Title = "x" }).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Only_completed_passes()
    {
        _validator.TestValidate(new UpdateTodoRequest { Completed = true }).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Empty_request_fails()
    {
        _validator.TestValidate(new UpdateTodoRequest()).ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Blank_title_fails()
    {
        _validator.TestValidate(new UpdateTodoRequest { Title = "" }).ShouldHaveValidationErrorFor(x => x.Title);
    }
}
