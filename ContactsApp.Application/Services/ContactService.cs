using ContactsApp.Application.DTOs;
using ContactsApp.Application.Interfaces;
using ContactsApp.Application.Models;
using ContactsApp.Domain.Entities;
using ContactsApp.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace ContactsApp.Application.Services
{
    public class ContactService : IContactService
    {
        private readonly SqlServerDbContext _context;

        public ContactService(SqlServerDbContext context)
        {
            _context = context;
        }
        public async Task<ContactDto> CreateAsync(ContactDto conatct)
        {
            var contact = new Contact
            {
                Id = Guid.NewGuid(),
                Name = conatct.Name,
                Email = conatct.Email,
                Phone = conatct.Phone,
                CreatedAt = DateTime.UtcNow
            };

            _context.Contacts.Add(contact);

            await _context.SaveChangesAsync();

            return conatct;
        }

        public async Task<ContactDto?> UpdateAsync(Guid id, ContactDto updatedContact)
        {
            var contact = await _context.Contacts.FindAsync(id);

            if (contact == null) return null;

            _context.Entry(contact).CurrentValues.SetValues(updatedContact);
            await _context.SaveChangesAsync();
            return updatedContact;
        }

        public async Task DeleteAsync(Guid id)
        {
            var contact = await _context.Contacts.FindAsync(id);

            if (contact == null) return;

            _context.Contacts.Remove(contact);

            await _context.SaveChangesAsync();
        }

        public async Task<ContactDto?> GetByIdAsync(Guid id)
        {
            var contact = await _context.Contacts
                .Include(c => c.CustomFields)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contact == null) return null;

            var contactDto = new ContactDto
            {
                Id = contact.Id,
                Name = contact.Name,
                Email = contact.Email,
                Phone = contact.Phone,
                CreatedAt = contact.CreatedAt
            };

            return contactDto;
        }

        public async Task<PagedResult<ContactDto>> GetContactsAsync(ContactQuery query)
        {
            var contactsQuery = _context.Contacts.AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                contactsQuery = contactsQuery.Where(c =>
                    c.Name.Contains(query.Search) ||
                    c.Email.Contains(query.Search) ||
                    c.Phone.Contains(query.Search));
            }

            contactsQuery = query.Desc
                ? contactsQuery.OrderByDescending(c => c.CreatedAt)
                : contactsQuery.OrderBy(c => c.CreatedAt);

            var total = await contactsQuery.CountAsync();

            var contacts = await contactsQuery
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(c => new ContactDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Email = c.Email,
                    Phone = c.Phone,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();

            return new PagedResult<ContactDto>
            {
                Total = total,
                Items = contacts
            };
        }

        public async Task BulkMergeAsync(List<ContactDto> contacts)
        {
            var emails = contacts.Select(c => c.Email).ToList();

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existing = await _context.Contacts
                    .Where(c => emails.Contains(c.Email))
                    .ToListAsync();

                var existingEmails = existing.Select(c => c.Email).ToHashSet();

                foreach (var request in contacts)
                {
                    var match = existing.FirstOrDefault(c => c.Email == request.Email);

                    if (match != null)
                    {
                        match.Name = request.Name;
                        match.Email = request.Email;
                        match.Phone = request.Phone;
                    }
                    else
                    {
                        _context.Contacts.Add(new Contact
                        {
                            Id = Guid.NewGuid(),
                            Name = request.Name,
                            Email = request.Email,
                            Phone = request.Phone,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }

                var toRemove = await _context.Contacts
                    .Where(c => !emails.Contains(c.Email))
                    .ToListAsync();

                _context.Contacts.RemoveRange(toRemove);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}





