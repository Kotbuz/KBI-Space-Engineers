# Space Engineers · Памятка агенту по модам мира

**Можно использовать API установленных модов, когда это помогает решить задачу.** Выбирай зависимости для конкретного проекта. Например, для поиска руды подойдёт Revisited, для ручного управления из кабины — Control Module, а для визуальной проверки траектории в офлайн-мире — DebugAPI.

В списке «Активные моды» этого мира **26 модов**. Для пяти из них в установленных исходниках найдены интерфейсы программируемого блока (ПБ). Список описывает конкретный мир. Перед переносом на другой сервер сверь активные моды, их версии и доступность внутриигровых скриптов.

## Как выбирать зависимости

1. Объясни, какую функцию даст мод. Если задача решается стандартным API игры, подключать мод необязательно.
2. Проверь в коде установленной версии, на каком блоке зарегистрировано свойство, как оно называется и какой тип принимает. Интерфейс для связи между модами сам по себе недоступен скрипту ПБ.
3. В игре проверь свойство через `GetProperty` или действие через `GetActionWithName` на нужном блоке. Для чтения через `GetValue<T>` нужен точный тип `T`. Наличие свойства ещё не гарантирует готовность данных.
4. В инструкции к скрипту перечисли обязательные и дополнительные моды, настройки и ограничения мультиплеера. Для дополнительной функции предусмотри простой запасной вариант, например управление аргументами ПБ при отсутствии сенсорного ввода.
5. Если обязательный API недоступен, сообщи причину и не начинай зависимую операцию. Во время полёта продолжай стабилизацию, контроль топлива и аварийные проверки, даже когда поиск руды задержался.

## Пять модов с API для ПБ

Ссылки открывают страницы Steam Workshop. Числа рядом с названиями — ID публикаций.

| Мод | ID | Что можно сделать |
|---|---|---|
| [(DevTool) Programmable Block DebugAPI](https://steamcommunity.com/sharedfiles/filedetails/?id=2654858862) | `2654858862` | Показать в пространстве точки, линии, объёмы, маршрут и тормозной путь. Работает только в офлайн-мире |
| [Control Module - basically key binding for ships](https://steamcommunity.com/sharedfiles/filedetails/?id=655948251) | `655948251` | Читать ввод с клавиатуры, мыши и геймпада, запускать ПБ по событию ввода |
| [Ore Detectors Reforged - Revisited](https://steamcommunity.com/sharedfiles/filedetails/?id=3637755459) | `3637755459` | Искать выбранный ресурс в сфере, получать мировые координаты точек, повторно проверять область забоя |
| [Projector+ API](https://steamcommunity.com/sharedfiles/filedetails/?id=3750104915) | `3750104915` | Получить точные типы, количество и позиции блоков текущей проекции, включая разновидности брони |
| [TouchScreenAPI](https://steamcommunity.com/sharedfiles/filedetails/?id=2668820525) | `2668820525` | Добавить обработку нажатий и элементы управления на LCD-панелях |

### Отладка и сенсорные панели

У DebugAPI свойство на `Me` называется `"DebugAPI"`, у TouchScreenAPI — `"2668820525"`. Во втором случае ID передаётся именно строкой. Оба свойства возвращают `IReadOnlyDictionary<string, Delegate>` — таблицу функций по именам. Названия функций и типы их аргументов у модов отличаются. Перед вызовом сверь их в `PBInterface.cs` и `TouchDelegates.cs` соответственно. Не делай отрисовку обязательной для работы автопилота на сервере.

### Управление из кабины

В `TerminalControls.cs` мода Control Module зарегистрированы свойства с префиксом `ControlModule.`. Выбери имя события из `ControlModule.AllPossibleInputs` или через команду чата `/cm showinput`. Подписку добавляй при настройке, а состояние читай во время работы. В настройках ПБ можно включить `Run on input`.

```csharp
// Фрагмент для добавления в класс скрипта. Передай точное имя из мода.
void MonitorInput(string inputName)
{
    if (Me.GetProperty("ControlModule.AddInput") != null)
        Me.SetValue<string>("ControlModule.AddInput", inputName);
}
```

Для чтения используй `ControlModule.Inputs` с типом `IReadOnlyDictionary<string, object>`. Проверяй тип значения конкретного события перед приведением. Снять подписку можно записью имени в `ControlModule.RemoveInput`.

### Поиск руды для автошахтёра

У Revisited свойства зарегистрированы на самом ПБ (`Me`). В проверенной версии обработчик запроса не требует физического рудоискателя. Если проект должен учитывать наличие, питание или дальность рудоискателя, добавь проверки в скрипт. Старый Ore Detector GPS Script API в этом мире отсутствует. Не рассчитывай на `Survey.DetectedOre`.

| Свойство | Тип и назначение |
|---|---|
| `RevisitedDetect` | Запись `string`. Один запрос для одного ресурса |
| `RevisitedResults` | Чтение `string`. ID запроса, ресурс, состояние или число результатов, первая точка |
| `RevisitedLastError` | Чтение `string`. Сообщение об ошибке или пустая строка |
| `ReforgedResults` | Чтение `Dictionary<string, List<Vector3D>>`. Последний список точек для каждого ресурса. Обрати внимание на префикс `Reforged` |

Пример запроса и возможных ответов с условными координатами.

```text
Запрос         v1|42|100,200,300,150|Iron|5
Ожидание       v1|42|Iron|-1|
Нет совпадений v1|42|Iron|0|
Есть точки     v1|42|Iron|2|106.5,203,294.5
```

Здесь `42` — уникальный ID, `100,200,300` — мировые X, Y, Z, `150` — радиус в метрах, `5` — максимум точек. Для дробных чисел используй точку и `InvariantCulture`. Идентификатор ресурса чувствителен к регистру, например `Iron`, `Nickel` или `Cobalt`.

- Отправь запрос один раз. В следующих вызовах `Main` проверяй ошибку, версию, ID, ресурс и статус. Предусмотри тайм-аут. Не жди ответа в цикле внутри одного вызова ПБ.
- Веди один активный запрос на ПБ. Читай словарь после подтверждённого ответа, затем сохраняй собственную копию координат вместе с ID и сферой. В словаре нет ID, а поздний ответ может обновить запись по имени руды.
- Точки показывают, где искать ресурс. API не выдаёт массу залежи, её точные границы или безопасную траекторию. Подлёт и вход в породу рассчитывай отдельно. Завершение прохода проверяй по нескольким сканам и фактическому поступлению ресурса при исправных бурах и свободном месте в контейнерах.

### Проектор и состав чертежа

Projector+ API 3.0 регистрирует на ПБ свойство `ProjectorPlusApi`. В папке мода есть `README.txt` и обёртка `ProjectorPlusApi.cs`. Для вызова методов подключи обёртку и проверь результат `api.Activate(Me)`. ПБ и проектор должны быть на одной конструкции или принадлежать одному владельцу с ненулевым ID.

- `GetProjectedBlockCounts` считает блоки по `MyDefinitionId` на всей текущей виртуальной сетке, включая уже установленные позиции. `GetProjectedBlocks` также даёт координаты, имя и ориентацию. При показе отдельного слоя или одной сетки учитывай, какая часть чертежа сейчас отображается.
- Для отсутствующих блоков нужны рецепты. Для установленного каркаса вызывай `GetMissingComponents(missing)` на реальном блоке со словарём `Dictionary<string, int>`. Полностью сваренный виртуальный блок может вернуть пустой список.

## Ещё 21 мод в списке мира

Для этих модов учитывай прежде всего их влияние на механику игры. Если потребуется специальный доступ из ПБ, сначала проверь его в установленной сборке.

| Мод | ID | Что учитывать |
|---|---|---|
| [AQD - Emissive Colors](https://steamcommunity.com/sharedfiles/filedetails/?id=2711430394) | `2711430394` | Меняет цвета светящихся элементов блоков. Определяй состояние по свойствам блока. |
| [AQD - No Armor Edges](https://steamcommunity.com/sharedfiles/filedetails/?id=1825460112) | `1825460112` | Убирает видимые кромки брони. |
| [AQD - Reinforced Windows](https://steamcommunity.com/sharedfiles/filedetails/?id=2486269122) | `2486269122` | Добавляет усиленные окна. Учитывай их определения при расчёте компонентов. |
| [Autofill Bottles](https://steamcommunity.com/sharedfiles/filedetails/?id=2308085590) | `2308085590` | Автозаправка баллонов влияет на расход газа |
| [Automatic Ore Pickup](https://steamcommunity.com/sharedfiles/filedetails/?id=657749341) | `657749341` | Автосбор руды может влиять на измерение добычи по изменению инвентаря |
| [Build Colors](https://steamcommunity.com/sharedfiles/filedetails/?id=1475392343) | `1475392343` | Инструменты выбора цветов при строительстве. |
| [Build Info](https://steamcommunity.com/sharedfiles/filedetails/?id=514062285) | `514062285` | Показывает игроку свойства и состояние блоков |
| [Build Vision 3.0](https://steamcommunity.com/sharedfiles/filedetails/?id=1697184408) | `1697184408` | Позволяет игроку просматривать и менять настройки блоков |
| [Cooperative NPC Takeover](https://steamcommunity.com/sharedfiles/filedetails/?id=2968719733) | `2968719733` | Меняет захват конструкций NPC. После захвата проверяй доступ ПБ к блокам. |
| [Eyes Just Got Clear (1.186 Drugs Are Bad Mkay Update)](https://steamcommunity.com/sharedfiles/filedetails/?id=1157796670) | `1157796670` | Меняет визуальные эффекты через `Environment.sbc`. Проверь сочетание со Screen Gunk Be Gone! |
| [Freight Contracts](https://steamcommunity.com/sharedfiles/filedetails/?id=2915223144) | `2915223144` | Грузовые контракты. В журнале от 22.12.2026 скрипт мода не скомпилировался из-за параметра `definitionId` у `MyContractCustom`. |
| [Improvised Engineering (Grid Pickup/Holding/Manipulation Mod) Nicknamed: Grabby Hands](https://steamcommunity.com/sharedfiles/filedetails/?id=2890866161) | `2890866161` | Позволяет поднимать, удерживать и перемещать конструкции вручную. |
| [Optimization Mod - Part 1 (No Smoke)](https://steamcommunity.com/sharedfiles/filedetails/?id=2916917176) | `2916917176` | Меняет эффекты частиц и дыма. |
| [Optimization Mod - Part 2 (Block FiX)](https://steamcommunity.com/sharedfiles/filedetails/?id=2922386759) | `2922386759` | Меняет определения блоков. Проверяй итоговые параметры в игре. |
| [Optimization Mod - Part 3 (Sound FiX)](https://steamcommunity.com/sharedfiles/filedetails/?id=2923773480) | `2923773480` | Меняет определения звуков. |
| [Ore Detector +++](https://steamcommunity.com/sharedfiles/filedetails/?id=2794409143) | `2794409143` | В `CubeBlocks_Tools.sbc` предел обычного детектора — 3500 м на большой сетке и 2000 м на малой. Сфера запроса Revisited задаётся отдельно |
| [Rich HUD Master](https://steamcommunity.com/sharedfiles/filedetails/?id=1965654081) | `1965654081` | Библиотека интерфейсов для модов. Прямой API для ПБ в установленном коде не найден. |
| [Screen Gunk Be Gone!](https://steamcommunity.com/sharedfiles/filedetails/?id=1289657379) | `1289657379` | Меняет визуальные эффекты в `Environment.sbc`. Разрешение LCD этим файлом не задаётся. |
| [Speed of Light mod](https://steamcommunity.com/sharedfiles/filedetails/?id=404292251) | `404292251` | Повышает предел скорости кораблей обеих сеток. Задавай собственную рабочую скорость автопилота |
| [Text HUD API](https://steamcommunity.com/sharedfiles/filedetails/?id=758597413) | `758597413` | Вывод текста на HUD из модов. Прямой API для ПБ в установленном коде не найден. |
| [Vanilla Turrets Targeting Range Increase + Projectile Drop Removal](https://steamcommunity.com/sharedfiles/filedetails/?id=2752978867) | `2752978867` | Увеличивает дальность наведения стандартных турелей и убирает падение снарядов. Проверяй баллистику в целевом мире. |

**Дополнительно при загрузке.** В сохранении и журнале за 22.12.2026 есть [Leak Finder](https://steamcommunity.com/sharedfiles/filedetails/?id=3170315974) для поиска утечек воздуха. На экране активных модов его нет, поэтому в число 26 он не входит.

**Для экранов** получай размеры отдельно для каждой поверхности. Видимая область имеет размер `surface.SurfaceSize`, её начало на текстуре — `(surface.TextureSize - surface.SurfaceSize) / 2f`. Масштабируй интерфейс по видимой области. Если координаты касания заданы в пикселях текстуры, вычти это смещение. Проверь границы текста и совпадение кнопок с зонами нажатия на LCD и в кабине.

**Для навигации** измеряй фактическую скорость и массу корабля, доступную тягу вдоль направления торможения и влияние гравитации. Проверяй запас на торможение с полным грузом. Предел скорости мира не определяет безопасную скорость подхода к поверхности или стыковки.

## Как найти исходники на компьютере коллеги

Открой папку библиотеки Steam, в которую загружены моды Space Engineers. Подставь ID из таблицы в путь относительно этой библиотеки.

```text
steamapps/workshop/content/244850/<ID мода>/
```

- В `Data/Scripts/` ищи файлы C# и регистрацию свойств через `CreateProperty`. У Revisited найди `TerminalProgrammableBlock.cs` и `DetectorServer.cs` поиском по вложенным папкам.
- В `Data/` ищи определения блоков и мира с расширением `.sbc`. Старые публикации могут храниться внутри `*_legacy.bin`. Просматривай их архиватором без изменения файлов Workshop.
- Для сверки сборок сравни поле `manifest` для одного ID в `steamapps/workshop/appworkshop_244850.acf`. Загруженный мод может быть выключен в конкретном мире.

## Приложение. Проверка пяти интерфейсов в игре

Скопируй этот блок C# в **отдельный пустой ПБ**. Он использует `Storage` для ID запроса и не управляет кораблём. Первый запуск без аргумента проверяет свойства. Запуск с `SCAN` запрашивает до пяти точек железа в радиусе 150 м от ПБ. Через несколько секунд запусти без аргумента для чтения ответа. Повторный `SCAN` создаёт новый запрос.

Число функций или записей подтверждает чтение свойства. Работу нажатий, отрисовки и точность координат проверяй отдельно в целевом мире.

```csharp
public void Main(string argument, UpdateType source)
{
    ShowApi("DebugAPI", "DebugAPI");
    ShowApi("Projector+ API", "ProjectorPlusApi");
    ShowApi("TouchScreenAPI", "2668820525");

    if (Me.GetProperty("ControlModule.Inputs") != null)
    {
        var inputs = Me.GetValue<IReadOnlyDictionary<string, object>>("ControlModule.Inputs");
        Echo(inputs == null ? "Control Module — нет данных" :
            "Control Module — записей ввода " + inputs.Count);
    }
    else Echo("Control Module — свойство недоступно");

    if (Me.GetProperty("RevisitedDetect") == null ||
        Me.GetProperty("RevisitedResults") == null ||
        Me.GetProperty("RevisitedLastError") == null)
    {
        Echo("Revisited — нет полного набора свойств");
        return;
    }

    // Один запрос по команде. Повторный запуск без аргумента только читает ответ.
    if (argument == "SCAN")
    {
        var p = Me.GetPosition();
        var culture = System.Globalization.CultureInfo.InvariantCulture;
        string sphere = p.X.ToString("0.###", culture) + "," +
            p.Y.ToString("0.###", culture) + "," + p.Z.ToString("0.###", culture) + ",150";
        Storage = DateTime.UtcNow.Ticks.ToString();
        Me.SetValue<string>("RevisitedDetect", "v1|" + Storage + "|" + sphere + "|Iron|5");
    }
    string error = Me.GetValue<string>("RevisitedLastError");
    if (!string.IsNullOrEmpty(error)) { Echo("Ошибка Revisited — " + error); return; }
    if (string.IsNullOrEmpty(Storage)) { Echo("Revisited — для поиска запусти SCAN"); return; }
    string result = Me.GetValue<string>("RevisitedResults") ?? "";
    Echo(result.StartsWith("v1|" + Storage + "|Iron|") ?
        result : "Нет ответа с ожидаемым ID");
}

void ShowApi(string name, string key)
{
    if (Me.GetProperty(key) == null) { Echo(name + " — свойство недоступно"); return; }
    var api = Me.GetValue<IReadOnlyDictionary<string, Delegate>>(key);
    Echo(api == null ? name + " — нет данных" : name + " — функций " + api.Count);
}
```
