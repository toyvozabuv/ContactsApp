using ContactsApp.API.Requests;
using ContactsApp.Application.DTOs;
using ContactsApp.Domain.Enums;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using Xunit;

public class CustomFieldsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public CustomFieldsControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private HttpClient GetClient() => _factory.CreateClient();

    [Fact]
    public async Task Create_ReturnsCreatedCustomField()
    {
        var client = GetClient();

        var request = new CreateCustomFieldRequest
        {
            Name = "VIP Status",
            Type = CustomFieldType.Boolean
        };

        var response = await client.PostAsJsonAsync("/CustomFields", request);
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var field = await response.Content.ReadFromJsonAsync<CustomFieldDto>();
        field.Should().NotBeNull();
        field!.Name.Should().Be("VIP Status");
        field.Type.Should().Be(CustomFieldType.Boolean);
    }

    [Fact]
    public async Task GetAll_ReturnsCustomFields()
    {
        var client = GetClient();

        var request = new CreateCustomFieldRequest { Name = "Age", Type = CustomFieldType.Integer };
        await client.PostAsJsonAsync("/CustomFields", request);

        var response = await client.GetAsync("/CustomFields");
        response.EnsureSuccessStatusCode();

        var fields = await response.Content.ReadFromJsonAsync<List<CustomFieldDto>>();
        fields.Should().NotBeNull();
        fields!.Count.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Delete_RemovesCustomField()
    {
        var client = GetClient();

        var createRequest = new CreateCustomFieldRequest { Name = "TestField", Type = CustomFieldType.String };
        var createResponse = await client.PostAsJsonAsync("/CustomFields", createRequest);
        var field = await createResponse.Content.ReadFromJsonAsync<CustomFieldDto>();

        var deleteResponse = await client.DeleteAsync($"/CustomFields/{field!.Id}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task AssignValue_Succeeds_WhenValid()
    {
        var client = GetClient();

        var contactRequest = new CreateContactRequest { Name = "Test", Email = "test@t.com" };
        var contactResponse = await client.PostAsJsonAsync("/Contacts", contactRequest);
        var contact = await contactResponse.Content.ReadFromJsonAsync<ContactDto>();

        var fieldRequest = new CreateCustomFieldRequest { Name = "VIP", Type = CustomFieldType.Boolean };
        var fieldResponse = await client.PostAsJsonAsync("/CustomFields", fieldRequest);
        var field = await fieldResponse.Content.ReadFromJsonAsync<CustomFieldDto>();

        var assignRequest = new AssignCustomFieldRequest
        {
            ContactId = contact!.Id,
            FieldId = field!.Id,
            Value = true
        };

        var assignResponse = await client.PostAsJsonAsync("/CustomFields/assign", assignRequest);
        assignResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task AssignValue_ReturnsBadRequest_WhenValueIsNull()
    {
       var client = GetClient();

        var assignRequest = new AssignCustomFieldRequest
        {
            ContactId = Guid.NewGuid(),
            FieldId = Guid.NewGuid(),
            Value = null
        };

        var response = await client.PostAsJsonAsync("/CustomFields/assign", assignRequest);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}