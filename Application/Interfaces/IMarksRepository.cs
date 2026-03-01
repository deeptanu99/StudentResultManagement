using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IMarksRepository
    {
        Task<Marks> AddAsync(Marks marks);
        Task<List<Marks>> GetMarksByStudentId(int studentId);
    }
}
