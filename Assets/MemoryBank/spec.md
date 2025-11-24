# Спецификация: Декомпозиция задачи City Builder

## Обзор
Декомпозиция задачи разработки мини-ситибилдера на небольшие итерации. Каждая таска приводит к компилируемому проекту с возможностью демонстрации прогресса.

---

## Таска 1: Базовая инфраструктура проекта
**Цель:** Настроить структуру проекта с Assembly Definitions и DI контейнером.

### Результат:
- Создана структура папок согласно Clean Architecture
- Созданы Assembly Definition файлы для каждого слоя
- Настроен VContainer с базовым Installer
- Создана пустая сцена с минимальным UI
- Проект компилируется без ошибок

### Файлы:
```
Assets/Scripts/
├── Domain/
│   ├── Domain.asmdef
│   └── Models/
├── UseCases/
│   ├── UseCases.asmdef
│   └── .gitkeep
├── Presentation/
│   ├── Presentation.asmdef
│   └── Views/
├── Infrastructure/
│   ├── Infrastructure.asmdef
│   └── DI/
└── Repositories/
    ├── Repositories.asmdef
    └── .gitkeep
```

### Критерий приёмки:
- Проект компилируется
- VContainer корректно резолвит зависимости
- Scene загружается без ошибок

---

## Таска 2: Domain модели для зданий и сетки
**Цель:** Реализовать базовые модели данных в Domain слое.

### Результат:
- Созданы модели: `BuildingType`, `BuildingData`, `GridPosition`, `GridCell`
- Созданы DTO для команд: `PlaceBuildingDTO`, `RemoveBuildingDTO`
- Реализована модель `GridModel` с коллекцией клеток
- Добавлены unit-тесты для проверки занятости клеток
- Проект компилируется

### Модели:
```csharp
// GridPosition.cs
public struct GridPosition
{
    public int X { get; set; }
    public int Y { get; set; }
}

// BuildingType.cs
public enum BuildingType
{
    None = 0,
    House = 1,
    Farm = 2,
    Mine = 3
}

// BuildingData.cs
public class BuildingData
{
    public BuildingType Type { get; set; }
    public int Level { get; set; }
    public GridPosition Position { get; set; }
    public ReactiveProperty<int> CurrentLevel { get; set; }
}

// GridCell.cs
public class GridCell
{
    public GridPosition Position { get; set; }
    public BuildingData Building { get; set; }
    public bool IsOccupied => Building != null;
}

// GridModel.cs
public class GridModel
{
    private readonly Dictionary<GridPosition, GridCell> _cells = new();
    
    public bool IsCellOccupied(GridPosition position);
    public bool TryPlaceBuilding(GridPosition position, BuildingData building);
    public bool TryRemoveBuilding(GridPosition position);
}
```

### Критерий приёмки:
- Domain слой не зависит от Unity API
- Unit-тесты проходят (проверка занятости клеток)
- Проект компилируется

---

## Таска 3: Repositories и конфигурации зданий
**Цель:** Создать ScriptableObject конфигурации для типов зданий.

### Результат:
- Создан `BuildingConfigRepository` (ScriptableObject)
- Добавлены конфигурации для 3 типов зданий (House, Farm, Mine)
- Каждое здание имеет: стоимость, уровни улучшений, доход
- Проект компилируется

### Конфигурация:
```csharp
// BuildingConfig.cs
[Serializable]
public class BuildingConfig
{
    public BuildingType Type;
    public string Name;
    public int BaseCost;
    public int BaseIncome;
    public int MaxLevel;
    public int UpgradeCostMultiplier;
}

// BuildingConfigRepository.cs
[CreateAssetMenu(fileName = "BuildingConfigs", menuName = "CityBuilder/Building Configs")]
public class BuildingConfigRepository : ScriptableObject
{
    public List<BuildingConfig> Buildings = new();
    
    public BuildingConfig GetConfig(BuildingType type);
}
```

### Критерий приёмки:
- Создан asset с конфигурациями зданий
- Конфигурации корректно загружаются через VContainer
- Проект компилируется

---

## Таска 4: Use Cases для управления зданиями
**Цель:** Реализовать бизнес-логику установки, удаления и перемещения зданий.

### Результат:
- Реализованы Use Cases: `PlaceBuildingUseCase`, `RemoveBuildingUseCase`, `MoveBuildingUseCase`
- Настроена MessagePipe для DTO сообщений
- Use Cases валидируют операции (проверка занятости, стоимости)
- Проект компилируется

### Use Cases:
```csharp
// PlaceBuildingUseCase.cs
public class PlaceBuildingUseCase : IMessageHandler<PlaceBuildingDTO>
{
    [Inject] private GridModel _gridModel;
    [Inject] private BuildingConfigRepository _configs;
    [Inject] private IPublisher<BuildingPlacedDTO> _placedPublisher;
    
    public void Handle(PlaceBuildingDTO dto)
    {
        // Валидация и размещение здания
    }
}

// RemoveBuildingUseCase.cs
// MoveBuildingUseCase.cs
```

### Критерий приёмки:
- Use Cases обрабатывают команды через MessagePipe
- Валидация работает корректно
- Unit-тесты для Use Cases проходят
- Проект компилируется

---

## Таска 5: Визуализация сетки и камера
**Цель:** Отобразить игровую сетку и настроить управление камерой.

### Результат:
- Создан `GridView` с визуализацией сетки (32x32)
- Настроен Input System для управления камерой (WASD, зум)
- Реализована подсветка клетки под курсором
- Проект компилируется и запускается

### Компоненты:
```csharp
// GridView.cs
public class GridView : MonoBehaviour
{
    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private Transform gridContainer;
    
    public void Initialize(int width, int height);
    public void HighlightCell(GridPosition position, bool canPlace);
}

// CameraController.cs (Infrastructure)
public class CameraController : MonoBehaviour
{
    private Camera _camera;
    private InputAction _moveAction;
    private InputAction _zoomAction;
    
    public void HandleInput();
}
```

### Критерий приёмки:
- Сетка отображается на сцене
- Камера перемещается по WASD
- Клетка подсвечивается под курсором
- Проект компилируется и запускается

---

## Таска 6: UI Toolkit - панель выбора зданий
**Цель:** Создать UI для выбора типа здания.

### Результат:
- Создан UXML документ с панелью выбора зданий
- Реализован `BuildingSelectionView` (UI Toolkit)
- Реализован `BuildingSelectionPresenter` (MVP)
- Выбор здания отправляет сообщение через MessagePipe
- Проект компилируется и запускается

### UI:
```csharp
// BuildingSelectionView.cs
public class BuildingSelectionView : LayoutViewBase
{
    private Button _houseButton;
    private Button _farmButton;
    private Button _mineButton;
    
    public event Action<BuildingType> OnBuildingSelected;
}

// BuildingSelectionPresenter.cs
public class BuildingSelectionPresenter : LayoutPresenterBase<BuildingSelectionView>
{
    [Inject] private IPublisher<BuildingTypeSelectedDTO> _publisher;
    
    public override void Initialize()
    {
        layoutView.OnBuildingSelected += HandleBuildingSelected;
    }
}
```

### Критерий приёмки:
- UI панель отображается
- Клик по кнопке выбирает тип здания
- Сообщение отправляется через MessagePipe
- Проект компилируется и запускается

---

## Таска 7: Установка зданий на сетку
**Цель:** Реализовать размещение зданий на карте с визуализацией.

### Результат:
- Создан `BuildingView` для отображения зданий на сетке
- Реализован режим размещения с ghost-preview
- Клик по клетке размещает здание через Use Case
- Визуальная обратная связь (зелёная/красная подсветка)
- Проект компилируется и запускается

### Компоненты:
```csharp
// BuildingView.cs
public class BuildingView : MonoBehaviour
{
    public BuildingType Type { get; set; }
    public GridPosition Position { get; set; }
    
    public void Initialize(BuildingType type, GridPosition position);
}

// BuildingPlacementController.cs
public class BuildingPlacementController : MonoBehaviour
{
    [Inject] private IPublisher<PlaceBuildingDTO> _placePublisher;
    [Inject] private GridModel _gridModel;
    
    public void StartPlacement(BuildingType type);
    public void UpdateGhostPosition(GridPosition position);
}
```

### Критерий приёмки:
- Выбор здания активирует режим размещения
- Ghost-preview следует за курсором
- Клик размещает здание
- Невозможно разместить на занятой клетке
- Проект компилируется и запускается

---

## Таска 8: Экономика и ресурсы
**Цель:** Реализовать систему валюты Gold и пассивного дохода.

### Результат:
- Создана модель `ResourceModel` с ReactiveProperty для Gold
- Реализован `EconomyService` с таймером дохода (UniTask)
- Проверка стоимости при размещении/улучшении зданий
- UI отображает текущий баланс Gold
- Проект компилируется и запускается

### Компоненты:
```csharp
// ResourceModel.cs (Domain)
public class ResourceModel
{
    public ReactiveProperty<int> Gold { get; set; }
    
    public bool CanAfford(int cost);
    public bool Spend(int amount);
    public void Add(int amount);
}

// EconomyService.cs (UseCases)
public class EconomyService : IInitializable, IDisposable
{
    [Inject] private ResourceModel _resourceModel;
    [Inject] private GridModel _gridModel;
    
    private CancellationTokenSource _cts;
    
    public async UniTask StartIncomeLoop();
}

// ResourceView.cs (Presentation)
public class ResourceView : LayoutViewBase
{
    private Label _goldLabel;
    
    public void UpdateGold(int amount);
}
```

### Критерий приёмки:
- Gold отображается в UI
- Пассивный доход начисляется каждые N секунд
- Нельзя разместить здание при недостатке Gold
- Проект компилируется и запускается

---

## Таска 9: Выбор и удаление зданий
**Цель:** Реализовать выделение зданий и их удаление.

### Результат:
- Клик по зданию выделяет его
- UI показывает панель свойств выбранного здания
- Кнопка Delete / клавиша Del удаляет здание
- Удаление проходит через `RemoveBuildingUseCase`
- Проект компилируется и запускается

### Компоненты:
```csharp
// BuildingSelectionService.cs (UseCases)
public class BuildingSelectionService
{
    public ReactiveProperty<BuildingData> SelectedBuilding { get; set; }
    
    public void SelectBuilding(BuildingData building);
    public void DeselectBuilding();
}

// BuildingPropertiesView.cs (Presentation)
public class BuildingPropertiesView : LayoutViewBase
{
    private Label _nameLabel;
    private Label _levelLabel;
    private Button _deleteButton;
    private Button _upgradeButton;
    
    public event Action OnDeleteClicked;
    public event Action OnUpgradeClicked;
}
```

### Критерий приёмки:
- Клик по зданию выделяет его
- Панель свойств отображает информацию о здании
- Удаление работает корректно
- Проект компилируется и запускается

---

## Таска 10: Перемещение зданий
**Цель:** Реализовать перенос зданий на новую клетку.

### Результат:
- Кнопка Move в панели свойств активирует режим перемещения
- Ghost-preview показывает здание на новой позиции
- Клик размещает здание через `MoveBuildingUseCase`
- Проверка на занятость новой клетки
- Проект компилируется и запускается

### Компоненты:
```csharp
// MoveBuildingUseCase.cs (UseCases)
public class MoveBuildingUseCase : IMessageHandler<MoveBuildingDTO>
{
    [Inject] private GridModel _gridModel;
    [Inject] private IPublisher<BuildingMovedDTO> _movedPublisher;
    
    public void Handle(MoveBuildingDTO dto)
    {
        // Валидация и перемещение
    }
}
```

### Критерий приёмки:
- Режим перемещения активируется кнопкой
- Здание нельзя переместить на занятую клетку
- Старая клетка освобождается после перемещения
- Проект компилируется и запускается

---

## Таска 11: Улучшение зданий
**Цель:** Реализовать систему улучшения зданий.

### Результат:
- Реализован `UpgradeBuildingUseCase`
- Проверка стоимости и максимального уровня
- Улучшение увеличивает доход здания
- UI отображает текущий уровень и стоимость улучшения
- Проект компилируется и запускается

### Компоненты:
```csharp
// UpgradeBuildingUseCase.cs (UseCases)
public class UpgradeBuildingUseCase : IMessageHandler<UpgradeBuildingDTO>
{
    [Inject] private GridModel _gridModel;
    [Inject] private ResourceModel _resourceModel;
    [Inject] private BuildingConfigRepository _configs;
    [Inject] private IPublisher<BuildingUpgradedDTO> _upgradedPublisher;
    
    public void Handle(UpgradeBuildingDTO dto)
    {
        // Проверка и улучшение
    }
}
```

### Критерий приёмки:
- Кнопка Upgrade улучшает здание
- Проверка стоимости и максимального уровня
- Доход здания увеличивается после улучшения
- UI обновляется корректно
- Проект компилируется и запускается

---

## Таска 12: Сохранение и загрузка
**Цель:** Реализовать сериализацию состояния игры.

### Результат:
- Создан `SaveLoadService` для сериализации в JSON
- Модели Domain сериализуются/десериализуются
- Кнопки Save/Load в UI
- Автосохранение каждые N секунд (UniTask)
- Проект компилируется и запускается

### Компоненты:
```csharp
// SaveData.cs (Domain)
[Serializable]
public class SaveData
{
    public int Gold;
    public List<BuildingSaveData> Buildings;
}

[Serializable]
public class BuildingSaveData
{
    public BuildingType Type;
    public int Level;
    public GridPosition Position;
}

// SaveLoadService.cs (UseCases)
public class SaveLoadService : IInitializable, IDisposable
{
    [Inject] private GridModel _gridModel;
    [Inject] private ResourceModel _resourceModel;
    
    public void Save();
    public void Load();
    public async UniTask StartAutoSave(int intervalSeconds);
}
```

### Критерий приёмки:
- Состояние сохраняется в JSON
- Загрузка восстанавливает здания и ресурсы
- Автосохранение работает
- Проект компилируется и запускается

---

## Таска 13: Горячие клавиши и Input System
**Цель:** Добавить поддержку горячих клавиш.

### Результат:
- Настроен Input System с Action Map
- 1/2/3 - быстрый выбор типа здания
- R - вращение (заглушка для будущего)
- Del - удаление выбранного здания
- Проект компилируется и запускается

### Компоненты:
```csharp
// InputService.cs (Infrastructure)
public class InputService : IInitializable, IDisposable
{
    private InputAction _selectHouseAction;
    private InputAction _selectFarmAction;
    private InputAction _selectMineAction;
    private InputAction _deleteAction;
    
    [Inject] private IPublisher<BuildingTypeSelectedDTO> _selectPublisher;
    [Inject] private IPublisher<DeleteBuildingRequestDTO> _deletePublisher;
    
    public void Initialize();
}
```

### Критерий приёмки:
- Горячие клавиши работают
- Input System не конфликтует с UI
- Проект компилируется и запускается

---

## Таска 14: Unit и интеграционные тесты
**Цель:** Добавить необходимое покрытие тестами.

### Результат:
- Минимум 3 unit-теста Domain (проверка GridModel, валидация)
- 1 интеграционный тест: Place → Save → Load → проверка инвариантов
- Все тесты в отдельной Assembly Definition
- Тесты проходят

### Тесты:
```csharp
// GridModelTests.cs
[TestFixture]
public class GridModelTests
{
    [Test]
    public void TryPlaceBuilding_OnEmptyCell_ReturnsTrue();
    
    [Test]
    public void TryPlaceBuilding_OnOccupiedCell_ReturnsFalse();
    
    [Test]
    public void TryRemoveBuilding_RemovesBuilding();
}

// SaveLoadIntegrationTests.cs
[TestFixture]
public class SaveLoadIntegrationTests
{
    [Test]
    public async Task PlaceSaveLoad_PreservesState();
}
```

### Критерий приёмки:
- Все тесты проходят
- Покрытие Domain слоя >= 70%
- Проект компилируется

---

## Таска 15: Полировка и финальная интеграция
**Цель:** Финальная проверка и улучшение UX.

### Результат:
- Проверка всех функциональных требований
- Добавление визуальных эффектов (анимации, звуки - опционально)
- Оптимизация производительности (отсутствие аллокаций в Update)
- UI/UX улучшения (подсказки, уведомления)
- Проект компилируется и готов к демо

### Критерий приёмки:
- Все операции CRUD работают корректно
- Экономика функционирует
- Сохранение/загрузка стабильны
- Нет критических ошибок в консоли
- Проект готов к видео-демо

---

## Итоговая проверка (Demo Script)
1. Выбор типа здания → наведение → подсветка → установка
2. Клик по зданию → перемещение → постановка на новую клетку
3. Клик по зданию → улучшение (списание ресурсов)
4. Удаление здания (кнопка/клавиша)
5. Пассивный доход → Gold растёт
6. Сохранение → перезапуск → загрузка → состояние восстановлено
7. Горячие клавиши и камера работают

---

## Примечания
- Каждая таска должна завершаться компилируемым проектом
- Соблюдение Clean Architecture обязательно
- Использование стека: VContainer, MessagePipe, UniTask, R3, UI Toolkit, Input System
- Следовать кодстайлу из RC Code Style.md
