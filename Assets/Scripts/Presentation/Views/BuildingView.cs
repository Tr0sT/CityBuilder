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
            
            EnsureCollider();
        }
        
        private void EnsureCollider()
        {
            if (GetComponent<Collider>() == null)
            {
                var boxCollider = gameObject.AddComponent<BoxCollider>();
                boxCollider.size = new Vector3(1f, 2f, 1f);
                boxCollider.center = new Vector3(0f, 1f, 0f);
            }
        }

        public void UpdatePosition(GridPosition newPosition)
        {
            Position = newPosition;
            transform.position = new Vector3(newPosition.X, 0, newPosition.Y);
        }
    }
}
