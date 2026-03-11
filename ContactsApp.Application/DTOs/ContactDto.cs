using System;
using System.Collections.Generic;
using System.Text;

namespace ContactsApp.Application.DTOs
{
    public class ContactDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
