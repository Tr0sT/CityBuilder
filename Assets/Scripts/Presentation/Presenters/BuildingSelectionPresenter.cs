#nullable enable

using Domain.MessagesDTO;
using Domain.Models;
using MessagePipe;
using Presentation.Views;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Presentation.Presenters
{
    public class BuildingSelectionPresenter : IInitializable
    {
        [Inject] private readonly BuildingSelectionView _view = null!;
        [Inject] private readonly IPublisher<BuildingTypeSelectedDTO> _selectedPublisher = null!;

        private BuildingType _currentSelectedType = BuildingType.None;

        public void Initialize()
        {
            Debug.Log("BuildingSelectionPresenter: Initialize called");
            Debug.Log($"BuildingSelectionPresenter: View is {(_view != null ? "not null" : "null")}");
            _view.OnBuildingSelected += HandleBuildingSelected;
            Debug.Log("BuildingSelectionPresenter: Subscribed to OnBuildingSelected event");
        }

        private void HandleBuildingSelected(BuildingType type)
        {
            Debug.Log($"BuildingSelectionPresenter: HandleBuildingSelected called with type = {type}");
            
            if (_currentSelectedType == type)
            {
                _currentSelectedType = BuildingType.None;
                _view.SetButtonActive(type, false);
            }
            else
            {
                if (_currentSelectedType != BuildingType.None)
                {
                    _view.SetButtonActive(_currentSelectedType, false);
                }

                _currentSelectedType = type;
                _view.SetButtonActive(type, true);
            }

            Debug.Log($"BuildingSelectionPresenter: Publishing BuildingTypeSelectedDTO with Type = {_currentSelectedType}");
            _selectedPublisher.Publish(new BuildingTypeSelectedDTO { Type = _currentSelectedType });
        }
    }
}
