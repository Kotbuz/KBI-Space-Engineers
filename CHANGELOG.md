# История изменений

## Drilling System 1.5.1

- [Буровая установка](Mining/DrillingSystem/) ждёт стабилизации стрелы после поворота. При небольшом смещении поднимает буры, восстанавливает позицию и продолжает текущую скважину. На Diagnostics LCD добавлены измерения положения и число коррекций.
- Диапазон скорости бурения расширен до 300 %. Команда `SPEEDRESET` и кнопка Control LCD возвращают 70 %. Компиляция и модельные проверки пройдены.

## Navigation Center 1.1.0 и Landing Control 1.4.0

- [Настройки отдельных LCD](Navigation/NavigationCenter/KBI_NavigationCenter.md#экран-площадки) позволяют закрепить площадку, повернуть дисплей и разделить список и карточку. Менеджер меток использует ту же компоновку.
- В карточке появились имя корабля и длительности стоянки и брони. Подтверждение защищает изменение доступа к площадке.

## Navigation 1.2.0, AutoDock 2.2.0 и Mining Dashboard 1.3.0

- [Navigation](Navigation/Navigation/KBI_Navigation.md) проверяет корабль перед вылетом, сохраняет маршрут при паузе и поддерживает удержание позиции. Добавлены CHECK, PAUSE, RESUME, HOLD и сочетания Control Module.
- [AutoDock](Navigation/AutoDock/) передаёт оценку массы и запас тяги, сохраняет связь до завершения посадки. [Mining Dashboard](Navigation/MiningDashboard/) показывает диагностику и кнопки управления маршрутом.
- Сервер остаётся 1.1.1. Проведены компиляция и модельная проверка сохранения. Нужны испытания на корабле.

## Navigation и Navigation Server 1.1.1

- [Корабль и сервер](Navigation/Navigation/) сверяют версию перед записью и обмениваются пакетами до 12 изменений. Сервер сохранил поддержку клиентов 1.1.0. Обновляй сервер первым.
- Конфликты и MISS выводятся из очереди с сохранением локальной правки. Добавлены CONFLICTS, KEEP и DROP. После отката или замены сервера общий кэш заменяется только после REVIEW и ACCEPT.

## Подготовка к первой публикации

- Скрипты разложены по категориям и проектам. Имена исходников, команды ПБ и содержимое HTML-инструментов сохранены.
- Добавлены инструкции установки, обновления и связи между проектами. Переустанавливать код в игре из-за перемещения файлов не требуется.
- Начальные версии для сравнения приведены ниже. История отдельных версий есть в заголовках исходников.

| Проект | Версия |
|---|---|
| [Universal Dashboard](Production/Dashboard/) | 1.3.2 |
| [Auto Craft](Production/AutoCraft/) | 1.0.0 |
| [Resource Dashboard](Production/ResourceDashboard/) | 1.1.0 |
| [Energy Monitor](Energy/EnergyMonitor/) | 1.0.0 |
| [Energy Dashboard](Energy/EnergyDashboard/) | 2.1.0 |
| [Hydrogen Control](Energy/HydrogenControl/) | 1.0.0 |
| [Drilling System](Mining/DrillingSystem/) | 1.5.0 |
| [Navigation](Navigation/Navigation/) | 1.1.0 |
| [Navigation Server](Navigation/Navigation/KBI_NavigationServer.cs) | 1.1.0 |
| [AutoDock](Navigation/AutoDock/) | 2.1.0 |
| [Navigation Center](Navigation/NavigationCenter/) | 1.0.0 |
| [Landing Control](Navigation/LandingControl/) | 1.3.0 |
| [Mining Dashboard](Navigation/MiningDashboard/) | 1.2.0 |
| [Lift Monitor](Navigation/Lift/) | 1.0.0 |
| [Ore Survey](Diagnostics/OreSurvey/) | 1.0.0 |
| [Projector Probe](Diagnostics/ProjectorProbe/) | 1.0.0 |
