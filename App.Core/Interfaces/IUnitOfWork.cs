using App.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Core.Interfaces
{
    public interface IUnitOfWork
    {
        IRepository<Student> Students { get; }
        Task<int> CompleteAsync();

    }
}
