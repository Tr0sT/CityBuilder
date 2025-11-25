#nullable enable

using Domain.MessagesDTO;
using Domain.Models;
using MessagePipe;
using Presentation.Views;
using Repositories;
using VContainer;
using VContainer.Unity;

namespace Presentation.Presenters
{
    public class BuildingSelectionPresenter : IInitializable
    {
        [Inject] private readonly BuildingSelectionView _view = null!;
        [Inject] private readonly BuildingConfigRepository _configRepository = null!;
        [Inject] private readonly IPublisher<BuildingTypeSelectedDTO> _selectedPublisher = null!;
        [Inject] private readonly ISubscriber<BuildingTypeSelectedDTO> _selectedSubscriber = null!;

        private BuildingType _currentSelectedType = BuildingType.None;

        public void Initialize()
        {
            _view.Initialize(_configRepository);
            _view.OnBuildingSelected += HandleBuildingSelected;
            _selectedSubscriber.Subscribe(HandleBuildingTypeSelectedFromExternal);
        }

        private void HandleBuildingSelected(BuildingType type)
        {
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

            _selectedPublisher.Publish(new BuildingTypeSelectedDTO { Type = _currentSelectedType });
        }

        private void HandleBuildingTypeSelectedFromExternal(BuildingTypeSelectedDTO dto)
        {
            if (_currentSelectedType != BuildingType.None)
            {
                _view.SetButtonActive(_currentSelectedType, false);
            }

            _currentSelectedType = dto.Type;

            if (_currentSelectedType != BuildingType.None)
            {
                _view.SetButtonActive(_currentSelectedType, true);
            }
        }
    }
}
