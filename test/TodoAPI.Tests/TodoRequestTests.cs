using System.ComponentModel.DataAnnotations;
using TodoAPI.DTOs;
using Xunit;

namespace TodoAPI.Tests;

public class TodoRequestTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void MissingOrBlankTitle_FailsValidation(string? invalidTitle)
    {
        var request = new CreateTodoRequest(invalidTitle!, false);
        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            request, new ValidationContext(request), results, validateAllProperties: true);

        Assert.False(isValid);
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateTodoRequest.Title)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateRequest_MissingOrBlankTitle_FailsValidation(string? invalidTitle)
    {
        var request = new UpdateTodoRequest(1, invalidTitle!, true);
        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            request, new ValidationContext(request), results, validateAllProperties: true);

        Assert.False(isValid);
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(UpdateTodoRequest.Title)));
    }
}
