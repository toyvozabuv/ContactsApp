using ContactsApp.Application.DTOs;
using ContactsApp.Application.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ContactsApp.Application.Interfaces
{
    public interface IContactService
    {
        Task<ContactDto> CreateAsync(ContactDto request);

        Task<PagedResult<ContactDto>> GetContactsAsync(ContactQuery query);

        Task<ContactDto?> GetByIdAsync(Guid id);

        Task<ContactDto?> UpdateAsync(Guid id, ContactDto request);

        Task DeleteAsync(Guid id);

        Task BulkMergeAsync(List<ContactDto> contacts);
    }
}
