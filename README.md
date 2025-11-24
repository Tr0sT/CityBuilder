# City Builder - Mini Strategy Game

Тестовое задание: минимальный city builder на Unity 6 с Clean Architecture.

## Технологический стек

- **Unity**: Unity 6
- **Архитектура**: Clean Architecture (Domain, UseCases, Presentation, Infrastructure)
- **DI**: VContainer
- **Реактивность**: UniRx (R3)
- **Асинхронность**: UniTask
- **Сообщения**: MessagePipe
- **UI**: UI Toolkit
- **Ввод**: Input System

## Структура проекта

```
Assets/
├── Scripts/
│   ├── Domain/              # Чистые модели данных и DTO
│   │   ├── Models/
│   │   ├── MessagesDTO/
│   │   └── Tests/
│   ├── UseCases/            # Бизнес-логика
│   ├── Presentation/        # Views и Presenters (MVP)
│   │   ├── Views/
│   │   └── Presenters/
│   ├── Infrastructure/      # Внешние сервисы и DI
│   │   └── DI/
│   └── Repositories/        # Конфигурации (ScriptableObjects)
└── UI/                      # UXML документы для UI Toolkit
```

## Функционал

### Реализовано:
- ✅ Сетка 32x32 с визуальной подсветкой
- ✅ 3 типа зданий (House, Farm, Mine)
- ✅ Установка зданий на карту
- ✅ Удаление зданий
- ✅ Перемещение зданий
- ✅ Улучшение зданий (до макс. уровня)
- ✅ Экономика: валюта Gold, пассивный доход
- ✅ Проверка стоимости при размещении/улучшении
- ✅ Управление камерой (WASD, зум, правый клик/drag)
- ✅ Горячие клавиши (1/2/3 - выбор здания, Del - удаление)
- ✅ Сохранение/загрузка (JSON в PlayerPrefs)
- ✅ Автосохранение каждые 60 секунд
- ✅ UI Toolkit для всех панелей
- ✅ Unit-тесты для Domain слоя

## Управление

### Камера:
- **WASD** или **Стрелки** - перемещение камеры
- **Колесо мыши** - зум
- **Правый клик + drag** - перемещение камеры

### Здания:
- **1** - выбрать House
- **2** - выбрать Farm
- **3** - выбрать Mine
- **ЛКМ** - разместить здание / выбрать здание
- **Del** - удалить выбранное здание
- Кнопки в UI:
  - **Upgrade** - улучшить здание
  - **Move** - переместить здание
  - **Delete** - удалить здание

### Сохранение:
- **Save** - сохранить игру
- **Load** - загрузить игру
- Автосохранение каждые 60 секунд

## Запуск

1. Открыть проект в Unity 6
2. Загрузить сцену `Assets/Scenes/SampleScene.unity`
3. Запустить Play Mode

## Настройка

### BuildingConfigRepository
Создать ScriptableObject:
- `Assets → Create → CityBuilder → Building Configs`
- Заполнить конфигурации для 3 типов зданий

### Подключение в сцене
Добавить `GameSceneInstaller` на GameObject и назначить:
- BuildingConfigRepository
- Все View компоненты (BuildingSelectionView, GridView, etc.)

## Тесты

Unit-тесты находятся в `Assets/Scripts/Domain/Tests/`:
- `GridModelTests.cs` - тесты сетки
- `ResourceModelTests.cs` - тесты экономики

Запуск: `Window → General → Test Runner`

## Архитектурные принципы

- **Изоляция слоёв**: Domain не зависит от других слоёв
- **Чистота**: Domain содержит только данные и простую логику
- **Use Cases**: Единственный слой, изменяющий Domain модели
- **Коммуникация**: Через MessagePipe (pub/sub)
- **Dependency Injection**: VContainer для всех зависимостей
- **Реактивность**: ReactiveProperty для изменяемых данных

## Критерии приёмки

- [x] Выбор типа здания → наведение → подсветка → установка
- [x] Клик по зданию → перемещение → постановка на новую клетку
- [x] Клик по зданию → улучшение (списание ресурсов)
- [x] Удаление здания (кнопка/клавиша)
- [x] Пассивный доход → Gold растёт
- [x] Сохранение → перезапуск → загрузка → состояние восстановлено
- [x] Горячие клавиши и камера работают

## Автор

Реализовано согласно спецификации из `Assets/MemoryBank/RC Task.md`
