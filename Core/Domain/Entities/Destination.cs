using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class Destination : BaseEntity<int>
{
    public string Name { get; set; } = string.Empty;
    public string ImageURL { get; set; } = string.Empty;
    public IEnumerable<PublicActivity> PublicActivities { get; set; } = new List<PublicActivity>();
    public IEnumerable<StartBranch> StartBranchs { get; set; } = new List<StartBranch>();
    public IEnumerable<EndBranch> EndBranchs { get; set; } = new List<EndBranch>();
}
