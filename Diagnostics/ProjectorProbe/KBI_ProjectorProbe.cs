/*
 * [KBI] KOTBUZ INDUSTRIES | Projector Probe v1.0.0
 * 1.0.0 — диагностика проекции и недостающих компонентов одного каркаса.
 *
 * Дополнительные моды не нужны. Вставь код в отдельный программируемый
 * блок и назови проектор [KBI] Projector. Запуск без аргумента показывает
 * счётчики активной проекции и до MAX_TYPES типов оставшихся блоков.
 * Для проверки реального блока на сетке проектора запусти с аргументом
 * X Y Z (три целых индекса ячейки сетки, не мировые координаты GPS).
 * Аргумент NEAR проверяет ячейку на один шаг перед самим ПБ на сетке ПБ.
 * Для опыта поставь там каркас, затем довари его и повтори запуск.
 * Показания одной ячейки не подтверждают её принадлежность к чертежу.
 * Результат смотри в терминале ПБ. Очереди производства не изменяются.
 */
const string PROJECTOR = "[KBI] Projector";
const int MAX_TYPES = 15;

public void Main(string argument, UpdateType source)
{
    Echo("[KBI] KOTBUZ INDUSTRIES\nProjector Probe v1.0.0");
    string command = (argument ?? "").Trim();
    if (command == "NEAR")
    {
        Inspect(Me.CubeGrid, Me.Position + Base6Directions.GetIntVector(Me.Orientation.Forward));
        return;
    }

    var projector = GridTerminalSystem.GetBlockWithName(PROJECTOR) as IMyProjector;
    if (projector == null) { Echo("Не найден проектор " + PROJECTOR); return; }
    if (command.Length > 0)
    {
        string[] fields = command.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        int x, y, z;
        if (fields.Length != 3 || !int.TryParse(fields[0], out x) ||
            !int.TryParse(fields[1], out y) || !int.TryParse(fields[2], out z))
        {
            Echo("Аргумент — NEAR или X Y Z");
            return;
        }
        Inspect(projector.CubeGrid, new Vector3I(x, y, z));
        return;
    }

    if (!projector.IsProjecting) { Echo("Нет активной проекции"); return; }
    Echo("Всего блоков — " + projector.TotalBlocks);
    Echo("Осталось поставить — " + projector.RemainingBlocks);
    Echo("Можно поставить сейчас — " + projector.BuildableBlocksCount);
    Echo("Общая группа брони — " + projector.RemainingArmorBlocks);
    int rows = 0, total = projector.RemainingArmorBlocks;
    foreach (var entry in projector.RemainingBlocksPerType)
    {
        total += entry.Value;
        if (++rows <= MAX_TYPES) Echo(entry.Key.ToString() + " × " + entry.Value);
    }
    if (rows > MAX_TYPES) Echo("Ещё типов — " + (rows - MAX_TYPES));
    if (total != projector.RemainingBlocks) Echo("Счётчики расходятся. Повтори замер.");
    Echo("Степень сварки каркасов здесь не учтена.");
}

void Inspect(IMyCubeGrid grid, Vector3I cell)
{
    Echo("Ячейка " + cell);
    var block = grid.GetCubeBlock(cell);
    if (block == null) { Echo("Реального блока нет"); return; }
    Echo("Сварка — " + block.BuildLevelRatio.ToString("P1"));
    var missing = new Dictionary<string, int>();
    block.GetMissingComponents(missing);
    foreach (var item in missing) Echo(item.Key + " × " + item.Value);
    if (missing.Count == 0) Echo("Дополнительные компоненты не требуются");
    Echo(block.IsFullIntegrity ? "Полная прочность" : "Прочность ниже максимума");
}
