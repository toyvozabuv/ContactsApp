using ContactsApp.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ContactsApp.Application.Interfaces
{
    public interface ICustomFieldService
    {
        Task<List<CustomFieldDto>> GetAllAsync();

        Task<CustomFieldDto> CreateAsync(CustomFieldDto request);

       Task DeleteAsync(Guid id);

        Task AssignValueAsync(Guid ContactId, Guid FieldId, object Value);
    }
}
