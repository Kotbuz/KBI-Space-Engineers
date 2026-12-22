# Navigation · 1.2.0

Для CHECK, PAUSE, RESUME и HOLD обнови AutoDock до 2.2.0, для страницы 7 также Mining Dashboard до 1.3.0. Сервер остаётся 1.1.1. [Установка и проверка](../Navigation/KBI_Navigation.md).

Планетарный перелёт и обмен метками с сервером базы.

[KBI_Navigation.cs](KBI_Navigation.cs) · [KBI_NavigationServer.cs](KBI_NavigationServer.cs) · сервер 1.1.1 · [Установка и обновление](../../README.md) · [Каталог](../../PROJECTS.md)

Сначала обнови сервер до 1.1.1, затем корабли. На корабле используй `CONFLICTS` для локальных правок и `REVIEW` для сравнения после отката базы. [Порядок подтверждения](KBI_Navigation.md#откат-или-замена-сервера).

## Первый запуск

Прочитай [инструкцию по установке и проверке](KBI_Navigation.md). На корабле подготовь `[KBI] Pilot`, группы `[KBI] Cameras Down` и `[KBI] Cameras Front`, тягу и гироскопы. AutoDock отвечает за взлёт и посадку.

Для общих меток установи сервер на отдельный ПБ базы. Сверь `NetworkName`, включи антенны, выполни `SYNC` на корабле и `LIST` на сервере. Перед полётом обеспечь ручной доступ к `ABORT`. Камеры не гарантируют обход препятствий.

## Связанные проекты

[AutoDock](../AutoDock/README.md) · [Mining Dashboard](../MiningDashboard/README.md) · [Navigation Center](../NavigationCenter/README.md) · [Landing Control](../LandingControl/README.md)
