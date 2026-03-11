using System;
using System.Collections.Generic;
using System.Text;

namespace ContactsApp.Application.Models
{
    public class ContactQuery
    {
        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public string? Search { get; set; }

        public string SortBy { get; set; } = "CreatedAt";

        public bool Desc { get; set; } = true;
    }
}
