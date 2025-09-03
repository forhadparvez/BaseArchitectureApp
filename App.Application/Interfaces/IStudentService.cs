using App.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Infrastructure.Interfaces
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentDto>> GetAllAsync();
        Task<StudentDto> GetByIdAsync(Guid id);
        Task<StudentDto> CreateAsync(StudentDto dto);
        Task<StudentDto> UpdateAsync(Guid id, StudentDto dto);
        Task<bool> DeleteAsync(Guid id);
    }

}
