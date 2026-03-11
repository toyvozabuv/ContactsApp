using System;
using System.Collections.Generic;
using System.Text;

namespace ContactsApp.Application.Models
{
    public class PagedResult<T>
    {
        public int Total { get; set; }

        public List<T> Items { get; set; }
    }
}
