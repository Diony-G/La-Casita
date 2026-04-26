using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PensionSystem.Domain.Enums;

namespace PensionSystem.Domain.Entities;

public class Incident
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public Room Room { get; set; }
    public string Description { get; set; }
    public DateTime Date { get; set; }
    public IncidentStatus Status { get; set; }
}
