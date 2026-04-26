using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PensionSystem.Domain.Entities;

public class Assignment
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public Room Room { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
}