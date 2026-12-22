# Space Engineers · Активные моды мира

В последнем списке мира поимённо указано **25 активных модов**, включая 5 с API для программируемого блока (ПБ). Ссылки ведут в Steam Workshop. В других мирах и на серверах состав может отличаться. Наличие файлов в библиотеке Steam само по себе не подтверждает, что мод включён.

Справка с примерами API и диагностическим скриптом — [KBI_Mods_Guide.md](Docs/KBI_Mods_Guide.md).

## Моды с API для программируемого блока

| Мод | Возможности и ограничения |
|---|---|
| [(DevTool) Programmable Block DebugAPI](https://steamcommunity.com/sharedfiles/filedetails/?id=2654858862) | Свойство `DebugAPI` на ПБ. Отрисовка траекторий, точек и зон для отладки. Работает только в офлайн-мире. |
| [Control Module - basically key binding for ships](https://steamcommunity.com/sharedfiles/filedetails/?id=655948251) | Ввод с клавиатуры, мыши и геймпада через `ControlModule.AddInput` и `ControlModule.Inputs`. Можно запускать ПБ по событию ввода. |
| [Ore Detectors Reforged - Revisited](https://steamcommunity.com/sharedfiles/filedetails/?id=3637755459) | Поиск руды в заданной сфере через `Me`. Запрос `RevisitedDetect`, ответ `RevisitedResults`, ошибки `RevisitedLastError`, список точек `ReforgedResults`. Масса залежи недоступна. |
| [Projector+ API](https://steamcommunity.com/sharedfiles/filedetails/?id=3750104915) | Версия 3.0. Проверь свойство `ProjectorPlusApi` на ПБ и активацию обёртки из `ProjectorPlusApi.cs`. `GetProjectedBlockCounts` и `GetProjectedBlocks` дают состав текущей проекции. Компоненты для сварки рассчитывай отдельно. |
| [TouchScreenAPI](https://steamcommunity.com/sharedfiles/filedetails/?id=2668820525) | Интерактивные LCD-панели и обработка нажатий. В проверенной версии имя свойства ПБ — строка `"2668820525"`. |

## Другие активные моды

| Мод | Что учитывать в проектах |
|---|---|
| [AQD - Emissive Colors](https://steamcommunity.com/sharedfiles/filedetails/?id=2711430394) | Меняет цвета светящихся элементов блоков. Определяй состояние по свойствам блока. |
| [AQD - No Armor Edges](https://steamcommunity.com/sharedfiles/filedetails/?id=1825460112) | Убирает видимые кромки брони. |
| [AQD - Reinforced Windows](https://steamcommunity.com/sharedfiles/filedetails/?id=2486269122) | Добавляет усиленные окна. Учитывай их определения при расчёте компонентов. |
| [Autofill Bottles](https://steamcommunity.com/sharedfiles/filedetails/?id=2308085590) | Автоматическая заправка баллонов. Учитывай при управлении запасами газов. |
| [Automatic Ore Pickup](https://steamcommunity.com/sharedfiles/filedetails/?id=657749341) | Автоматический сбор руды. Учитывай при подсчёте поступления ресурсов. |
| [Build Colors](https://steamcommunity.com/sharedfiles/filedetails/?id=1475392343) | Инструменты выбора цветов при строительстве. |
| [Build Info](https://steamcommunity.com/sharedfiles/filedetails/?id=514062285) | Сведения о характеристиках и состоянии блоков для игрока. |
| [Build Vision 3.0](https://steamcommunity.com/sharedfiles/filedetails/?id=1697184408) | Просмотр и настройка блоков игроком. |
| [Cooperative NPC Takeover](https://steamcommunity.com/sharedfiles/filedetails/?id=2968719733) | Меняет захват конструкций NPC. После захвата проверяй доступ ПБ к блокам. |
| [Eyes Just Got Clear (1.186 Drugs Are Bad Mkay Update)](https://steamcommunity.com/sharedfiles/filedetails/?id=1157796670) | Меняет визуальные эффекты через `Environment.sbc`. Проверь сочетание со Screen Gunk Be Gone! |
| [Freight Contracts](https://steamcommunity.com/sharedfiles/filedetails/?id=2915223144) | Грузовые контракты. В журнале от 22.12.2026 скрипт мода не скомпилировался из-за параметра `definitionId` у `MyContractCustom`. |
| [Improvised Engineering (Grid Pickup/Holding/Manipulation Mod) Nicknamed: Grabby Hands](https://steamcommunity.com/sharedfiles/filedetails/?id=2890866161) | Позволяет поднимать, удерживать и перемещать конструкции вручную. |
| [Optimization Mod - Part 1 (No Smoke)](https://steamcommunity.com/sharedfiles/filedetails/?id=2916917176) | Меняет эффекты частиц и дыма. |
| [Optimization Mod - Part 3 (Sound FiX)](https://steamcommunity.com/sharedfiles/filedetails/?id=2923773480) | Меняет определения звуков. |
| [Ore Detector +++](https://steamcommunity.com/sharedfiles/filedetails/?id=2794409143) | В файлах мода максимальная дальность обычного детектора составляет 3500 м для большой сетки и 2000 м для малой. Радиус запроса Revisited задаётся отдельно. |
| [Rich HUD Master](https://steamcommunity.com/sharedfiles/filedetails/?id=1965654081) | Библиотека интерфейсов для модов. Прямой API для ПБ в установленном коде не найден. |
| [Screen Gunk Be Gone!](https://steamcommunity.com/sharedfiles/filedetails/?id=1289657379) | Меняет визуальные эффекты в `Environment.sbc`. Разрешение LCD этим файлом не задаётся. |
| [Speed of Light mod](https://steamcommunity.com/sharedfiles/filedetails/?id=404292251) | Повышает предел скорости обеих сеток. Не закладывай стандартный предел скорости в расчёты автопилота. |
| [Text HUD API](https://steamcommunity.com/sharedfiles/filedetails/?id=758597413) | Вывод текста на HUD из модов. Прямой API для ПБ в установленном коде не найден. |
| [Vanilla Turrets Targeting Range Increase + Projectile Drop Removal](https://steamcommunity.com/sharedfiles/filedetails/?id=2752978867) | Увеличивает дальность наведения стандартных турелей и убирает падение снарядов. Проверяй баллистику в целевом мире. |

## Моды, активность которых требует уточнения

**Дополнительно при загрузке.** В сохранении и журнале за 22.12.2026 есть [Leak Finder](https://steamcommunity.com/sharedfiles/filedetails/?id=3170315974) для поиска утечек воздуха. На экране активных модов его нет, поэтому он не включён в таблицу активных модов.

## Где проверять реализацию

- Библиотека Steam — `steamapps/workshop/content/244850/<ID мода>/`. ID указан в конце ссылки Workshop. Ищи код в `Data\Scripts\`, определения блоков и мира — в `Data\*.sbc`. Старые публикации могут храниться в архиве `*_legacy.bin`.
- Для автошахтёров см. [сравнение API поиска руды и диагностический пример](Docs/KBI_OreDetector_Comparison.md) и [скрипт проверки](Diagnostics/OreSurvey/KBI_OreSurvey.cs). Старый Ore Detector GPS Script API (`Survey.DetectedOre`) в списке активных модов этого мира отсутствует.
