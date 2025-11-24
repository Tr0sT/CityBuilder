# Быстрая настройка CityBuilder

## Порядок действий

### 1. Базовая настройка (обязательно)
```
Unity Editor → CityBuilder → Setup Scene
```
Создаст:
- Префабы (GridCell, House, Farm, Mine)
- Материалы для сетки
- BuildingConfigRepository
- Grid объект на сцене
- CameraController на Main Camera

### 2. UI компоненты (опционально, но рекомендуется)
```
Unity Editor → CityBuilder → Create UI Views
```
Создаст GameObject'ы с компонентами и автоматически назначит UXML файлы:
- BuildingSelectionView → BuildingSelectionPanel.uxml
- ResourceView → ResourcePanel.uxml
- BuildingPropertiesView → BuildingPropertiesPanel.uxml
- SaveLoadView → SaveLoadPanel.uxml

**UXML файлы уже готовы** в папке `Assets/UI/`

### 3. DI контейнер (обязательно)
```
Unity Editor → CityBuilder → Add GameSceneInstaller
```
Создаст GameSceneInstaller и автоматически назначит все найденные компоненты.

## Минимальная конфигурация

Для базовой работы достаточно:
1. ✅ BuildingConfigRepository
2. ✅ GridView на сцене
3. ✅ GameSceneInstaller

## Управление

### Без UI (только хоткеи):
- `1` - выбрать House
- `2` - выбрать Farm
- `3` - выбрать Mine
- `ЛКМ` - разместить здание / выбрать здание
- `Delete` - удалить выбранное здание
- `WASD` - движение камеры
- `Mouse Wheel` - зум камеры

### С UI:
- Кнопки выбора зданий
- Отображение ресурсов
- Панель свойств здания
- Кнопки Save/Load

## Проверка

После настройки нажмите Play:
- Должна отрисоваться сетка 32x32
- Камера должна двигаться
- Можно размещать здания хоткеями (1, 2, 3)
