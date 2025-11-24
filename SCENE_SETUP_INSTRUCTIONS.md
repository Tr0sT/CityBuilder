# Инструкции по настройке сцены CityBuilder

## Автоматическая настройка (РЕКОМЕНДУЕТСЯ)

1. В Unity Editor откройте меню **CityBuilder → Setup Scene**
2. Подтвердите создание ассетов нажатием **Yes**
3. Дождитесь завершения (появится окно с подтверждением)

### Что создаст автоматическая настройка:

- **BuildingConfigRepository** (`Assets/Resources/Configs/BuildingConfigs.asset`)
  - Конфигурации для House, Farm, Mine
  - Базовые параметры: стоимость, доход, уровни улучшений
  
- **Префабы** (`Assets/Resources/Prefabs/`)
  - `GridCell.prefab` - клетка сетки (Plane 0.1x0.1)
  - `House.prefab` - красный куб (0.8x1.5x0.8)
  - `Farm.prefab` - зелёный куб (1.2x0.8x1.2)
  - `Mine.prefab` - синий куб (0.9x1.2x0.9)

- **Материалы** (`Assets/Resources/Materials/`)
  - `GridNormal.mat` - серый, непрозрачный
  - `GridCanPlace.mat` - зелёный, прозрачный (валидная подсветка)
  - `GridCannotPlace.mat` - красный, прозрачный (невалидная подсветка)

- **Объекты на сцене**
  - `Grid` с компонентом `GridView` (настроенный)
  - `Main Camera` с компонентом `CameraController`

---

## Ручная настройка (если нужна кастомизация)

### Шаг 1: Создание BuildingConfigRepository

1. В Project Window: ПКМ → **Create → CityBuilder → Building Configs**
2. Сохраните как `BuildingConfigs` в `Assets/Resources/Configs/`
3. Добавьте 3 конфигурации:

| Тип   | Name  | BaseCost | BaseIncome | MaxLevel | UpgradeCostMultiplier |
|-------|-------|----------|------------|----------|-----------------------|
| House | House | 100      | 10         | 5        | 2                     |
| Farm  | Farm  | 150      | 15         | 5        | 2                     |
| Mine  | Mine  | 200      | 20         | 5        | 2                     |

### Шаг 2: Создание префабов

#### GridCell.prefab
1. Hierarchy → **Create → 3D Object → Plane**
2. Назовите `GridCell`
3. Transform → Scale: `(0.1, 1, 0.1)`
4. MeshRenderer → Shadow Casting Mode: `Off`
5. Перетащите в `Assets/Resources/Prefabs/`
6. Удалите из сцены

#### Building префабы (House, Farm, Mine)
1. Hierarchy → **Create → 3D Object → Cube**
2. Назовите соответственно (`House`, `Farm`, `Mine`)
3. Настройте масштаб:
   - House: `(0.8, 1.5, 0.8)`
   - Farm: `(1.2, 0.8, 1.2)`
   - Mine: `(0.9, 1.2, 0.9)`
4. Добавьте компонент **BuildingView**
5. Создайте материал для каждого:
   - House: красный `RGB(204, 76, 76)`
   - Farm: зелёный `RGB(76, 204, 76)`
   - Mine: синий `RGB(76, 127, 204)`
6. Назначьте материал на MeshRenderer
7. Перетащите в `Assets/Resources/Prefabs/`
8. Удалите из сцены

### Шаг 3: Создание материалов для сетки

1. Project Window → **Create → Material**
2. Shader: `Universal Render Pipeline/Lit`

#### GridNormal.mat
- Color: `RGB(127, 127, 127)` серый
- Surface Type: Opaque

#### GridCanPlace.mat
- Color: `RGBA(76, 204, 76, 180)` зелёный, прозрачный
- Surface Type: Transparent
- Blend Mode: Alpha

#### GridCannotPlace.mat
- Color: `RGBA(204, 76, 76, 180)` красный, прозрачный
- Surface Type: Transparent
- Blend Mode: Alpha

Сохраните в `Assets/Resources/Materials/`

### Шаг 4: Настройка сцены

#### Grid
1. Hierarchy → **Create Empty → Grid**
2. Добавьте компонент **GridView**
3. Настройте поля:
   - Cell Prefab: перетащите `GridCell.prefab`
   - Grid Container: создайте пустой дочерний объект `CellContainer`
   - Normal Material: `GridNormal.mat`
   - Can Place Material: `GridCanPlace.mat`
   - Cannot Place Material: `GridCannotPlace.mat`

#### Main Camera
1. Выберите Main Camera
2. Добавьте компонент **CameraController**
3. Transform → Position: `(16, 20, 16)`
4. Transform → Rotation: `(60, 0, 0)`

#### GameSceneInstaller
1. Создайте пустой объект в Hierarchy → **Create Empty → GameSceneInstaller**
2. Добавьте компонент **GameSceneInstaller**
3. Назначьте обязательные ссылки:
   - **Building Config Repository**: `BuildingConfigs.asset`
   - **Grid View**: объект Grid на сцене
4. Опциональные ссылки (можно оставить null):
   - Building Selection View
   - Resource View
   - Building Properties View
   - Save Load View

**Примечание**: Если View компоненты null, соответствующие презентеры и контроллеры не будут зарегистрированы. Это нормально для минимальной настройки.

---

## Проверка настройки

### Минимальные требования для запуска:
- [x] BuildingConfigRepository создан и заполнен
- [x] Префабы для всех типов зданий созданы
- [x] GridCell префаб создан
- [x] Материалы для подсветки сетки созданы
- [x] Grid объект на сцене с GridView компонентом
- [x] Main Camera имеет CameraController
- [x] GameSceneInstaller ссылается на BuildingConfigRepository

### Тестирование:
1. Нажмите **Play**
2. Проверьте, что сетка отрисовывается (32x32 клетки)
3. WASD - камера должна двигаться
4. Mouse Wheel - камера должна зуммиться
5. Наведение на клетку должно подсвечивать её

---

## Решение проблем

### Ошибка: "NullReferenceException in GridView"
- Проверьте, что все поля GridView заполнены
- Убедитесь, что Grid Container является дочерним объектом Grid

### Ошибка: "BuildingConfig is null"
- Проверьте, что GameSceneInstaller ссылается на BuildingConfigRepository
- Убедитесь, что BuildingConfigRepository содержит конфигурации для всех типов

### Сетка не отображается
- Проверьте, что GridModel инициализирован в DI контейнере
- Убедитесь, что Grid объект активен в иерархии

### Камера не двигается
- Проверьте, что InputActions ассет настроен и активен
- Убедитесь, что CameraController включён

---

## Дальнейшая настройка

После базовой настройки вы можете:

1. **Кастомизировать префабы зданий**
   - Добавить 3D модели вместо кубов
   - Добавить анимации
   - Добавить частицы

2. **Настроить UI**
   - Создать UI Toolkit документы для панелей
   - Добавить стилизацию

3. **Настроить балансировку**
   - Изменить стоимость зданий
   - Настроить доход и скорость улучшений
   - Добавить новые типы зданий

4. **Добавить визуальные эффекты**
   - Анимации размещения/удаления
   - Звуки для действий
   - Визуальные эффекты улучшений
