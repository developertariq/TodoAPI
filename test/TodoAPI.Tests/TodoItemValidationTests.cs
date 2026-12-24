using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TodoAPI.Models;
using Xunit;

namespace TodoAPI.Tests;

public class TodoItemValidationTests
{
    private static IList<ValidationResult> ValidateModel(object model)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(model, serviceProvider: null, items: null);
        Validator.TryValidateObject(model, context, results, validateAllProperties: true);
        return results;
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void TodoItem_MissingOrBlankTitle_FailsValidation(string? invalidTitle)
    {
        // Arrange
        var item = new TodoItem { Id = 1, Title = invalidTitle, IsComplete = false };

        // Act
        var validationResults = ValidateModel(item);

        // Assert
        Assert.NotEmpty(validationResults);
        Assert.Contains(validationResults, r => r.MemberNames.Contains(nameof(TodoItem.Title)));
    }

    [Fact]
    public void TodoItem_ValidTitle_PassesValidation()
    {
        // Arrange
        var item = new TodoItem { Id = 1, Title = "Complete xUnit suite", IsComplete = false };

        // Act
        var validationResults = ValidateModel(item);

        // Assert
        Assert.Empty(validationResults);
    }
    
    [Fact]
    public void TodoItem_TitleAtMaxLength200_PassesValidation()
    {
        // Arrange
        var item = new TodoItem { Id = 1, Title = new string('a', 200), IsComplete = false };

        // Act
        var validationResults = ValidateModel(item);

        // Assert
        Assert.Empty(validationResults);
    }

    [Fact]
    public void TodoItem_TitleExceeds200Characters_FailsValidation()
    {
        // Arrange
        var item = new TodoItem { Id = 1, Title = new string('a', 201), IsComplete = false };

        // Act
        var validationResults = ValidateModel(item);

        // Assert
        Assert.NotEmpty(validationResults);
        Assert.Contains(validationResults, r => r.ErrorMessage == "Title cannot exceed 200 characters.");
    }

}
