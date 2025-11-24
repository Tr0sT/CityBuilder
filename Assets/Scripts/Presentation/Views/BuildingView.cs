#nullable enable

using Domain.Models;
using UnityEngine;

namespace Presentation.Views
{
    public class BuildingView : MonoBehaviour
    {
        public BuildingType Type { get; private set; }
        public GridPosition Position { get; private set; }
        public BuildingData Data { get; private set; } = null!;

        public void Initialize(BuildingType type, GridPosition position, BuildingData data)
        {
            Type = type;
            Position = position;
            Data = data;

            transform.position = new Vector3(position.X, 0, position.Y);
        }

        public void UpdatePosition(GridPosition newPosition)
        {
            Position = newPosition;
            transform.position = new Vector3(newPosition.X, 0, newPosition.Y);
        }
    }
}
