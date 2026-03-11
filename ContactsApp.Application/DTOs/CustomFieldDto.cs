using ContactsApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ContactsApp.Application.DTOs
{
    public class CustomFieldDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public CustomFieldType Type { get; set; }
    }
}
