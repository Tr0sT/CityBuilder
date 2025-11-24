#nullable enable

using Presentation;
using Presentation.Presenters;
using System.Collections.Generic;
using UseCases;
using VContainer;
using VContainer.Unity;

namespace Infrastructure
{
    public class GameInitializer : IStartable
    {
        [Inject] private readonly PlaceBuildingUseCase _placeBuildingUseCase;
        [Inject] private readonly RemoveBuildingUseCase _removeBuildingUseCase;
        [Inject] private readonly MoveBuildingUseCase _moveBuildingUseCase;
        [Inject] private readonly UpgradeBuildingUseCase _upgradeBuildingUseCase;
        [Inject] private readonly EconomyService _economyService;
        [Inject] private readonly BuildingSelectionPresenter _buildingSelectionPresenter;
        [Inject] private readonly BuildingPropertiesPresenter _buildingPropertiesPresenter;
        [Inject] private readonly BuildingPlacementController _buildingPlacementController;
        [Inject] private readonly InputService _inputService;

        private readonly List<IInitializable> _initializables = new();

        public void Start()
        {
            CollectInitializables();
            InitializeAll();
        }

        private void CollectInitializables()
        {
            _initializables.Add(_placeBuildingUseCase);
            _initializables.Add(_removeBuildingUseCase);
            _initializables.Add(_moveBuildingUseCase);
            _initializables.Add(_upgradeBuildingUseCase);
            _initializables.Add(_economyService);
            _initializables.Add(_buildingSelectionPresenter);
            _initializables.Add(_buildingPropertiesPresenter);
            _initializables.Add(_buildingPlacementController);
            _initializables.Add(_inputService);
        }

        private void InitializeAll()
        {
            foreach (var initializable in _initializables)
            {
                initializable.Initialize();
            }
        }
    }
}
