using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SeatView.Domain.ValueObjects
{
  public record Vector3D(double X, double Y, double Z)
{
    public double DistanceTo(Vector3D other)
    {
        var dx = X - other.X;
        var dy = Y - other.Y;
        var dz = Z - other.Z;
        return Math.Sqrt(dx * dx + dy * dy + dz * dz);
    }
}
}