using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class MarksRepository : IMarksRepository
    {
        private readonly ApplicationDbContext _context;

        public MarksRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Marks> AddAsync(Marks marks)
        {
            _context.Marks.Add(marks);
            await _context.SaveChangesAsync();
            return marks;
        }

        public async Task<List<Marks>> GetMarksByStudentId(int studentId)
        {
            return await _context.Marks
                .Where(m => m.StudentId == studentId)
                .ToListAsync();
        }
    }
}
