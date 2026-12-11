using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SeatView.Domain.Common;
using SeatView.Domain.Enums;
using SeatView.Domain.ValueObjects;

namespace SeatView.Domain.Entities
{
    public class Hall : BaseEntity
    {
    public string Name { get; private set; } = string.Empty;
    public VenueType VenueType { get; private set; }
    public int RowCount { get; private set; }
    public int ColumnsPerRow { get; private set; }
    public double RowSpacing { get; private set; }
    public double SeatSpacing { get; private set; }
    public double StepHeight { get; private set; }
    public Vector3D FocalPoint { get; private set; } = new(0, 3.5, -10);

    private readonly List<Seat> _seats = new();
    public IReadOnlyCollection<Seat> Seats => _seats.AsReadOnly();

    private Hall() { } // EF Core için

    public Hall(
        string name,
        VenueType venueType,
        int rowCount,
        int columnsPerRow,
        double rowSpacing,
        double seatSpacing,
        double stepHeight,
        Vector3D focalPoint)
    {
        Name = name;
        VenueType = venueType;
        RowCount = rowCount;
        ColumnsPerRow = columnsPerRow;
        RowSpacing = rowSpacing;
        SeatSpacing = seatSpacing;
        StepHeight = stepHeight;
        FocalPoint = focalPoint;
    }

    public void AddSeats(IEnumerable<Seat> seats) => _seats.AddRange(seats);
        
    }
}