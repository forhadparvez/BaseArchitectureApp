using App.Core.DTOs;
using App.Core.Entities;
using App.Core.Interfaces;
using App.Infrastructure.Interfaces;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public StudentService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<StudentDto>> GetAllAsync()
        {
            var students = await _unitOfWork.Students.GetAllAsync();
            return _mapper.Map<IEnumerable<StudentDto>>(students);
        }

        public async Task<StudentDto> GetByIdAsync(Guid id)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id);
            return _mapper.Map<StudentDto>(student);
        }

        public async Task<StudentDto> CreateAsync(StudentDto dto)
        {
            var student = _mapper.Map<Student>(dto);
            await _unitOfWork.Students.AddAsync(student);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<StudentDto>(student);
        }

        public async Task<StudentDto> UpdateAsync(Guid id, StudentDto dto)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null) return null;

            _mapper.Map(dto, student);
            _unitOfWork.Students.Update(student);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<StudentDto>(student);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null) return false;

            _unitOfWork.Students.Delete(student);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
