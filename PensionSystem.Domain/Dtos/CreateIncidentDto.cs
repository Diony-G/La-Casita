using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PensionSystem.Domain.Dtos
{
    public class CreateIncidentDto
    {
        public int RoomId { get; set; }
        public string Description { get; set; }
    }
}
