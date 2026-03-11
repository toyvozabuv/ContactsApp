using ContactsApp.Domain.Enums;

namespace ContactsApp.API.Requests
{
    public class CreateCustomFieldRequest
    {
        public string Name { get; set; }

        public CustomFieldType Type { get; set; } 
    }
}
