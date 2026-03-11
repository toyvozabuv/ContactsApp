using Azure.Core;
using ContactsApp.Application.DTOs;
using ContactsApp.Application.Interfaces;
using ContactsApp.Domain.Entities;
using ContactsApp.Domain.Enums;
using ContactsApp.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ContactsApp.Application.Services
{
    public class CustomFieldService : ICustomFieldService
    {
        private readonly SqlServerDbContext _context;

        public CustomFieldService(SqlServerDbContext context)
        {
            _context = context;
        }

        public async Task<CustomFieldDto> CreateAsync(CustomFieldDto newField)
        {
            var field = new CustomField
            {
                Id = Guid.NewGuid(),
                Name = newField.Name,
                Type = newField.Type
            };

            _context.CustomFields.Add(field);

            await _context.SaveChangesAsync();

            return new CustomFieldDto
            {
                Id = field.Id,
                Name = field.Name,
                Type = field.Type
            };
        }

        public async Task<List<CustomFieldDto>> GetAllAsync()
        {
            return await _context.CustomFields
                .Select(f => new CustomFieldDto
                {
                    Id = f.Id,
                    Name = f.Name,
                    Type = f.Type
                })
                .ToListAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var field = await _context.CustomFields.FindAsync(id);

            if (field == null) return;

            _context.CustomFields.Remove(field);

            await _context.SaveChangesAsync();
        }

        public async Task AssignValueAsync(Guid ContactId, Guid FieldId, object Value)
        {
            var definition = await _context.CustomFields
            .FirstOrDefaultAsync(f => f.Id == FieldId);

            var value = new ContactCustomFieldValue
            {
                Id = Guid.NewGuid(),
                ContactId = ContactId,
                CustomFieldId = FieldId
            };

            switch (definition.Type)
            {
                case CustomFieldType.String:
                    value.StringValue = Value.ToString();
                    break;

                case CustomFieldType.Integer:
                    value.IntValue = Convert.ToInt32(Value);
                    break;

                case CustomFieldType.Boolean:
                    value.BoolValue = Convert.ToBoolean(Value);
                    break;
            }

            _context.ContactCustomFieldValues.Add(value);

            await _context.SaveChangesAsync();
        }

    }
}
