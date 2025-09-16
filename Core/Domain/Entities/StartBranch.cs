using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class StartBranch : BaseEntity<int>
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int DestinationId { get; set; }
    public Destination Destination { get; set; } = null!;
    public IEnumerable<Trip> Trips { get; set; } = new List<Trip>();
}
