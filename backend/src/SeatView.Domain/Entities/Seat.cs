using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SeatView.Domain.Common;
using SeatView.Domain.Enums;
using SeatView.Domain.ValueObjects;

namespace SeatView.Domain.Entities
{
    public class Seat : BaseEntity
    {
    public Guid HallId { get; private set; }
    public int RowNumber { get; private set; }
    public int SeatNumber { get; private set; }
    public SeatCategory Category { get; private set; }
    public decimal Price { get; private set; }
    public Vector3D Position { get; private set; } = new(0, 0, 0);

    private Seat() { }

    public Seat(Guid hallId, int rowNumber, int seatNumber, SeatCategory category, decimal price, Vector3D position)
    {
        HallId = hallId;
        RowNumber = rowNumber;
        SeatNumber = seatNumber;
        Category = category;
        Price = price;
        Position = position;
    }
    }
}