using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class Bus : BaseEntity<int>
{
    public int Number { get; set; }
    public int Capacity { get; set; }
    public bool Available { get; set; } = true;
    public string CurrentBranch { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Year { get; set; } = string.Empty;
    public int BusCategoryId { get; set; }
    public BusCategory BusCategory { get; set; } = null!;
    public string DriverId { get; set; } = string.Empty;
    public ApplicationUser Driver { get; set; } = null!;
    public IEnumerable<Trip> Trips { get; set; } = new List<Trip>();

}
