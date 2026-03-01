using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ISubjectRepository
    {
        Task<Subject> AddAsync(Subject subject);
        Task<List<Subject>> GetAllAsync();
    }
}
