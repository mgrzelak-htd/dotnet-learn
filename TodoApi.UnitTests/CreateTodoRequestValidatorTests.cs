using FluentValidation.TestHelper;
using TodoApi.Contracts.Todos;

namespace TodoApi.UnitTests;

public class CreateTodoRequestValidatorTests
{
    private readonly CreateTodoRequestValidator _validator = new();

    [Fact]
    public void Valid_request_passes()
    {
        var result = _validator.TestValidate(new CreateTodoRequest { Title = "Buy milk" });

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Empty_title_fails(string title)
    {
        var result = _validator.TestValidate(new CreateTodoRequest { Title = title });

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Title_longer_than_200_chars_fails()
    {
        var result = _validator.TestValidate(new CreateTodoRequest { Title = new string('a', 201) });

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }
}
