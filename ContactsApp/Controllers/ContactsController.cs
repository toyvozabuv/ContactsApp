using ContactsApp.API.Requests;
using ContactsApp.Application.DTOs;
using ContactsApp.Application.Interfaces;
using ContactsApp.Application.Models;
using ContactsApp.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ContactsApp.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ContactsController : ControllerBase
    {
        private readonly IContactService _contactService;
        public ContactsController(IContactService contactService)
        {
            _contactService = contactService;
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateContactRequest request)
        {
            var contact = new ContactDto
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Email = request.Email,
                Phone = request.Phone,
                CreatedAt = DateTime.UtcNow,
            };

            var res = await _contactService.CreateAsync(contact);

            return Ok(res);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var res = await _contactService.GetByIdAsync(id);
            if (res == null) return NotFound();
            return Ok(res);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _contactService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateContactRequest request)
        {
            var contact = new ContactDto
            {
                Id = id,
                Name = request.Name,
                Email = request.Email,
                Phone = request.Phone,
                CreatedAt = DateTime.UtcNow,
            };
            var res = await _contactService.UpdateAsync(id, contact);
            if (res == null) return NotFound();
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] ContactQuery query)
            => Ok(await _contactService.GetContactsAsync(query));


        [HttpPut("bulk-merge")]
        public async Task<IActionResult> BulkMerge([FromBody] List<CreateContactRequest> contacts)
        {
            if (contacts == null || !contacts.Any())
                return BadRequest("Contacts list is empty");

            var dtos = contacts.Select(c => new ContactDto
            {
                Id = Guid.NewGuid(),
                Name = c.Name,
                Email = c.Email,
                Phone = c.Phone,
                CreatedAt = DateTime.UtcNow
            }).ToList();

            await _contactService.BulkMergeAsync(dtos);

            return NoContent();
        }

    }
}
