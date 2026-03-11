namespace ContactsApp.API.Requests
{
    public class AssignCustomFieldRequest
    {
        public Guid ContactId { get; set; }

        public Guid FieldId { get; set; }

        public object Value { get; set; }
    }
}
