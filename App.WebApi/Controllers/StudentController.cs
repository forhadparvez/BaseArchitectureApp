using App.Core.DTOs;
using App.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace App.WebApi.Controllers
{
    // WebAPI/Controllers/StudentController.cs
    //[Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _studentService.GetAllAsync());

        [HttpPost]
        public async Task<IActionResult> Create(StudentDto dto) => Ok(await _studentService.CreateAsync(dto));

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, StudentDto dto)
        {
            var updated = await _studentService.UpdateAsync(id, dto);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _studentService.DeleteAsync(id);
            return success ? NoContent() : NotFound();
        }
    }
}
