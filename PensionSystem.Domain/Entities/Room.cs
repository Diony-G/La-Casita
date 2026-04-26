using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PensionSystem.Domain.Enums;

namespace PensionSystem.Domain.Entities;

public class Room
{
    public int Id { get; set; }
    public string Number { get; set; }
    public int Capacity { get; set; }
    public RoomStatus Status { get; set; }
}