# AutoDock · 2.2.0

Для Navigation 1.2.0 добавлены NAV CHECK, общий запас тяги, подтверждение посадки и сохранение связи до завершения HOME. На этапе AutoDock пауза маршрута освобождает бронь. [Установка и проверка](../Navigation/KBI_Navigation.md).

Автоматическая стыковка и взлёт.

[KBI_AutoDock.cs](KBI_AutoDock.cs) · [Установка и обновление](../../README.md) · [Каталог](../../PROJECTS.md)

## Первый запуск

Для `[KBI] AutoDock` подготовь `[KBI] Pilot` и один нижний `[KBI] Connector Bottom`. Сначала состыкуйся вручную и выполни `SAVE_DOCK`.

На стоянке проверь `LIST`, `CHECK` и при работе с диспетчером `LINK`. До манёвра назначь `ABORT`. Для автономного режима без брони укажи `UseTower=false`. DebugAPI нужен только для отрисовки офлайн.

## Связанные проекты

[Landing Control](../LandingControl/README.md) · [Navigation](../Navigation/README.md) · [Mining Dashboard](../MiningDashboard/README.md)
