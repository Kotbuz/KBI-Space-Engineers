/*
 * [KBI] KOTBUZ INDUSTRIES | Lift Monitor v1.0.0
 * 1.0.0 — проверка массы, гравитации и вертикальной тяги для KBI_Lift.html.
 *
 * Настройка в игре
 * 1. Назови программируемый блок [KBI] Lift Monitor и вставь этот файл.
 * 2. Назови кабину или пульт на той же сетке [KBI] Lift Controller.
 * 3. Для сравнения отстыкуй корабль, выровняй его и включи двигатели.
 *    Показания выводятся на первый экран программируемого блока и в Echo.
 *    Для проверки максимума обеспечь питание и подачу топлива.
 *    Скрипт только читает параметры корабля, управление не меняет.
 */
const string ControllerName = "[KBI] Lift Controller";
const double ReservePercent = 30;
const float ScreenFont = 0.72f;

readonly List<IMyThrust> thrusters = new List<IMyThrust>();
readonly List<IMyShipController> controllers = new List<IMyShipController>();

public Program()
{
    Runtime.UpdateFrequency = UpdateFrequency.Update100;
}

public void Main(string argument, UpdateType updateSource)
{
    GridTerminalSystem.GetBlocksOfType(controllers,
        c => c.CubeGrid == Me.CubeGrid && c.CustomName == ControllerName);
    if (controllers.Count != 1)
    {
        Show("Нужна одна кабина или пульт\n" + ControllerName);
        return;
    }

    var controller = controllers[0];
    var gravity = controller.GetNaturalGravity();
    double g = gravity.Length();
    double kg = controller.CalculateShipMass().PhysicalMass;
    double lift = 0;
    GridTerminalSystem.GetBlocksOfType(thrusters,
        t => t.CubeGrid == Me.CubeGrid && t.IsWorking);
    if (g > 0)
    {
        var up = -gravity / g;
        foreach (var t in thrusters)
        {
            double projection = Vector3D.Dot(t.WorldMatrix.Backward, up);
            if (projection > 0) lift += projection * t.MaxEffectiveThrust;
        }
    }
    double target = kg * g * (1 + ReservePercent / 100);
    Show("Физ. масса   " + kg.ToString("N0") + " кг\n" +
         "Гравитация   " + (g / 9.81).ToString("F3") + " g\n" +
         (g == 0 ? "Нет естественной гравитации" :
         "Зависание    " + (kg * g / 1000).ToString("N1") + " кН\n" +
         "Цель +" + ReservePercent + "%   " + (target / 1000).ToString("N1") + " кН\n" +
         "Вверх, макс. " + (lift / 1000).ToString("N1") + " кН\n" +
         (lift >= target ? "Запас обеспечен" :
          "Не хватает " + ((target - lift) / 1000).ToString("N1") + " кН")));
}

void Show(string message)
{
    var display = Me.GetSurface(0);
    display.ContentType = ContentType.TEXT_AND_IMAGE;
    display.Font = "Monospace";
    display.FontSize = ScreenFont;
    display.TextPadding = 3;
    string text = "[KBI] KOTBUZ INDUSTRIES\nПодъёмная тяга v1.0.0\n\n" + message;
    display.WriteText(text);
    Echo(text);
}
