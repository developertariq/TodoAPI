using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TodoAPI.DTOs;
using TodoAPI.Models;
using Xunit;

namespace TodoAPI.Tests;

public class TodoRequestTests
{
    private static IList<ValidationResult> ValidateModel(object model)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(model, serviceProvider: null, items: null);
        Validator.TryValidateObject(model, context, results, validateAllProperties: true);
        return results;
    }

    private static bool IsValid(object model)
    {
        var results = new List<ValidationResult>();
        return Validator.TryValidateObject(
            model, new ValidationContext(model), results, validateAllProperties: true);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateRequest_MissingOrBlankTitle_FailsValidation(string? invalidTitle)
    {
        var request = new CreateTodoRequest { Title = invalidTitle!, IsComplete = false };
        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            request, new ValidationContext(request), results, validateAllProperties: true);

        Assert.False(isValid);
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateTodoRequest.Title)));
    }

    [Theory]
    [InlineData(200, true)]
    [InlineData(201, false)]
    public void CreateRequest_TitleLength_ChecksBoundary(int length, bool expectedValid)
    {
        var request = new CreateTodoRequest { Title = new string('a', length), IsComplete = false };

        Assert.Equal(expectedValid, IsValid(request));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateRequest_MissingOrBlankTitle_FailsValidation(string? invalidTitle)
    {
        var request = new UpdateTodoRequest { Title = invalidTitle!, IsComplete = true };
        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            request, new ValidationContext(request), results, validateAllProperties: true);

        Assert.False(isValid);
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(UpdateTodoRequest.Title)));
    }

    [Theory]
    [InlineData(200, true)]
    [InlineData(201, false)]
    public void UpdateRequest_TitleLength_ChecksBoundary(int length, bool expectedValid)
    {
        var request = new UpdateTodoRequest { Title = new string('a', length), IsComplete = true };

        Assert.Equal(expectedValid, IsValid(request));
    }
}
