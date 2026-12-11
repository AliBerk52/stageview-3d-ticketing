using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SeatView.Domain.Common;
namespace SeatView.Domain.Entities
{
    public class Event : BaseEntity
    {
    public Guid HallId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public DateTime StartsAtUtc { get; private set; }

    private Event() { }

    public Event(Guid hallId, string title, DateTime startsAtUtc)
    {
        HallId = hallId;
        Title = title;
        StartsAtUtc = startsAtUtc;
    }
    }
}