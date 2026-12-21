# Navigation · 1.1.0

Планетарный перелёт и обмен метками с сервером базы.

[KBI_Navigation.cs](KBI_Navigation.cs) · [KBI_NavigationServer.cs](KBI_NavigationServer.cs) · сервер 1.1.0 · [Установка и обновление](../../README.md) · [Каталог](../../PROJECTS.md)

## Первый запуск

Прочитай [инструкцию по установке и проверке](KBI_Navigation.md). На корабле подготовь `[KBI] Pilot`, группы `[KBI] Cameras Down` и `[KBI] Cameras Front`, тягу и гироскопы. AutoDock отвечает за взлёт и посадку.

Для общих меток установи сервер на отдельный ПБ базы. Сверь `NetworkName`, включи антенны, выполни `SYNC` на корабле и `LIST` на сервере. Перед полётом обеспечь ручной доступ к `ABORT`. Камеры не гарантируют обход препятствий.

## Связанные проекты

[AutoDock](../AutoDock/README.md) · [Mining Dashboard](../MiningDashboard/README.md) · [Navigation Center](../NavigationCenter/README.md) · [Landing Control](../LandingControl/README.md)
