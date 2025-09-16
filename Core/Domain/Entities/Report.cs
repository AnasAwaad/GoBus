using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class Report : BaseEntity<int>
{
    public int ReservationNumber { get; set; }
    public string MessageTitle { get; set; } = string.Empty;
    public string MessageContent { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
}
