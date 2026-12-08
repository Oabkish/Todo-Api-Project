using System.ComponentModel.DataAnnotations;
using TodoApi.Models;

namespace TodoApi.Tests;

public class TodoItemValidationTests
{
    private static bool IsValid(TodoItem item)
    {
        var context = new ValidationContext(item);
        var errors = new List<ValidationResult>();
        return Validator.TryValidateObject(item, context, errors, validateAllProperties: true);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Title_EmptyOrSpaces_IsInvalid(string title)
    {
        var item = new TodoItem { Title = title };

        Assert.False(IsValid(item));
    }

    [Fact]
    public void Title_Missing_IsInvalid()
    {
        var item = new TodoItem();

        Assert.False(IsValid(item));
    }

    [Fact]
    public void Title_WithText_IsValid()
    {
        var item = new TodoItem { Title = "Clean my room" };

        Assert.True(IsValid(item));
    }
}