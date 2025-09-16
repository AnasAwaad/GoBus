using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class CategoryImage : BaseEntity<int>
{
    public int BusCategoryId { get; set; }
    public string ImageURL { get; set; } = string.Empty;
    public BusCategory BusCategory { get; set; } = null!;
}
