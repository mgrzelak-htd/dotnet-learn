using FluentValidation.TestHelper;
using TodoApi.Contracts.Todos;

namespace TodoApi.UnitTests;

public class CreateTodoRequestValidatorTests
{
    private readonly CreateTodoRequestValidator _validator = new();

    [Fact]
    public void Validate_ValidRequest_PassesValidation()
    {
        var result = _validator.TestValidate(new CreateTodoRequest { Title = "Buy milk" });

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_EmptyTitle_FailsValidation(string title)
    {
        var result = _validator.TestValidate(new CreateTodoRequest { Title = title });

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Validate_TitleLongerThan200Chars_FailsValidation()
    {
        var result = _validator.TestValidate(new CreateTodoRequest { Title = new string('a', 201) });

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }
}
