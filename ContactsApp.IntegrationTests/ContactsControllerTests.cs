using ContactsApp.API.Requests;
using ContactsApp.Application.DTOs;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

namespace ContactsApp.Tests
{
    public class ContactsControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public ContactsControllerTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        private HttpClient GetClient() => _factory.CreateClient();

        [Fact]
        public async Task Create_ReturnsCreatedContact()
        {
            var client = GetClient();

            var request = new CreateContactRequest
            {
                Name = "Alice",
                Email = "alice@test.com",
                Phone = "12345",
            };

            var response = await client.PostAsJsonAsync("Contacts", request);

            response.EnsureSuccessStatusCode();

            var created = await response.Content.ReadFromJsonAsync<ContactDto>();
            created.Should().NotBeNull();
            created!.Name.Should().Be("Alice");
            created.Email.Should().Be("alice@test.com");
        }

        [Fact]
        public async Task GetById_ReturnsContact()
        {
            var client = GetClient();

            // First, create a contact
            var request = new CreateContactRequest
            {
                Name = "Bob",
                Email = "bob@test.com",
                Phone = "54321"
            };

            var createResponse = await client.PostAsJsonAsync("/Contacts", request);
            var created = await createResponse.Content.ReadFromJsonAsync<ContactDto>();

            var getResponse = await client.GetAsync($"Contacts/{created!.Id}");
            getResponse.EnsureSuccessStatusCode();

            var contact = await getResponse.Content.ReadFromJsonAsync<ContactDto>();
            contact!.Name.Should().Be("Bob");
            contact.Email.Should().Be("bob@test.com");
        }

        [Fact]
        public async Task Update_ReturnsUpdatedContact()
        {
            var client = GetClient();

            var createRequest = new CreateContactRequest
            {
                Name = "Charlie",
                Email = "charlie@test.com"
            };

            var createResponse = await client.PostAsJsonAsync("Contacts", createRequest);
            var created = await createResponse.Content.ReadFromJsonAsync<ContactDto>();

            var updateRequest = new UpdateContactRequest
            {
                Name = "Charlie Updated",
                Phone = "9999"
            };

            var updateResponse = await client.PutAsJsonAsync($"Contacts/{created!.Id}", updateRequest);
            updateResponse.EnsureSuccessStatusCode();

            var updated = await updateResponse.Content.ReadFromJsonAsync<ContactDto>();
            updated!.Name.Should().Be("Charlie Updated");
            updated.Phone.Should().Be("9999");
        }

        [Fact]
        public async Task Delete_RemovesContact()
        {
            var client = GetClient();

            var createRequest = new CreateContactRequest
            {
                Name = "David",
                Email = "david@test.com"
            };

            var createResponse = await client.PostAsJsonAsync("Contacts", createRequest);
            var created = await createResponse.Content.ReadFromJsonAsync<ContactDto>();

            var deleteResponse = await client.DeleteAsync($"Contacts/{created!.Id}");
            deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var getResponse = await client.GetAsync($"Contacts/{created.Id}");
            getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task BulkMerge_UpdatesAndInsertsContacts()
        {
            var client = GetClient();

            var bulkContacts = new List<CreateContactRequest>
        {
            new() { Name = "Eve", Email = "eve@test.com" },
            new() { Name = "Frank", Email = "frank@test.com" }
        };

            var response = await client.PutAsJsonAsync("Contacts/bulk-merge", bulkContacts);
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            // Verify both contacts exist
            foreach (var c in bulkContacts)
            {
                var getResponse = await client.GetAsync($"Contacts/{c.Email}");
                getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            }
        }
    }
}

