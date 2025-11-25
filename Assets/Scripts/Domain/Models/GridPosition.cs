#nullable enable

using System;

namespace Domain.Models
{
    /// <summary>
    /// Структура, представляющая позицию на сетке карты.
    /// </summary>
    [Serializable]
    public struct GridPosition : IEquatable<GridPosition>
    {
        /// <summary>
        /// Координата X на сетке.
        /// </summary>
        public int X { get; set; }
        
        /// <summary>
        /// Координата Y на сетке.
        /// </summary>
        public int Y { get; set; }

        public GridPosition(int x, int y)
        {
            X = x;
            Y = y;
        }

        public bool Equals(GridPosition other) => X == other.X && Y == other.Y;

        public override bool Equals(object obj) => obj is GridPosition other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(X, Y);

        public static bool operator ==(GridPosition left, GridPosition right) => left.Equals(right);

        public static bool operator !=(GridPosition left, GridPosition right) => !left.Equals(right);

        public override string ToString() => $"({X}, {Y})";
    }
}
