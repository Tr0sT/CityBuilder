#nullable enable

using Cysharp.Threading.Tasks;
using Domain.Models;
using Repositories;
using System;
using System.Threading;
using VContainer;
using VContainer.Unity;

namespace UseCases
{
    /// <summary>
    /// Сервис экономики, управляющий пассивным доходом от зданий.
    /// </summary>
    public class EconomyService : IInitializable, IDisposable
    {
        [Inject] private readonly ResourceModel _resourceModel;
        [Inject] private readonly GridModel _gridModel;
        [Inject] private readonly BuildingConfigRepository _configRepository;

        private CancellationTokenSource? _cts;
        private const int IncomeIntervalSeconds = 5;

        public void Initialize()
        {
            _cts = new CancellationTokenSource();
            StartIncomeLoop().Forget();
        }

        public void Dispose()
        {
            _cts?.Cancel();
            _cts?.Dispose();
        }

        private async UniTaskVoid StartIncomeLoop()
        {
            while (!_cts.Token.IsCancellationRequested)
            {
                try
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(IncomeIntervalSeconds), cancellationToken: _cts.Token);
                    CalculateAndApplyIncome();
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }

        private void CalculateAndApplyIncome()
        {
            var totalIncome = 0;

            foreach (var building in _gridModel.GetAllBuildings())
            {
                var config = _configRepository.GetConfig(building.Type);
                if (config != null)
                {
                    var income = config.GetIncomeForLevel(building.CurrentLevel.CurrentValue);
                    totalIncome += income;
                }
            }

            if (totalIncome > 0)
            {
                _resourceModel.Add(totalIncome);
            }
        }
    }
}
