using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class Ticket : BaseEntity<int>
{
    public int SeatNumber { get; set; }
    public int ReservationId { get; set; }
    public Reservation Reservation { get; set; } = null!;
}
