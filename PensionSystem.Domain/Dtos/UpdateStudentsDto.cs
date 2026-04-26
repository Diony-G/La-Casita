using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PensionSystem.Domain.Dtos
{

    public class UpdateStudentDto
    {
        public string FullName { get; set; }
        public string Document { get; set; }
        public string Career { get; set; }
        public bool IsActive { get; set; }
    }
}
