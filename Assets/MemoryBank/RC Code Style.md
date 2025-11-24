 

Руководство по кодстайлу и архитектуре
Содержание


Обзор проекта
GameDev-Last-War — Unity-проект городской стратегии, построенный на принципах Clean Architecture. Проект следует строгим архитектурным принципам с четким разделением ответственности между слоями и контекстами.

.editorconfig подхватит VS/VS Code автоматически.

RiderSettings.DotSettings можно подключить через Preferences → Editor → Code Style → Import Scheme.



Ключевые характеристики:
Clean Architecture с разделением на слои
MVP паттерн в Presentation слое
Dependency Injection с VContainer
Реактивное программирование с R3/UniRx
Асинхронность с UniTask
Строгое тестирование с NUnit
Архитектура проекта
Принципы Clean Architecture
Проект строго следует принципам чистой архитектуры с четким разделением на слои и контексты:

┌─────────────────────────────────────────────────────────┐
│                    Presentation                         │
│  ┌─────────────────┐  ┌─────────────────────────────────┐│
│  │   Presenters    │  │            Views                ││
│  │                 │  │                                 ││
│  │ MVP Pattern     │  │ UI Toolkit + MonoBehaviour      ││
│  └─────────────────┘  └─────────────────────────────────┘│
└─────────────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────────────┐
│                     UseCases                            │
│                                                         │
│  Бизнес-логика и сценарии использования                 │
│  Единственный слой, изменяющий модели Domain            │
└─────────────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────────────┐
│                      Domain                             │
│                                                         │
│  Модели данных без логики + DTO сообщения               │
│  Не зависит от других слоев                             │
└─────────────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────────────┐
│  Infrastructure  │              Repositories            │
│                  │                                      │
│  Внешние сервисы │  Конфигурации и параметры            │
│  (PlayFab, etc.) │  (ScriptableObjects)                 │
└─────────────────────────────────────────────────────────┘
Контекстное разделение
Каждый слой разделен на два контекста:

Application — функциональность уровня приложения
Gameplay — функциональность игрового процесса
Каждый контекст ограничен AssemblyDefinition для обеспечения изоляции.

Структура проекта
Основные директории
Assets/Scripts/
├── ContractsInterfaces/          # Интерфейсы для DI
│   ├── DomainApplication/
│   ├── DomainGameplay/
│   ├── ViewsApplication/
│   ├── ViewsGameplay/
│   ├── PresentersApplication/
│   ├── UseCasesApplication/
│   └── Infrastructure/
├── Domain/                       # Модели данных и DTO Core
│   ├── Application/
│   │   ├── Models/
│   │   ├── MessagesDTO/
│   │   └── Tests/
│   └── Gameplay/
│       ├── Models/
│       ├── MessagesDTO/
│       └── Tests/
├── UseCases/                     # Бизнес-логика Core
│   ├── Application/
│   └── Gameplay/
├── Presentation/                 # MVP слой
│   ├── Application/
│   │   ├── Presenters/
│   │   └── Views/
│   └── Gameplay/
│       ├── Presenters/
│       ├── Views/
│       └── ECS/
├── Infrastructure/               # Внешние сервисы
├── Repositories/                 # Конфигурации
│   ├── Application/
│   └── Gameplay/
├── Installers/                   # VContainer биндинги
│   ├── Application/
│   └── Gameplay/
├── Utilities/                    # Вспомогательные классы
└── TestUtilities/                # Утилиты для тестирования
├── SubEpics/                     # Подэпики (герои, инвентарь, здания, и тд)
│   ├── Application/
│   │   ├── Models/
│   │   ├── MessagesDTO/
│   │   └── Tests/
Директории контента
Assets/Content/
├── 2D/
│   ├── UI/                      # Изображения для UI
│   └── Sprites/                 # Спрайты для игровой карты
├── Prefabs/                     # Префабы
├── SFX/                         # Звуковые эффекты
└── Scenes/                      # Игровые сцены
Кодстайл и соглашения
Соглашения по именованию
Классы, интерфейсы, методы (PascalCase)
// ✅ ПРАВИЛЬНО
public class DatabaseProviderService : IDatabaseProvider
public interface ILayoutView
public abstract class LayoutViewBase
public void InitializeDatabase()
public enum BuildingProcessStatus

// ❌ НЕПРАВИЛЬНО
public class databaseProviderService
public interface layoutView
public void initialize_database()
Переменные и параметры (camelCase)
// ✅ ПРАВИЛЬНО
private readonly DatabaseEncryption _encryptionDb;
protected VisualElement root;
public void AddItem(int itemCount)
private string fileName = "auth";

// ❌ НЕПРАВИЛЬНО
private readonly DatabaseEncryption _EncryptionDb;
protected VisualElement Root;
public void AddItem(int ItemCount)
Интерфейсы (префикс "I")
// ✅ ПРАВИЛЬНО
public interface ILayoutView
public interface IDatabaseProvider
public interface IInventoryItem
public interface IAuthStrategy

// ❌ НЕПРАВИЛЬНО
public interface LayoutView
public interface DatabaseProvider
Приватные поля (подчеркивание)
// ✅ ПРАВИЛЬНО
protected TView layoutView;
private readonly ILogger _logger;
private AuthTokenModel _authTokenModel;
private readonly CompositeDisposable _disposables = new();

// ❌ НЕПРАВИЛЬНО
private readonly ILogger logger;
protected AuthTokenModel _authTokenModel;
Современный C# синтаксис
Target-typed new expressions
// ✅ ПРАВИЛЬНО
private readonly List<VisualElement> _elements = new(10);
private readonly CompositeDisposable _disposables = new();
ProcessStatus = new(BuildingProcessStatus.None);

// ❌ НЕПРАВИЛЬНО
private readonly List<VisualElement> _elements = new List<VisualElement>();
private readonly CompositeDisposable disposables = new CompositeDisposable();
Expression-bodied members
// ✅ ПРАВИЛЬНО
public bool IsActive => _isActive;
public int KindId => (int)Kind;
public IInventoryItem GetItem(Type type) => _items.GetValueOrDefault(type);
private void HandleAuthFailure(string error) => failPublisher.Publish(new() { Reason = error });

// ❌ НЕПРАВИЛЬНО
public bool IsActive 
{ 
    get { return _isActive; } 
}
Nullable reference types
// ✅ ПРАВИЛЬНО
public void Dispose()
{
    _disposable?.Dispose();
    _disposable = null;
}

// ❌ НЕПРАВИЛЬНО
public void Dispose()
{
    if (_disposable != null)
    {
        _disposable.Dispose();
    }
}
Паттерны проектирования
1. MVP (Model-View-Presenter) Pattern
Presenter
/// <summary>
/// Базовый класс для всех LayoutPresenter. 
/// Автоматически получает ссылку на объект ILayoutView.
/// </summary>
public abstract class LayoutPresenterBase<TView> : ILayoutPresenter, IInitializable, IDisposable
    where TView : ILayoutView
{
    [Inject] protected TView layoutView;
    [Inject] protected ILogger logger;
    
    public virtual void Initialize()
    {
        // Инициализация презентера
    }
    
    public virtual async UniTask ActivateAsync()
    {
        await _layoutView.ShowAsync();
    }
    
    public virtual void Dispose()
    {
        // Очистка ресурсов
    }
}
View
/// <summary>
/// Базовый класс для всех layout views. 
/// Пассивное хранилище компонентов с UIToolkit.
/// </summary>
[RequireComponent(typeof(UIDocument))]
public abstract class LayoutViewBase : MonoBehaviour, ILayoutView
{
    protected VisualElement root;
    protected UIDocument uiDocument;
    
    public virtual void Awake()
    {
        _uiDocument = GetComponent<UIDocument>();
        _root = _uiDocument.rootVisualElement;
        InitializeElements();
    }
    
    public virtual async UniTask ShowAsync()
    {
        Show();
        await UniTask.Yield();
    }
}
2. Factory Pattern
public class ConstructBuildingUseCase : IInitializable
{
    private BuildingModelFactory _factory;
    
    public void Initialize()
    {
        _factory = new BuildingModelFactory(_configs);
    }
    
    public void Handle(ConstructBuildingDTO message)
    {
        var newBuildingModel = _factory.Create(kindId);
        _cityModel.AddBuilding(position, newBuildingModel);
    }
}
3. Strategy Pattern
public class AuthUseCase
{
    private readonly List<IAuthStrategy> authStrategies = new List<IAuthStrategy>
    {
        new AnonymousAuth(),
        new AndroidAuth(),
        new IOSAuth()
    };
    
    private async UniTask Authenticate(int type, params string[] credentials)
    {
        var strategy = strategyProvider.GetStrategy(type);
        var result = await strategy.Authenticate(credentials);
        HandleAuthResult(result, type);
    }
}
4. Repository Pattern
/// <summary>
/// Хранилище настроек графики для URP приложения.
/// </summary>
[CreateAssetMenu(fileName = "GraphicsSettingsRepository", 
                 menuName = "Settings/Graphics Settings Repository")]
public class GraphicsSettingsRepository : ScriptableObject
{
    [Header("Resolution Settings")]
    public int TargetFrameRate = 60;
    public bool VSync = false;
    
    public void ApplySettings()
    {
        Application.targetFrameRate = TargetFrameRate;
        QualitySettings.vSyncCount = VSync ? 1 : 0;
    }
}
5. Observer Pattern с R3
public abstract class BuildingModelBase
{
    /// <summary>
    /// Статус процесса строительства
    /// </summary>
    public ReactiveProperty<BuildingProcessStatus> ProcessStatus { get; set; }
    
    public BuildingModelBase(int id, int level)
    {
        ProcessStatus = new(BuildingProcessStatus.None);
    }
}
6. Message Passing Pattern
public class AuthUseCase : IMessageHandler<AuthRequestDTO>, IMessageHandler<LogoutRequestDTO>
{
    [Inject] private readonly IPublisher<SuccessAuthDTO> _successPublisher;
    [Inject] private readonly ISubscriber<AuthRequestDTO> _authRequestSubscriber;
    
    public void Handle(AuthRequestDTO dto)
    {
        logger.Debug("[AuthUseCase] handle AuthRequestDTO");
        Authenticate(dto.AuthType, dto.Credentials).Forget();
    }
}
Технологический стек
1. Dependency Injection с VContainer
Инъекция зависимостей
public class AuthUseCase : IDisposable, IInitializable
{
    [Inject] private AuthTokenModel _authTokenModel;
    [Inject] private readonly ILogger _logger;
    [Inject] private readonly IAuthDataService _dataService;
    [Inject] private readonly IAuthStrategyProvider _strategyProvider;
}
Installer для биндинга
public class InfrastructureInstaller : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<IDatabaseProvider, DatabaseProviderService>(Lifetime.Singleton);
        builder.Register<IAuthDataService, AuthDataService>(Lifetime.Singleton);
    }
}
Правила:

❌ ЗАПРЕЩЕНО: static зависимости
✅ ОБЯЗАТЕЛЬНО: использование интерфейсов
✅ ОБЯЗАТЕЛЬНО: реализация IInitializable и IDisposable
2. Асинхронность с UniTask
// ✅ ПРАВИЛЬНО
public UniTask InitializeDatabase(CancellationToken cancellation = default)
public async UniTask ShowAsync()
public async UniTaskVoid Activate() // для fire-and-forget

// Фоновые операции
SilentLoginInternal().Forget();

// ❌ НЕПРАВИЛЬНО
public Task InitializeDatabase() // использование Task
Thread.Sleep(1000); // блокирующие операции
Task.Wait(); // блокирующие операции
3. Реактивное программирование с R3
Управление подписками
public class AuthUseCase : IDisposable
{
    private readonly CompositeDisposable _disposables = new();
    
    public void Initialize()
    {
        disposables.Add(authRequestSubscriber.Subscribe(this));
        disposables.Add(logoutRequestSubscriber.Subscribe(this));
    }
    
    public void Dispose()
    {
        disposables?.Dispose(); // ОБЯЗАТЕЛЬНАЯ отмена подписок
    }
}
ReactiveProperty
public class AppGraphicsQuality
{
    public ReactiveProperty<GraphicsQuality> CurrentSettings { get; set; }
}

public class BuildingModelBase
{
    public ReactiveProperty<BuildingProcessStatus> ProcessStatus { get; set; }
}
4. Логирование с Serilog
Формат логирования
// ✅ ПРАВИЛЬНО - формат [КлассНазвание.Метод] Описание {переменные}
logger.Debug("[AuthUseCase.Initialize] Starting authentication");
logger.Information($"[AuthUseCase.HandleAuthResult] Auth success. Type: {type}");
logger.Warning($"[DatabaseService.Connect] Connection failed: {ex.Message}");
logger.Error($"[ConstructBuildingUseCase.Handle] Failed to add building kindId='{kindId}'");

// ❌ НЕПРАВИЛЬНО
logger.Debug("Starting authentication"); // без класса и метода
Debug.Log("Auth success"); // Debug.Log в продакшене
Правила логирования
Serilog — для локальных/кастомных логов
PlayFab Events — для аналитики
Debug.Log — ТОЛЬКО для отладки
❌ ЗАПРЕЩЕНО: Debug.Log в продакшен коде
Документирование кода
XML-документация
Обязательная документация для всех публичных элементов
/// <summary>
/// Сервис, предоставляющий доступ к локальной и удаленной базам данных.
/// </summary>
public class DatabaseProviderService : IDatabaseProvider, IDisposable
{
    /// <summary>
    /// Получает экземпляр локальной базы данных.
    /// </summary>
    public IDatabase Local { get; }
    
    /// <summary>
    /// Инициализирует базы данных.
    /// </summary>
    /// <param name="cancellation">Токен отмены для прерывания операции инициализации.</param>
    /// <returns>Асинхронная задача, представляющая операцию инициализации.</returns>
    public UniTask InitializeDatabase(CancellationToken cancellation = default)
    {
        return _playFabDb.InitializeDatabase(cancellation);
    }
}
Документация для generic типов
/// <summary>
/// Добавляет указанное количество предметов в инвентарь.
/// </summary>
/// <typeparam name="T">Тип предмета, реализующий интерфейс IInventoryItem.</typeparam>
/// <param name="item">Предмет для добавления.</param>
/// <param name="count">Количество предметов для добавления.</param>
public void AddItem<T>(T item, int count) where T : IInventoryItem
Документация для enum
/// <summary>
/// Перечисление, представляющее статус процесса строительства здания
/// </summary>
public enum BuildingProcessStatus
{
    /// <summary>
    /// Здание не строится
    /// </summary>
    None = 0,
    /// <summary>
    /// Здание в процессе строительства
    /// </summary>
    Constructing = 1,
    /// <summary>
    /// Здание построено
    /// </summary>
    Constructed = 2,
}
Комментарии в коде
Правила комментирования
✅ Объясняют цель, а не реализацию
✅ Объясняют неочевидные моменты
❌ НЕ дублируют очевидное
// ✅ ПРАВИЛЬНО
// Надо будет понять оптимальное начальное значение
private readonly List<VisualElement> _elementsUnderCursor = new(10);

// Вызовите тесты в методе Initialize(). 
// ВАЖНО! Сервисы PlayFab работают только в рантайме
// RunAuthenticationTests().Forget();

// ❌ НЕПРАВИЛЬНО
// Создаем новый список
private readonly List<VisualElement> _elementsUnderCursor = new(10);
Тестирование
Unit-тесты с NUnit
Структура тестов
[TestFixture]
public class BuildingModelTests
{
    private GameplayConfigsModel _gameplayConfigs;

    [SetUp]
    public void SetUp()
    {
        // Arrange - инициализация тестовых данных
        _gameplayConfigs = new GameplayConfigsModel
        {
            BuildingInfos = new Dictionary<int, BuildingInfo>
            {
                { 1, new BuildingInfo { Id = 1, Name = "Field" } }
            }
        };
    }

    [Test]
    public void Field_Parse_SetsCorrectProperties()
    {
        // Arrange
        var building = new FieldBuildingModel(1, 1);

        // Act
        building.Parse(_gameplayConfigs);

        // Assert
        Assert.AreEqual("Field", building.Name);
        Assert.AreEqual("Civilian", building.BehaviorKind);
        Assert.AreEqual("Farmer", building.SurvivorKind);
        Assert.AreEqual("field.png", building.IconName);
        Assert.AreEqual(1, building.KindId);
    }
}
Требования к тестированию
Покрытие: не менее 70% для критических компонентов
Unit-тесты: NUnit для модульного тестирования
Интеграционные тесты: Unity Test Framework
UI тесты: Unity UI Test Automation
Performance тесты: Profiler и Performance Testing API
Организация тестов
Assets/Scripts/
├── Domain/
│   ├── Application/Tests/
│   └── Gameplay/Tests/
├── UseCases/
│   ├── Application/
│   │   ├── Authentication/Tests/
│   │   ├── Inventory/Tests/
│   │   └── Chests/Tests/
│   └── Gameplay/
│       └── CityBuilder/Buildings/Tests/
└── Infrastructure/
    ├── Database/Tests/
    ├── SceneManagement/Tests/
    └── AssetsManagement/Tests/
Организация файлов
Суффиксы файлов
Model — модели данных
UseCase — сценарии использования
View — представления UI
Presenter — презентеры MVP
Repository — хранилища конфигураций
DTO — объекты передачи данных
Tests — тестовые классы
Installer — VContainer биндинги
Пространства имен
Пространства имен должны соответствовать структуре папок:

namespace Domain.Gameplay.Models.Buildings
namespace UseCases.Application.Authentication
namespace Presentation.Application.Views
namespace Infrastructure.Database
namespace ContractsInterfaces.Application.Views
namespace Repositories.Application
Assembly Definitions
Каждый контекст ограничен AssemblyDefinition:

DomainApplication.asmdef
DomainGameplay.asmdef
UseCasesApplication.asmdef
UseCasesGameplay.asmdef
PresentationApplication.asmdef
PresentationGameplay.asmdef
Infrastructure.asmdef
RepositoriesApplication.asmdef
RepositoriesGameplay.asmdef
Рекомендации и лучшие практики
1. Обработка ошибок
// ✅ ПРАВИЛЬНО - каждый try с catch
try
{
    var result = await strategy.Authenticate(credentials);
    HandleAuthResult(result, type);
}
catch (Exception ex)
{
    logger.Warning($"Authentication error: {ex.Message}");
    HandleAuthFailure(ex.Message);
}

// ❌ НЕПРАВИЛЬНО
try
{
    var result = await strategy.Authenticate(credentials);
} // отсутствует catch
2. Unity-специфичные паттерны
MonoBehaviour с UI Toolkit
[RequireComponent(typeof(UIDocument))]
public abstract class LayoutViewBase : MonoBehaviour, ILayoutView
{
    protected VisualElement root;
    protected UIDocument uiDocument;
    
    public virtual void Awake()
    {
        _uiDocument = GetComponent<UIDocument>();
        _root = _uiDocument.rootVisualElement;
    }
}
ScriptableObject для конфигураций
[CreateAssetMenu(fileName = "GraphicsSettings", menuName = "Settings/Graphics")]
public class GraphicsSettingsRepository : ScriptableObject
{
    [Header("Resolution Settings")]
    public int TargetFrameRate = 60;
    
    public void ApplySettings()
    {
        Application.targetFrameRate = TargetFrameRate;
    }
}
3. Архитектурные ограничения
Domain слой
✅ Только модели данных и DTO
✅ Методы проверки данных, добавления/удаления
❌ ЗАПРЕЩЕНО: бизнес-логика, зависимости от других слоев
UseCases слой
✅ Высокоуровневая бизнес-логика
✅ Единственный слой, изменяющий модели Domain
✅ Коммуникация через DTO с MessagePipe
❌ ЗАПРЕЩЕНО: прямое обращение к Infrastructure без интерфейсов
Presentation слой
✅ MVP паттерн с разделением Presenters/Views
✅ View — пассивное хранилище компонентов
✅ Presenter подписывается на реактивные свойства
❌ ЗАПРЕЩЕНО: бизнес-логика в View, изменение моделей в Presenter
Infrastructure слой
✅ Коммуникация с внешними сервисами
✅ Реализация интерфейсов из ContractsInterfaces
❌ ЗАПРЕЩЕНО: бизнес-логика, прямые зависимости от Domain
4. Performance рекомендации
Управление памятью
// ✅ ПРАВИЛЬНО - переиспользование коллекций
private readonly List<VisualElement> _elementsUnderCursor = new(10);

public List<VisualElement> GetAllElementsAtPosition(Vector2 position)
{
    var underCursorElements = _elementsUnderCursor;
    underCursorElements.Clear(); // очистка вместо создания новой
    
    // заполнение коллекции
    return underCursorElements;
}
ECS для высоконагруженной графики
Assets/Scripts/Presentation/Gameplay/ECS/
├── Components/
├── Systems/
└── Jobs/
5. Безопасность и надежность
Defensive Programming
public void Dispose()
{
    _disposable?.Dispose();
    _disposable = null;
}

public IInventoryItem GetItem(Type type) => 
    _items.GetValueOrDefault(type);
Валидация входных данных
public bool RemoveItem(Type type, int count)
{
    if (!_items.TryGetValue(type, out var existingItem))
    {
        return false;
    }

    if (existingItem.Count >= count)
    {
        existingItem.Count -= count;
    }
    else
    {
        return false;
    }

    if (existingItem.Count == 0)
    {
        _items.Remove(type);
    }
    
    return true;
}
Заключение
Данное руководство представляет исчерпывающий обзор кодстайла, архитектуры и паттернов проекта GameDev-Last-War. Следование этим принципам обеспечивает:

Поддерживаемость кода
Масштабируемость архитектуры
Тестируемость компонентов
Читаемость и понятность кода
Соответствие принципам Clean Architecture
Все разработчики проекта должны строго следовать данным рекомендациям для обеспечения единообразия и качества кодовой базы.

 