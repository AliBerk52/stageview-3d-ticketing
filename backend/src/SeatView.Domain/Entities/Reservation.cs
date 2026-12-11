using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SeatView.Domain.Common;
using SeatView.Domain.Enums;

namespace SeatView.Domain.Entities
{
    public class Reservation : BaseEntity
    {
    public Guid EventId { get; private set; }
    public Guid SeatId { get; private set; }
    public SeatStatus Status { get; private set; }
    public string? LockedBySessionId { get; private set; }
    public DateTime? LockedUntilUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>(); // Optimistic Concurrency

    private Reservation() { }

    public Reservation(Guid eventId, Guid seatId)
    {
        EventId = eventId;
        SeatId = seatId;
        Status = SeatStatus.Available;
    }

    public bool IsAvailable(DateTime nowUtc)
    {
        if (Status == SeatStatus.Available) return true;
        if (Status == SeatStatus.Locked && LockedUntilUtc <= nowUtc) return true;
        return false;
    }

    public void Lock(string sessionId, TimeSpan duration, DateTime nowUtc)
    {
        if (!IsAvailable(nowUtc))
            throw new InvalidOperationException("Bu koltuk şu an dolu veya başka bir kullanıcı tarafından kilitlenmiş.");

        Status = SeatStatus.Locked;
        LockedBySessionId = sessionId;
        LockedUntilUtc = nowUtc.Add(duration);
    }

    public void ConfirmSale(string sessionId)
    {
        if (Status != SeatStatus.Locked || LockedBySessionId != sessionId)
            throw new InvalidOperationException("Satın alma işlemi için koltuğun aynı oturum tarafından kilitlenmiş olması gerekir.");

        Status = SeatStatus.Sold;
        LockedUntilUtc = null;
    }
        
    }
}