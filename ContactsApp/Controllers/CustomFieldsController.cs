using ContactsApp.API.Requests;
using ContactsApp.Application.DTOs;
using ContactsApp.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

namespace ContactsApp.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CustomFieldsController : ControllerBase
    {
        private readonly ICustomFieldService _customFieldService;
        public CustomFieldsController(ICustomFieldService customFieldService)
        {
            _customFieldService = customFieldService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCustomFieldRequest request)
        {
            var customField = new CustomFieldDto
            {
                Name = request.Name,
                Type = request.Type
            };

            var field = await _customFieldService.CreateAsync(customField);
            return CreatedAtAction(nameof(Create), new { id = field.Id }, field);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var fields = await _customFieldService.GetAllAsync();
            return Ok(fields);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _customFieldService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("assign")]
        public async Task<IActionResult> AssignValue([FromBody] AssignCustomFieldRequest request)
        {
            if (request.Value == null)
                return BadRequest("Value is required.");

            await _customFieldService.AssignValueAsync(request.ContactId, request.FieldId, request.Value);
            return NoContent();
        }

    }
}
