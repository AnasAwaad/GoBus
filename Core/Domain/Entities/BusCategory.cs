using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class BusCategory : BaseEntity<int>
{
    public string Name { get; set; } = string.Empty;
    public string AveragePrice { get; set; } = string.Empty;
    public ICollection<Bus> Buses { get; set; } = new List<Bus>();
    public ICollection<CategoryImage> CategoryImages { get; set; } = new List<CategoryImage>();

}
