/*
 * [KBI] KOTBUZ INDUSTRIES | Ore Survey v1.0.0
 * 1.0.0 — сравнение GPS Script API и Revisited без управления кораблём.
 *
 * Вставь код в отдельный программируемый блок. Включи нужные моды в мире.
 * Для GPS назови рабочий детектор [KBI] Ore Detector и подожди 200 тиков.
 * Останови корабль. Запусти блок с аргументом Iron, Nickel или другим
 * точным именем руды. Пустой аргумент запускает поиск DEFAULT_ORE.
 * Вывод смотри в терминале блока. Для Revisited без детектора центр — сам ПБ.
 * GPS читает последний снимок всех руд, Revisited запрашивает одну руду.
 * Для повторного замера запусти блок ещё раз после завершения запроса.
 */
const string DETECTOR = "[KBI] Ore Detector";
const string DEFAULT_ORE = "Iron";
const double RADIUS = 150; // Радиус сферы Revisited в метрах
const int LIMIT = 12;      // Сколько точек запросить
const int SHOW = 5;        // Сколько точек каждого мода показать
const int MAX_POLLS = 180; // Около 30 секунд при 60 тиках/с

string requestId, ore, snapshot;
int polls;

public void Main(string argument, UpdateType source)
{
    if (requestId == null)
    {
        if (source == UpdateType.Update10) return;
        ore = string.IsNullOrWhiteSpace(argument) ? DEFAULT_ORE : argument.Trim();
        if (ore.Contains("|")) { Echo("Недопустимое имя руды"); return; }
        var detector = GridTerminalSystem.GetBlockWithName(DETECTOR) as IMyOreDetector;
        var center = detector == null ? Me.GetPosition() : detector.GetPosition();
        snapshot = "[KBI] KOTBUZ INDUSTRIES\nOre Survey v1.0.0 | " + ore
            + "\nЦентр сферы — " + (detector == null ? "ПБ" : "детектор")
            + "\n" + ReadGps(detector);
        if (Me.GetProperty("RevisitedDetect") == null ||
            Me.GetProperty("RevisitedResults") == null ||
            Me.GetProperty("RevisitedLastError") == null)
        {
            Echo(snapshot + "\nRevisited API недоступен");
            return;
        }
        requestId = DateTime.UtcNow.Ticks.ToString();
        polls = 0;
        string sphere = Number(center.X) + "," + Number(center.Y) + ","
            + Number(center.Z) + "," + Number(RADIUS);
        Me.SetValue<string>("RevisitedDetect", "v1|" + requestId + "|"
            + sphere + "|" + ore + "|" + LIMIT);
        Runtime.UpdateFrequency = UpdateFrequency.Update10;
    }

    Echo(snapshot);
    string error = Me.GetValue<string>("RevisitedLastError");
    if (!string.IsNullOrEmpty(error)) { Finish("Ошибка Revisited — " + error); return; }
    string[] parts = Me.GetValue<string>("RevisitedResults").Split('|');
    int count;
    if (parts.Length != 5 || parts[0] != "v1" || parts[1] != requestId ||
        parts[2] != ore || !int.TryParse(parts[3], out count) || count < 0)
    {
        if (++polls >= MAX_POLLS) Finish("Revisited — истекло время ожидания");
        else Echo("Revisited — ожидаю ответ");
        return;
    }

    Echo("Revisited — точек " + count + " из " + LIMIT + ", радиус " + RADIUS + " м");
    // В строке только первая точка. Словарь читаем после ответа с нашим ID.
    if (count > 0 && Me.GetProperty("ReforgedResults") != null)
    {
        var results = Me.GetValue<Dictionary<string, List<Vector3D>>>("ReforgedResults");
        List<Vector3D> points;
        if (results != null && results.TryGetValue(ore, out points) && points.Count == count)
        {
            for (int i = 0; i < Math.Min(count, SHOW); i++)
            {
                var p = points[i];
                Echo("GPS:" + ore + ":" + Number(p.X) + ":" + Number(p.Y) + ":" + Number(p.Z) + ":");
            }
            Finish("Замер завершён");
            return;
        }
    }
    Finish(count == 0 ? "Совпадений нет" : "Первая точка — " + parts[4]);
}

string ReadGps(IMyOreDetector detector)
{
    if (detector == null || !detector.IsWorking) return "GPS — нет рабочего детектора";
    if (detector.GetProperty("Survey.DetectedOre") == null) return "GPS API недоступен";
    string raw = detector.GetValue<string>("Survey.DetectedOre");
    if (string.IsNullOrWhiteSpace(raw)) return "GPS — пустой снимок или скан ещё не готов";
    int n = 0;
    string lines = "";
    foreach (string line in raw.Split('\n'))
        if (line.StartsWith("GPS:" + ore + ":") && ++n <= SHOW)
            lines += "\n" + line.Trim();
    return "GPS — меток " + n + ", дальность " + detector.Range + " м" + lines;
}

string Number(double value)
{
    return value.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
}

void Finish(string message)
{
    Echo(message);
    requestId = null;
    Runtime.UpdateFrequency = UpdateFrequency.None;
}
