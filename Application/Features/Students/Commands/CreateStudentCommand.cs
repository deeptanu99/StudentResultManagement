using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Students.Commands
{
    public class CreateStudentCommand : IRequest<int>
    {
        public string? Name { get; set; }
        public int RollNo { get; set; }
    }
}
