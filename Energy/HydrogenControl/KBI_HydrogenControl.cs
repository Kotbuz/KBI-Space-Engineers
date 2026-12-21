/*
 * =============================================================
 *                [KBI] KOTBUZ INDUSTRIES
 *                Hydrogen Control v1.0.0
 * =============================================================
 * Управление водородными двигателями базы в Space Engineers.
 * 1.0.0 — первый выпуск KBI. Добавлены тег и русское оформление экрана.
 *
 * При обновлении сначала выполни OFF в старом скрипте и проверь, что
 * двигатели выключены. Создай группы KBI с тем же составом, что и у
 * прежних групп [BASE] Batteries, Hydrogen Tanks и Generators по порядку.
 *
 * 1. Включи скрипты в настройках мира. Назови программируемый блок
 *    [KBI] Hydrogen Control. Его имя и имя кнопочной панели нужны для удобства.
 * 2. В терминале K выдели нужные блоки, введи имя группы и нажми «Сохранить».
 *    [KBI] Base Batteries        — все аккумуляторы базы, режим «Авто».
 *    [KBI] Base Hydrogen Tanks   — водородные баки базы, без кислородных.
 *    [KBI] Base Hydrogen Engines — водородные двигатели, без генераторов O2/H2.
 *    Подключи баки и двигатели конвейерами. Отключи накопление газа в баках.
 * 3. Назови отдельную обычную LCD-панель в генераторной [KBI] Hydrogen LCD.
 *    Экран необязателен. Скрипт заменит его текст и настройки оформления.
 * 4. В редакторе программируемого блока замени весь текст содержимым файла.
 *    Проверь код и сохрани. Запусти с аргументом AUTO. Custom Data не нужны.
 * 5. На панели [KBI] Hydrogen Control Panel назначь трём кнопкам действие
 *    программируемого блока «Запустить» с аргументами AUTO, ON и OFF.
 *    AUTO — пуск ниже 70%, остановка при 75%. Между порогами сохраняется
 *    предыдущее решение. При первом запуске в этом диапазоне двигатели выключены.
 *    ON — работа независимо от заряда до смены режима или срабатывания защиты.
 *    OFF — выключить до следующей команды. После защиты из ON выбери AUTO или ON.
 *
 * Проверка: нажми OFF, проверь состояние двигателей и показания LCD, затем AUTO.
 * Для проверки защиты можно временно поднять Reserve до 100 и нажать ON.
 * Верни Reserve к 10, сохрани и включи AUTO. Не отключай программируемый блок:
 * при потере питания или остановке скрипта защита перестаёт действовать.
 */

// Имена должны совпадать с терминалом. Проценты задаются числами от 0 до 100.
const string VersionNumber = "1.0.0";
const string Tag = "[KBI]";
const string BatteryGroup = Tag + " Base Batteries";
const string TankGroup = Tag + " Base Hydrogen Tanks";
const string EngineGroup = Tag + " Base Hydrogen Engines";
const string ScreenName = Tag + " Hydrogen LCD";
readonly double StartBelow = 70;
readonly double StopAt = 75;
readonly double Reserve = 10;
// Запас на расход между проверками в процентных пунктах. Укажи 1 для отсечки
// при 11%. Расход других потребителей скрипт контролировать не может.
readonly double Margin = 0;

string mode = "AUTO";
bool requested;
readonly List<IMyBatteryBlock> batteries = new List<IMyBatteryBlock>();
readonly List<IMyGasTank> tanks = new List<IMyGasTank>();
readonly List<IMyFunctionalBlock> engines = new List<IMyFunctionalBlock>();
readonly List<IMyFunctionalBlock> previous = new List<IMyFunctionalBlock>();

public Program()
{
    // Восстанавливаем режим и решение в зоне гистерезиса после загрузки мира.
    string[] state = Storage.Split('|');
    if (state.Length == 2)
    {
        if (state[0] == "ON" || state[0] == "OFF") mode = state[0];
        requested = state[1] == "1";
    }
    Runtime.UpdateFrequency = UpdateFrequency.Update100;
}

public void Save()
{
    Storage = mode + "|" + (requested ? "1" : "0");
}

// Учитываем механические подрешётки базы, исключаем корабли на коннекторах.
void ReadGroup<T>(string name, List<T> blocks) where T : class, IMyTerminalBlock
{
    blocks.Clear();
    var group = GridTerminalSystem.GetBlockGroupWithName(name);
    if (group != null)
        group.GetBlocksOfType<T>(blocks, b => b.IsSameConstructAs(Me));
}

public void Main(string argument, UpdateType updateSource)
{
    string command = (argument ?? "").Trim().ToUpperInvariant();
    if (command == "ON" || command == "OFF" || command == "AUTO")
        mode = command;

    ReadGroup(EngineGroup, engines);
    // Не переключаем случайно добавленные в группу посторонние блоки.
    for (int i = engines.Count - 1; i >= 0; i--)
        if (engines[i].BlockDefinition.TypeIdString != "MyObjectBuilder_HydrogenEngine")
            engines.RemoveAt(i);

    // При переименовании группы или удалении из неё двигателя выключаем
    // ранее управляемые блоки, пока они ещё доступны на базе.
    foreach (var old in previous)
        if (!engines.Contains(old) && GridTerminalSystem.GetBlockWithId(old.EntityId) != null
            && old.IsSameConstructAs(Me)) old.Enabled = false;
    previous.Clear();
    previous.AddRange(engines);

    ReadGroup(BatteryGroup, batteries);
    ReadGroup(TankGroup, tanks);
    double energy = 0, maxEnergy = 0, gas = 0, capacity = 0;
    foreach (var battery in batteries)
    {
        energy += battery.CurrentStoredPower;
        maxEnergy += battery.MaxStoredPower;
    }
    // Суммируем литры, чтобы большой и малый баки имели правильный вес.
    foreach (var tank in tanks)
    {
        if (tank.BlockDefinition.SubtypeName.IndexOf("Hydrogen",
            StringComparison.OrdinalIgnoreCase) < 0) continue;
        gas += tank.Capacity * tank.FilledRatio;
        capacity += tank.Capacity;
    }
    double charge = maxEnergy > 0 ? 100 * energy / maxEnergy : 0;
    double hydrogen = capacity > 0 ? 100 * gas / capacity : 0;

    // Защита имеет приоритет над кнопками. При ошибке замеров запрещаем пуск.
    string reason = "";
    if (StartBelow < 0 || StartBelow >= StopAt || StopAt > 100 ||
        Reserve < 0 || Margin < 0 || Reserve + Margin > 100)
        reason = "Ошибка порогов";
    else if (engines.Count == 0) reason = "Нет двигателей в группе";
    else if (capacity <= 0) reason = "Нет баков H2 в группе";
    else if (maxEnergy <= 0) reason = "Нет АКБ в группе";
    else if (hydrogen <= Reserve + Margin) reason = "Защита запаса H2";

    if (reason != "")
    {
        requested = false;
        if (mode == "ON") mode = "OFF";
    }
    else if (mode != "AUTO")
        requested = mode == "ON";
    else if (charge >= StopAt)
        requested = false;
    else if (charge < StartBelow)
        requested = true;

    int enabled = 0;
    foreach (var engine in engines)
    {
        if (engine.Enabled != requested) engine.Enabled = requested;
        if (engine.Enabled) enabled++;
    }

    // Команды кнопок остаются английскими. На экране показываем режим по-русски.
    string modeName = mode == "AUTO" ? "Авто" : (mode == "ON" ? "Ручной пуск" : "Отключено");
    string line = "=========================\n";
    string report = Tag + " KOTBUZ INDUSTRIES\n" +
        "ГЕНЕРАТОРНАЯ       v" + VersionNumber + "\n" + line +
        Row("Заряд АКБ", Percent(charge, maxEnergy)) +
        Row("Водород", Percent(hydrogen, capacity)) +
        Row("Порог H2", (Reserve + Margin) + "%") + line +
        Row("Режим", modeName) +
        Row("Включено", enabled + " из " + engines.Count) +
        (reason == "" ? "" : "! " + reason);
    Echo(report);
    var lcd = GridTerminalSystem.GetBlockWithName(ScreenName) as IMyTextPanel;
    if (lcd == null || !lcd.IsSameConstructAs(Me))
    {
        Echo("Не найден экран " + ScreenName);
        return;
    }
    lcd.ContentType = VRage.Game.GUI.TextPanel.ContentType.TEXT_AND_IMAGE;
    lcd.Font = "Monospace";
    lcd.FontSize = 0.8f;
    lcd.Alignment = VRage.Game.GUI.TextPanel.TextAlignment.LEFT;
    lcd.TextPadding = 4f;
    lcd.BackgroundColor = new VRageMath.Color(5, 15, 25);
    // Предупреждения выделяем янтарным цветом.
    lcd.FontColor = reason == "" ? new VRageMath.Color(105, 220, 255)
                                 : new VRageMath.Color(255, 185, 70);
    lcd.WriteText(report);
}

// Выравниваем значения по правому краю в моноширинном шрифте.
string Row(string label, string value)
{
    return label + value.PadLeft(25 - label.Length) + "\n";
}

string Percent(double value, double maximum)
{
    return maximum > 0 ? value.ToString("0.00") + "%" : "нет данных";
}
