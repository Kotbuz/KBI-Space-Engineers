/*
 * ================================================================
 * [KBI] KOTBUZ INDUSTRIES | Drilling System v1.5.1
 * 1.5.1 — стабилизация стрелы, коррекция малых смещений, скорость до 300 % и SPEEDRESET.
 * 1.5.0 — отдельный Control LCD с двумя страницами и поддержкой TouchScreenAPI.
 * 1.4.1 — кнопки SPEED+ и SPEED- с сохранением скорости в Custom Data.
 * 1.4.0 — автозамер головки, скорость в процентах, подача по повороту ротора.
 * 1.3.2 — DrillCount вместо диаметра в метрах, число буров и диаметр на LCD.
 * Подсказки для каждого параметра Custom Data обновляются при загрузке.
 * 1.3.1 — автопоиск АКБ базы, работа без АКБ с предупреждением.
 * 1.3.0 — SERVICE, горячая настройка скоростей и защит, отложенный маршрут.
 * При переходе с 1.2.0 сохрани прежние Custom Data и группы до загрузки
 * карты. Старое сохранение содержит только подпись настроек.
 * 1.2.0 — SAFEHOME с сохранением прохода, REFRESH, автообновление АКБ.
 * 1.1.1 — обновление углов до старта, обход сектора в обоих направлениях.
 * 1.1.0 — живая карта, профиль глубины, квадратные и широкие LCD.
 * 1.0.0 — секторное бурение, пауза, диагностика и карта скважин.
 * ================================================================
 * Ванильная большая сетка. Стационарная база, все поршни каждой группы
 * стоят последовательно. Основание выдвигается вверх, стрела радиально
 * наружу, вертикальные поршни вниз. Оси роторов параллельны вертикали.
 * Ровная плотная линия буров по центру выходной части ротора головки.
 *
 * 1. Установи программируемый блок [KBI-D01] Drilling System. Вставь весь
 *    файл в редактор и сохрани. При пустых пользовательских данных скрипт
 *    запишет настройки. Для второй установки замени D01 на D02 в InstanceID
 *    и во всех её именах. Общая группа аккумуляторов остаётся [KBI].
 * 2. Создай группы через K. Один механизм не должен входить в две установки.
 *    [KBI-D01] Base Pistons      подъём основания (необязательно)
 *    [KBI-D01] Base Rotor        один ротор стрелы (без него бурим по прямой)
 *    [KBI-D01] Arm Pistons       горизонтальные поршни
 *    [KBI-D01] Vertical Pistons  поршни погружения
 *    [KBI-D01] Head Rotor        один ротор головки
 *    [KBI-D01] Drills            только буры этой головки
 *    [KBI] Base Batteries        необязательная группа аккумуляторов базы
 *    Подключи конвейеры, включи механизмы, настрой момент и торможение.
 *    Оба ротора должны свободно вращаться без угловых ограничений в K.
 *    Сектор ограничивает программа. Пределы поршней в K сохраняются.
 * 3. Квадратные или широкие LCD (по желанию), имена отдельных блоков:
 *    [KBI-D01] Status LCD       ход работ
 *    [KBI-D01] Diagnostics LCD  состояние блоков и заполнение
 *    [KBI-D01] Map LCD          схема сверху, нулевой луч направлен вверх
 *    [KBI-D01] Profile LCD      вид сбоку, глубина от точки калибровки
 *    [KBI-D01] Control LCD      управление и обслуживание (отдельный блок)
 *    Обязательных модов нет. Для нажатий включи TouchScreenAPI (2668820525)
 *    в мире и разреши скрипты ПБ. Используй обычную квадратную или широкую
 *    LCD без поворота. Скрипт сам настроит экран. Убери инструмент, подойди
 *    к панели, наведи прицел на кнопку и нажми ЛКМ. Удержание не повторяет
 *    команду. Страницы переключаются сверху. Серые кнопки недоступны.
 *    «Домой» отменяет проход, «Домой без сброса» сохраняет его (SAFEHOME).
 *    «Сервис» переводит механику в положение обслуживания. Калибровка
 *    и сброс стирают прогресс одним нажатием, без подтверждения!
 *    Ввод локальный. В сетевой игре рассчитывай только на ввод хоста.
 *    На выделенном сервере и без мода LCD показывает состояние без ввода.
 *    Обычные кнопки ПБ работают независимо от мода.
 *    Назначь экранам уникальные имена. При обновлении выполни PAUSE,
 *    замени код, дождись карты и нажми RESUME. Настройки не менялись.
 *    Экраны можно добавить и после запуска. Скрипт сам выберет режим LCD.
 *    Белая линия — стрела, оранжевая — буры. Пунктир ведёт к цели.
 *    Положительные углы идут вправо. Без ротора начало отсчёта — положение
 *    головки при калибровке. Профиль показывает ход, а не поверхность породы.
 * 4. Подними головку ВЫШЕ всех препятствий, втяни стрелу, выставь высоту
 *    основания и нулевое направление. Останови механизмы. CALIBRATE запомнит
 *    текущие положения как ноль. До START меняй MinAngle и MaxAngle в Custom Data.
 *    Первый ряд идёт от MinAngle к MaxAngle, в том числе от 90 к -90
 *    через ноль. При равных углах бурим по одному лучу. Без ротора угол 0.
 *    Скорости, пороги, BatteryGuard и StallSeconds меняются на ходу.
 *    Геометрия маршрута применяется дома после HOME или завершения прохода.
 *    DrillingSpeed=70 задаёт 70 % расчётных оборотов. Диаметр определяется
 *    по крайним бурам группы Drills. Буры должны стоять плотным рядом через
 *    ось головки. При замене блоков или перестройке ряда повтори CALIBRATE.
 *    При замедлении ротора уменьшается подача, при остановке или обратном
 *    ходе она обнуляется на следующем такте. После разгона работа продолжается.
 *    Если головка не вращается дольше StallSeconds, проверь её и нажми RESUME.
 *    LCD показывает измеренные обороты и заданную подачу в м/с.
 *    После поворота скрипт ждёт стабилизации стрелы. При малом смещении
 *    поднимает буры, восстанавливает позицию и повторяет текущую скважину.
 *    При большом смещении или повторных неудачах работа останавливается.
 *    Скорость выше 100 % используй для прохода воздуха. Снизь её у грунта.
 *    При обновлении с 1.3.x прежняя скорость в м/с заменяется на 70 %.
 *    Старый проход сохраняет шаг скважин до HOME или завершения. Сначала
 *    проверь работу на малой глубине. Автоматика не измеряет остатки породы.
 *    SAFEHOME и SERVICE сохраняют незаконченный маршрут. При ошибке INI
 *    действуют последние рабочие значения. Для смены InstanceID или
 *    состава механики нужна CALIBRATE. Она сбрасывает старый проход.
 *    Углы отсчитываются в направлении положительной скорости ротора.
 *    Глубина включает воздух от стартовой высоты. Камера не нужна.
 *    MaxExtension=0 и MaxDepth=0 используют весь доступный ход.
 *    Если разрешено опускать основание, заранее проверь зазор ПОД ВСЕЙ стрелой.
 *    Автоматического поиска препятствий нет. Для пробы задай один угол 0,
 *    MaxExtension=1, MinExtension=1 и MaxDepth=0.5. Проверь на свободном месте.
 * 5. Кнопки -> программируемый блок -> «Запустить» -> аргумент:
 *    CALIBRATE  новая калибровка в безопасном исходном положении
 *    RELOAD     повторно проверить настройки без прерывания прохода
 *    SPEED+     увеличить DrillingSpeed на 10 процентных пунктов, максимум 300 %
 *    SPEED-     уменьшить DrillingSpeed на 10 процентных пунктов, минимум 1 %
 *    SPEEDRESET вернуть стандартную скорость 70 %
 *    Назначь кнопкам действие «Запустить» с аргументом SPEED+, SPEED- или SPEEDRESET.
 *    Одно нажатие — один шаг. Новая скорость сохраняется и при паузе.
 *    START      новый проход из дома после калибровки или завершения
 *    PAUSE      остановить всё на месте, RESUME продолжить после проверки
 *    SKIP       пропустить текущую точку и подняться к следующей
 *    HOME       отменить проход, поднять головку, вернуть стрелу и основание
 *    SAFEHOME   возврат по калибровке даже при низком заряде или ошибке групп
 *    REFRESH    обновить АКБ и LCD, проверить состав механики без сброса
 *    SERVICE    выключить буры, поднять основание до MaxLimit, втянуть
 *               погружение и стрелу до MinLimit, оба ротора на абсолютные 0°.
 *    Перед SERVICE освободи весь путь. Заряд и заполнение не проверяются.
 *    До калибровки используются группы InstanceID, при ошибке INI — метка
 *    [KBI-D01] в имени программируемого блока (замени D01 своим кодом).
 *    PAUSE и EMERGENCY останавливают движение. Для повтора нажми SERVICE.
 *    Затем CALIBRATE для нового нуля либо SAFEHOME и RESUME для старого
 *    прохода. При возврате к старому нулю проверь зазор под стрелой.
 *    RESET      очистить маршрут и калибровку без движения
 *    EMERGENCY  остановить до проверки и SAFEHOME
 *
 *    Примерно раз в секунду скрипт проверяет группу [KBI] Base Batteries.
 *    Если группы нет или в ней нет исправных АКБ базы, учитываются все АКБ
 *    базы и её механических подсеток. Корабли на коннекторах исключаются.
 *    При BatteryGuard=true без АКБ бурение продолжается с предупреждением.
 *    Когда АКБ появятся, контроль заряда возобновится автоматически.
 *
 *    Перед SAFEHOME проверь питание и свободный путь. Работают только
 *    механизмы, запомненные при калибровке. Ротор головки останавливается.
 *    Порядок возврата — основание, подъём буров, стрела, поворот к нулю.
 *    PAUSE остановит возврат. Для продолжения возврата снова нажми SAFEHOME.
 *    Дома восстанови группы и настройки, выполни REFRESH и затем RESUME.
 *    Буры заново войдут в незавершённую скважину сверху с рабочей скоростью.
 *    Без калибровки, при повреждении привода или изменении его пределов
 *    движение блокируется. Не заменяй механику и не перекомпилируй в движении.
 *
 *    После загрузки мира работа на паузе. Прогресс хранится в Storage.
 *    До калибровки работает SERVICE. Не назначай один
 *    InstanceID двум программируемым блокам. Предел маршрута — 320 точек.
 *    Перед изменением групп механики или кода выполни PAUSE. Не отключай
 *    питание программируемого блока во время движения — он не сможет дать
 *    команду остановки. Не двигай механизмы вручную во время прохода.
 */

// Подсказки для новых и существующих настроек. Дробные числа вводятся через точку.
const string Defaults = @"[KBI.Drilling]
; Код установки в названиях групп и LCD, например D01 для [KBI-D01]. Смена требует CALIBRATE.
InstanceID=D01
; Начальный угол первого ряда от нуля калибровки, от -180 до 180 градусов.
MinAngle=-90
; Конечный угол первого ряда, от -180 до 180 градусов. Равен MinAngle для бурения по одному лучу.
MaxAngle=90
; Ближайшая точка бурения, вылет стрелы от калибровки в метрах. 0 — начать с исходного положения.
MinExtension=0
; Дальняя точка бурения, вылет стрелы от калибровки в метрах. 0 — весь доступный ход.
MaxExtension=0
; Глубина опускания от калибровки в метрах, включая воздух. 0 — весь доступный ход.
MaxDepth=0
; Опускать всю стрелу для дополнительной глубины после выхода вертикальных поршней. true — да, false — нет.
UseBasePistonsForDepth=false

; Перекрытие соседних скважин в процентах (0–75). Больше значение — меньше шаг между скважинами.
Overlap=15
; Скорость бурения (1–300 %). Выше 100 % — ускоренный спуск до грунта.
DrillingSpeed=70
; Скорость подъёма буров и основания при возврате (0.01–1 м/с на группу).
RetractSpeed=0.5
; Скорость выдвижения и втягивания горизонтальной стрелы (0.01–1 м/с на группу).
ArmSpeed=0.3
; Скорость поворота всей стрелы ротором основания (0.02–1 об/мин).
BaseRotorRPM=0.3

; Приостановить бурение, если хотя бы один бур заполнен до этого уровня (1–100 %).
CargoStop=95
; Продолжить бурение, когда заполнение каждого бура не выше этого процента (от 0 до значения ниже CargoStop).
CargoResume=80
; Контроль заряда АКБ. true — включить, false — отключить. Без группы учитываются АКБ базы, без АКБ работа продолжается.
BatteryGuard=true
; Приостановить работу при заряде АКБ ниже этого процента (0–99), если включён BatteryGuard.
MinBattery=15
; Возобновить работу при достижении этого заряда АКБ в процентах (выше MinBattery, до 100).
BatteryResume=30
; Через сколько секунд без движения считать привод заклинившим и остановить установку (2–120 с).
StallSeconds=8
";
const string VersionNo = "1.5.1", Section = "KBI.Drilling";
const string ControlName = "Control LCD", TouchProperty = "2668820525";
const int SpeedStep=10; // Шаг кнопок в процентных пунктах.
const int DefaultSpeed=70, MaxSpeed=300;
const double SettleSeconds=0.65; // Время устойчивого положения после блокировки ротора.
const double AngleHoldFactor=1.5; // Допуск удержания равен 150 % допуска наведения.
const double MaxCorrectionDistance=0.25; // Предельное смещение конца стрелы для автовозврата, м.
const double MaxCorrectionAngle=1; // Предельное угловое смещение для автовозврата, град.
const int MaxAlignmentRetries=3; // Число повторных наведений на одну скважину.
const double DrillWidth=2.5; // Ширина одного большого бура в метрах.
// Начальные ограничения для плотного ряда. Проверить на своей установке.
const double RimSpeed=2.0; // Скорость края головки при 100 %, м/с.
const double MaxHeadRPM=4; // Предел для короткой головки при 100 %, об/мин.
const double HalfTurnDepth=0.5; // Максимальная подача на 180 градусов, м.
const double ServiceRPM=2; // Возврат головки на 0° вне режима бурения.
double headWidth,percent,actualRPM;
bool trackingHead;
const double FramePeriod = 1.0/15; // Частота отрисовки при движении.
const double Deg = 180 / Math.PI, Tol = 0.015;
const int MaxPoints = 320; // Ограничиваем сложность маршрута и число спрайтов.
MyIni ini = new MyIni();
string tag, config, note = "", fault = "", wait = "";
bool ready, paused = true, emergency, full, low, useBase, guard, home;
bool safeHome, pendingPass, noPowerData;
double aMin,aMax,xMin,xMax,depth,diameter,overlap,feed,lift,travel,rpm,spin;
bool reverseSweep;
string liveConfig, seenConfig, warning="";
bool seenHome, service;
int phase;
string[] serviceLabels={"Подъём основания","Подъём буров","Втягивание стрелы",
    "Роторы на 0°","Обслуживание"};
double stopFill,startFill,minPower,startPower,timeout,fill,battery;
double angle,lastAngle,zeroAngle,radius,headLast,headIdle,headRun,turnIdle;
double settleTime, settleElapsed;
bool settling;
int alignmentRetries;
double dt,screenTime,checkTime;
int index,configId;
enum Step { Idle, RaiseBase, Raise, MoveArm, Turn, SpinUp, Down, LowerBase, Done }
Step step;
class Axis
{
    public List<IMyPistonBase> p = new List<IMyPistonBase>();
    public List<double> zero = new List<double>();
    public List<double> idle = new List<double>();
    public List<double> last = new List<double>();
    public List<float> minLimits = new List<float>(), maxLimits = new List<float>();
    public double sign;
    public Axis(double direction) { sign = direction; }
    public double Range(int i) {
        return sign > 0 ? p[i].MaxLimit-zero[i] : zero[i]-p[i].MinLimit;
    }
    public double Span() {
        double sum=0;
        for(int i=0;i<p.Count;i++) sum+=Range(i);
        return sum;
    }
    public double Position() {
        double sum=0;
        for(int i=0;i<p.Count;i++) sum+=sign*(p[i].CurrentPosition-zero[i]);
        return sum;
    }
}
Axis arm=new Axis(1), down=new Axis(1), foot=new Axis(-1);
List<IMyMotorStator> bases=new List<IMyMotorStator>(), heads=new List<IMyMotorStator>();
List<IMyShipDrill> drills=new List<IMyShipDrill>();
List<IMyBatteryBlock> cells=new List<IMyBatteryBlock>();
List<IMyFunctionalBlock> parts=new List<IMyFunctionalBlock>();
IMyMotorStator rotor,head;
IMyTextPanel status,diagnostics,map,profile;
struct Point
{
    public double x,a;
    public Point(double extension,double degrees) { x=extension; a=degrees; }
}
List<Point> plan=new List<Point>();
string skipped="";
Point Target() { return home || index>=plan.Count ? new Point(0,0) : plan[index]; }
double Wrap(double a) { return (a+900)%360-180; }
double Raw() { return rotor==null ? 0 : rotor.Angle*Deg; }
double Limit(double x,double m) { return Math.Max(-m,Math.Min(m,x)); }

public Program()
{
    Runtime.UpdateFrequency=UpdateFrequency.Update10;
    if(Storage.Length==0 && string.IsNullOrWhiteSpace(Me.CustomData)) {
        string id=NameId();
        Me.CustomData=id=="" ? Defaults : Defaults.Replace("InstanceID=D01","InstanceID="+id);
    }
    try {
        // Пока владелец второй установки меняет D01, не трогаем чужие группы.
        if(Storage.Length>0) { Restore(); }
        else note="Нужна CALIBRATE";
        // Сначала проверяем подпись старого сохранения с исходным текстом.
        string raw=Me.CustomData;
        string updated=AddHints(raw);
        if(updated!=raw) Me.CustomData=updated;
    } catch(Exception e) { Fail(e.Message); }
}
// Обновляем только штатные подсказки в секции буровой, сохраняя заметки игрока.
string AddHints(string raw)
{
    var data=new MyIni();
    if(!data.TryParse(raw)) return raw;
    bool legacy=OldSpeed(data);
    var hints=new Dictionary<string,string>();
    string last="";
    foreach(string row in Defaults.Split('\n')) {
        int eq=row.IndexOf('=');
        if(eq>0 && !row.StartsWith(";")) hints[row.Substring(0,eq).ToUpperInvariant()]=last;
        last=row.Trim();
    }
    // Удаляем только устаревшие ключи и их стандартные подсказки.
    var removed=new HashSet<string> {
        "; Число буров в плотном ряду (1–400), каждый по 2.5 м. 0 — определить ширину по крайним бурам.",
        "; Скорость вращения буровой головки вокруг своей оси (0.1–10 об/мин).",
        "; Модули скоростей в об/мин",
        "; Рабочий диаметр в метрах, 0 для расчёта по крайним бурам",
        "; Число буров в плотном ряду (1–400), 0 для расчёта по крайним бурам",
        "; Старый диаметр в метрах. Для автоматической ширины замени строку ниже на DrillCount=0."
    };
    var previous=new HashSet<string> {
        "; Скорость бурения (1–100 %). Чем длиннее головка, тем медленнее вращение и погружение.",
        "; Скорость опускания буров при бурении (0.01–0.5 м/с на группу), включая подачу основанием.",
        "; Уникальный код установки",
        "; Начало и конец первого ряда в градусах от нуля, каждое от -180 до 180",
        "; Дополнительный вылет и глубина в метрах от калибровки",
        "; Число буров в плотном ряду (1–400), 0 для расчёта по крайним бурам",
        "; Перекрытие в процентах, от 0 до 75",
        "; Суммарная скорость каждой группы в м/с",
        "; Модули скоростей в об/мин",
        "; Пороги заполнения самого полного бура, %",
        "; Пороги заряда аккумуляторов группы или всей базы, %",
        "; Допустимое время без движения, секунды",
        "; Рабочий диаметр в метрах, 0 для расчёта по крайним бурам",
        "; Пороги заряда общей группы аккумуляторов, %"
    };
    string nl=raw.Contains("\r\n") ? "\r\n" : "\n";
    var result=new List<string>();
    bool active=false, end=false;
    foreach(string row in raw.Replace("\r\n","\n").Split('\n')) {
        string line=row.Trim();
        if(line=="---") end=true;
        if(line.StartsWith("[")) active=line.ToUpperInvariant()=="["+Section.ToUpperInvariant()+"]";
        int eq=line.IndexOf('=');
        string hint;
        string key=active && !end && eq>0 ? line.Substring(0,eq).Trim().ToUpperInvariant() : "";
        if(key=="DRILLCOUNT" || key=="DRILLDIAMETER" || key=="HEADROTORRPM") {
            if(result.Count>0 && removed.Contains(result[result.Count-1].Trim())) result.RemoveAt(result.Count-1);
            continue;
        }
        if(hints.TryGetValue(key,out hint)) {
            int k=result.Count-1;
            if(k>=0 && previous.Contains(result[k].Trim())) result[k]=hint;
            else if(k<0 || result[k].Trim()!=hint) result.Add(hint);
        }
        result.Add(legacy && key=="DRILLINGSPEED" ? "DrillingSpeed=70" : row);
    }
    return string.Join(nl,result);
}
// В прежних настройках скорость измерялась в м/с и не превышала 0.5.
bool OldSpeed(MyIni data)
{
    double n=data.Get(Section,"DrillingSpeed").ToDouble(-1);
    return n>=0.01 && n<=0.5 && (data.ContainsKey(Section,"HeadRotorRPM") ||
        data.ContainsKey(Section,"DrillCount") || data.ContainsKey(Section,"DrillDiameter"));
}
void Require(bool ok,string message) { if(!ok) throw new Exception(message); }
double Num(string key,double lo,double hi)
{
    double n=ini.Get(Section,key).ToDouble(double.NaN);
    Require(n>=lo && n<=hi,"Проверь "+key);
    return n;
}
bool Flag(string key)
{
    bool value;
    Require(bool.TryParse(ini.Get(Section,key).ToString(),out value),"Проверь "+key);
    return value;
}
IMyTextPanel Panel(string name)
{
    var t=GridTerminalSystem.GetBlockWithName(tag+name+" LCD") as IMyTextPanel;
    return t!=null && t.IsSameConstructAs(Me) ? t : null;
}
void Group<T>(string name,List<T> list) where T:class,IMyTerminalBlock
{
    list.Clear();
    var g=GridTerminalSystem.GetBlockGroupWithName(name);
    if(g!=null) g.GetBlocksOfType<T>(list,b=>b.IsSameConstructAs(Me));
    list.Sort((a,b)=>a.EntityId.CompareTo(b.EntityId));
}
void Bind(string raw, string[] saved=null)
{
    ready=false;
    liveConfig=config=raw;
    ini=new MyIni();
    Require(ini.TryParse(config),"Ошибка Custom Data");
    string id=ini.Get(Section,"InstanceID").ToString().Trim();
    Require(id.Length>0 && id.Length<=12,"Проверь InstanceID");
    tag="[KBI-"+id+"] ";
    BindParts(saved);
    ReadRoute();
    ReadLive();
    configId=Signature();
}
void LoadGroup<T>(string name,List<T> list,string[] saved,int slot) where T:class,IMyTerminalBlock
{
    if(saved==null) { Group(tag+name,list); return; }
    list.Clear();
    if(saved[slot]=="") return;
    foreach(string id in saved[slot].Split(',')) {
        var b=GridTerminalSystem.GetBlockWithId(long.Parse(id)) as T;
        Require(b!=null && b.IsSameConstructAs(Me),"Нет блока "+name);
        list.Add(b);
    }
}
string Ids<T>(List<T> list) where T:class,IMyTerminalBlock {
    string s="";
    foreach(var b in list) s+=(s=="" ? "" : ",")+b.EntityId;
    return s;
}
void BindParts(string[] saved)
{
    FindScreens();
    LoadGroup("Base Pistons",foot.p,saved,0);
    LoadGroup("Arm Pistons",arm.p,saved,1);
    LoadGroup("Vertical Pistons",down.p,saved,2);
    LoadGroup("Base Rotor",bases,saved,3);
    LoadGroup("Head Rotor",heads,saved,4);
    LoadGroup("Drills",drills,saved,5);
    FindBatteries();
    parts.Clear();
    parts.AddRange(foot.p); parts.AddRange(arm.p); parts.AddRange(down.p);
    parts.AddRange(bases); parts.AddRange(heads); parts.AddRange(drills);
    rotor=bases.Count==1 ? bases[0] : null;
    head=heads.Count==1 ? heads[0] : null;
    Stop();
    Require(bases.Count<=1 && head!=null,"Проверь группы роторов");
    Require(arm.p.Count>0 && down.p.Count>0 && drills.Count>0,"Нет поршней или буров");
    var ids=new HashSet<long>();
    foreach(var b in parts) {
        Require(ids.Add(b.EntityId),"Повтор блока в группах");
        Require(b.CubeGrid.GridSize>2,"Нужна большая сетка");
    }
    MeasureHead();
}
// Параметры маршрута читаются отдельно от скоростей и защит.
void ReadRoute()
{
    double first=Num("MinAngle",-180,180),last=Num("MaxAngle",-180,180);
    reverseSweep=rotor!=null && first>last;
    aMin=rotor==null ? 0 : Math.Min(first,last);
    aMax=rotor==null ? 0 : Math.Max(first,last);
    xMin=Num("MinExtension",0,10000); xMax=Num("MaxExtension",0,10000);
    depth=Num("MaxDepth",0,10000);
    useBase=Flag("UseBasePistonsForDepth");
    diameter=headWidth;
    overlap=Num("Overlap",0,75);
    overlap=Num("Overlap",0,75);
}
// Сначала проверяем весь набор, затем меняем рабочие значения.
void ReadLive()
{
    double f=OldSpeed(ini) ? DefaultSpeed : Num("DrillingSpeed",1,MaxSpeed);
    double l=Num("RetractSpeed",0.01,1);
    double t=Num("ArmSpeed",0.01,1); double r=Num("BaseRotorRPM",0.02,1);
    double h=HeadSpeed(headWidth,f);
    double sf=Num("CargoStop",1,100); double af=Num("CargoResume",0,sf-0.01);
    bool g=Flag("BatteryGuard");
    double mp=Num("MinBattery",0,99); double sp=Num("BatteryResume",mp+0.01,100);
    timeout=Num("StallSeconds",2,120);
    percent=f; lift=l; travel=t; rpm=r; spin=h;
    stopFill=sf; startFill=af; guard=g; minPower=mp; startPower=sp;
}
int Signature(bool legacy=false) {
    string s=(legacy ? config : tag)+"|"+foot.p.Count+"|"+arm.p.Count+"|"+bases.Count;
    foreach(var b in parts) {
        s+="|"+b.EntityId;
        var p=b as IMyPistonBase;
        if(p!=null) s+=":"+Mm(p.MinLimit)+":"+Mm(p.MaxLimit);
    }
    return Hash(s);
}
int Hash(string s) {
    long h=17;
    foreach(char c in s) h=(h*31+c)%2147483647;
    return (int)h;
}
int Mm(double v) { return (int)Math.Round(v*1000); }

// Нули сохраняются в миллиметрах, углы в тысячных долях градуса.
// Это позволяет перенести сохранение между разными языками игры.
void Zeros(Axis axis,Queue<string> data)
{
    axis.zero.Clear(); axis.last.Clear(); axis.idle.Clear();
    axis.minLimits.Clear(); axis.maxLimits.Clear();
    foreach(var p in axis.p) {
        double z=data==null ? p.CurrentPosition : int.Parse(data.Dequeue())/1000.0;
        Require(z>=p.MinLimit-0.01 && z<=p.MaxLimit+0.01,"Проверь пределы поршня");
        axis.zero.Add(Math.Max(p.MinLimit,Math.Min(p.MaxLimit,z)));
        axis.minLimits.Add(p.MinLimit); axis.maxLimits.Add(p.MaxLimit);
        axis.idle.Add(0); axis.last.Add(p.CurrentPosition);
    }
}
void Build()
{
    mapDirty=true;
    FindOuter();
    double max=down.Span()+(useBase ? foot.Span() : 0);
    if(depth==0) depth=max;
    if(xMax==0) xMax=arm.Span();
    Require(depth>0.03 && depth<=max+0.002,"Недоступна глубина");
    Require(xMax>=xMin && xMax<=arm.Span()+0.002,"Недоступен вылет");
    Require(diameter>=0.1 && diameter<=1000,"Проверь диаметр");
    plan=MakePlan(aMin,aMax,reverseSweep);
}
List<Point> MakePlan(double lo,double hi,bool reverse)
{
    var result=new List<Point>();
    // В секторе расстояние до центра ближайшей скважины складывается
    // из радиального и поперечного смещений. Оставляем запас на диагональ.
    double pitch=diameter*(1-overlap/100);
    double arc=hi-lo;
    if(arc>0 && xMax>xMin) pitch/=Math.Sqrt(2);
    int rows=(int)Math.Ceiling((xMax-xMin)/pitch);
    Require(rows<MaxPoints,"Слишком много рядов");
    for(int i=0;i<=rows;i++) {
        double x=rows==0 ? xMin : xMin+(xMax-xMin)*i/rows;
        int n=arc==0 ? 0 : Math.Max(1,(int)Math.Ceiling((radius+x)*arc/Deg/pitch));
        bool circle=arc==360;
        if(circle) n=Math.Max(3,n);
        int last=circle ? n-1 : n;
        Require(result.Count+last+1<=MaxPoints,"Больше 320 точек");
        for(int j=0;j<=last;j++) {
            int k=i%2==0 ? j : last-j;
            double offset=n==0 ? 0 : arc*k/n;
            result.Add(new Point(x,reverse ? hi-offset : lo+offset));
        }
    }
    return result;
}
string Sector()
{
    if(rotor==null) return "Нет Base Rotor";
    return (reverseSweep ? aMax : aMin)+"° > "+(reverseSweep ? aMin : aMax)+"°";
}
string[] routeKeys={"MinAngle","MaxAngle","MinExtension","MaxExtension",
    "MaxDepth","UseBasePistonsForDepth","Overlap"};
void UpdateSettings(bool force)
{
    string raw=Me.CustomData;
    bool atHome=!home && !service && (step==Step.Idle || step==Step.Done);
    if(!force && raw==seenConfig && atHome==seenHome) return;
    seenConfig=raw; seenHome=atHome; warning="";
    var old=new MyIni();
    old.TryParse(config);
    ini=new MyIni();
    try {
        Require(ini.TryParse(raw),"Ошибка Custom Data");
        Require("[KBI-"+ini.Get(Section,"InstanceID").ToString().Trim()+"] "==tag,
            "Смена ID: CALIBRATE");
        ReadLive();
        liveConfig=raw;
        bool changed=Math.Abs(diameter-headWidth)>Tol;
        foreach(string key in routeKeys)
            if(ini.Get(Section,key).ToString()!=old.Get(Section,key).ToString()) changed=true;
        if(!changed) return;
        if(!atHome) { warning="Новый план после HOME"; return; }
        Verify();
        // При ошибке Build не заменит список точек. Восстанавливаем его параметры.
        double d=diameter, x=xMax, z=depth;
        try {
            ReadRoute();
            Build();
        } catch {
            ini=old; ReadRoute();
            diameter=d; xMax=x; depth=z;
            throw;
        }
        config=raw; index=0; skipped=""; step=Step.Idle;
        note="Маршрут обновлён";
    } catch(Exception e) { warning=e.Message; }
}
// Окружность равна πD. Ограничиваем линейную скорость края и обороты.
double HeadSpeed(double width,double setting)
{
    return Math.Min(MaxHeadRPM,60*RimSpeed/(Math.PI*width))*setting/100;
}
void MeasureHead()
{
    double r=0;
    var u=head.WorldMatrix.Up;
    foreach(var b in drills) {
        var v=b.GetPosition()-head.GetPosition();
        r=Math.Max(r,(v-u*Vector3D.Dot(v,u)).Length());
    }
    headWidth=Mm(2*r+DrillWidth)/1000.0;
}
void Calibrate()
{
    Require(paused,"Сначала PAUSE");
    Stop(); alignmentRetries=0; safeHome=pendingPass=service=false; phase=0; seenConfig=null; warning="";
    Bind(Me.CustomData);
    Check();
    Zeros(arm,null); Zeros(down,null); Zeros(foot,null);
    zeroAngle=lastAngle=Raw(); angle=0;
    // Проекция на плоскость вращения исключает разность высот роторов.
    radius=0;
    if(rotor!=null) {
        var offset=head.GetPosition()-rotor.GetPosition();
        var axis=rotor.WorldMatrix.Up;
        radius=(offset-axis*Vector3D.Dot(offset,axis)).Length();
        Require(radius>0.1,"Проверь радиус стрелы");
    }
    radius=Mm(radius)/1000.0;
    diameter=headWidth;
    Build();
    ready=true; emergency=false; full=low=false;
    paused=true; home=false; index=0; skipped=""; step=Step.Idle;
    fault=wait=""; note="Готово к START";
}
public void Save()
{
    if(!ready) return;
    string s="1|"+configId+"|"+Mm(zeroAngle)+"|"+Mm(angle)+"|"+Mm(radius)+"|"+
        Mm(diameter)+"|"+index+"|"+(int)step+"|"+home+"|"+emergency+"|"+skipped+
        "|"+full+"|"+low;
    foreach(var a in new Axis[]{arm,down,foot})
        foreach(double z in a.zero) s+="|"+Mm(z);
    // Снимок активного плана и последних рабочих скоростей хранится отдельно
    // от редактируемых данных. Длина исключает конфликт с разделителями INI.
    Storage=s+"|"+safeHome+"|"+pendingPass+"|"+service+"|"+phase+"\n"+
        Ids(foot.p)+"|"+Ids(arm.p)+"|"+Ids(down.p)+"|"+Ids(bases)+"|"+Ids(heads)+"|"+Ids(drills)+
        "\n"+config.Length+"\n"+config+(liveConfig==config ? "" : liveConfig);
}
void Restore()
{
    var fields=Storage.Split(new char[]{'\n'},4);
    bool legacy=fields.Length==1;
    if(legacy) Bind(Me.CustomData);
    else {
        int n=int.Parse(fields[2]);
        Bind(fields[3].Substring(0,n),fields[1].Split('|'));
        if(fields[3].Length>n) {
            liveConfig=fields[3].Substring(n);
            ini=new MyIni();
            Require(ini.TryParse(liveConfig),"Ошибка сохранения");
            ReadLive();
        }
    }
    var q=new Queue<string>(fields[0].Split('|'));
    Require(q.Dequeue()=="1" && int.Parse(q.Dequeue())==Signature(legacy),"Повтори CALIBRATE");
    // Шаг уже начатого прохода берём из сохранения. Скорость всегда
    // рассчитываем для реальной ширины, даже если раньше она задавалась вручную.
    zeroAngle=int.Parse(q.Dequeue())/1000.0;
    angle=int.Parse(q.Dequeue())/1000.0;
    lastAngle=Raw();
    angle+=Wrap(lastAngle-zeroAngle-angle);
    radius=int.Parse(q.Dequeue())/1000.0;
    diameter=int.Parse(q.Dequeue())/1000.0;
    index=int.Parse(q.Dequeue()); step=(Step)int.Parse(q.Dequeue());
    home=bool.Parse(q.Dequeue()); emergency=bool.Parse(q.Dequeue()); skipped=q.Dequeue();
    full=bool.Parse(q.Dequeue()); low=bool.Parse(q.Dequeue());
    Zeros(arm,q); Zeros(down,q); Zeros(foot,q);
    // У сохранений до 1.2.0 этих двух полей нет.
    safeHome=q.Count>0 && bool.Parse(q.Dequeue());
    pendingPass=q.Count>0 && bool.Parse(q.Dequeue());
    service=q.Count>0 && bool.Parse(q.Dequeue());
    phase=q.Count>0 ? int.Parse(q.Dequeue()) : 0;
    Build();
    Require(index>=0 && index<=plan.Count && (int)step>=0 && step<=Step.Done,"Ошибка сохранения");
    ready=true; paused=true; note="После загрузки";
}

// Остановка не меняет заданные игроком пределы и момент силы.
void HaltRotor(IMyMotorStator r) {
    r.TargetVelocityRPM=0; r.RotorLock=true;
}
void Stop()
{
    foreach(var a in new Axis[]{arm,down,foot})
        foreach(var p in a.p) p.Velocity=0;
    foreach(var r in bases) HaltRotor(r);
    foreach(var r in heads) HaltRotor(r);
    foreach(var d in drills) d.Enabled=false;
    turnIdle=headIdle=headRun=actualRPM=feed=0;
    settling=false; settleTime=settleElapsed=0;
    trackingHead=false;
    foreach(var a in new Axis[]{arm,down,foot})
        for(int i=0;i<a.idle.Count;i++) a.idle[i]=0;
}
void Fail(string why) {
    paused=true; fault=why;
    Stop(); Echo(why);
}
void CheckMechanics()
{
    foreach(var b in parts) {
        if((safeHome || service) && b is IMyShipDrill) continue;
        Require(b.IsFunctional && b.IsSameConstructAs(Me),"Проверь "+b.CustomName);
        var slim=b.CubeGrid.GetCubeBlock(b.Position);
        Require(slim!=null && slim.CurrentDamage<=0,"Повреждён "+b.CustomName);
        var p=b as IMyPistonBase;
        var r=b as IMyMotorStator;
        if(p!=null) Require(p.IsAttached && p.IsWorking,"Поршень "+p.CustomName);
        if(r!=null) Require(r.IsAttached && r.IsWorking,"Ротор "+r.CustomName);
    }
}
void Check()
{
    CheckMechanics();
    fill=0;
    foreach(var d in drills) {
        var inv=d.GetInventory();
        Require(inv!=null && (double)inv.MaxVolume>0,"Нет инвентаря бура");
        fill=Math.Max(fill,100*(double)inv.CurrentVolume/(double)inv.MaxVolume);
    }
    ReadPower();
    full=full ? fill>startFill : fill>=stopFill;
}
bool BaseBattery(IMyBatteryBlock b)
{
    // Учитываем механические связи с базой, исключаем стыковку через коннектор.
    return b.IsSameConstructAs(Me) && b.IsFunctional && b.MaxStoredPower>0;
}
void FindBatteries()
{
    cells.Clear();
    var group=GridTerminalSystem.GetBlockGroupWithName("[KBI] Base Batteries");
    if(group!=null) group.GetBlocksOfType<IMyBatteryBlock>(cells,BaseBattery);
    if(cells.Count==0) GridTerminalSystem.GetBlocksOfType<IMyBatteryBlock>(cells,BaseBattery);
}
void ReadPower()
{
    if(!guard) { low=noPowerData=false; return; }
    double current=0,total=0;
    foreach(var c in cells) {
        if(!BaseBattery(c)) continue;
        current+=c.CurrentStoredPower; total+=c.MaxStoredPower;
    }
    noPowerData=total<=0;
    battery=noPowerData ? 0 : current/total*100;
    low=!noPowerData && (low ? battery<startPower : battery<minPower);
}
void RefreshAux()
{
    FindBatteries();
    ReadPower();
    FindScreens();
}
void VerifyGroup<T>(string name,List<T> expected) where T:class,IMyTerminalBlock
{
    var list=new List<T>();
    Group(name,list);
    Require(list.Count==expected.Count,"Изменена "+name);
    for(int i=0;i<list.Count;i++) Require(list[i].EntityId==expected[i].EntityId,"Изменена "+name);
}
void Verify()
{
    VerifyGroup(tag+"Arm Pistons",arm.p); VerifyGroup(tag+"Vertical Pistons",down.p);
    VerifyGroup(tag+"Base Pistons",foot.p); VerifyGroup(tag+"Base Rotor",bases);
    VerifyGroup(tag+"Head Rotor",heads); VerifyGroup(tag+"Drills",drills);
    Require(Signature()==configId,"Изменены пределы");
}
double Error(Axis a,int i,double target,double span) {
    return a.zero[i]+a.sign*(span>0 ? a.Range(i)*target/span : 0)-a.p[i].CurrentPosition;
}
bool At(Axis a,double target)
{
    double span=a.Span();
    for(int i=0;i<a.p.Count;i++)
        if(Math.Abs(Error(a,i,target,span))>Tol) return false;
    return true;
}
bool Up() { return At(foot,0) && At(down,0); }
double AngleTol() { return Math.Min(0.25,0.06*Deg/Math.Max(1,radius+arm.Position())); }
bool Aligned(Point t) { return At(arm,t.x) && Math.Abs(angle-t.a)<=AngleTol()*AngleHoldFactor; }
double ArmError(Point t)
{
    double error=0, span=arm.Span();
    for(int i=0;i<arm.p.Count;i++) error=Math.Max(error,Math.Abs(Error(arm,i,t.x,span)));
    return error;
}
void RecoverAlignment(Point t)
{
    double maxAngle=Math.Min(MaxCorrectionAngle,MaxCorrectionDistance*Deg/Math.Max(1,radius+arm.Position()));
    // Во время наведения угол ещё может быть далеко от цели.
    Require((step==Step.Turn || Math.Abs(angle-t.a)<=maxAngle) && ArmError(t)<=4*Tol,
        "Большое смещение стрелы");
    Require(alignmentRetries<MaxAlignmentRetries,"Стрела не держит позицию");
    alignmentRetries++;
    // Сначала поднять основание и буры. Вылет и угол менять только наверху.
    Stop();
    step=Step.RaiseBase;
}
// Делим общую скорость пропорционально оставшемуся пути каждого поршня.
// Замедление перед целью уменьшает перелёт между вызовами Update10.
bool Drive(Axis a,double target,double speed,bool endStop=false)
{
    double span=a.Span(),sum=0;
    for(int i=0;i<a.p.Count;i++) sum+=Math.Abs(endStop ? EndError(a,i) : Error(a,i,target,span));
    bool done=true;
    for(int i=0;i<a.p.Count;i++) {
        var p=a.p[i];
        double e=endStop ? EndError(a,i) : Error(a,i,target,span);
        if(Math.Abs(e)<=(endStop ? 0.001 : Tol)) { p.Velocity=0; a.idle[i]=0; continue; }
        done=false;
        // При медленной подаче каждый поршень проходит лишь долю общего пути.
        double velocity=e*Math.Min(2,speed/sum);
        double threshold=Math.Min(0.0005,Math.Abs(velocity)*timeout*0.25);
        if(Math.Abs(p.CurrentPosition-a.last[i])>threshold) {
            a.last[i]=p.CurrentPosition; a.idle[i]=0;
        } else a.idle[i]+=dt;
        Require(a.idle[i]<timeout,"Застрял "+p.CustomName);
        p.Velocity=(float)velocity;
    }
    return done;
}
bool Rotate(double target,double delta)
{
    if(rotor==null) return true;
    double e=target-angle;
    if(settling || settleElapsed>0) {
        settleElapsed+=dt;
        Require(settleElapsed<timeout,"Стрела не стабилизируется");
    }
    if(settling) {
        if(Math.Abs(e)<=AngleTol()*AngleHoldFactor && rotor.RotorLock) {
            if(Math.Abs(delta)<=Math.Min(0.01,AngleTol()*0.25)) settleTime+=dt;
            else settleTime=0;
            return settleTime>=SettleSeconds;
        }
        settling=false;
        settleTime=0;
    }
    if(Math.Abs(e)<=AngleTol()) {
        HaltRotor(rotor);
        settling=true; settleTime=0; turnIdle=0;
        return false;
    }
    turnIdle=Math.Abs(delta)>0.001 ? 0 : turnIdle+dt;
    Require(turnIdle<timeout,"Заклинила стрела");
    rotor.RotorLock=false;
    rotor.TargetVelocityRPM=(float)Limit(e*0.25,rpm);
    return false;
}

// Плотный ряд проходит весь круг за пол-оборота. На один оборот в минуту
// приходится 6 градусов в секунду и два прохода ряда в минуту.
bool Spinning()
{
    foreach(var d in drills) {
        if(!d.Enabled) { d.Enabled=true; trackingHead=false; }
        else Require(d.IsWorking,"Не работает "+d.CustomName);
    }
    head.RotorLock=false;
    head.TargetVelocityRPM=(float)spin;
    double now=head.Angle*Deg;
    double delta=Wrap(now-headLast);
    headLast=now;
    if(!trackingHead) {
        trackingHead=true;
        actualRPM=feed=headRun=0;
        return false;
    }
    actualRPM=delta/(6*dt);
    // Не засчитываем дрожание и обратный ход как бурение.
    if(actualRPM<=spin*0.02) {
        feed=headRun=0;
        headIdle+=dt;
        Require(headIdle<timeout,"Нет вращения головки");
        return false;
    }
    headIdle=0;
    headRun+=dt;
    if(headRun<0.65) return false;
    // При замедлении ограничиваем подачу сразу, при разгоне наращиваем
    // плавно. Пропущенный во время остановки ход не наверстываем.
    double limit=Math.Min(spin,actualRPM)*HalfTurnDepth/30;
    feed=Math.Min(limit,feed+spin*HalfTurnDepth/30*dt);
    return true;
}
void ReturnUp() { Stop(); alignmentRetries=0; step=Step.RaiseBase; }
// Маршрут не пересчитываем. Для возврата используем ссылки на приводы,
// закреплённые за каждой осью при калибровке, даже если изменились группы.
void BeginSafeHome()
{
    Stop();
    alignmentRetries=0;
    if(!safeHome)
        pendingPass=step!=Step.Idle && step!=Step.Done && index<plan.Count;
    safeHome=true; home=true; paused=true;
    emergency=false; wait=note=fault="";
    step=Step.RaiseBase;
    CheckReturn();
    paused=false;
}
void CheckReturn()
{
    CheckMechanics();
    // Проверяем пределы напрямую без повторного разбора настроек и групп.
    foreach(var a in new Axis[]{arm,down,foot})
        for(int i=0;i<a.p.Count;i++)
            Require(a.p[i].MinLimit==a.minLimits[i] && a.p[i].MaxLimit==a.maxLimits[i],
                "Проверь пределы поршней");
    Require(home && step>=Step.RaiseBase && step<=Step.Turn,"Повтори SAFEHOME");
    foreach(var d in drills) if(d.Enabled) d.Enabled=false;
    if(!head.RotorLock || head.TargetVelocityRPM!=0) HaltRotor(head);
}
// Сервисный ход не использует нули калибровки и не меняет номер скважины.
double EndError(Axis a,int i)
{
    var p=a.p[i];
    return (a==foot ? p.MaxLimit : p.MinLimit)-p.CurrentPosition;
}
string NameId()
{
    string name=Me.CustomName;
    int k=name.IndexOf("[KBI-");
    int j=k<0 ? -1 : name.IndexOf(']',k+5);
    return j>k+5 && j<=k+17 ? name.Substring(k+5,j-k-5) : "";
}
void BeginService()
{
    Stop(); paused=true;
    if(!ready) {
        // Даже при изменении пределов берём прежние приводы из сохранения.
        var fields=Storage.Split(new char[]{'\n'},4);
        var data=new MyIni();
        string raw=fields.Length==4 ? fields[3].Substring(0,int.Parse(fields[2])) : Me.CustomData;
        string id=data.TryParse(raw) ? data.Get(Section,"InstanceID").ToString().Trim() : "";
        if(id.Length==0 || id.Length>12) id=NameId();
        Require(id!="","Укажи [KBI-D01] в имени");
        tag="[KBI-"+id+"] ";
        BindParts(fields.Length==4 ? fields[1].Split('|') : null);
        Zeros(arm,null); Zeros(down,null); Zeros(foot,null);
        ini=new MyIni(); ini.TryParse(Defaults); ReadLive();
        ini=new MyIni();
        if(ini.TryParse(Me.CustomData)) {
            try { ReadLive(); } catch { /* Оставляем штатные скорости. */ }
        }
    }
    service=true; phase=0;
    emergency=false; fault=note=wait="";
    headLast=head.Angle*Deg;
    paused=false;
}
bool ZeroRotor(IMyMotorStator r,double change,ref double idle)
{
    if(r==null) return true;
    double e=Wrap(-r.Angle*Deg);
    if(Math.Abs(e)<=0.1) { HaltRotor(r); idle=0; return true; }
    idle=Math.Abs(change)>0.001 ? 0 : idle+dt;
    Require(idle<timeout,"Застрял "+r.CustomName);
    r.RotorLock=false;
    r.TargetVelocityRPM=(float)Limit(e*0.25,r==head ? ServiceRPM : rpm);
    return false;
}
void RunService(double delta)
{
    CheckMechanics();
    foreach(var d in drills) if(d.Enabled) d.Enabled=false;
    for(int i=0;i<phase;i++) {
        Axis a0=i==0 ? foot : i==1 ? down : arm;
        for(int j=0;j<a0.p.Count;j++)
            Require(Math.Abs(EndError(a0,j))<=Tol,"Сдвиг поршня");
    }
    if(phase==0 && Drive(foot,0,lift,true)) phase++;
    if(phase==1 && Drive(down,0,lift,true)) phase++;
    if(phase==2 && Drive(arm,0,travel,true)) phase++;
    if(phase<3) return;
    double now=head.Angle*Deg;
    bool a=ZeroRotor(rotor,delta,ref turnIdle);
    bool b=ZeroRotor(head,Wrap(now-headLast),ref headIdle);
    headLast=now;
    if(!a || !b) return;
    Stop(); phase=4; paused=true;
    angle=Wrap(Raw()-zeroAngle);
    Save();
}
// Меняем только число в нужной секции. Сохраняем комментарии, пробелы,
// переводы строк и отложенные изменения маршрута.
void ChangeSpeed(int change,bool reset=false)
{
    string raw=Me.CustomData;
    double current;
    if(ready) {
        UpdateSettings(false);
        if(raw!=liveConfig) return; // При ошибке настроек оставляем рабочую скорость.
        current=percent;
    } else {
        var data=new MyIni();
        if(!data.TryParse(raw)) { warning="Ошибка Custom Data"; return; }
        current=OldSpeed(data) ? DefaultSpeed : data.Get(Section,"DrillingSpeed").ToDouble(-1);
        if(!(current>=1 && current<=MaxSpeed)) { warning="Проверь DrillingSpeed"; return; }
        warning="";
    }
    double next=reset ? DefaultSpeed : Math.Max(1,Math.Min(MaxSpeed,current+change));
    if(next==current) return;
    bool active=false;
    int start=0;
    foreach(string row in raw.Split('\n')) {
        string line=row.Trim();
        if(line=="---") break;
        if(line.StartsWith("[")) active=line.ToUpperInvariant()=="["+Section.ToUpperInvariant()+"]";
        int eq=row.IndexOf('=');
        if(active && eq>0 && row.Substring(0,eq).Trim().ToUpperInvariant()=="DRILLINGSPEED") {
            string tail=row.Substring(eq+1);
            string value=tail.Trim();
            if(value.Length==0) break;
            int pos=start+eq+1+tail.IndexOf(value);
            string number=next.ToString("0.############").Replace(',','.');
            Me.CustomData=raw.Substring(0,pos)+number+raw.Substring(pos+value.Length);
            if(ready) UpdateSettings(false);
            else note="Бурение "+number+" %";
            return;
        }
        start+=row.Length+1;
    }
    warning="Проверь DrillingSpeed";
}
void Command(string cmd)
{
    if(cmd=="") return;
    if(cmd=="PAUSE" || cmd=="EMERGENCY") {
        Stop(); paused=true;
        if(cmd=="EMERGENCY") emergency=true;
        note=emergency ? "Авария. Проверь приводы" : "Ручная пауза";
        return;
    }
    if(cmd=="RESET") {
        Stop(); paused=true; ready=false; safeHome=pendingPass=service=false; warning=""; Storage=""; plan.Clear();
        index=0; step=Step.Idle; emergency=false; fault=wait=""; note="Нужна CALIBRATE";
        return;
    }
    if(cmd=="SERVICE") { BeginService(); return; }
    if(cmd=="CALIBRATE") {
        Save();
        bool hadCalibration=ready;
        try { Calibrate(); }
        catch {
            if(hadCalibration && !ready) Restore();
            throw;
        }
        return;
    }
    Require(ready,"Нужна CALIBRATE");
    if(cmd=="SAFEHOME") { service=false; phase=0; BeginSafeHome(); return; }
    Require(!service,"Сначала SAFEHOME");
    if(cmd=="REFRESH") {
        RefreshAux();
        if(safeHome) CheckReturn();
        else { Verify(); Check(); }
        fault=""; note="Группы проверены";
        return;
    }
    Require(!safeHome,"Повтори SAFEHOME");
    if(cmd=="RELOAD") return;
    RefreshAux();
    Check(); Verify();
    Require(!emergency || cmd=="HOME","Проверь и нажми SAFEHOME");
    if(cmd=="START") {
        Require((step==Step.Idle || step==Step.Done) && Up() && Aligned(new Point(0,0)),
            "Сначала HOME или RESUME");
        home=false; index=0; skipped=""; ReturnUp();
    } else if(cmd=="HOME") {
        home=true; emergency=false; ReturnUp();
    } else if(cmd=="SKIP") {
        Require(!home && index<plan.Count && step!=Step.Idle && step!=Step.Done,"Нет текущей точки");
        skipped+=","+index+",";
        index++; ReturnUp();
    } else if(cmd=="RESUME") {
        Require(step!=Step.Idle && step!=Step.Done,"Используй START");
        Stop();
        alignmentRetries=0;
    } else { note="Неизвестная команда"; return; }
    paused=false; fault=note=wait="";
}
void Run(double delta)
{
    Point t=Target();
    bool returning=home || index==plan.Count;
    bool drilling=step==Step.SpinUp || step==Step.Down || step==Step.LowerBase;
    // Подъём и возврат домой допустимы при заполненных бурах.
    string block=safeHome ? "" : low ? "Низкий заряд АКБ" :
        (full && !returning && step!=Step.RaiseBase && step!=Step.Raise ? "Буры заполнены" : "");
    if(block!="") {
        if(wait=="") Stop();
        wait=block; return;
    }
    wait="";
    if(!useBase && !safeHome) Require(At(foot,0),"Сдвиг основания");
    if(step==Step.MoveArm || step==Step.Turn) Require(Up(),"Головка не поднята");
    if(drilling) {
        if(!Aligned(t) || (rotor!=null && !rotor.RotorLock)) {
            RecoverAlignment(t);
            return;
        }
        if(!Spinning()) {
            foreach(var p in down.p) p.Velocity=0;
            foreach(var p in foot.p) p.Velocity=0;
            return;
        }
    }
    switch(step) {
        case Step.RaiseBase:
            if((!useBase && !safeHome) || Drive(foot,0,lift)) step=Step.Raise;
            break;
        case Step.Raise:
            Require(At(foot,0),"Сдвиг основания");
            if(Drive(down,0,lift)) step=Step.MoveArm;
            break;
        case Step.MoveArm:
            if(Drive(arm,t.x,travel)) step=Step.Turn;
            break;
        case Step.Turn:
            if(!At(arm,t.x)) {
                RecoverAlignment(t);
                break;
            }
            if(Rotate(t.a,delta)) {
                settling=false; settleTime=settleElapsed=0;
                if(returning) {
                    if(safeHome) {
                        Stop(); paused=true; safeHome=home=false;
                        // Повторно заходим сверху, не включаем подачу на базе.
                        step=pendingPass ? Step.RaiseBase : (index==plan.Count ? Step.Done : Step.Idle);
                        note=pendingPass ? "Дома. Далее RESUME" : "Дома";
                        pendingPass=false;
                        Save();
                        break;
                    }
                    Stop(); paused=true; step=home ? Step.Idle : Step.Done;
                    note=home ? "Дома" : "Проход завершён";
                    home=false;
                } else step=Step.SpinUp;
            }
            break;
        case Step.SpinUp:
            step=Step.Down; break;
        case Step.Down:
            Require(At(foot,0),"Сдвиг основания");
            if(Drive(down,Math.Min(depth,down.Span()),feed)) step=Step.LowerBase;
            break;
        case Step.LowerBase:
            Require(At(down,Math.Min(depth,down.Span())),"Сдвиг поршней");
            if(depth<=down.Span() || Drive(foot,depth-down.Span(),feed)) {
                index++; ReturnUp();
            }
            break;
    }
}
public void Main(string argument,UpdateType source)
{
    // Ввод опрашиваем каждый кадр, движение по-прежнему обновляем по Update10.
    // Суммируем время, чтобы частота LCD не влияла на защиту от заклинивания.
    double elapsed=Runtime.TimeSinceLastRun.TotalSeconds;
    controlTime+=elapsed; frameTime+=elapsed;
    string cmd=(argument ?? "").Trim().ToUpperInvariant();
    string click=PollControl(elapsed);
    if(cmd=="" || click=="EMERGENCY" || (click=="PAUSE" && cmd!="EMERGENCY")) cmd=click;
    if(source==UpdateType.Update1 && cmd=="") {
        if(animating && frameTime>=FramePeriod-0.0005) Paint();
        return;
    }
    if(cmd=="SPEED+" || cmd=="SPEED-" || cmd=="SPEEDRESET") {
        ChangeSpeed(cmd=="SPEED+" ? SpeedStep : -SpeedStep,cmd=="SPEEDRESET");
        Save();
        // Нажатие между тактами не должно имитировать остановку ротора.
        screenTime=1;
        if((source & UpdateType.Update10)==0) return;
        cmd="";
    }
    dt=Math.Max(0.001,Math.Min(0.5,controlTime));
    controlTime=0;
    try {
        double now=Raw(),delta=Wrap(now-lastAngle);
        lastAngle=now;
        if(ready) angle+=delta;
        if(ready && cmd!="PAUSE" && cmd!="EMERGENCY" && cmd!="RESET" && cmd!="CALIBRATE")
            UpdateSettings(cmd=="RELOAD");
        Command(cmd);
        if(service) {
            if(!paused) RunService(delta);
        } else if(ready && safeHome) {
            if(!paused) { CheckReturn(); Run(delta); }
        } else if(ready && (!paused || cmd=="")) {
            checkTime+=dt;
            if(checkTime>=1) { checkTime=0; RefreshAux(); Verify(); }
            Check();
            if(!paused) Run(delta);
        }
        if(cmd!="") Save();
    } catch(Exception e) { Fail(e.Message); }
    screenTime+=dt; scanTime+=dt;
    if(scanTime>=4 && ready) { scanTime=0; FindScreens(); }
    if(screenTime>=1 || cmd!="") {
        screenTime=0;
        try { Display(); } catch(Exception e) { Echo("Ошибка LCD "+e.Message); }
    }
    bool animate=ready && !paused && wait=="" && (map!=null || profile!=null);
    bool changed=animate!=animating;
    animating=animate;
    var rate=animate || touch!=null ? UpdateFrequency.Update1 | UpdateFrequency.Update10 : UpdateFrequency.Update10;
    if(Runtime.UpdateFrequency!=rate) Runtime.UpdateFrequency=rate;
    if(cmd!="") controlPaint=1;
    if(changed || cmd!="" || frameTime>=(animate ? FramePeriod-0.0005 : 0.95)) Paint();
}

string[] labels={"Готовность","Подъём базы","Подъём буров","Вылет стрелы",
    "Поворот стрелы","Разгон","Бурение","Подача базы","Завершено"};
string F(double value) { return value.ToString("0.00"); }
string Health<T>(List<T> list) where T:class,IMyFunctionalBlock
{
    int good=0;
    foreach(var b in list) if(b.IsFunctional && b.IsSameConstructAs(Me)) good++;
    return list.Count==0 ? "нет" : good+"/"+list.Count;
}
string Row(string name,string value) { return name+value.PadLeft(26-name.Length)+"\n"; }
void TextLCD(IMyTextPanel panel,string title,string body,bool alert)
{
    if(panel==null) return;
    panel.ContentType=ContentType.TEXT_AND_IMAGE;
    panel.Font="Monospace"; panel.FontSize=panel==status ? 0.63f : 0.58f; panel.TextPadding=3;
    panel.Alignment=TextAlignment.LEFT;
    panel.BackgroundColor=new Color(5,15,25);
    panel.FontColor=alert ? new Color(255,185,70) : new Color(105,220,255);
    panel.WriteText("[KBI] KOTBUZ INDUSTRIES\n"+Row(title,"v"+VersionNo)+
        "==========================\n"+body);
}
string Hint()
{
    if(service) return !paused ? "PAUSE - остановить" : phase<4 ? "Повтори SERVICE" :
        ready ? "CALIBRATE / SAFEHOME" : "CALIBRATE";
    if(!ready) return "SERVICE / CALIBRATE";
    if(safeHome) return paused ? "Проверка / SAFEHOME" : "PAUSE - остановить";
    if(emergency) return "Проверка / SAFEHOME";
    if(fault!="" || wait!="") return "REFRESH / SAFEHOME";
    if(paused && step!=Step.Idle && step!=Step.Done) return "RESUME / SAFEHOME";
    return "";
}
string DrillInfo()
{
    return drills.Count+" шт. / "+F(headWidth)+" м";
}
// У цели поршни замедляются. Показываем сумму команд активной группы.
double CommandedFeed()
{
    if(!trackingHead || paused || feed==0) return 0;
    double sum=0;
    if(step==Step.Down) foreach(var p in down.p) sum+=p.Velocity;
    if(step==Step.LowerBase) foreach(var p in foot.p) sum-=p.Velocity;
    return sum;
}
void Display()
{
    bool missing=guard && noPowerData && !service && !safeHome;
    bool alert=emergency || fault!="" || wait!="" || missing || (warning!="" && !service);
    string msg=emergency ? "АВАРИЯ" : fault!="" ? fault :
        service ? (paused && phase<4 ? "Пауза обслуживания" : serviceLabels[phase]) :
        safeHome ? (paused ? "Возврат на паузе" : "Аварийный возврат") :
        paused ? (note!="" ? note : "Пауза") : wait!="" ? wait : labels[(int)step];
    if(!paused && !service && wait=="" && trackingHead && feed==0)
        msg=headIdle>0 ? "Ожидание вращения" : "Разгон головки";
    if(!paused && !service && !safeHome && wait=="") {
        if(step==Step.Turn && settling) msg="Стабилизация стрелы";
        else if(alignmentRetries>0 && step>=Step.RaiseBase && step<=Step.Turn) msg="Коррекция стрелы";
    }
    string hint=Hint();
    string info=msg+"\n"+(hint=="" ? "" : hint+"\n");
    if(missing) info+="Нет АКБ! Контроль выкл.\n";
    if(warning!="" && !service) info+=warning+"\n";
    if(ready && !service) {
        double ratio=(double)index/plan.Count;
        int bars=(int)(ratio*20);
        info+=Row("Этап",labels[(int)step])+Row("Скважина",Math.Min(index+1,plan.Count)+" / "+plan.Count)+
            Row("Пройдено",F(100*ratio)+"%")+"["+new string('#',bars)+new string('-',20-bars)+"]\n"+
            Row("Глубина, м",F(down.Position()+foot.Position())+"/"+F(depth))+
            Row("Угол, град",F(angle))+Row("Вылет, м",F(arm.Position()))+
            Row("Буры",DrillInfo())+Row("Сектор",Sector())+
            Row("Бурение",percent+" %")+Row("Головка, об/мин",F(actualRPM))+
            Row("Подача, м/с",CommandedFeed().ToString("0.0000"));
    }
    Echo(tag+"v"+VersionNo+"\n"+info);
    TextLCD(status,"БУРОВАЯ",info,alert);
    string alignment="";
    if(ready && !service) {
        Point target=Target();
        alignment=Row("Цель, град",target.a.ToString("0.000"))+
            Row("Угол, град",angle.ToString("0.000"))+
            Row("Отклонение, град",(angle-target.a).ToString("0.000"))+
            Row("Допуск, град",(AngleTol()*AngleHoldFactor).ToString("0.000"))+
            Row("Ошибка вылета, м",ArmError(target).ToString("0.000"))+
            Row("Коррекции",alignmentRetries+"/"+MaxAlignmentRetries);
    }
    TextLCD(diagnostics,"ДИАГНОСТИКА",Row("Основание",Health(foot.p))+
        Row("Стрела",Health(arm.p))+Row("Погружение",Health(down.p))+
        Row("Ротор базы",Health(bases))+Row("Ротор буров",Health(heads))+
        Row("Буры",Health(drills))+Row("Заполнение",F(fill)+"%")+
        Row("Заряд АКБ",!guard ? "откл." : safeHome || service ? "обход" : missing ? "нет АКБ! обход" : F(battery)+"%")+alignment+msg+"\n"+hint,alert);
}

// TouchScreenAPI для ПБ. Мод отдаёт делегаты через свойство на Me.
// Терминальных действий мода здесь нет. Команды идут через общий Main.
IMyTextPanel control;
IMyTextSurface touchSurface;
object touch, mouse;
Action<IMyCubeBlock,IMyTextSurface> removeTouch;
Func<object,bool> onPanel, justPressed;
Func<object,Vector2> cursorAt;
double controlScan=4, controlPaint=1, flashTime;
bool maintenance, pointerVisible, pressSeen;
string flash="", touchError="";
Vector2 pointer;
struct Zone {
    public Vector4 bounds;
    public string command;
    public bool Contains(Vector2 p) {
        return p.X>=bounds.X && p.X<bounds.Z && p.Y>=bounds.Y && p.Y<bounds.W;
    }
}
List<Zone> zones=new List<Zone>();
void DisconnectControl()
{
    try { if(touch!=null && removeTouch!=null) removeTouch(control,touchSurface); }
    catch(Exception e) { Echo("Отключение LCD: "+e.Message); }
    touch=mouse=null; touchSurface=null; zones.Clear(); pointerVisible=pressSeen=false;
    controlPaint=1;
}
void ScanControl()
{
    // До калибровки ищем только дисплей. Механику не привязываем.
    string prefix=tag;
    if(!ready && !service) {
        var data=new MyIni();
        string id=data.TryParse(Me.CustomData) ? data.Get(Section,"InstanceID").ToString().Trim() : "";
        if(id=="" || id.Length>12) id=NameId();
        prefix=id=="" ? "" : "[KBI-"+id+"] ";
    }
    var next=string.IsNullOrEmpty(prefix) ? null :
        GridTerminalSystem.GetBlockWithName(prefix+ControlName) as IMyTextPanel;
    if(next!=null && !next.IsSameConstructAs(Me)) next=null;
    if(next!=control) {
        DisconnectControl(); control=next; maintenance=false; flash="";
    }
    if(control==null || touch!=null) return;
    touchError="Нет TouchScreenAPI";
    var prop=Me.GetProperty(TouchProperty);
    if(prop==null) return;
    var typed=prop.As<IReadOnlyDictionary<string,Delegate>>();
    if(typed==null) { touchError="Другой тип API"; return; }
    var api=typed.GetValue(Me);
    if(api==null) return;
    var create=(Func<IMyCubeBlock,IMyTextSurface,object>)api["CreateTouchScreen"];
    removeTouch=(Action<IMyCubeBlock,IMyTextSurface>)api["RemoveTouchScreen"];
    onPanel=(Func<object,bool>)api["TouchScreen_IsOnScreen"];
    cursorAt=(Func<object,Vector2>)api["TouchScreen_GetCursorPosition"];
    justPressed=(Func<object,bool>)api["ButtonState_JustPressed"];
    var getMouse=(Func<object,object>)api["TouchScreen_GetMouse1"];
    // Мод ищет индекс по совпадению ссылки с GetSurface(i).
    // Сам блок LCD тоже реализует IMyTextSurface, но это другая ссылка.
    var provider=control as IMyTextSurfaceProvider;
    touchSurface=provider!=null && provider.SurfaceCount>0 ? provider.GetSurface(0) : null;
    if(touchSurface==null) { touchError="Нет поверхности LCD"; return; }
    touch=create(control,touchSurface);
    if(touch==null) { touchError="LCD не поддерживается"; return; }
    var getIndex=(Func<object,int>)api["TouchScreen_GetIndex"];
    if(getIndex(touch)!=0) {
        DisconnectControl(); touchError="Нет привязки LCD"; return;
    }
    mouse=getMouse(touch);
    touchError=""; controlPaint=1;
}
bool Available(string c)
{
    if(c=="MAIN" || c=="TOOLS" || c=="EMERGENCY" || c=="PAUSE" || c=="RESET") return true;
    if(c=="SERVICE") return !service || paused;
    if(c=="CALIBRATE") return paused;
    if(!ready) return false;
    if(c=="SAFEHOME") return service || !safeHome || paused;
    if(c=="SPEED+") return percent<MaxSpeed;
    if(c=="SPEED-") return percent>1;
    if(c=="SPEEDRESET") return percent!=DefaultSpeed;
    if(service) return false;
    if(c=="REFRESH") return true;
    if(safeHome) return false;
    if(c=="RELOAD" || c=="HOME") return true;
    if(emergency) return false;
    bool idle=step==Step.Idle || step==Step.Done;
    if(c=="START") return idle && Up() && Aligned(new Point(0,0));
    if(c=="SKIP") return !idle && !home && index<plan.Count;
    return c=="RESUME" && !idle && paused;
}
string PollControl(double elapsed)
{
    controlScan+=elapsed; controlPaint+=elapsed; flashTime-=elapsed;
    string action="";
    try {
        if(controlScan>=3) { controlScan=0; ScanControl(); }
        if(control==null || !control.IsWorking) return "";
        bool visible=touch!=null && onPanel(touch);
        if(visible!=pointerVisible) controlPaint=1;
        pointerVisible=visible;
        if(touch!=null) {
            bool pressed=justPressed(mouse);
            bool clicked=pressed && !pressSeen;
            pressSeen=pressed;
            if(visible) {
                pointer=cursorAt(touch);
                if(clicked && control.IsSameConstructAs(Me)) {
                    foreach(var z in zones) {
                        if(!z.Contains(pointer) || !Available(z.command)) continue;
                        flash=z.command; flashTime=0.22; controlPaint=1;
                        if(flash=="MAIN" || flash=="TOOLS") maintenance=flash=="TOOLS";
                        else action=flash;
                        break;
                    }
                }
            }
        }
        if(controlPaint>=(visible ? FramePeriod-0.0005 : 0.45)) {
            controlPaint=0; DrawControl();
        }
    } catch(Exception e) {
        DisconnectControl(); touchError="Ошибка TouchScreenAPI";
        Echo("Control LCD: "+e.Message);
    }
    return action;
}

// Границы для нажатий и спрайты используют один прямоугольник в координатах
// текстуры. На широком экране верх видимой области смещён от края текстуры.
void Button(string cmd,string label,float x,float y,float w,float h,Color accent,bool selected=false)
{
    var z=new Zone {command=cmd,bounds=new Vector4(origin.X+x*unit,origin.Y+y*unit,
        origin.X+(x+w)*unit,origin.Y+(y+h)*unit)};
    bool enabled=touch!=null && Available(cmd);
    if(enabled) zones.Add(z);
    bool hover=enabled && pointerVisible && z.Contains(pointer);
    bool lit=flashTime>0 && flash==cmd;
    float cx=x+w/2,cy=y+h/2;
    Color edge=enabled ? accent : grid;
    Box(cx,cy,w,h,hover ? white : edge);
    Box(cx,cy,w-4,h-4,lit ? accent : !enabled ? ink : selected || hover ? grid :
        cmd=="EMERGENCY" ? new Color(103,23,37) : new Color(12,35,53));
    if(selected) Box(cx,y+h-4,w-4,5,accent);
    float size=Math.Min(h>50 ? 0.76f : 0.64f,(w-14)/(Math.Max(1,label.Length)*18f));
    Middle(label,cx,cy-15*size,size,lit ? ink : !enabled ? muted : hover ? white : accent);
}
void DrawControl()
{
    if(control.ContentType!=ContentType.SCRIPT) control.ContentType=ContentType.SCRIPT;
    if(!string.IsNullOrEmpty(control.Script)) control.Script="";
    if(control.ScriptBackgroundColor!=ink) control.ScriptBackgroundColor=ink;
    zones.Clear();
    Vector2 surface=control.SurfaceSize;
    unit=Math.Min(surface.X,surface.Y)/512f;
    if(unit<=0) return;
    width=surface.X/unit;
    origin=(control.TextureSize-V(width,512)*unit)*0.5f;
    bool large=width>=790;
    float left=large ? width*0.36f : 16, area=width-left-16;
    float infoWidth=large ? left-32 : width-32;
    canvas=control.DrawFrame();
    try {
        Box(width/2,18,width,36,grid);
        Label("[KBI] KOTBUZ INDUSTRIES",16,7,0.64f,ice);
        Label("v"+VersionNo,width-16,7,0.61f,muted,TextAlignment.RIGHT);
        float tab=(area-10)/2;
        Button("MAIN","УПРАВЛЕНИЕ",left,48,tab,44,ice,!maintenance);
        Button("TOOLS","ОБСЛУЖИВАНИЕ",left+tab+10,48,tab,44,ice,maintenance);
        ControlInfo(large,infoWidth);
        if(touch==null) {
            Middle(touchError,left+area/2,263,0.82f,gold);
            Middle("Управление через кнопки ПБ",left+area/2,307,0.65f,muted);
            return;
        }
        float top=large ? 124 : 201, gap=10;
        float h=(418-top-2*gap)/3, pitch=h+gap, col=(area+gap)/3;
        float half=(area-gap)/2;
        if(!maintenance) {
            Button("START","СТАРТ",left,top,col-gap,h,green);
            Button("RESUME","ПРОДОЛЖИТЬ",left+col,top,col-gap,h,green);
            Button("SKIP","ПРОПУСК",left+2*col,top,col-gap,h,gold);
            Button("HOME","ДОМОЙ",left,top+pitch,half,h,orange);
            Button("SAFEHOME","ДОМОЙ БЕЗ СБРОСА",left+half+gap,top+pitch,half,h,ice);
            float y=top+2*pitch;
            Button("SPEED-","−10",left,y,col-gap,h,ice);
            Button("SPEED+","+10",left+2*col,y,col-gap,h,ice);
            Middle(ready ? percent+" %" : "—",left+area/2,y+2,0.85f,white);
            Button("SPEEDRESET","СБРОС 70 %",left+col,y+h*0.53f,col-gap,h*0.47f,ice);
        } else {
            Button("SERVICE","СЕРВИС",left,top,half,h,ice);
            Button("SAFEHOME","ДОМОЙ БЕЗ СБРОСА",left+half+gap,top,half,h,ice);
            Button("REFRESH","ПРОВЕРКА БЛОКОВ",left,top+pitch,half,h,ice);
            Button("RELOAD","ПЕРЕЧИТАТЬ INI",left+half+gap,top+pitch,half,h,ice);
            float y=top+2*pitch;
            Middle("СБРАСЫВАЮТ ПРОГРЕСС",left+area/2,y-3,0.49f,orange);
            Button("CALIBRATE","КАЛИБРОВКА",left,y+17,half,h-17,orange);
            Button("RESET","СБРОС",left+half+gap,y+17,half,h-17,red);
        }
        Button("PAUSE","ПАУЗА",left,438,col-gap,58,gold);
        Button("EMERGENCY","АВАРИЙНАЯ ОСТАНОВКА",left+col,438,area-col,58,red);
        if(pointerVisible) {
            Vector2 v=(pointer-origin)/unit;
            Dot(v,15,ink); Dot(v,10,white); Dot(v,5,ice);
        }
    } finally { canvas.Dispose(); }
}
void ControlInfo(bool large,float w)
{
    string state=fault!="" ? fault : emergency ? "Аварийная остановка" :
        service && paused && phase<4 ? "Пауза обслуживания" :
        !service && paused && note!="" ? note : StateText();
    int limit=large ? 26 : 40;
    if(state.Length>limit) state=state.Substring(0,limit-1)+"…";
    float y=large ? 64 : 102;
    Color signal=emergency || fault!="" ? red : paused || wait!="" ? gold : green;
    Dot(V(23,y+11),11,signal);
    Label(state,37,y,Math.Min(0.72f,(w-24)/(Math.Max(1,state.Length)*17)),signal);
    bool has=ready && plan.Count>0;
    float ratio=has ? (float)index/plan.Count : 0;
    string hole=has ? Math.Min(index+1,plan.Count)+" / "+plan.Count : "—";
    string z=has ? F(down.Position()+foot.Position())+" / "+F(depth)+" м" : "—";
    float line=large ? 133 : 132;
    Label("Скважина  "+hole,16,line,0.59f,white);
    Label((ratio*100).ToString("0")+" %",16+w,line,0.59f,ice,TextAlignment.RIGHT);
    Box(16+w/2,line+26,w,6,grid);
    if(ratio>0) Box(16+w*ratio/2,line+26,w*ratio,6,ice);
    Label("Глубина  "+z,16,line+39,0.58f,muted);
    if(!large) return;
    Box(w+24,272,2,440,grid);
    Label("БУРЕНИЕ",16,234,0.54f,muted);
    Label(ready ? percent+" %" : "—",16,254,1.05f,white);
    Label("Головка    "+F(actualRPM)+" об/мин",16,310,0.61f,ice);
    Label("Подача     "+CommandedFeed().ToString("0.0000")+" м/с",16,344,0.61f,ice);
    Label("Буры        "+Health(drills),16,384,0.61f,white);
    Label("АКБ          "+(!guard ? "откл." : noPowerData ? "нет АКБ" : F(battery)+" %"),16,418,0.61f,white);
    Label(warning.Length>24 ? warning.Substring(0,23)+"…" : warning,16,463,0.53f,gold);
}

// Графика не меняет ни маршрут, ни показания, используемые автоматикой.
double controlTime,frameTime,scanTime;
bool animating,mapDirty=true;
Color ink=new Color(6,17,29), grid=new Color(23,51,68), muted=new Color(144,178,196);
Color ice=new Color(81,211,255), green=new Color(61,218,156), gold=new Color(255,218,74);
Color orange=new Color(255,128,40), red=new Color(255,85,96), white=new Color(230,244,251);
void FindScreens()
{
    status=Panel("Status"); diagnostics=Panel("Diagnostics");
    map=Panel("Map"); profile=Panel("Profile");
}
void Paint()
{
    frameTime=0;
    try { if(map!=null) Render(map,true); }
    catch(Exception e) { Echo("Карта LCD "+e.Message); }
    try { if(profile!=null) Render(profile,false); }
    catch(Exception e) { Echo("Профиль LCD "+e.Message); }
}

// Координаты макета в единицах высоты 512. Отступ текстуры особенно
// важен у широких панелей, где полезная поверхность занимает её часть.
MySpriteDrawFrame canvas;
Vector2 origin;
float unit,width,plot;
bool wide;
Vector2 V(double x,double y) { return new Vector2((float)x,(float)y); }
void Shape(string name,Vector2 p,float w,float h,Color c,float rotation=0)
{
    canvas.Add(new MySprite(SpriteType.TEXTURE,name,origin+p*unit,V(w,h)*unit,
        c,null,TextAlignment.CENTER,rotation));
}
void Box(float x,float y,float w,float h,Color c)
{
    Shape("SquareSimple",V(x,y),w,h,c);
}
void Dot(Vector2 p,float size,Color c)
{
    Shape("Circle",p,size,size,c);
}
void Line(Vector2 a,Vector2 b,float thickness,Color c)
{
    Vector2 d=b-a;
    if(d.LengthSquared()>0.01f)
        Shape("SquareSimple",(a+b)*0.5f,d.Length(),thickness,c,(float)Math.Atan2(d.Y,d.X));
}
void Label(string s,float x,float y,float size,Color c,TextAlignment align=TextAlignment.LEFT)
{
    var t=MySprite.CreateText(s,"Debug",c,size*unit,align);
    t.Position=origin+V(x,y)*unit; canvas.Add(t);
}
void Middle(string s,float x,float y,float size,Color c)
{
    Label(s,x,y,size,c,TextAlignment.CENTER);
}
string StateText()
{
    if(emergency) return "АВАРИЯ";
    if(fault!="") return "ОШИБКА";
    if(service) return serviceLabels[phase];
    if(safeHome) return paused ? "Пауза возврата" : "Возврат домой";
    if(wait!="") return wait;
    if(!ready) return "Нет калибровки";
    if(paused && step!=Step.Done && step!=Step.Idle) return "Пауза";
    if(step==Step.Turn && settling) return "Стабилизация стрелы";
    if(alignmentRetries>0 && step>=Step.RaiseBase && step<=Step.Turn) return "Коррекция стрелы";
    return labels[(int)step];
}
bool ActivePoint() { return !service && !home && step!=Step.Idle && index<plan.Count; }
void Render(IMyTextPanel lcd,bool top)
{
    if(lcd.ContentType!=ContentType.SCRIPT) lcd.ContentType=ContentType.SCRIPT;
    if(!string.IsNullOrEmpty(lcd.Script)) lcd.Script="";
    if(lcd.ScriptBackgroundColor!=ink) lcd.ScriptBackgroundColor=ink;
    Vector2 surface=lcd.SurfaceSize;
    unit=Math.Min(surface.X,surface.Y)/512f;
    if(unit<=0) return;
    width=surface.X/unit;
    origin=(lcd.TextureSize-V(width,512)*unit)*0.5f;
    wide=width>=790;
    plot=wide ? width-264 : width;
    canvas=lcd.DrawFrame();
    try {
        bool alert=emergency || fault!="" || wait!="";
        Box(width/2,18,width,36,grid);
        Label("[KBI] KOTBUZ INDUSTRIES",14,7,0.64f,ice);
        Label("v"+VersionNo,width-14,7,0.61f,muted,TextAlignment.RIGHT);
        Label(top ? "КАРТА БУРЕНИЯ" : "ПРОФИЛЬ БУРЕНИЯ",14,43,0.71f,white);
        Label(StateText(),width-15,43,0.68f,alert ? red : green,TextAlignment.RIGHT);
        if(service) { Middle(StateText(),width/2,235,0.65f,ice); return; }
        if(!ready) { Middle(fault!="" ? fault : "Нужна калибровка",width/2,235,0.65f,muted); return; }
        float x=(float)arm.Position(),z=(float)(down.Position()+foot.Position());
        double a=angle+Wrap(Raw()-lastAngle);
        if(top) TopView(x,z,a); else SideView(x,z);
        if(wide) {
            Box(plot+3,281,1,405,grid);
            float left=plot+22;
            Label("ТЕКУЩАЯ ТОЧКА",left,92,0.57f,muted);
            Label(ActivePoint() ? "№ "+(index+1)+" / "+plan.Count : "—",left,115,0.9f,gold);
            Label("СЛЕДУЮЩАЯ",left,161,0.57f,muted);
            Label(ActivePoint() && index+1<plan.Count ? "№ "+(index+2) : "—",left,185,0.82f,ice);
            Label("Угол     "+F(a)+"°",left,250,0.67f,white);
            Label("Вылет   "+F(x)+" м",left,284,0.67f,white);
            Label(DrillInfo(),left,318,0.60f,white);
            Label("Ход      "+F(z)+" м",left,352,0.67f,white);
            Label("ПРОЙДЕНО",left,411,0.56f,muted);
            Meter(left,450,215,8,(float)index/plan.Count,green);
            Label(F(100.0*index/plan.Count)+"%",left,462,0.64f,green);
        }
        if(alert || (safeHome && paused)) {
            string warning=emergency ? "Аварийная остановка" : fault!="" ? fault : wait;
            if(warning=="") warning="Возврат на паузе";
            Box(plot/2,98,plot-24,44,new Color(81,28,37));
            Middle(warning.Length>35 ? warning.Substring(0,34)+"..." : warning,plot/2,78,0.55f,white);
            Middle(Hint(),plot/2,98,0.55f,gold);
        }
    } finally { canvas.Dispose(); }
}
void Meter(float x,float y,float w,float h,float ratio,Color c)
{
    Box(x+w/2,y,w,h,grid);
    float bar=w*Math.Max(0,Math.Min(1,ratio));
    if(bar>0) Box(x+bar/2,y,bar,h,c);
}
Vector2 Ray(double a) { return V(Math.Sin(a/Deg),-Math.Cos(a/Deg)); }

// Расчёт проекции выполняется один раз на маршрут. Включаем в рамку
// промежуточные углы перемещения, даже если на них нет скважин.
Vector2 pivot;
float zoom,disc,lastPlot;
List<Vector2> holes=new List<Vector2>();
List<MySprite> layer=new List<MySprite>();
int paintedIndex=-1;
string paintedSkip="";
Vector2 Polar(double x,double a) { return pivot+Ray(a)*(float)((radius+x)*zoom); }
void Project()
{
    float r=(float)(radius+xMax);
    float left=0,right=0,up=0,bottom=0;
    double from=Math.Min(0,aMin),to=Math.Max(0,aMax);
    for(int k=-2;k<=2;k++) {
        Vector2 v=Ray(Math.Max(from,Math.Min(to,90*k)))*r;
        left=Math.Min(left,v.X); right=Math.Max(right,v.X);
        up=Math.Min(up,v.Y); bottom=Math.Max(bottom,v.Y);
    }
    zoom=Math.Min((plot-86)/(right-left+(float)diameter),270/(bottom-up+(float)diameter));
    pivot=V(plot/2-(left+right)*zoom/2,249-(up+bottom)*zoom/2);
    disc=(float)diameter*zoom;
    holes.Clear();
    foreach(var t in plan) holes.Add(Polar(t.x,t.a));
    lastPlot=plot; mapDirty=false; paintedIndex=-1;
}
// Кэшируем неподвижный слой, чтобы не пересчитывать сотни окружностей
// на каждом кадре. Координаты спрайтов здесь уже в пикселях текстуры.
void RebuildLayer()
{
    layer.Clear();
    for(int i=0;i<holes.Count;i++) {
        Color c=i>=index ? ice : skipped.Contains(","+i+",") ? red : green;
        c.A=(byte)(i>=index ? 60 : 145);
        layer.Add(new MySprite(SpriteType.TEXTURE,"Circle",origin+holes[i]*unit,
            new Vector2(Math.Max(2,disc)*unit),c));
    }
    paintedIndex=index; paintedSkip=skipped;
}
Vector2 layerOrigin;
float layerUnit;
void Key(float x,string caption,Color c)
{
    Dot(V(x,484),10,c); Label(caption,x+10,474,0.53f,white);
}
void Badge(int i,Color c,bool right)
{
    Vector2 p=holes[i];
    float bx=Math.Max(34,Math.Min(plot-34,p.X+(right ? 31 : -31)));
    float by=Math.Max(97,Math.Min(400,p.Y+(right ? -19 : 19)));
    Line(p,V(bx,by),1,c); Box(bx,by,49,21,ink);
    Middle("№"+(i+1),bx,by-10,0.55f,c);
}
void TopView(float x,float z,double a)
{
    if(mapDirty || lastPlot!=plot) Project();
    if(layerOrigin!=origin || layerUnit!=unit || paintedIndex!=index || paintedSkip!=skipped) {
        layerOrigin=origin; layerUnit=unit; RebuildLayer();
    }
    for(float g=plot/2%38;g<plot;g+=38) Box(g,248,1,338,grid);
    for(int y=80;y<=416;y+=38) Box(plot/2,y,plot-18,1,grid);
    if(rotor!=null) {
        Line(pivot,Polar(xMax,0),1,muted);
        Line(pivot,Polar(xMax,aMin),2,ice);
        Line(pivot,Polar(xMax,aMax),2,ice);
        int segments=(int)Math.Ceiling((aMax-aMin)/10);
        for(int j=0;j<segments;j++) {
            double da=(aMax-aMin)/segments;
            Line(Polar(xMax,aMin+j*da),Polar(xMax,aMin+(j+1)*da),1,muted);
        }
        for(int k=-180;k<180;k+=15) {
            if(k<aMin || k>aMax) continue;
            Vector2 edge=Polar(xMax,k);
            Line(edge,edge+Ray(k)*(k%45==0 ? 9 : 4),2,muted);
        }
        Label(Sector(),16,80,0.55f,muted);
    } else Label("Прямой ход • нет Base Rotor",16,80,0.51f,muted);
    foreach(var sprite in layer) canvas.Add(sprite);
    Vector2 p=Polar(x,a);
    Line(pivot,p,6,ink); Line(pivot,p,3,white);
    bool active=ActivePoint(),next=active && index+1<holes.Count;
    if(active) {
        Vector2 goal=holes[index];
        Dot(goal,Math.Max(7,disc),new Color(255,218,74,130));
        if(next) {
            Vector2 end=holes[index+1]; Dot(end,9,ice); Dot(end,5,ink);
            for(int j=1;j<12;j+=2) Line(goal+(end-goal)*(j/12f),goal+(end-goal)*((j+1)/12f),2,ice);
        }
        // Переход идёт по радиусу, затем по дуге, как в автоматике.
        Vector2 bend=Polar(plan[index].x,a);
        for(int j=0;j<10;j+=2) Line(p+(bend-p)*(j/10f),p+(bend-p)*((j+1)/10f),2,gold);
        double da=plan[index].a-a;
        int n=Math.Max(2,2*(int)Math.Ceiling(Math.Abs(da)/15));
        for(int j=0;j<n;j+=2)
            Line(Polar(plan[index].x,a+da*j/n),Polar(plan[index].x,a+da*(j+1)/n),2,gold);
    }
    Dot(pivot,15,white); Dot(pivot,9,grid);
    // Положение линии считываем по крайнему буру относительно стрелы.
    // Это учитывает угол монтажа головки и остановку при паузе.
    Vector2 dir=Ray(a+head.Angle*Deg);
    if(drills.Count>1) {
        Vector3D axis=arm.p[0].WorldMatrix.Up;
        Vector3D side=Vector3D.Cross(axis,rotor==null ? -head.WorldMatrix.Up : rotor.WorldMatrix.Up);
        Vector3D v=drills[outer].GetPosition()-head.GetPosition();
        dir=Ray(a+Math.Atan2(Vector3D.Dot(v,side),Vector3D.Dot(v,axis))*Deg);
    }
    float half=disc/2;
    Line(p-dir*half,p+dir*half,6,ink);
    Line(p-dir*half,p+dir*half,4,orange);
    Dot(p,10,orange); Dot(p,4,ink);
    // У переставленных границ контур одинаковый. До пуска отмечаем,
    // с какого края начнётся новый проход.
    if(step==Step.Idle && index==0 && holes.Count>0) {
        Dot(holes[0],12,gold); Dot(holes[0],6,ink);
        Badge(0,gold,true);
    }
    if(next) Badge(index+1,ice,false);
    if(active) Badge(index,gold,true);
    Box(plot/2,421,plot-24,1,grid);
    Middle("Угол "+F(a)+"°     Вылет "+F(x)+" м     Ход "+F(z)+" м",plot/2,432,0.57f,white);
    float span=plot/5;
    Key(16,"План",ice); Key(16+span,"Готово",green); Key(16+2*span,"Цель",gold);
    Key(16+3*span,"Пропуск",red); Key(16+4*span,"Буры",orange);
}
int outer;
void FindOuter()
{
    outer=0; double far=-1;
    for(int i=0;i<drills.Count;i++) {
        double d=(drills[i].GetPosition()-head.GetPosition()).LengthSquared();
        if(d>far) { far=d; outer=i; }
    }
}

// Профиль — кинематическая схема. Разные масштабы по осям позволяют
// видеть ход длинной стрелы и короткое погружение на одном дисплее.
void SideView(float x,float z)
{
    float ratio=(float)(z/depth), baseDrop=(float)(foot.Position()/depth)*198;
    float mast=54, end=plot-144, hx=150+(end-150)*x/(float)Math.Max(0.01,xMax);
    float boom=123+baseDrop, tip=186+198*ratio;
    for(int i=0;i<=4;i++) {
        float y=186+i*49.5f;
        Box(plot/2-32,y,plot-116,1,i==0 ? ice : grid);
        Label(F(depth*i/4)+" м",plot-12,y-10,0.51f,muted,TextAlignment.RIGHT);
    }
    // Высота базы, вылет стрелы и ход вертикальных поршней показаны раздельно.
    Box(mast,368,66,8,muted);
    Box(mast,(368+boom)/2,14,368-boom,grid);
    Box(mast,(368+boom)/2,5,368-boom,white);
    Box((mast+hx)/2,boom,hx-mast,12,grid);
    Box((mast+hx)/2,boom,hx-mast,4,white);
    Dot(V(mast,boom),20,ice); Dot(V(mast,boom),10,ink);
    Box(hx,(boom+tip-18)/2,8,tip-boom-18,ice);
    Box(hx,boom,22,18,muted);
    Box(hx,tip-15,30,12,white);
    Box(hx,tip-6,75,9,orange);
    // Проекция плотной линии буров на ось стрелы. При повороте поперёк
    // стрелы видимые головки сходятся в одну точку.
    float reach=0;
    if(drills.Count>1) {
        Vector3D offset=drills[outer].GetPosition()-head.GetPosition();
        reach=(float)Limit(Vector3D.Dot(offset,arm.p[0].WorldMatrix.Up)/
            (1.25*(drills.Count-1)),1)*32;
    }
    int teeth=Math.Min(24,drills.Count);
    for(int j=0;j<teeth;j++) {
        float u=teeth==1 ? 0 : (2f*j/(teeth-1)-1);
        Box(hx+reach*u,tip,Math.Max(2,Math.Min(10,55f/teeth)),7,gold);
    }
    Label("Ноль",14,161,0.52f,ice);
    Label("Вылет "+F(x)+" м",plot-14,84,0.59f,muted,TextAlignment.RIGHT);
    Middle("Глубина  "+F(z)+" / "+F(depth)+" м",plot/2,406,0.78f,white);
    Meter(20,451,plot-40,9,ratio,orange);
    Middle(F(100*ratio)+"%    •    От положения калибровки",plot/2,468,0.59f,ice);
}

