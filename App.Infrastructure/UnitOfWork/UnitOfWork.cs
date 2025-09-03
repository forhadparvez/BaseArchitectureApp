using App.Core.Entities;
using App.Core.Interfaces;
using App.Infrastructure.Data;
using App.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public IRepository<Student> Students { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Students = new Repository<Student>(_context);
        }

        public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();
    }

}
