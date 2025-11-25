#nullable enable

using Domain.Models;
using MessagePipe;
using Presentation.Presenters;
using Presentation.Views;
using Repositories;
using UnityEngine;
using UseCases;
using VContainer;
using VContainer.Unity;

namespace Infrastructure.DI
{
    public class GameSceneInstaller : LifetimeScope
    {
        [SerializeField] private BuildingConfigRepository _buildingConfigRepository = null!;
        [SerializeField] private BuildingSelectionView _buildingSelectionView = null!;
        [SerializeField] private GridView _gridView = null!;
        [SerializeField] private ResourceView _resourceView = null!;
        [SerializeField] private BuildingPropertiesView _buildingPropertiesView = null!;
        [SerializeField] private SaveLoadView _saveLoadView = null!;

        protected override void Configure(IContainerBuilder builder)
        {
            var options = builder.RegisterMessagePipe();
            builder.RegisterMessageBroker<Domain.MessagesDTO.PlaceBuildingDTO>(options);
            builder.RegisterMessageBroker<Domain.MessagesDTO.RemoveBuildingDTO>(options);
            builder.RegisterMessageBroker<Domain.MessagesDTO.MoveBuildingDTO>(options);
            builder.RegisterMessageBroker<Domain.MessagesDTO.EnterMoveModeDTO>(options);
            builder.RegisterMessageBroker<Domain.MessagesDTO.UpgradeBuildingDTO>(options);
            builder.RegisterMessageBroker<Domain.MessagesDTO.BuildingPlacedDTO>(options);
            builder.RegisterMessageBroker<Domain.MessagesDTO.BuildingRemovedDTO>(options);
            builder.RegisterMessageBroker<Domain.MessagesDTO.BuildingMovedDTO>(options);
            builder.RegisterMessageBroker<Domain.MessagesDTO.BuildingUpgradedDTO>(options);
            builder.RegisterMessageBroker<Domain.MessagesDTO.BuildingTypeSelectedDTO>(options);

            builder.Register<GridModel>(Lifetime.Singleton)
                .WithParameter(32)
                .WithParameter(32);

            builder.Register<ResourceModel>(Lifetime.Singleton)
                .WithParameter(1000);

            builder.Register<BuildingSelectionModel>(Lifetime.Singleton);

            builder.RegisterInstance(_buildingConfigRepository);

            builder.RegisterComponent(_buildingSelectionView);
            builder.RegisterComponent(_gridView).AsImplementedInterfaces();
            builder.RegisterComponent(_resourceView).AsImplementedInterfaces();
            builder.RegisterComponent(_buildingPropertiesView);
            builder.RegisterComponent(_saveLoadView);

            builder.Register<PlaceBuildingUseCase>(Lifetime.Singleton);
            builder.Register<RemoveBuildingUseCase>(Lifetime.Singleton);
            builder.Register<MoveBuildingUseCase>(Lifetime.Singleton);
            builder.Register<UpgradeBuildingUseCase>(Lifetime.Singleton);
            builder.Register<EconomyService>(Lifetime.Singleton);

            builder.Register<SaveLoadService>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();

            builder.Register<BuildingSelectionPresenter>(Lifetime.Singleton);
            builder.Register<BuildingPropertiesPresenter>(Lifetime.Singleton);

            builder.Register<Presentation.BuildingPlacementController>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<Presentation.BuildingSelectionController>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<Presentation.BuildingMoveController>(Lifetime.Singleton).AsImplementedInterfaces();

            builder.Register<InputService>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();

            builder.RegisterEntryPoint<GameInitializer>();
        }
    }
}