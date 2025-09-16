using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class PublicActivity : BaseEntity<int>
{
    public string Title { get; set; } = string.Empty;
    public string ImageURL { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DestinationId { get; set; }
    public Destination Destination { get; set; } = null!;
}
