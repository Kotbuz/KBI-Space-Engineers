# Landing Control · 1.4.0

Передаёт Navigation Center имя подключённой сетки, время стоянки и длительность брони. Имена сохраняются по ID разъёма, таймеры показывают время наблюдения после запуска. [Настройка панели](../NavigationCenter/KBI_NavigationCenter.md#экран-площадки).

Бронирование неподвижных посадочных площадок.

[KBI_LandingControl.cs](KBI_LandingControl.cs) · [Установка и обновление](../../README.md) · [Каталог](../../PROJECTS.md)

## Первый запуск

Подготовь `[KBI] Landing Control`, неподвижный разъём `[KBI] Pad HOME` и радиоантенну. Каждой площадке присвой уникальный код.

Выполни `REFRESH`, проверь связь через `LINK` на AutoDock. Освобождай бронь вручную через `RELEASE HOME` только после осмотра площадки.

## Связанные проекты

[AutoDock](../AutoDock/README.md) · [Navigation Center](../NavigationCenter/README.md)
