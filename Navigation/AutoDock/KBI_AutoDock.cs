/*
 * [KBI] KOTBUZ INDUSTRIES | AutoDock v2.2.0
 * 2.2.0 — проверка массы для Navigation 1.2, пауза до конца посадки.
 * 2.1.0 — SCRIPT идёт носом к порту, после торможения принимает курс посадки.
 * В [KBI.Motion] ShortApproach=25 задаёт порог короткого захода в метрах.
 * 2.1.0 — совместная работа с [KBI] Navigation 1.0 через KBI.NAV.LOCAL.1.
 * Взлёт и посадку выполняет AutoDock. ABORT доступен и в перелёте.
 * 2.0.0 — DOCK до 3 км, расчёт торможения вдоль движения, перехват
 * на скорости и горячие клавиши. Обновляй на стоянке с Landing Control 1.2.
 * [KBI.Motion] задаёт рабочий потолок независимо от лимита мира.
 * Speed of Light необязателен. В мире с меньшим пределом понизь MaxCruiseSpeed.
 * При AutoSpeed=true потолок подлёта берётся из MaxCruiseSpeed. При false
 * используется также ограничение CruiseSpeed * SpeedMultiplier. Разгон на
 * открытом участке зависит от тяги и оставшегося тормозного пути.
 * На скорости свыше 10 м/с проверь, что весь путь до остановки свободен.
 * Проверка оценивает путь до порта и высоту над его плоскостью, не рельеф.
 * Необязательный Control Module (655948251) даёт Alt+D / U / X для DOCK /
 * UNDOCK / ABORT и Alt+влево / вправо для PREV / NEXT. Только из [KBI] Pilot.
 * Для замены клавиш измени [KBI.Keyboard] и список Input в [ControlModuleMod].
 * Имена клавиш — /cm showinput. Не используй эти сочетания для других действий.
 * В сети возможна задержка ввода. Оставь ABORT на панели быстрого доступа.
 * Без мода работают команды ПБ и перехват при удержании движения 0,4 с.
 * Поддерживается только нижний порт. Дополнительные [KBI] Connector Rear
 * и [KBI] Connector Top можно ставить, подключение любого другого разъёма
 * запрещает манёвр. Не перестраивай сетку в полёте.
 * 1.9.0 — визуализация полёта и выбранной площадки через DebugAPI.
 * Обязательных модов нет. Для рисунков включи в офлайн-мире (DevTool)
 * Programmable Block DebugAPI (2654858862). В мультиплеере рисунков нет.
 * В Custom Data этого ПБ в [KBI.Debug] поставь DebugDraw=true. Изменения
 * читаются без перекомпиляции. Для выключения верни DebugDraw=false.
 * Вручную видны цель и коридор выбранного порта. На стоянке рисунки
 * скрываются. После ABORT остаются только ориентиры ручного полёта.
 * Зелёный — план скрипта, голубой — коридор, фиолетовый — цель.
 * Белый — скорость за 1 с, красный — оценка пути до остановки при
 * немедленном торможении, жёлтый — расчётное начало замедления участка.
 * В HYBRID до перехвата показана точка захода без маршрута игрового ИИ.
 * Рисунки не обнаруживают препятствия. Прогноз предполагает неизменную
 * тягу и ориентацию. Дополнительные слои включаются отдельно в [KBI.Debug].
 * 1.8.0 — обмен с [KBI] Mining Dashboard на этой же сетке. Пока второй
 * блок обслуживает кабину, AutoDock рисует только на [KBI] Dock LCD.
 * Номера экранов в этом режиме смотри командой SCREENS на Mining Dashboard.
 * Без второго блока действует прежняя настройка [KBI.Displays].
 * 1.7.0 — автоматическая скорость и центрирование во время снижения.
 * В [KBI.AutoDock] AutoSpeed=true действует и без добавления строки.
 * Для разворота и снижения диапазон 0.5..3, SpeedMultiplier игнорируется. Для ручного множителя
 * задай AutoSpeed=false. На подлёте экран AutoDock показывает потолок,
 * фактическую скорость дополнительно ограничивают торможение и точная посадка.
 * 1.6.0 — включение антенны, множитель скорости и торможение перед портом.
 * В [KBI.AutoDock] можно добавить AutoEnableAntenna=true, SpeedMultiplier=1.5
 * и PrecisionHeight=5. Без этих строк действуют указанные значения.
 * DOCK, UNDOCK, LINK и повторные запросы при обрыве связи включают вещание
 * одной антенны на основной сетке. Радиус от 3500 м. Для ручного управления
 * укажи AutoEnableAntenna=false. Имена антенн не важны.
 * Множитель меняет пределы подлёта, подъёма на заходе, снижения и разворота
 * по курсу. Взлёт, выравнивание наклона и точная стыковка не ускоряются.
 * PrecisionHeight считается от плоскости порта. Начинай испытания с пустым
 * кораблём на свободной трассе. Для обычных скоростей используй
 * AutoSpeed=false и SpeedMultiplier=1.
 * 1.5.0 — требуется Landing Control v1.1.0. Обновляй оба блока на стоянке.
 * При обрыве связи ждём до 60 с. После посадки, взлёта, ошибки или ABORT
 * повторяем снятие брони до ответа базы. Антенну оставляем включённой.
 * Если корабль потерян, на базе после проверки площадки выполни RELEASE HOME.
 * 1.5.0 — выравнивание при DOCK в SCRIPT и HYBRID до 180° в гравитации.
 * В [KBI.AutoDock] можно добавить MaxInitialTilt=180 (0..180 градусов).
 * До поворота проверяем тягу на всей дуге с учётом LiftMargin. Если для
 * удержания высоты её не хватает, манёвр запрещён даже высоко над портом.
 * В невесомости нет ограничения по начальному наклону.
 * 1.4.0 — адаптивная высота захода и выравнивание до 45° при DOCK в SCRIPT.
 * В [KBI.AutoDock] добавь MinApproachHeight=10 для бокового подлёта.
 * Если строки нет, действует 10 м. Выше ApproachHeight летим на своей
 * высоте до площадки. Прямо над портом можно снижаться с меньшей высоты.
 * 1.3.1 — при задержке ответа во время захода корабль тормозит и повторяет
 * продление брони через общий канал. При 8 с без ответа управление ручное.
 * LINK проверяет связь в момент запуска, не продлевая бронь.
 * 1.3.0 — отдельный расчёт массы на стоянке, крупные панели и подстраницы.
 * 1.2.0 — исправлены знаки команд гироскопам и порядок включения перехвата.
 * Увеличен шрифт, добавлена прокрутка длинных строк на LCD и в кабине.
 * 1.1.1 — подтверждение продления до движения, LINK, раздельное управление
 * наклоном и курсом в гравитации. Требуется Landing Control v1.0.1 на базе.
 * 1.1.0 — экраны кабины, диагностика вылета, подсказки при ошибках.
 * 1.0.0 — профили площадок, посадка, диспетчерская, взлёт и режим ИИ.
 *
 * КОРАБЛЬ. Ванильная малая или большая сетка. Все управляемые блоки должны
 * стоять на той же сетке, что программируемый блок [KBI] AutoDock.
 * Назови кабину или блок ДУ [KBI] Pilot, нижний разъём [KBI] Connecor Bottom.
 * Допустимы также [KBI] Connector Bottom и [KBI] Connector. Оставь одно
 * совпадение. Простое переименование не требует повторного SAVE_DOCK.
 * Отдельный квадратный или широкий экран [KBI] Dock LCD необязателен.
 * ЭКРАНЫ. Если управление через ДУ, назови отдельную кабину [KBI] Cockpit.
 * Иначе используются экраны самой кабины [KBI] Pilot. Имена поверхностей
 * менять не нужно. На стоянке запусти SCREENS для показа номеров на 10 с.
 * Меняй [KBI.Displays] в пользовательских данных программируемого блока.
 * Номера начинаются с 0. Если номер слишком велик, страница переходит на
 * последний экран. Одинаковые номера означают чередование страниц. -1
 * отключает страницу. При ошибке поверх всех назначенных страниц и
 * внешнего LCD выводятся причина и подсказка. Сначала устрани причину.
 * Для старой конфигурации можно дописать в [KBI.Displays] FontScale=1.3
 * и ScrollSpeed=55. PanelZoom=1.5 увеличивает показания ещё на 50%.
 * Эти значения действуют и без добавления строк. PanelZoom=1 — старый размер.
 * На стоянке масса рассчитывается по корпусу и инвентарям своей сетки,
 * с резервом 150 кг на занятое кресло. Для подрешёток и перевозимых сеток
 * укажи верхнюю оценку их общей массы вместе с кораблём в LaunchMassKg.
 * После взлёта используется измеренная физическая масса. Во время подготовки
 * не веди сварку, не меняй конфигурацию корабля и не загружай его.
 * CHECK повторяет проверку и показывает диагностику на 8 секунд.
 * На стоянке перед CHECK нажми WAKE.
 * Проценты АКБ и H2 — показания бортовых запасов, пустые баки сами по себе
 * не запрещают взлёт на других двигателях. Проверь топливо и питание сам.
 * Нужны гироскопы и тяга по шести направлениям. Не используй одновременно
 * другие автопилоты, скрипты тяги или рули на подрешётках. Отключи автозахват
 * опор. У разъёма должна быть возможность соединиться до касания корпусом.
 * При заметном раскачивании уменьши силу притяжения обоих коннекторов.
 *
 * БАЗА. Закрепи площадку неподвижно, разъём вверх. Назови [KBI] Pad HOME.
 * Для второго порта выбери другой код, например MINE. Поставь на базе
 * KBI_LandingControl.cs в отдельный программируемый блок. Включи антенны
 * с обеих сторон (вещание, радиус от 3500 м). Используй доверенную сеть.
 * Для автономной работы без брони укажи UseTower=false в данных корабля.
 *
 * ОБУЧЕНИЕ. Вручную соединись в желаемом направлении и выполни SAVE_DOCK.
 * Повтори на каждой площадке. Запоминаются положение корабельного разъёма,
 * ориентация кабины и номер порта базы. После перестройки или перемещения
 * площадки выполни SAVE_DOCK заново. Не копируй калибровку на другой корабль.
 *
 * КНОПКИ. Действие «Запустить» с аргументом:
 *   SAVE_DOCK     сохранить и выбрать подключённую площадку
 *   SELECT HOME   выбрать код, NEXT / PREV — сменить, LIST — список в терминале
 *   DOCK          посадка до 3 км, DOCK MINE — по коду
 *   UNDOCK        включить системы, проверить тягу, отстыковаться и взлететь
 *   ABORT         остановить автопилот, снять перехват, включить гасители
 *   PARK          повторить парковку после ручного соединения
 *   WAKE          вернуть питание и тягу для ручного вылета, без отцепления
 *   CHECK         проверить тягу без полёта (после стоянки сначала WAKE)
 *   LINK          проверить обе очереди связи без брони и управления кораблём
 *   SCREENS       временная нумерация экранов, повторное нажатие — выход
 * Не управляй кораблём вручную во время полёта. Пустое кресло допустимо.
 * Выход из кресла не считается командой отмены. При возврате управления
 * гасители должны удерживать корабль. Не отключай питание и код в полёте.
 *
 * ГИБРИД. FlightMode=HYBRID. На корабле отдельный [KBI] Flight (AI Flight)
 * и для каждого порта [KBI] Route HOME, [KBI] Route MINE ... (AI Recorder).
 * Запиши ОДНУ точку над соответствующим разъёмом на высоте ApproachHeight
 * в нужном направлении, без действий и повторения. Включи «Поведение ИИ»
 * у AI Flight, затем выключи сам блок до старта. При запуске скрипт включает
 * его и проигрывает маршрут. Заходи со стороны свободной трассы. Отключи
 * другие задачи и боевой ИИ. Снижение и взлёт всегда выполняет скрипт.
 *
 * ПЕРВЫЙ ТЕСТ. Сделай копию мира. Испытай пустой корабль с пилотом, начиная
 * над площадкой в свободном пространстве, проверь ABORT на панели кабины.
 * SCRIPT летит по прямым отрезкам без поиска препятствий. В HYBRID обход ИИ
 * только на подлёте. Высота считается от плоскости порта, не от рельефа.
 * До движения нужно подтверждение именно адресного продления брони.
 * На первый ответ отводится 5 с, на восстановление связи в полёте 60 с.
 * После выравнивания предел наклона 15°. LINK проверяй вне стыковки.
 * Бронь не гарантирует отсутствие людей и препятствий. Оставь место для
 * поворота корпуса и торможения. В HYBRID выравнивание идёт до включения ИИ.
 * На стоянке двигатели и гироскопы выключаются, АКБ заряжаются, водород
 * накапливается. Базе нужно питание для корабля. При взлёте фары и инструменты
 * остаются отключёнными, захват опор — вручную. Не отцепляйся через P.
 */
const string Defaults=@"[KBI.AutoDock]
; Рабочие настройки — в пользовательских данных, не в редакторе кода
FlightMode=SCRIPT
UseTower=true
; Включать одну корабельную антенну и её вещание, радиус не ниже 3500 м
AutoEnableAntenna=true
; Допустимый начальный наклон при DOCK в гравитации, градусы (0..180)
MaxInitialTilt=180
; Высоты от разъёма в метрах
ApproachHeight=35
; Минимум бокового подлёта в SCRIPT, от 1 м до ApproachHeight
MinApproachHeight=10
LaunchHeight=25
; Автоматическая скорость по массе, тяге и гравитации (манёвры x0.5..3)
AutoSpeed=true
; Ручной множитель только при AutoSpeed=false
SpeedMultiplier=1.5
; Высота точного снижения (4..30 м)
PrecisionHeight=5
; Скорости в м/с
CruiseSpeed=15
DescentSpeed=2
FinalSpeed=0.25
; Число повторных заходов после первой попытки
Retries=2
; Запас тяги относительно веса в процентах
LiftMargin=20
; Необязательно. Верхняя оценка массы полностью загруженного корабля, кг.
; 0 — авторасчёт. Положительное значение не может занизить расчётную массу.
LaunchMassKg=0
";
const string DisplayDefaults=@"[KBI.Displays]
; 0 — первый экран, -1 — отключить страницу
NavigationScreen=0
ShipStatusScreen=1
DiagnosticsScreen=2
; Секунды на одну страницу общего дисплея (1..300)
PageInterval=8
; Масштаб текста от 1 до 1.4 и скорость прокрутки от 15 до 150
FontScale=1.3
PanelZoom=1.5
ScrollSpeed=55
";
const string Section="KBI.AutoDock";
const string MotionDefaults=@"[KBI.Motion]
; Рабочая дальность 100..3000 м и потолок подлёта 5..120 м/с
MaxDistance=3000
MaxCruiseSpeed=120
ShortApproach=25
; Запас тормозного пути в процентах и время реакции в секундах
BrakingReserve=30
ReactionTime=0.65
";
const string KeyboardDefaults=@"[KBI.Keyboard]
Enabled=true
Modifier=alt
Dock=d
Undock=u
Abort=x
Prev=left
Next=right
ManualOverride=true
OverrideDelay=0.4
";
const string ModuleDefaults=@"[ControlModuleMod]
Input=alt d u x left right
Check=0
State=1
Hold=0
Repeat=0.03
Release=0
InMenus=false
Run=true
";
const double RadioRadius=3500;
double Range=3000,maxCruise=120,brakeReserve=1.3,reaction=0.65;
// Обмен между двумя программируемыми блоками через штатные антенны.
// Координаты — целые миллиметры, направления — миллионные доли.
// Формат одинаков для клиентов с разными языками игры.
const double LinkTimeout=60;
const string VersionNo="2.2.0", Wire="KBI.DOCK.1", PadPrefix="[KBI] Pad ";
const string DebugSection="KBI.Debug";
const string DebugDefaults=@"[KBI.Debug]
; Только офлайн, нужен Programmable Block DebugAPI
DebugDraw=false
ShowTrajectory=true
ShowLandingCorridor=true
ShowBrakingDistance=true
ShowVelocity=true
ShowTarget=true
; Дополнительные слои: допуск на высоте корабля, прогноз остановки,
; оси корабля и площадки, запрошенное ускорение (оранжевый)
ShowTolerance=false
ShowStopPoint=false
ShowAxes=false
ShowAcceleration=false
";
string Pack(Vector3D v,double scale=1000) {
    return (long)Math.Round(v.X*scale)+","+(long)Math.Round(v.Y*scale)+","+(long)Math.Round(v.Z*scale);
}
Color bg=new Color(5,15,27),card=new Color(14,35,53),ice=new Color(76,207,250),
    white=new Color(232,246,255),soft=new Color(147,182,203),gold=new Color(255,201,81),
    green=new Color(68,221,157),red=new Color(255,101,108);
MySpriteDrawFrame frame;
Vector2 origin;
float unit,width;
Vector2 V(double x,double y) { return new Vector2((float)x,(float)y); }
void Box(float x,float y,float w,float h,Color c) {
    frame.Add(new MySprite(SpriteType.TEXTURE,"SquareSimple",origin+V(x+w/2,y+h/2)*unit,V(w,h)*unit,c));
}
void Dot(float x,float y,float size,Color c) {
    frame.Add(new MySprite(SpriteType.TEXTURE,"Circle",origin+V(x,y)*unit,new Vector2(size*unit),c));
}
IMyTextSurface output;
float fontScale=1.3f,scrollSpeed=55,zoom=1.5f;
bool Large() { return fontScale*zoom>1.4f; }
StringBuilder measure=new StringBuilder();
float TextWidth(string s,float size) {
    measure.Clear(); measure.Append(s);
    return output.MeasureStringInPixels(measure,"Debug",size*fontScale*unit).X/unit;
}
// Прокрутка только внутри своей строки. На обоих концах делаем паузу.
void Text(string s,float x,float y,float size,Color c,TextAlignment a=TextAlignment.LEFT,float space=0) {
    if(string.IsNullOrEmpty(s)) return;
    float factor=size>2 ? 1 : fontScale*(y<85 ? 1 : zoom);
    if(space<=0) space=a==TextAlignment.CENTER ? 2*Math.Min(x,width-x)-34 :
        a==TextAlignment.RIGHT ? x-15 : width-x-15;
    float extra=size>2 ? 0 : TextWidth(s,size*factor/fontScale)-space;
    if(extra>0) {
        float left=a==TextAlignment.CENTER ? x-space/2 : a==TextAlignment.RIGHT ? x-space : x;
        double travel=extra/scrollSpeed;
        double t=(time-scrollStart)%(2*travel+3);
        double pos=Math.Min(travel,Math.Max(0,Math.Min(t-1.5,2*travel+3-t)));
        frame.Add(MySprite.CreateClipRect(new Rectangle((int)(origin.X+left*unit),0,
            Math.Max(1,(int)(space*unit)),(int)output.TextureSize.Y)));
        x=left-(float)pos*scrollSpeed; a=TextAlignment.LEFT;
    }
    var sprite=MySprite.CreateText(s,"Debug",c,size*factor*unit,a);
    sprite.Position=origin+V(x,y-14*size*(factor-1))*unit; frame.Add(sprite);
    if(extra>0) frame.Add(MySprite.CreateClearClipRect());
}
void Right(string s,float x,float y,float size,Color c,float space=0) {
    Text(s,x,y,size,c,TextAlignment.RIGHT,space);
}
void Begin(IMyTextSurface p,string title) {
    output=p;
    if(p.ContentType!=ContentType.SCRIPT) p.ContentType=ContentType.SCRIPT;
    if(!string.IsNullOrEmpty(p.Script)) p.Script="";
    if(p.ScriptBackgroundColor!=bg) p.ScriptBackgroundColor=bg;
    unit=Math.Min(p.SurfaceSize.X,p.SurfaceSize.Y)/512f;
    width=Math.Min(1024,p.SurfaceSize.X/unit);
    origin=(p.TextureSize-V(width,512)*unit)*0.5f;
    frame=p.DrawFrame();
    Box(0,0,width,39,card); Box(0,0,5,39,ice);
    Text("[KBI] KOTBUZ INDUSTRIES",16,7,0.64f,ice,TextAlignment.LEFT,width-142);
    Right("v"+VersionNo,width-16,7,0.6f,soft);
    Text(title,16,51,0.79f,white);
}

class Dock {
    public string name;
    public long id,plug,pilot;
    public Vector3D pos,normal,basePos,baseUp,forward,up;
}
List<Dock> known=new List<Dock>();
Dock dock;
IMyShipController seat;
IMyShipConnector plug;
IMyTextPanel lcd;
IMyFlightMovementBlock flight;
IMyPathRecorderBlock recorder;
IMyPathRecorderComponent path;
List<IMyThrust> jets=new List<IMyThrust>();
List<IMyGyro> gyros=new List<IMyGyro>();
List<IMyLandingGear> feet=new List<IMyLandingGear>();
List<IMyBatteryBlock> batteries=new List<IMyBatteryBlock>();
List<IMyGasTank> tanks=new List<IMyGasTank>();
List<IMyFunctionalBlock> tools=new List<IMyFunctionalBlock>();
enum Stage { Idle, Request, AI, Brake, Rise, Transit, Align, Descend, Retry, Prepare, Release, Launch, Level, Capture }
Stage phase;
string[] captions={"Ожидание","Запрос брони","Подлёт ИИ","Торможение","Набор высоты","Подлёт",
    "Центрирование","Снижение","Повторный заход","Подготовка","Расстыковка","Взлёт","Выравнивание","Гашение скорости"};
bool hybrid,tower,depart,granted,portNear,aiActive,alarm;
bool confirmed,probing;
bool relayRetry,waitingReply;
double tilt,maxInitialTilt;
double approach,launch,cruise,descent,final,margin,launchMass;
double minApproach,entryHeight;
double speedMultiplier,precisionHeight,nextAntennaCheck;
bool autoSpeed;
string alignReason="";
bool autoEnableAntenna;
double time,stageTime,drawTime,ping,ack,connectTime,lastTry,startTime,stable;
int retries,tries;
long station;
string session="",info="Проверка";
Vector3D fixedPoint;
double height,lateral,distance,speed,error;
double[] capacity=new double[6];
Vector3D[] axes=new Vector3D[6];
int[] jetAxis;
double mass,braking;
double failedKn,neededKn;
Vector3D gravity;
void Need(bool valid,string why) { if(!valid) throw new Exception(why); }
double Number(MyIni ini,string key,double lo,double hi) {
    double n=ini.Get(Section,key).ToDouble(double.NaN);
    Need(n>=lo && n<=hi,"Проверь "+key);
    return n;
}
double Motion(MyIni ini,string key,double fallback,double min,double max) {
    if(!ini.ContainsKey("KBI.Motion",key)) return fallback;
    double v=ini.Get("KBI.Motion",key).ToDouble(double.NaN);
    Need(v>=min && v<=max,"Проверь "+key);
    return v;
}
void Settings(bool linkOnly=false) {
    var ini=new MyIni();
    Need(ini.TryParse(Me.CustomData),"Ошибка Custom Data");
    autoEnableAntenna=true;
    if(ini.ContainsKey(Section,"AutoEnableAntenna"))
        Need(bool.TryParse(ini.Get(Section,"AutoEnableAntenna").ToString(),out autoEnableAntenna),
            "Проверь AutoEnableAntenna");
    if(linkOnly) return;
    Range=Motion(ini,"MaxDistance",3000,100,3000);
    shortApproach=Motion(ini,"ShortApproach",25,0,3000);
    maxCruise=Motion(ini,"MaxCruiseSpeed",120,5,120);
    brakeReserve=1+Motion(ini,"BrakingReserve",30,10,150)/100;
    reaction=Motion(ini,"ReactionTime",0.65,0.4,3);
    string mode=ini.Get(Section,"FlightMode").ToString().Trim().ToUpperInvariant();
    Need(mode=="HYBRID" || mode=="SCRIPT","Проверь FlightMode");
    hybrid=mode=="HYBRID";
    maxInitialTilt=ini.ContainsKey(Section,"MaxInitialTilt") ?
        Number(ini,"MaxInitialTilt",0,180) : 180;
    Need(bool.TryParse(ini.Get(Section,"UseTower").ToString(),out tower),"Проверь UseTower");
    approach=Number(ini,"ApproachHeight",10,200); launch=Number(ini,"LaunchHeight",5,200);
    minApproach=ini.ContainsKey(Section,"MinApproachHeight") ?
        Number(ini,"MinApproachHeight",1,approach) : 10;
    cruise=Number(ini,"CruiseSpeed",2,30); descent=Number(ini,"DescentSpeed",0.5,4);
    autoSpeed=true;
    if(ini.ContainsKey(Section,"AutoSpeed"))
        Need(bool.TryParse(ini.Get(Section,"AutoSpeed").ToString(),out autoSpeed),"Проверь AutoSpeed");
    speedMultiplier=autoSpeed ? 1 : ini.ContainsKey(Section,"SpeedMultiplier") ?
        Number(ini,"SpeedMultiplier",0.5,3) : 1.5;
    precisionHeight=ini.ContainsKey(Section,"PrecisionHeight") ?
        Number(ini,"PrecisionHeight",4,30) : 5;
    final=Number(ini,"FinalSpeed",0.08,0.5);
    retries=(int)Number(ini,"Retries",0,5);
    margin=1+Number(ini,"LiftMargin",5,100)/100;
    launchMass=Number(ini,"LaunchMassKg",0,1e10);
}
bool Local(IMyTerminalBlock b) { return b.CubeGrid==Me.CubeGrid; }
T Named<T>(string name) where T:class,IMyTerminalBlock {
    var list=new List<T>();
    GridTerminalSystem.GetBlocksOfType<T>(list,b=>Local(b) && b.CustomName=="[KBI] "+name);
    Need(list.Count<=1,"Дубликат "+name);
    return list.Count==0 ? null : list[0];
}
const string BottomName="[KBI] Connecor Bottom";
List<IMyShipConnector> connectors=new List<IMyShipConnector>();
void ScanPorts() {
    GridTerminalSystem.GetBlocksOfType<IMyShipConnector>(connectors,b=>Local(b));
    plug=null;
    foreach(var p in connectors) {
        string n=p.CustomName.Trim();
        if(n!=BottomName && n!="[KBI] Connector Bottom" && n!="[KBI] Connector") continue;
        if(plug!=null) { plug=null; throw new Exception("Два нижних разъёма"); }
        plug=p;
    }
}
void CheckOtherPorts() {
    foreach(var p in connectors) if(p!=plug && Local(p) && p.Status==MyShipConnectorStatus.Connected)
        throw new Exception("Подключён "+p.CustomName);
}
void Scan() {
    lcd=Named<IMyTextPanel>("Dock LCD");
    seat=Named<IMyShipController>("Pilot"); ScanPorts();
    Need(seat!=null && seat.CanControlShip && seat.IsWorking,"Проверь [KBI] Pilot");
    Need(plug!=null && plug.IsFunctional,"Проверь "+BottomName);
    flight=Named<IMyFlightMovementBlock>("Flight");
    GridTerminalSystem.GetBlocksOfType<IMyThrust>(jets,b=>Local(b));
    GridTerminalSystem.GetBlocksOfType<IMyGyro>(gyros,b=>Local(b));
    GridTerminalSystem.GetBlocksOfType<IMyLandingGear>(feet,b=>Local(b));
    GridTerminalSystem.GetBlocksOfType<IMyBatteryBlock>(batteries,b=>Local(b));
    GridTerminalSystem.GetBlocksOfType<IMyGasTank>(tanks,b=>Local(b) && b.BlockDefinition.SubtypeName.Contains("Hydrogen"));
    GridTerminalSystem.GetBlocksOfType<IMyFunctionalBlock>(tools,b=>Local(b) &&
        (b is IMyShipDrill || b is IMyShipWelder || b is IMyShipGrinder || b is IMyReflectorLight));
    jetAxis=new int[jets.Count];
}
bool Connected() { return plug!=null && plug.Status==MyShipConnectorStatus.Connected; }
bool Matched() {
    return Connected() && dock!=null && plug.OtherConnector!=null && plug.OtherConnector.EntityId==dock.id;
}
Dock Lookup(string name) { foreach(var p in known) if(p.name==name) return p; return null; }
Vector3D Unpack(string s,double scale=1000) {
    string[] f=s.Split(',');
    return new Vector3D(long.Parse(f[0])/scale,long.Parse(f[1])/scale,long.Parse(f[2])/scale);
}
Vector3D Unit(string s) { return Vector3D.Normalize(Unpack(s,1000000)); }
// При загрузке мира полёт прерывается. Запоминаем и активный сеанс,
// чтобы после перезапуска отправить FREE за прерванный манёвр.
List<string> releases=new List<string>();
double nextRelease;
string ReleaseKey() { return dock.id+"|"+dock.plug+"|"+session+"|"+station; }
public void Save() {
    string s="1|"+(dock==null?"":dock.name)+"|"+(phase!=Stage.Idle);
    foreach(string key in releases) s+="\n!"+key;
    if(phase!=Stage.Idle && tower && dock!=null && session!="") s+="\n!"+ReleaseKey();
    foreach(var p in known) s+="\n"+p.name+"|"+p.id+"|"+p.plug+"|"+p.pilot+"|"+Pack(p.pos)+"|"+
        Pack(p.normal,1000000)+"|"+Pack(p.basePos)+"|"+Pack(p.baseUp,1000000)+"|"+
        Pack(p.forward,1000000)+"|"+Pack(p.up,1000000);
    Storage=s;
}
bool Restore() {
    if(string.IsNullOrEmpty(Storage)) return false;
    string[] lines=Storage.Split('\n'),h=lines[0].Split('|');
    Need(h.Length==3 && h[0]=="1","Ошибка памяти");
    for(int i=1;i<lines.Length;i++) {
        if(lines[i].StartsWith("!")) { releases.Add(lines[i].Substring(1)); continue; }
        string[] f=lines[i].Split('|');
        known.Add(new Dock{name=f[0],id=long.Parse(f[1]),plug=long.Parse(f[2]),pilot=long.Parse(f[3]),
            pos=Unpack(f[4]),normal=Unit(f[5]),basePos=Unpack(f[6]),baseUp=Unit(f[7]),forward=Unit(f[8]),up=Unit(f[9])});
    }
    dock=Lookup(h[1]); return bool.Parse(h[2]);
}
void Learn() {
    Need(Connected() && plug.OtherConnector!=null,"Сначала соедини разъёмы");
    var other=plug.OtherConnector;
    Need(other.CustomName.StartsWith(PadPrefix),"Имя базы [KBI] Pad HOME");
    string name=other.CustomName.Substring(PadPrefix.Length).Trim().ToUpperInvariant();
    Need(name.Length>0 && name.Length<=16,"Длина кода 1..16");
    foreach(char c in name) Need("ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_".Contains(c.ToString()),"Код A-Z, 0-9, _");
    var m=seat.WorldMatrix; var b=other.WorldMatrix;
    Need(Vector3D.Dot(m.Up,b.Forward)>0.995 && Vector3D.Dot(plug.WorldMatrix.Forward,b.Forward)<-0.995,"Разъём должен быть снизу");
    Need(seat.GetShipSpeed()<0.2,"Площадка движется");
    var prev=Lookup(name);
    if(prev!=null) known.Remove(prev);
    dock=new Dock{name=name,id=other.EntityId,plug=plug.EntityId,pilot=seat.EntityId,
        pos=plug.GetPosition(),normal=b.Forward,basePos=other.GetPosition(),baseUp=b.Up,forward=m.Forward,up=m.Up};
    known.Add(dock); Save(); info="Сохранено "+name;
}
void Select(string name) {
    Dock choice=Lookup(name); Need(choice!=null,"Нет профиля "+name);
    dock=choice; Save(); info="Выбрано "+name;
}
public Program() {
    displayRequests=IGC.RegisterBroadcastListener(DisplayBus);
    Runtime.UpdateFrequency=UpdateFrequency.Update10;
    if(string.IsNullOrWhiteSpace(Me.CustomData)) Me.CustomData=Defaults;
    // Обновление с 1.0.0: не перезаписываем настройки полёта и профили портов.
    var config=new MyIni();
    if(config.TryParse(Me.CustomData) && !Me.CustomData.Contains("---")) {
        if(!config.ContainsSection("KBI.Displays"))
            Me.CustomData=Me.CustomData.TrimEnd()+"\n\n"+DisplayDefaults;
        if(!config.ContainsSection(DebugSection))
            Me.CustomData=Me.CustomData.TrimEnd()+"\n\n"+DebugDefaults;
        if(!config.ContainsSection("KBI.Motion")) Me.CustomData+="\n"+MotionDefaults;
        if(!config.ContainsSection("KBI.Keyboard")) Me.CustomData+="\n"+KeyboardDefaults;
        if(!config.ContainsSection("ControlModuleMod")) Me.CustomData+="\n"+ModuleDefaults;
    }
    try {
        bool interrupted=Restore();
        Scan();
        if(interrupted) { StopAI(); Neutral(); info="Полёт прерван"; alarm=true; Save(); }
        else info="Готово";
        Settings();
    } catch(Exception e) { info=e.Message; alarm=true; }
}
void Go(Stage next) { phase=next; stageTime=time; stable=0; }
double Age() { return time-stageTime; }
void Send(string action) {
    if((!tower && !probing) || dock==null || session=="") return;
    string msg=action+"|"+dock.id+"|"+dock.plug+"|"+session;
    // У диспетчера обе очереди ведут к одной проверке порта, корабля и сеанса.
    // После сбоя используем общий канал до конца манёвра.
    if(station!=0 && !relayRetry) IGC.SendUnicastMessage(station,Wire,msg);
    else IGC.SendBroadcastMessage(Wire,msg,TransmissionDistance.AntennaRelay);
}
// Повторяем освобождение даже после возврата к ручному управлению.
// Старый сеанс не может снять бронь нового захода того же корабля.
void FreePorts() {
    if(releases.Count==0 || time<nextRelease) return;
    nextRelease=time+3;
    var f=releases[0].Split('|');
    string msg="FREE|"+f[0]+"|"+f[1]+"|"+f[2];
    long address=long.Parse(f[3]);
    if(address!=0) IGC.SendUnicastMessage(address,Wire,msg);
    IGC.SendBroadcastMessage(Wire,msg,TransmissionDistance.AntennaRelay);
    if(releases.Count>1) { releases.Add(releases[0]); releases.RemoveAt(0); }
}
void Released(string[] f,long source) {
    if(f.Length!=7 || f[0]!="FREED") return;
    for(int i=releases.Count-1;i>=0;i--) {
        var k=releases[i].Split('|');
        if(k[0]!=f[1] || k[2]!=f[2] || (k[3]!="0" && k[3]!=source.ToString())) continue;
        releases.RemoveAt(i); nextRelease=0; Save();
    }
}
// Не трогаем антенны базы и других сеток даже при соединённых разъёмах.
// Сначала выбираем работающую передающую антенну, при равенстве — дальнюю.
List<IMyRadioAntenna> antennas=new List<IMyRadioAntenna>();
void EnsureAntenna() {
    if(!autoEnableAntenna) return;
    nextAntennaCheck=time+2;
    GridTerminalSystem.GetBlocksOfType<IMyRadioAntenna>(antennas,a=>Local(a) && a.IsFunctional);
    IMyRadioAntenna best=null;
    int rank=-1;
    foreach(var a in antennas) {
        int score=a.IsWorking ? (a.EnableBroadcasting && a.IsBroadcasting ? 3 : 2) : a.Enabled ? 1 : 0;
        if(score>rank || (score==rank && a.Radius>best.Radius)) { best=a; rank=score; }
    }
    if(best==null) return;
    if(!best.Enabled) best.Enabled=true;
    if(best.Radius<RadioRadius) best.Radius=(float)RadioRadius;
    if(!best.EnableBroadcasting) best.EnableBroadcasting=true;
}
// Проверка без перехвата, в том числе при выключенном UseTower.
void Probe() {
    Need(dock!=null,"Сначала SAVE_DOCK");
    session=DateTime.UtcNow.Ticks.ToString(); station=0;
    relayRetry=waitingReply=false;
    probing=true; ping=ack=time; info="Проверка связи";
}
string NoReply() {
    GridTerminalSystem.GetBlocksOfType<IMyRadioAntenna>(antennas,b=>Local(b));
    // Состояние антенны в конце ожидания не объясняет всю историю обмена.
    bool working=false,enabled=false,live=false;
    foreach(var a in antennas) {
        if(!a.IsWorking) continue;
        working=true;
        if(!a.EnableBroadcasting) continue;
        enabled=true;
        if(a.IsBroadcasting) live=true;
    }
    if(antennas.Count==0) return "Антенна не найдена";
    if(!working) return "Антенна не работает";
    if(!enabled) return "Вещание отключено";
    if(!live) return "Нет передачи антенны";
    return station==0?"Нет ответа от базы":confirmed?"Обрыв связи на "+LinkTimeout+" с":"Нет адресного ответа";
}
void Radio() {
    if(!tower && !probing) { granted=confirmed=true; return; }
    if(confirmed && time-ack>=LinkTimeout) throw new Exception(NoReply());
    if(autoEnableAntenna && time-ack>=1.8 && time>=nextAntennaCheck) EnsureAntenna();
    if(confirmed && !relayRetry && time-ack>=1.8) {
        relayRetry=true; ping=time;
    }
    if(time>=ping) {
        string action=probing ? (station==0?"PING":"DIRECT") :
            (depart?"OUT":"IN")+(granted?"2":"");
        Send(action); ping=time+(phase==Stage.Descend || waitingReply?0.35:1);
    }
    int budget=12;
    while(IGC.UnicastListener.HasPendingMessage && budget-->0) {
        var msg=IGC.UnicastListener.AcceptMessage();
        if(msg.Tag!=Wire || !(msg.Data is string)) continue;
        var f=((string)msg.Data).Split('|');
        if(f[0]=="FREED") { Released(f,msg.Source); continue; }
        if(station!=0 && station!=msg.Source) continue;
        if(f.Length!=7 || f[1]!=dock.id.ToString() || f[2]!=session) continue;
        if(probing) {
            if(f[0]=="PONG" && station==0) {
                station=msg.Source; ping=ack=time; info="Проверка адресной связи";
            } else if(f[0]=="LINKED" && station!=0) {
                probing=false; info="Связь в обе стороны ОК";
                session=""; station=0; return;
            }
            continue;
        }
        Need(f[0]=="OK" || f[0]=="HELD","Порт занят или недоступен");
        Need(Vector3D.Distance(Unpack(f[3]),dock.basePos)<0.12 &&
            Vector3D.Dot(Unit(f[4]),dock.normal)>0.9999 && Vector3D.Dot(Unit(f[5]),dock.baseUp)>0.9999,
            "Площадка сместилась");
        if(!granted) ping=time;
        if(f[0]=="HELD" && granted) confirmed=true;
        station=msg.Source; ack=time; granted=true; portNear=f[6]=="1";
    }
    // База хранит бронь до FREE. Для движения всё равно нужен свежий ответ.
    waitingReply=confirmed && time-ack>=1.8;
    if(!confirmed && time-ack>=5) throw new Exception(NoReply());
}

// Автопилот работает только с блоками этого корабля. Подключённая база
// и её аккумуляторы не попадают в списки даже во время парковки.
void Neutral() {
    foreach(var t in jets) t.ThrustOverridePercentage=0;
    foreach(var g in gyros) {
        if(g.GyroOverride) g.Pitch=g.Yaw=g.Roll=0;
        g.GyroOverride=false;
    }
    if(seat!=null) seat.DampenersOverride=true;
}
void Service(bool parking) {
    if(parking) Need(Matched(),"Не тот порт");
    Neutral();
    foreach(var b in batteries) b.ChargeMode=parking?ChargeMode.Recharge:ChargeMode.Auto;
    foreach(var b in tanks) b.Stockpile=parking;
    foreach(var b in tools) b.Enabled=false;
    foreach(var t in jets) t.Enabled=!parking;
    foreach(var g in gyros) g.Enabled=!parking;
    foreach(var f in feet) {
        f.AutoLock=false;
        if(parking && !f.IsLocked) f.Lock();
    }
}
void StopAI() {
    if(flight!=null) flight.Enabled=false;
    if(path!=null && path.IsPlaying) path.StopPlay();
    aiActive=false;
}
void StartAI() {
    Need(flight!=null && flight.IsFunctional,"Нет [KBI] Flight");
    recorder=Named<IMyPathRecorderBlock>("Route "+dock.name);
    Need(recorder!=null && recorder.IsFunctional,"Нет Route "+dock.name);
    Need(recorder.Components.TryGet(out path) && !path.IsRecording,"Проверь AI Recorder");
    Neutral(); aiActive=true; flight.Enabled=true; recorder.Enabled=true;
    flight.SpeedLimit=(float)AILimit(); flight.CollisionAvoidance=true; flight.PrecisionMode=true;
    flight.AlignToPGravity=gravity.Length()>0.05;
    // В некоторых версиях поведение включается только через терминал.
    var action=flight.GetActionWithName("ActivateBehavior_On");
    if(action!=null) action.Apply(flight);
    path.RepeatPath=false; path.Play();
    Go(Stage.AI);
}
// Локальная передача управления. Право на перелёт продлевается только
// работающим ПБ Navigation. На взлёте и при посадке управляет AutoDock.
long navId;
string navToken="",navHome="";
double navUntil;
bool navFlying,navV2;
double navMargin;
double FlightMargin(){return navId!=0&&navV2?Math.Max(margin,navMargin):margin;}
void NavReply(string status) {
    if(navId!=0) IGC.SendUnicastMessage(navId,"KBI.NAV.LOCAL.1",navToken+"|"+status);
}
void NavDrop(string reason) {
    NavReply("STOP|"+reason); navToken=""; navFlying=false; navId=0;
}
void NavCommand(string cmd) {
    var a=cmd.Split(' ');
    if(a.Length<3) return;
    // Запрос без включения двигателей и без захвата управления.
    if(a[1]=="CHECK") {
        var reader=Named<IMyProgrammableBlock>("Navigation");
        if(reader==null)return;
        string result="Занят AutoDock";
        if(navId==0 && phase==Stage.Idle) {
            try {
                Scan(); Settings(); CheckOtherPorts();
                Need(plug.IsWorking,"Проверь разъём");
                result="OK|"+(Connected()?(long)LocalMass():0);
            } catch(Exception e){result=e.Message.Replace('|',' ');}
        }
        IGC.SendUnicastMessage(reader.EntityId,"KBI.NAV.LOCAL.1",a[2]+"|CHECK|"+result);
        return;
    }
    if(a[1]=="START") {
        if(navId!=0 || phase!=Stage.Idle || (a.Length!=4 && a.Length!=5)) return;
        var client=Named<IMyProgrammableBlock>("Navigation");
        Need(client!=null,"Нет [KBI] Navigation");
        navId=client.EntityId; navToken=a[2]; navUntil=time+3; probing=false;
        alarm=false; failedKn=neededKn=0;
        Scan(); Settings(); CheckOtherPorts();
        navV2=a.Length==5;
        navMargin=navV2?1+int.Parse(a[4])/100.0:1;
        Need(plug.IsWorking,"Проверь разъём");
        Need(a[3]!="~"||!Connected(),"HOLD только в полёте");
        navHome=a[3]=="~"?"-":a[3];
        Dock target=navHome=="-"?null:Lookup(navHome);
        Need(navHome=="-" || target!=null,"Нет профиля "+navHome);
        if(target!=null) NavReply("BASE|"+Pack(target.pos)+"|"+(int)Range);
        if(Connected()) {
            Need(target==null || plug.OtherConnector.EntityId!=target.id,"Уже на базе");
            foreach(var p in known) if(p.id==plug.OtherConnector.EntityId) { Select(p.name); break; }
            EnsureAntenna(); Start(true); NavReply("WAIT");
        } else {
            StopAI(); Neutral(); navFlying=true; NavReply("FLY");
        }
        return;
    }
    if(navId==0 || navToken!=a[2]) return;
    if(a[1]=="STOP") { End("Ручное управление",false); return; }
    navUntil=time+3;
    if(a[1]=="PING") { NavReply(navFlying?"FLY":depart?"WAIT":"LAND"); return; }
    if(a[1]=="LAND" && navFlying && navHome!="-") {
        Neutral(); Scan(); Settings(); Select(navHome); EnsureAntenna(); Start(false);
        NavReply("LAND"); navFlying=false;
        if(!navV2){navId=0;navToken="";}
    }
}
void End(string text,bool failed,bool launched=false) {
    if(navId!=0) {
        if(!failed && phase==Stage.Launch && launched) {
            navFlying=true; NavReply("FLY");
        } else {
            if(!failed && text=="Стыковка завершена") NavReply("DONE");
            NavDrop(text);
        }
    }
    moveHeld=0;
    // Даже если первый ответ не дошёл, база могла успеть выделить порт.
    if(phase!=Stage.Idle && tower && dock!=null && session!="") {
        releases.Add(ReleaseKey()); nextRelease=0;
    }
    if(aiActive) StopAI();
    Neutral();
    Go(Stage.Idle); Runtime.UpdateFrequency=UpdateFrequency.Update10;
    info=text; alarm=failed;
    Save();
    relayRetry=waitingReply=false;
    session=""; granted=confirmed=false; portNear=false; station=0;
}
void Start(bool outbound) {
    CheckOtherPorts();
    Need(dock!=null,"Сначала SAVE_DOCK");
    Need(dock.plug==plug.EntityId && dock.pilot==seat.EntityId,"Повтори SAVE_DOCK");
    Need(outbound ? Matched() : !Connected(),outbound?"Выбери текущий порт":"Уже пристыкован");
    Need(!Me.CubeGrid.IsStatic,"Корабль закреплён");
    if(outbound) {
        Need(Vector3D.Distance(plug.GetPosition(),dock.pos)<0.4 &&
            Vector3D.Dot(seat.WorldMatrix.Forward,dock.forward)>0.995 &&
            Vector3D.Dot(seat.WorldMatrix.Up,dock.up)>0.995,"Повтори SAVE_DOCK");
    }
    Need(plug.IsWorking && seat.ControlThrusters,"Проверь кабину и разъём");
    Need(Vector3D.Distance(plug.GetPosition(),dock.pos)<=Range,"Площадка дальше "+Range+" м");
    if(outbound) Need(seat.GetShipSpeed()<=0.25,"Сначала затормози");
    Vector3D g=seat.GetNaturalGravity();
    double initialTilt=0;
    if(g.Length()>0.05) {
        Need(Vector3D.Dot(-Vector3D.Normalize(g),dock.normal)>0.98,"Площадка не горизонтальна");
        double vertical=Vector3D.Dot(-Vector3D.Normalize(g),seat.WorldMatrix.Up);
        if(outbound) Need(vertical>0.985,"Выровняй корабль");
        else {
            initialTilt=TiltDegrees(vertical);
            CheckInitialTilt(initialTilt);
        }
    }
    if(!outbound) {
        foreach(var f in feet) Need(!f.IsLocked,"Освободи опоры");
        CheckDrive(false);
        if(initialTilt>5) PlanLevel();
        CheckEntry();
    }
    entryHeight=approach;
    depart=outbound; tries=0; turnSign=0; granted=confirmed=portNear=false; station=0;
    session=DateTime.UtcNow.Ticks.ToString(); ping=ack=startTime=time;
    alarm=false; info=""; StopAI(); Neutral();
    foreach(var f in feet) f.AutoLock=false;
    Go(Stage.Request); Runtime.UpdateFrequency=UpdateFrequency.Update1; Save();
}
void Command(string cmd) {
    if(navId!=0 && time>navUntil) { End("Нет ответа Navigation",true); return; }
    if(cmd.StartsWith("NAV ")) { NavCommand(cmd); return; }
    if(cmd=="") return;
    if(navId!=0 && cmd=="PAUSE"){End("Пауза Navigation",false);return;}
    if(navId!=0 && cmd=="ABORT") NavReply("CANCEL");
    if(navId!=0 && cmd!="ABORT") { Echo("Активна навигация / ABORT"); return; }
    probing=false;
    if(cmd=="ABORT") { End("Ручное управление",false); return; }
    if(phase!=Stage.Idle) { Echo("Для отмены: ABORT"); return; }
    alarm=false; failedKn=neededKn=0; Scan();
    if(cmd=="LINK") { Settings(true); EnsureAntenna(); Probe(); return; }
    if(cmd=="SAVE_DOCK") { Learn(); return; }
    if(cmd=="WAKE") { Service(false); info="Системы включены"; return; }
    if(cmd=="PARK") { Service(true); info="Стоянка"; return; }
    if(cmd=="LIST") { info="Площадок "+known.Count; return; }
    if(cmd=="NEXT" || cmd=="PREV") {
        Need(known.Count>0,"Сначала SAVE_DOCK");
        int i=known.IndexOf(dock);
        Select(known[(i<0?(cmd=="NEXT"?0:known.Count-1):(i+known.Count+(cmd=="NEXT"?1:-1))%known.Count)].name); return;
    }
    if(cmd.StartsWith("SELECT ")) { Select(cmd.Substring(7).Trim()); return; }
    Settings();
    if(cmd=="CHECK") {
        CheckDrive(Connected()); info="Тяга есть: "+Math.Round(mass)+" кг"; return;
    }
    if(cmd.StartsWith("DOCK ")) { Select(cmd.Substring(5).Trim()); cmd="DOCK"; }
    Need(cmd=="DOCK" || cmd=="UNDOCK","Неизвестная команда");
    EnsureAntenna();
    Start(cmd=="UNDOCK");
}

// При стыковке CalculateShipMass может включать связанные сетки базы.
// Проверяем ячейки только своей сетки, включая броню. Для многоклеточного
// блока учитываем ровно одну ячейку — его собственную Position.
Vector3I corner,edge,cell;
bool weighing;
double hull,partialHull,nextWeigh;
double unlockUntil,detachedAt;
List<IMyCubeBlock> payload=new List<IMyCubeBlock>();
void BeginWeigh() {
    corner=Me.CubeGrid.Min; edge=Me.CubeGrid.Max; cell=corner;
    partialHull=0; weighing=true; payload.Clear();
}
void WeighStep() {
    int left=450;
    while(weighing && left-->0 && Runtime.CurrentInstructionCount<Runtime.MaxInstructionCount*0.35) {
        var slim=Me.CubeGrid.GetCubeBlock(cell);
        if(slim!=null && slim.Position==cell) {
            partialHull+=slim.Mass;
            var b=slim.FatBlock;
            if(b!=null && (b.HasInventory || b is IMyShipController)) payload.Add(b);
        }
        if(++cell.X<=edge.X) continue;
        cell.X=corner.X;
        if(++cell.Y<=edge.Y) continue;
        cell.Y=corner.Y;
        if(++cell.Z<=edge.Z) continue;
        hull=partialHull; weighing=false; nextWeigh=time+20;
    }
}
double LocalMass() {
    if(weighing || hull<=0) return 0;
    double kg=hull;
    // Перечитываем груз непосредственно перед расцеплением.
    foreach(var b in payload) {
        for(int i=0;i<b.InventoryCount;i++) kg+=(double)b.GetInventory(i).CurrentMass;
        var pilot=b as IMyShipController;
        if(pilot!=null && pilot.IsUnderControl) kg+=150;
    }
    return Math.Max(kg,launchMass);
}
// Силы рассчитываются в Ньютонах. Учитываем реальную эффективную тягу
// в текущей атмосфере и распределяем её по шести осям кабины.
void CheckDrive(bool attached) {
    var m=seat.WorldMatrix;
    axes[0]=m.Right; axes[1]=m.Left; axes[2]=m.Up; axes[3]=m.Down; axes[4]=m.Forward; axes[5]=m.Backward;
    gravity=seat.GetNaturalGravity();
    mass=attached ? LocalMass() : seat.CalculateShipMass().PhysicalMass;
    if(attached) Need(mass>0,"Идёт расчёт массы");
    Need(mass>0,"Не определена масса");
    int count=0;
    foreach(var g in gyros) if(g.IsWorking && Local(g) && g.GyroPower>0) count++;
    Need(count>0,"Нет исправного гироскопа");
    for(int i=0;i<6;i++) capacity[i]=0;
    for(int j=0;j<jets.Count;j++) {
        var t=jets[j]; jetAxis[j]=-1;
        if(!t.IsWorking || !Local(t) || t.MaxEffectiveThrust<=0) continue;
        for(int i=0;i<6;i++) if(Vector3D.Dot(t.WorldMatrix.Backward,axes[i])>0.999) {
            jetAxis[j]=i; capacity[i]+=t.MaxEffectiveThrust; break;
        }
    }
    double weakest=double.MaxValue;
    for(int i=0;i<6;i++) {
        double needed=Math.Max(0,-Vector3D.Dot(gravity,axes[i]));
        double free=capacity[i]/mass-needed;
        if(!(free>0.15 && free>=needed*(FlightMargin()-1))) {
            failedKn=capacity[i]/1000;
            neededKn=mass*Math.Max(needed+0.15,needed*FlightMargin())/1000;
            throw new Exception("Не хватает тяги: "+AxisName(i));
        }
        weakest=Math.Min(weakest,free);
    }
    // Слабейшая ось нужна для поворота, когда направление тяги меняется.
    braking=weakest/brakeReserve;
    if(autoSpeed) speedMultiplier=AutoFactor(Available(dock==null?m.Up:dock.normal));
}
double AutoFactor(double acceleration) {
    // При одинаковом тормозном пути скорость растёт как корень из ускорения.
    // Опорный запас по нормали площадки 3 м/с² соответствует множителю 1.
    return Math.Max(0.5,Math.Min(3,Math.Sqrt(acceleration/3)));
}
// Для ускорения a вдоль u двигатели должны создать a*u - gravity.
// Проверяем каждую ось отдельно. CheckDrive уже проверил зависание.
double Available(Vector3D direction) {
    double len=direction.Length();
    if(len<0.000001) return braking;
    var u=direction/len;
    double a=double.MaxValue;
    for(int i=0;i<6;i++) {
        double projection=Vector3D.Dot(u,axes[i]);
        if(projection>0.000001)
            a=Math.Min(a,(capacity[i]/mass+Vector3D.Dot(gravity,axes[i]))/projection);
    }
    return a*0.95;
}
// Путь за время реакции плюс торможение с запасом. SafeSpeed решает
// то же уравнение в обратную сторону для оставшегося расстояния.
double StopLength(double v,double a) { return v*reaction+brakeReserve*v*v/(2*a); }
double SafeSpeed(double d,double a) {
    double decel=a/brakeReserve, t=decel*reaction;
    return Math.Sqrt(t*t+2*decel*Math.Max(0,d))-t;
}
double CruiseLimit() { return autoSpeed ? maxCruise : Math.Min(maxCruise,cruise*speedMultiplier); }
double AILimit() {
    var d=dock.pos+dock.normal*approach-plug.GetPosition();
    return Math.Max(1,Math.Min(CruiseLimit(),SafeSpeed(d.Length()-Math.Max(4,approach*0.15),Available(-d))));
}
// Проверяем дважды, поскольку до подтверждения брони корабль ещё движется.
void CheckEntry() {
    var v=seat.GetShipVelocities().LinearVelocity;
    double s=v.Length();
    if(s<=10) return;
    var offset=plug.GetPosition()-dock.pos;
    double stop=StopLength(s,Available(-v));
    var end=offset+v*(stop/s);
    Need(stop+2<offset.Length(),"Мало пути для торможения: "+Math.Ceiling(stop+2)+" м");
    Need(Math.Min(Along(offset),Along(end))>=2,"Мало высоты для торможения");
    Need(end.Length()<=Range+10,"Торможение за зоной захода");
}
// Сразу продолжаем прямой заход только при совпадении курса и ориентации.
bool JoinTransit() {
    if(hybrid || height<minApproach || lateral<2) return false;
    var v=seat.GetShipVelocities();
    var m=seat.WorldMatrix;
    var pathDir=Vector3D.Normalize(Flat(dock.pos-plug.GetPosition()));
    double forward=Vector3D.Dot(v.LinearVelocity,pathDir);
    if(forward<=0 || (v.LinearVelocity-pathDir*forward).Length()>0.5 ||
       v.AngularVelocity.Length()>0.04 || Vector3D.Dot(m.Up,dock.up)<0.99995 ||
       Vector3D.Dot(m.Forward,legForward)<0.99995 ||
       StopLength(forward,Available(-pathDir))+1>=lateral) return false;
    entryHeight=Math.Min(approach,height);
    fixedPoint=dock.pos+dock.normal*height;
    Go(Stage.Transit);
    return true;
}
string AxisName(int i) {
    return i==0?"вправо":i==1?"влево":i==2?"вверх":i==3?"вниз":i==4?"вперёд":"назад";
}
Vector3D Clamp(Vector3D v,double max) {
    double n=v.Length(); return n>max ? v*(max/n) : v;
}
double Along(Vector3D v) { return Vector3D.Dot(v,dock.normal); }
Vector3D Flat(Vector3D v) { return v-dock.normal*Along(v); }
void Measure() {
    Vector3D offset=plug.GetPosition()-dock.pos;
    distance=offset.Length(); height=Along(offset); lateral=Flat(offset).Length();
    speed=seat.GetShipSpeed();
}
// В гравитации выравниваем верх корабля независимо от курса. При развороте
// на 180 градусов не меняем направление из-за небольшого шума у границы.
double turnSign,shortApproach=25;
Vector3D legForward;
void SetCourse() {
    var d=dock.pos-plug.GetPosition();
    var flat=d-dock.up*Vector3D.Dot(d,dock.up);
    legForward=!hybrid && flat.Length()>Math.Max(1,shortApproach)?Vector3D.Normalize(flat):dock.forward;
}
Vector3D Course() {
    return phase==Stage.Brake || phase==Stage.Rise || phase==Stage.Transit ? legForward:dock.forward;
}
void Orient() {
    Vector3D turn;
    // При вертикальном носе проекция курса на горизонт равна нулю.
    // До выравнивания управляем только наклоном, без вычисления курса.
    if(phase==Stage.Level) turn=PlanLevel();
    else if(gravity.Length()>0.05) {
        var m=seat.WorldMatrix;
        Vector3D up=dock.up;
        Vector3D level=Vector3D.Cross(m.Up,up);
        Vector3D forward=Vector3D.Normalize(m.Forward-up*Vector3D.Dot(m.Forward,up));
        double yaw=Math.Atan2(Vector3D.Dot(Vector3D.Cross(forward,Course()),up),
            Vector3D.Dot(forward,Course()));
        if(Math.Abs(yaw)>3.05 && turnSign!=0) yaw=turnSign*Math.Abs(yaw);
        else turnSign=Math.Sign(yaw);
        error=Math.Max(level.Length(),Math.Abs(yaw));
        double yawLimit=0.32*(phase==Stage.Brake ? speedMultiplier : 1);
        double rate=level.Length()>0.06 ? 0 : Math.Max(-yawLimit,Math.Min(yawLimit,yaw*1.1));
        turn=Clamp(level*1.35,0.2)+up*rate;
    } else turn=SpaceTurn();
    foreach(var g in gyros) if(g.IsWorking && Local(g)) {
        // API переводит настройки гироскопа в угловую скорость с обратным
        // знаком. При выключенном перехвате игра игнорирует запись осей.
        var local=Vector3D.TransformNormal(-turn,MatrixD.Transpose(g.WorldMatrix));
        if(!g.GyroOverride) g.GyroOverride=true;
        g.Pitch=(float)local.X; g.Yaw=(float)local.Y; g.Roll=(float)local.Z;
    }
}
Vector3D SpaceTurn() {
    QuaternionD target=QuaternionD.CreateFromRotationMatrix(MatrixD.CreateWorld(Vector3D.Zero,Course(),dock.up));
    QuaternionD current=QuaternionD.CreateFromRotationMatrix(seat.WorldMatrix);
    QuaternionD q=target*QuaternionD.Conjugate(current);
    Vector3D axis=new Vector3D(q.X,q.Y,q.Z);
    error=2*Math.Atan2(axis.Length(),Math.Abs(q.W));
    if(axis.Length()<1e-8) return Vector3D.Zero;
    axis=Vector3D.Normalize(axis);
    // В космосе ускоряем только разворот вокруг вертикали площадки.
    double limit=0.65;
    if(phase==Stage.Brake && Math.Abs(Vector3D.Dot(axis,dock.up))>0.999)
        limit*=speedMultiplier;
    return axis*(q.W<0?-1:1)*Math.Min(limit,error*1.6);
}
// Возвращаемся к штатному снижению заранее. Запас пути на реакцию
// регулятора зависит от текущей скорости. Учитываем тягу вверх за вычетом гравитации.
double DescentLimit() {
    double fast=descent*speedMultiplier;
    double normal=Math.Min(Math.Min(descent,fast),final+(precisionHeight-0.8)*0.43);
    // Небольшой запас на запаздывание двигателей при переходе с ускоренного спуска.
    if(fast>normal) normal=Math.Max(Math.Min(final,normal),normal*0.98);
    if(height<=precisionHeight) return Math.Min(normal,final+Math.Max(0,height-0.8)*0.43);
    double room=Math.Max(0,height-precisionHeight-speed*Math.Max(1.65,reaction));
    return Math.Min(fast,Math.Sqrt(normal*normal+2*Available(dock.normal)*room/brakeReserve));
}
// Выше зоны точной посадки допускаем небольшую боковую коррекцию на ходу.
// Допуски плавно сужаются до прежних значений у PrecisionHeight.
double ApproachRoom() {
    return Math.Max(0,Math.Min(1,(height-precisionHeight)/5));
}
string AlignmentBlock(double sideSpeed) {
    double room=ApproachRoom();
    if(lateral>0.16+0.44*room) return "Смещение";
    if(error>0.035+0.035*room) return "Поворот";
    if(sideSpeed>0.18+0.52*room) return "Боковая скорость";
    return "";
}
double SideSpeed() {
    // Учитываем смещение разъёма относительно центра масс при повороте.
    var v=seat.GetShipVelocities();
    return Flat(v.LinearVelocity+Vector3D.Cross(v.AngularVelocity,
        plug.GetPosition()-seat.CenterOfMass)).Length();
}
void GuideDown() {
    double goal=alignReason=="" ? 0 : Math.Max(0,height);
    Fly(dock.pos+dock.normal*goal,DescentLimit());
}
// Заданная скорость ограничена тормозным путём и уменьшается у цели.
// Компенсируем движение смещённого разъёма при вращении корпуса.
void Fly(Vector3D point,double limit,bool hold=false) {
    Vector3D diff=point-plug.GetPosition();
    var velocity=seat.GetShipVelocities();
    limit=Math.Min(limit,maxCruise);
    double cap=Math.Min(limit,SafeSpeed(diff.Length(),Available(-diff)));
    // Тормозной путь считаем по полной дистанции, а для задания скорости
    // ограничиваем вертикальную составляющую, сохраняя боковую коррекцию.
    if(!hold && phase==Stage.Descend)
        diff=Flat(diff)+dock.normal*Math.Max(-cap/0.85,Along(diff));
    var desired=hold ? Vector3D.Zero : Clamp(diff*0.85,cap);
    var tip=Vector3D.Cross(velocity.AngularVelocity,plug.GetPosition()-seat.CenterOfMass);
    if(!hold && error<0.12) desired-=Clamp(tip,0.6);
    // На быстром подлёте регулятор должен успевать за снижением лимита.
    // При захвате и зависании оставляем плавную реакцию.
    double gain=phase==Stage.Transit && !hold ? 4 : 1.8;
    var demand=(desired-velocity.LinearVelocity)*gain;
    var accel=Clamp(demand,Available(demand));
    Vector3D force=(accel-gravity)*mass;
    // Передаём в визуализацию уже рассчитанные значения без повторного управления.
    debugFlying=true; debugHold=hold; debugGoal=point; debugAccel=accel; debugLimit=limit;
    seat.DampenersOverride=false;
    for(int j=0;j<jets.Count;j++) {
        int i=jetAxis[j];
        double share=i<0 ? 0 : Vector3D.Dot(force,axes[i])/capacity[i];
        jets[j].ThrustOverridePercentage=(float)Math.Max(0,Math.Min(1,share));
    }
}

double tick;
bool Held(bool condition,double seconds) {
    stable=condition ? stable+tick : 0;
    return stable>=seconds;
}
void ParkAfterContact() {
    Neutral();
    Need(Matched(),"Проверь чужой разъём");
    Service(true);
    End("Стыковка завершена",false);
}
void Retry() {
    Need(tries<retries,"Нет захвата. Управляй");
    entryHeight=Math.Max(entryHeight,minApproach);
    tries++; Go(Stage.Retry);
}
double TiltDegrees(double cosine) {
    return Math.Acos(Math.Min(1,Math.Max(-1,cosine)))*180/Math.PI;
}
void CheckInitialTilt(double degrees) {
    Need(degrees<=maxInitialTilt+0.00001,"Наклон выше "+maxInitialTilt+"°");
}
// Проекция вращающейся оси тяги на вертикаль равна c+a*cos(t)+b*sin(t).
// Сравниваем оба конца дуги и внутренний максимум, включая положение на боку.
double PeakLift(Vector3D jet,Vector3D axis,Vector3D up,double angle) {
    double c=Vector3D.Dot(axis,jet)*Vector3D.Dot(axis,up);
    double a=Vector3D.Dot(jet,up)-c;
    double b=Vector3D.Dot(Vector3D.Cross(axis,jet),up);
    double peak=Math.Max(a,a*Math.Cos(angle)+b*Math.Sin(angle));
    double t=Math.Atan2(b,a);
    if(t>0 && t<angle) peak=Math.Sqrt(a*a+b*b);
    return Math.Max(0,Math.Min(1,c+peak));
}
Vector3D PlanLevel() {
    double g=gravity.Length();
    if(g<=0.05) return Vector3D.Zero;
    Vector3D up=-gravity/g;
    Vector3D axis=Vector3D.Cross(axes[2],up);
    double angle=Math.Atan2(axis.Length(),Vector3D.Dot(axes[2],up));
    if(angle<1e-7) return Vector3D.Zero;
    if(axis.Length()<1e-7) {
        // Ровно вверх дном: выбираем две сильнейшие взаимно перпендикулярные
        // боковые тяги. В середине переворота они вместе удерживают вес.
        int x=capacity[0]>=capacity[1]?0:1, z=capacity[4]>=capacity[5]?4:5;
        Vector3D side=Vector3D.Normalize(axes[x]*capacity[x]+axes[z]*capacity[z]);
        axis=Vector3D.Cross(side,up);
    }
    axis=Vector3D.Normalize(axis);
    for(int i=0;i<6;i++) {
        double need=g*PeakLift(axes[i],axis,up,angle);
        double required=mass*Math.Max(need+0.15,need*FlightMargin());
        if(capacity[i]<required) {
            neededKn=required/1000; failedKn=capacity[i]/1000;
            throw new Exception("Поворот: мало тяги "+AxisName(i));
        }
        braking=Math.Min(braking,(capacity[i]/mass-need)/brakeReserve);
    }
    CheckLevelRoom();
    return axis*Math.Min(0.2,angle*1.35);
}
void BeginApproach() {
    SetCourse();
    if(hybrid && lateral>Math.Max(12,approach*0.4)) StartAI();
    else Go(Stage.Brake);
}
// Оцениваем место для поворота вокруг центра масс по восьми углам сетки.
// Высота относительно площадки не учитывает рельеф на пути.
void CheckLevelRoom() {
    var grid=Me.CubeGrid;
    var lo=grid.Min; var hi=grid.Max; var center=seat.CenterOfMass;
    double radius=0;
    for(int i=0;i<8;i++) {
        var cell=new Vector3I((i&1)==0?lo.X:hi.X,(i&2)==0?lo.Y:hi.Y,(i&4)==0?lo.Z:hi.Z);
        radius=Math.Max(radius,Vector3D.Distance(center,grid.GridIntegerToWorld(cell)));
    }
    double down=Math.Max(0,-Along(seat.GetShipVelocities().LinearVelocity));
    double stop=down*down/(2*braking)+down*reaction;
    Need(Along(center-dock.pos)>radius+grid.GridSize*0.87+stop+0.5,"Мало высоты для поворота");
}
void Control() {
    CheckOtherPorts();
    Need(seat.IsWorking && plug.IsWorking && Local(plug) && Local(seat),"Проверь кабину и порт");
    // Допустимое время не должно сокращаться при разгрузке по ходу полёта.
    double slow=autoSpeed ? 0.5 : Math.Min(1,speedMultiplier);
    Need(time-startTime<600+(Range/Math.Min(cruise,CruiseLimit())+approach/descent)/slow,"Тайм-аут полёта");
    Measure();
    if(!depart && Connected()) { ParkAfterContact(); return; }
    var natural=seat.GetNaturalGravity();
    tilt=natural.Length()>0.05 ? TiltDegrees(Vector3D.Dot(-Vector3D.Normalize(natural),seat.WorldMatrix.Up)) : 0;
    if(!depart && (phase==Stage.Request || phase==Stage.Capture)) CheckInitialTilt(tilt);
    else if(phase!=Stage.Level) Need(tilt<=15,"Наклон больше 15 градусов");
    Radio();
    if(waitingReply) {
        // Пауза не расходует время захода, повторной попытки и захвата.
        double delay=Runtime.TimeSinceLastRun.TotalSeconds;
        stageTime+=delay; startTime+=delay;
        if(connectTime>=0) connectTime+=delay;
        if(unlockUntil>0) unlockUntil+=delay;
        if(phase==Stage.Prepare) return;
    }
    if(phase==Stage.Request) {
        if(!confirmed) return;
        if(depart) {
            Need(Matched(),"Изменился порт");
            Service(false); BeginWeigh(); unlockUntil=0; Go(Stage.Prepare);
        } else {
            Need(distance<=Range+10,"Вне зоны захода");
            CheckDrive(false);
            CheckEntry();
            SetCourse();
            if(tilt<=5 && JoinTransit()) return;
            if(speed>10) Go(Stage.Capture);
            else if(tilt>5) { PlanLevel(); Go(Stage.Level); }
            else BeginApproach();
        }
        return;
    }
    if(phase==Stage.Prepare) {
        Need(Matched(),"Нет соединения");
        if(weighing) WeighStep();
        if(Age()<1.5 || weighing) return;
        Need(Me.CubeGrid.Min==corner && Me.CubeGrid.Max==edge,"Изменился корпус");
        CheckDrive(true);
        if(navV2&&navId!=0&&unlockUntil==0){
            double g0=seat.GetNaturalGravity().Length();
            double extra=capacity[2]/mass-g0;
            NavReply("LIFT|"+(long)mass+"|"+(int)(100*extra/Math.Max(.1,g0))+"|"+extra.ToString("0.0"));
        }
        // На большом корабле обход корпуса может длиться дольше снятия опор.
        if(unlockUntil==0) unlockUntil=time+3.5;
        foreach(var f in feet) if(f.IsLocked) f.Unlock();
        foreach(var f in feet) if(f.IsLocked) {
            Need(time<unlockUntil,"Не отпускают опоры"); return;
        }
        detachedAt=-1; plug.Disconnect(); Go(Stage.Release); return;
    }
    if(phase==Stage.Release) {
        Need(Age()<4,"Не удалось отцепиться");
        if(Connected()) { detachedAt=-1; return; }
        // Даём физике обновить массу после размыкания. Гасители включены.
        if(detachedAt<0) detachedAt=time;
        if(time-detachedAt<0.15) return;
        Go(Stage.Launch);
    }
    Need(!Connected(),"Повторное соединение");
    CheckDrive(false);
    if(phase==Stage.Capture) {
        // До поворота гасим инерцию с неизменной ориентацией корпуса.
        Fly(plug.GetPosition(),0,true);
        if(!waitingReply && speed<0.5) {
            if(tilt>5) { PlanLevel(); Go(Stage.Level); }
            else BeginApproach();
        }
        return;
    }
    if(phase==Stage.AI) {
        if(waitingReply) {
            if(aiActive) { StopAI(); Neutral(); }
            Fly(plug.GetPosition(),0,true);
            return;
        }
        if(!aiActive) { StartAI(); return; }
        Vector3D entry=dock.pos+dock.normal*approach;
        double toEntry=Vector3D.Distance(plug.GetPosition(),entry);
        // Сбавляем скорость ИИ до передачи управления скрипту.
        double handoff=Math.Max(4,approach*0.15);
        float aiLimit=(float)AILimit();
        if(Math.Abs(flight.SpeedLimit-aiLimit)>0.1) flight.SpeedLimit=aiLimit;
        if(toEntry<handoff) {
            StopAI(); Neutral(); SetCourse(); Go(Stage.Brake); return;
        }
        Need(Age()<Math.Max(240,Range/CruiseLimit()+60) && distance<Range+50,"ИИ вышел за пределы");
        Need(Age()<5 || (path.IsPlaying && flight.IsAutoPilotEnabled),"Проверь ИИ и точку");
        return;
    }
    Need(Age()<Math.Max(150,(Range/Math.Min(cruise,CruiseLimit())+approach/descent)/slow+60),"Нет продвижения");
    if(phase==Stage.Brake && speed>0.3) SetCourse();
    Orient();
    Vector3D pos=plug.GetPosition(),top=dock.pos+dock.normal*entryHeight;
    if(phase==Stage.Level) {
        Need(Age()<35,"Не удалось выровнять");
        Fly(pos,0,true);
        if(Held(!waitingReply && tilt<2 && speed<0.3 &&
            seat.GetShipVelocities().AngularVelocity.Length()<0.08,0.3)) BeginApproach();
        return;
    }
    if(waitingReply) {
        // Гасим скорость с компенсацией гравитации. Без ответа захват запрещён.
        stable=0;
        Fly(pos,0,true);
        return;
    }
    switch(phase) {
        case Stage.Brake:
            Fly(pos,0,true);
            if(Held(speed<0.24 && error<0.055 && seat.GetShipVelocities().AngularVelocity.Length()<0.05,0.5)) {
                // Выбираем высоту один раз после торможения и поворота корпуса.
                if(!hybrid) {
                    if(lateral<=0.4 && height>=0) {
                        entryHeight=Math.Min(approach,height);
                        Go(Stage.Align); break;
                    }
                    entryHeight=Math.Min(approach,Math.Max(minApproach,height));
                    if(height>=entryHeight) {
                        fixedPoint=dock.pos+dock.normal*height;
                        Go(Stage.Transit); break;
                    }
                }
                fixedPoint=pos+dock.normal*Math.Max(0,entryHeight-height);
                Go(Stage.Rise);
            }
            break;
        case Stage.Rise:
            Fly(fixedPoint,Math.Min(6,cruise)*speedMultiplier);
            if(Vector3D.Distance(pos,fixedPoint)<0.6 && speed<0.6 &&
               (hybrid || height>=entryHeight-0.05)) {
                fixedPoint=dock.pos+dock.normal*Math.Max(entryHeight,height); Go(Stage.Transit);
            }
            break;
        case Stage.Transit:
            Fly(fixedPoint,CruiseLimit());
            if(lateral<0.6 && speed<0.7) Go(Stage.Align);
            break;
        case Stage.Align:
            // Поворот смещает нижний порт. Удерживаем высоту до конца поворота.
            if(error>0.055 || seat.GetShipVelocities().AngularVelocity.Length()>0.08) {
                alignReason="Посадочный курс";
                Fly(dock.pos+dock.normal*height,2);
                break;
            }
            alignReason=AlignmentBlock(SideSpeed());
            if(height>entryHeight+2) alignReason="Снижение к точке";
            else if(speed>Math.Max(0.7,DescentLimit())) alignReason="Торможение";
            if(alignReason=="") {
                connectTime=-1; lastTry=-1;
                Go(Stage.Descend);
                GuideDown();
            } else {
                Fly(dock.pos+dock.normal*Math.Min(height,entryHeight),Math.Min(6,cruise));
            }
            break;
        case Stage.Descend:
            Need(height>-0.4,"Ниже уровня порта");
            if(lateral>1.3 || error>0.12) { Retry(); break; }
            alignReason=AlignmentBlock(SideSpeed());
            GuideDown();
            if(alignReason=="" && height<0.8 && lateral<0.18 && error<0.035 && speed<0.55 &&
                plug.Status==MyShipConnectorStatus.Connectable && (!tower || (portNear && time-ack<1.5)) && time-lastTry>0.4) {
                lastTry=time; plug.Connect();
                if(Connected()) { ParkAfterContact(); return; }
            }
            if(height<0.55 && connectTime<0) connectTime=time;
            if((connectTime>=0 && time-connectTime>9) || Age()>approach/(descent*slow)*2+45) Retry();
            break;
        case Stage.Retry:
            Fly(top,Math.Min(2,descent));
            if(height>entryHeight-0.4) Go(Stage.Align);
            break;
        case Stage.Launch:
            Fly(dock.pos+dock.normal*launch,Math.Min(5,1.5+Math.Max(0,height)));
            if(Held(Math.Abs(height-launch)<0.32 && lateral<0.35 && speed<0.22,0.6))
                End("Взлёт завершён",false,true);
            break;
    }
}
// Control Module хранит нажатые клавиши как ключи со значением null.
// Подписка в родной секции мода включает события нажатия и отпускания.
string keyConfig,keyWarning="";
string[] keys={"alt","d","u","x","left","right"};
string[] keyNames={"Modifier","Dock","Undock","Abort","Prev","Next"};
string[] commands={"","DOCK","UNDOCK","ABORT","PREV","NEXT"};
bool hotkeys,manualOverride=true;
double moveHeld,overrideDelay=0.4,keyRetry;
int previousKeys;
void ReadKeys() {
    string raw=Me.CustomData;
    if(raw==keyConfig) return;
    keyConfig=raw; previousKeys=0; keyWarning=""; hotkeys=false; keyRetry=0;
    var ini=new MyIni();
    if(!ini.TryParse(raw)) return;
    const string group="KBI.Keyboard";
    manualOverride=ini.Get(group,"ManualOverride").ToBoolean(true);
    overrideDelay=ini.Get(group,"OverrideDelay").ToDouble(0.4);
    if(!(overrideDelay>=0.2 && overrideDelay<=3)) overrideDelay=0.4;
    if(!ini.Get(group,"Enabled").ToBoolean(true)) return;
    string[] fallback={"alt","d","u","x","left","right"};
    string inputs=" "+ini.Get("ControlModuleMod","Input").ToString().ToLowerInvariant()+" ";
    for(int i=0;i<keys.Length;i++) {
        string k=ini.Get(group,keyNames[i]).ToString(fallback[i]).Trim().ToLowerInvariant();
        if(k=="" || (inputs.Trim()!="all" && !inputs.Contains(" "+k+" "))) {
            keyWarning="Проверь Input: "+k; return;
        }
        for(int j=0;j<i;j++) if(keys[j]==k) { keyWarning="Повтор клавиши "+k; return; }
        keys[i]=k;
    }
    hotkeys=true;
}
string KeyCommand() {
    int mask=0;
    bool pilot=seat!=null && Local(seat) && seat.IsUnderControl;
    try {
        ReadKeys();
        if(hotkeys && pilot && time>=keyRetry) {
            var prop=Me.GetProperty("ControlModule.Inputs");
            var typed=prop==null?null:prop.As<IReadOnlyDictionary<string,object>>();
            var pressed=typed==null?null:typed.GetValue(Me);
            if(pressed==null) { keyRetry=time+5; keyWarning="Нет Control Module"; }
            else {
                keyWarning="";
                for(int i=0;i<keys.Length;i++) if(pressed.ContainsKey(keys[i])) mask|=1<<i;
            }
        }
    } catch(Exception) { keyRetry=time+5; keyWarning="Проверь Control Module"; }
    int fresh=mask & ~previousKeys;
    previousKeys=mask;
    // Удержание сочетания Alt+D не должно также считаться движением вправо.
    bool chord=(mask&1)!=0;
    if(chord && (fresh&8)!=0) return "ABORT";
    if(manualOverride && phase!=Stage.Idle && pilot && !chord && seat.MoveIndicator.LengthSquared()>0.04) {
        moveHeld+=tick;
        if(moveHeld>=overrideDelay) return navId!=0?"PAUSE":"ABORT";
    } else moveHeld=0;
    if(phase==Stage.Idle && chord)
        for(int i=1;i<keys.Length;i++) if((fresh&(1<<i))!=0) return commands[i];
    return "";
}
public void Main(string argument,UpdateType source) {
    debugFlying=false;
    double dt=Runtime.TimeSinceLastRun.TotalSeconds;
    tick=Math.Min(dt,0.1); time+=dt; drawTime+=dt;
    string cmd=(argument??"").Trim().ToUpperInvariant();
    try {
        string key=KeyCommand();
        if(key=="ABORT" || cmd=="" || (key=="PAUSE"&&cmd.StartsWith("NAV PING "))) cmd=key;
        if(cmd=="SCREENS") {
            if(phase==Stage.Idle) numberUntil=time<numberUntil ? 0 : time+10;
            else Echo("SCREENS доступна на стоянке");
        } else {
            if(cmd!="") numberUntil=0;
            Command(cmd);
        }
        if(phase==Stage.Idle && Connected()) {
            if(!weighing && time>=nextWeigh) BeginWeigh();
            if(weighing) WeighStep();
        }
        if(probing) Radio();
        else if(phase!=Stage.Idle) Control();
        else if(releases.Count>0) {
            int budget=12;
            while(IGC.UnicastListener.HasPendingMessage && budget-->0) {
                var msg=IGC.UnicastListener.AcceptMessage();
                if(msg.Tag==Wire && msg.Data is string) Released(((string)msg.Data).Split('|'),msg.Source);
            }
        }
    } catch(Exception e) {
        probing=false;
        if(phase!=Stage.Idle || aiActive) {
            bool stillParked=phase==Stage.Prepare && Matched();
            End(e.Message,true);
            if(stillParked) Service(true);
        }
        else { if(navId!=0) NavDrop(e.Message); alarm=true; info=e.Message; }
    }
    try { FreePorts(); } catch(Exception) { Echo("Повторю снятие брони"); }
    if(cmd=="CHECK" && !alarm && phase==Stage.Idle) checkUntil=time+8;
    else if(cmd!="") checkUntil=0;
    if(drawTime>=0.15 || cmd!="" || alarm!=previousAlarm) {
        drawTime=0;
        if(alarm!=previousAlarm || cmd!="") scrollStart=time;
        previousAlarm=alarm;
        try { Display(cmd!=""); } catch(Exception e) { Echo("LCD: "+e.Message); }
        DebugFrame();
    }
}
// Рисуем только после управления и вывода на LCD. Если ПБ остановлен,
// короткое время жизни примитивов уберёт их даже без вызова RemoveDraw.
const float DebugLife=0.55f;
bool debugFlying,debugHold,debugEnabled,debugVisible;
Vector3D debugGoal,debugAccel;
double debugLimit,debugRetry;
string debugConfig,debugWarning="";
bool showPath,showCorridor,showBraking,showVelocity,showTarget,showTolerance,showStop,showAxes,showAccel;
Action<IMyProgrammableBlock> clearDraw;
Func<IMyProgrammableBlock,Vector3D,Vector3D,Color,float,float,bool,int> drawLine;
Func<IMyProgrammableBlock,Vector3D,Color,float,float,bool,int> drawPoint;
bool DebugFlag(MyIni ini,string key,bool fallback) {
    if(!ini.ContainsKey(DebugSection,key)) return fallback;
    bool b;
    if(!bool.TryParse(ini.Get(DebugSection,key).ToString(),out b))
        throw new Exception("Проверь "+key);
    return b;
}
void ReadDebug() {
    string raw=Me.CustomData;
    if(raw==debugConfig) return;
    debugConfig=raw; debugEnabled=false; debugRetry=0; debugWarning="";
    var ini=new MyIni();
    if(!ini.TryParse(raw)) return;
    try {
        if(!DebugFlag(ini,"DebugDraw",false)) return;
        showPath=DebugFlag(ini,"ShowTrajectory",true);
        showCorridor=DebugFlag(ini,"ShowLandingCorridor",true);
        showBraking=DebugFlag(ini,"ShowBrakingDistance",true);
        showVelocity=DebugFlag(ini,"ShowVelocity",true);
        showTarget=DebugFlag(ini,"ShowTarget",true);
        showTolerance=DebugFlag(ini,"ShowTolerance",false);
        showStop=DebugFlag(ini,"ShowStopPoint",false);
        showAxes=DebugFlag(ini,"ShowAxes",false);
        showAccel=DebugFlag(ini,"ShowAcceleration",false);
        debugEnabled=true;
    } catch(Exception e) { debugWarning=e.Message; }
}
void BindDebug() {
    // В установленной версии это свойство ПБ с таблицей функций, действий нет.
    var prop=Me.GetProperty("DebugAPI");
    var typed=prop==null?null:prop.As<IReadOnlyDictionary<string,Delegate>>();
    var api=typed==null?null:typed.GetValue(Me);
    if(api==null) throw new Exception("Нужен мод и офлайн-мир");
    drawLine=api["Line"] as Func<IMyProgrammableBlock,Vector3D,Vector3D,Color,float,float,bool,int>;
    drawPoint=api["Point"] as Func<IMyProgrammableBlock,Vector3D,Color,float,float,bool,int>;
    clearDraw=api["RemoveDraw"] as Action<IMyProgrammableBlock>;
    if(drawLine==null || drawPoint==null || clearDraw==null) throw new Exception("Несовместимая версия");
    debugWarning="";
}
void DebugFrame() {
    try {
        ReadDebug();
        if(debugVisible && clearDraw!=null) { clearDraw(Me); debugVisible=false; }
        if(debugEnabled && time>=debugRetry && Runtime.CurrentInstructionCount<Runtime.MaxInstructionCount*0.72) {
            if(clearDraw==null) BindDebug();
            if(dock!=null && seat!=null && plug!=null && Local(seat) && Local(plug)
                && !(phase==Stage.Idle && Connected())) {
                debugVisible=true;
                DrawFlight();
            }
        }
    } catch(Exception e) {
        debugVisible=false; clearDraw=null; drawLine=null; drawPoint=null;
        debugRetry=time+5; debugWarning=e.Message;
    }
    if(debugWarning!="") Echo("DebugAPI: "+debugWarning);
    else if(debugEnabled && dock==null) Echo("DebugAPI: сначала SAVE_DOCK");
}
void Segment(Vector3D a,Vector3D b,Color color,float width=0.045f) {
    if((a-b).LengthSquared()>0.000001) drawLine(Me,a,b,color,width,DebugLife,true);
}
void Mark(Vector3D p,Color color,float size) {
    drawPoint(Me,p,color,size,DebugLife,true);
}
void DrawAxes(Vector3D p,Vector3D up,Vector3D front) {
    Segment(p,p+Vector3D.Cross(front,up)*2,Color.Red);
    Segment(p,p+up*2,Color.Lime);
    Segment(p,p+front*2,Color.Blue);
}
void DrawFlight() {
    var pos=plug.GetPosition();
    var origin=dock.pos;
    var n=dock.normal;
    var front=dock.baseUp;
    var right=Vector3D.Cross(front,n);
    bool active=phase!=Stage.Idle;
    bool outbound=active && depart;
    double h=Along(pos-origin);
    double topHeight=outbound?launch:active && entryHeight>0?entryHeight:approach;
    var top=origin+n*topHeight;
    var target=outbound?top:origin;
    if(showTarget) {
        Mark(target,new Color(216,85,255),0.38f);
        if(!outbound) Mark(top,ice,0.25f);
    }
    if(showCorridor) {
        // Четыре образующие на расстоянии срыва захода 1,3 м от оси.
        // Это ориентир для разъёма, а не проверка габаритов корпуса.
        for(int i=0;i<4;i++) {
            var d=(i<2?front:right)*(i%2==0?1.3:-1.3);
            Segment(origin+d,top+d,ice,0.023f);
        }
        Segment(top-front*1.3,top+front*1.3,ice,0.023f);
        Segment(top-right*1.3,top+right*1.3,ice,0.023f);
    }
    if(showTolerance && !outbound) {
        double z=Math.Max(0,Math.Min(h,topHeight));
        double radius=0.16+0.44*Math.Max(0,Math.Min(1,(z-precisionHeight)/5));
        var center=origin+n*z;
        var prev=center+front*radius;
        for(int i=1;i<=16;i++) {
            double a=i*Math.PI/8;
            var next=center+(front*Math.Cos(a)+right*Math.Sin(a))*radius;
            Segment(prev,next,green,0.018f); prev=next;
        }
    }
    if(showAxes) {
        DrawAxes(origin,n,front);
        DrawAxes(pos,seat.WorldMatrix.Up,seat.WorldMatrix.Forward);
    }
    if(!active) return;
    if(showPath && !waitingReply) {
        if(outbound) Segment(pos,top,green);
        else if(phase==Stage.Rise || phase==Stage.Transit) {
            var over=origin+n*Math.Max(topHeight,Along(fixedPoint-origin));
            Segment(pos,fixedPoint,green); Segment(fixedPoint,over,green);
            Segment(over,origin,green);
        } else if(phase==Stage.AI) Segment(top,origin,green);
        else if(phase==Stage.Retry) { Segment(pos,top,green); Segment(top,origin,green); }
        else if(debugFlying && !debugHold) {
            Segment(pos,debugGoal,green); Segment(debugGoal,origin,green);
        }
    }
    var v=seat.GetShipVelocities().LinearVelocity;
    double speedNow=v.Length();
    if(showVelocity && speedNow>0.01) {
        Segment(pos,pos+v,white,0.065f); Mark(pos+v,white,0.14f);
    }
    if(!debugFlying || braking<=0) return;
    if(showAccel) Segment(pos,pos+debugAccel,new Color(255,136,18),0.075f);
    if(showBraking && !debugHold && debugLimit>0) {
        // В Fly предел скорости равен минимуму из лимита, 0.85*d и
        // SafeSpeed. Отмечаем, где лимит уступит замедлению.
        var delta=debugGoal-pos;
        double distanceToGoal=delta.Length();
        if(distanceToGoal>0.01) {
            double slowAt=Math.Max(debugLimit/0.85,StopLength(debugLimit,Available(-delta)));
            Mark(debugGoal-delta*Math.Min(1,slowAt/distanceToGoal),gold,0.21f);
        }
    }
    if((showBraking || showStop) && speedNow>0.01) {
        // Прогноз команды Fly(hold): сначала постоянное замедление,
        // затем плавный участок, где ускорение пропорционально скорости.
        double a=Available(-v),transition=Math.Min(speedNow,a/1.8);
        double length=(speedNow*speedNow-transition*transition)/(2*a)+transition/1.8;
        var end=pos+v*(length/speedNow);
        if(showBraking) Segment(pos,end,red,0.033f);
        if(showStop) Mark(end,red,0.26f);
    }
}
string F(double v) { return v.ToString("0.00"); }
string FlightState() {
    if(navFlying) return "Навигация";
    if(waitingReply) return "Жду базу: "+Math.Max(0,Math.Ceiling(LinkTimeout-(time-ack)))+" с";
    if((phase==Stage.Align || phase==Stage.Descend) && alignReason!="") return alignReason;
    return phase==Stage.Idle?info:captions[(int)phase];
}
void Display(bool immediate) {
    bool active=phase!=Stage.Idle;
    string state=FlightState();
    string name=dock==null?"Нет площадки":dock.name;
    Echo("[KBI] Автостыковка v"+VersionNo+"\n"+name+"   "+state);
    if(keyWarning!="") Echo(keyWarning);
    if(active && !depart) Echo("Подлёт до "+F(CruiseLimit())+" м/с, манёвры x"+F(speedMultiplier));
    if(releases.Count>0) Echo("Жду снятия брони: "+releases.Count);
    if(active) Echo("Наклон "+F(tilt)+"°   "+(!tower?"Без диспетчера":
        !granted?"Жду бронь":!confirmed?"Жду продление":"Ответ "+F(time-ack)+" с назад"));
    foreach(var p in known) Echo((p==dock?"* ":"  ")+p.name+"   "+(plug==null?"":F(Vector3D.Distance(plug.GetPosition(),p.pos))+" м"));
    Screens(immediate);
}
void Navigation() {
        bool active=phase!=Stage.Idle;
        string state=FlightState();
        string name=dock==null?"Нет площадки":dock.name;
        Right(name,width-16,56,0.59f,ice,width-46-TextWidth("АВТОСТЫКОВКА",0.79f));
        Box(15,89,width-30,51,card);
        Text(state,24,103,0.68f,alarm?red:active?gold:green,TextAlignment.LEFT,width-48);
        if(dock==null || plug==null || seat==null) {
            Text("Соединись и нажми SAVE_DOCK",20,209,0.75f,soft); return;
        }
        Measure();
        float x=width*0.27f,y=279,r=102;
        for(int i=3;i>0;i--) {
            Dot(x,y,2*r*i/3,card); Dot(x,y,2*r*i/3-3,bg);
        }
        Box(x-r-9,y-1,r*2+18,2,soft); Box(x-1,y-r-9,2,r*2+18,soft);
        Dot(x,y,12,green); Dot(x,y,7,bg);
        Vector3D shift=dock.pos-plug.GetPosition();
        double range=Math.Max(0.5,Math.Pow(10,Math.Ceiling(Math.Log10(Math.Max(0.01,lateral)))));
        Dot(x+(float)(Vector3D.Dot(shift,seat.WorldMatrix.Right)/range)*r,
            y-(float)(Vector3D.Dot(shift,seat.WorldMatrix.Forward)/range)*r,11,gold);
        Text("Радиус "+F(range)+" м",x,400,0.55f,soft,TextAlignment.CENTER,width*0.49f);
        float col=width*0.55f;
        Text("ВЫСОТА",col,155,0.52f,soft);
        Text(F(height)+" м",col,193,0.79f,white);
        Text("СМЕЩЕНИЕ",col,235,0.52f,soft);
        Text(F(lateral)+" м",col,273,0.79f,ice);
        Text(phase==Stage.Transit || phase==Stage.AI ? "ДО "+F(CruiseLimit())+" м/с" :
            active && !depart ? (autoSpeed?"АВТО x":"РУЧН. x")+F(speedMultiplier) : "СКОРОСТЬ",col,315,0.52f,soft);
        Text(F(speed)+" м/с",col,353,0.79f,white);
        Text(Connected()?"Соединено":plug.Status==MyShipConnectorStatus.Connectable?"Захват":"Свободен",col,409,0.60f,ice);
        Box(0,453,width,59,card);
        Text(!tower?"Без диспетчера":waitingReply?"Повтор запроса":confirmed?"Бронь активна":granted?"Жду продление":"Нет брони",17,469,0.62f,waitingReply?gold:confirmed?green:soft,TextAlignment.LEFT,width/2-24);
        Right(active?"ABORT  /  Стоп":hybrid?"ИИ + скрипт":"Скрипт",width-19,469,0.63f,active?gold:ice,width/2-24);
}


// Нарисованные страницы независимы от контура управления. В частности,
// диагностика не изменяет массив тяги, по которому автопилот ведёт корабль.
class SurfaceSlot {
    public IMyTextSurface screen;
    public ContentType mode;
    public string script;
    public Color background;
    public bool owned;
    public void Take() {
        if(owned) return;
        mode=screen.ContentType; script=screen.Script;
        background=screen.ScriptBackgroundColor; owned=true;
    }
    public void GiveBack() {
        if(!owned) return;
        screen.ScriptBackgroundColor=background;
        screen.Script=script;
        screen.ContentType=mode;
        owned=false;
    }
}
List<SurfaceSlot> slots=new List<SurfaceSlot>();
IMyTerminalBlock screenCabin;
int[] mapping={0,1,2};
string[] fields={"NavigationScreen","ShipStatusScreen","DiagnosticsScreen"};
string[] pageNames={"АВТОСТЫКОВКА","СОСТОЯНИЕ","ДИАГНОСТИКА"};
string displayConfig,displayWarning="";
double interval=8,numberUntil,rotationStart,searchAt,sampleAt,checkUntil,scrollStart;
bool previousAlarm;
void ReadDisplays() {
    string raw=Me.CustomData;
    if(displayConfig==raw) return;
    displayConfig=raw;
    var ini=new MyIni();
    if(!ini.TryParse(raw)) { displayWarning="Ошибка Custom Data"; return; }
    var order=new int[3];
    for(int i=0;i<3;i++) {
        order[i]=ini.ContainsKey("KBI.Displays",fields[i])
            ? ini.Get("KBI.Displays",fields[i]).ToInt32(-2) : i;
        if(order[i]<-1) { displayWarning="Проверь "+fields[i]; return; }
    }
    double seconds=ini.ContainsKey("KBI.Displays","PageInterval")
        ? ini.Get("KBI.Displays","PageInterval").ToDouble(-1) : 8;
    if(!(seconds>=1 && seconds<=300)) { displayWarning="PageInterval: 1..300 с"; return; }
    double scale=ini.Get("KBI.Displays","FontScale").ToDouble(1.3);
    double multiplier=ini.Get("KBI.Displays","PanelZoom").ToDouble(1.5);
    if(!(multiplier>=1 && multiplier<=1.6)) { displayWarning="PanelZoom: 1..1.6"; return; }
    zoom=(float)multiplier;
    double speedPx=ini.Get("KBI.Displays","ScrollSpeed").ToDouble(55);
    if(!(scale>=1 && scale<=1.4 && speedPx>=15 && speedPx<=150)) {
        displayWarning="Проверь FontScale / ScrollSpeed"; return;
    }
    fontScale=(float)scale; scrollSpeed=(float)speedPx; scrollStart=time;
    mapping=order; interval=seconds; rotationStart=time; displayWarning="";
}
void FindDisplays() {
    // Кабину ищем даже при отсутствии разъёма: сообщение о нём должно быть видно.
    IMyTerminalBlock cab=Named<IMyCockpit>("Cockpit");
    if(cab==null) cab=seat ?? Named<IMyShipController>("Pilot");
    var provider=cab as IMyTextSurfaceProvider;
    int n=provider==null?0:provider.SurfaceCount;
    if(cab==screenCabin && n==slots.Count) return;
    foreach(var old in slots) {
        try { old.GiveBack(); } catch(Exception) { Echo("Экран отключён"); }
    }
    slots.Clear(); screenCabin=cab;
    for(int i=0;i<n;i++) slots.Add(new SurfaceSlot{screen=provider.GetSurface(i)});
    rotationStart=time;
}
int subpage;
int PageFor(int surface,int n,out int count) {
    subpage=0;
    count=0;
    for(int i=0;i<3;i++) if(mapping[i]>=0 && Math.Min(mapping[i],n-1)==surface)
        count+=Large() && i!=0 ? 2 : 1;
    if(count==0) return -1;
    int pick=(int)(Math.Max(0,time-rotationStart)/interval)%count;
    for(int i=0;i<3;i++) {
        if(mapping[i]<0 || Math.Min(mapping[i],n-1)!=surface) continue;
        int pages=Large() && i!=0 ? 2 : 1;
        if(pick<pages) { subpage=pick; return i; }
        pick-=pages;
    }
    return -1;
}
// Отдельный канал не читает очередь диспетчерской. Запрос от другой сетки,
// в том числе от корабля на соседней площадке, не меняет наши экраны.
const string DisplayBus="KBI.MINING.1";
IMyBroadcastListener displayRequests;
long dashboardId,dashboardCab;
double dashboardUntil;
string CleanField(string value) { return (value??"").Replace('|',' ').Replace('\n',' '); }
bool Dashboard() {
    int budget=6;
    while(displayRequests.HasPendingMessage && budget-->0) {
        var m=displayRequests.AcceptMessage();
        if(!(m.Data is long)) continue;
        var pb=GridTerminalSystem.GetBlockWithId(m.Source) as IMyProgrammableBlock;
        if(pb==null || !Local(pb) || pb.CustomName!="[KBI] Mining Dashboard") continue;
        dashboardId=m.Source; dashboardCab=(long)m.Data; dashboardUntil=time+3;
    }
    if(dashboardId==0 || time>=dashboardUntil) return false;
    bool active=phase!=Stage.Idle;
    string state=FlightState(), name=dock==null?"":dock.name;
    string link=!tower?"Автономно":waitingReply?"Нет ответа":confirmed?"Бронь активна":
        granted?"Жду продление":releases.Count>0?"Снятие брони":"Нет брони";
    Vector3D offset=Vector3D.Zero;
    double h=0,r=0;
    if(dock!=null && plug!=null && seat!=null && Local(plug) && Local(seat)) {
        Vector3D delta=dock.pos-plug.GetPosition();
        h=-Along(delta);
        var flat=Flat(delta);
        r=flat.Length();
        offset=new Vector3D(Vector3D.Dot(flat,seat.WorldMatrix.Right),
            Vector3D.Dot(flat,seat.WorldMatrix.Forward),0);
    }
    // Метры и множитель передаём тысячными долями, тягу в ньютонах.
    string msg=(alarm?"2":waitingReply?"3":active?"1":"0")+"|"+CleanField(state)+"|"+name+
        "|"+Pack(new Vector3D(h,r,active && !depart?speedMultiplier:0))+"|"+Pack(offset)+
        "|"+link+"|"+(alarm?CleanField(Advice()):"")+"|"+(Connected()?"Соединено":
        plug!=null && plug.Status==MyShipConnectorStatus.Connectable?"Захват":"Свободен")+
        "|"+Pack(new Vector3D(neededKn,failedKn,0));
    IGC.SendUnicastMessage(dashboardId,DisplayBus,msg);
    return screenCabin!=null && screenCabin.EntityId==dashboardCab;
}
void Screens(bool immediate) {
    ReadDisplays();
    if(immediate || time>=searchAt) {
        searchAt=time+4;
        try { FindDisplays(); } catch(Exception e) { Echo("Кабина: "+e.Message); }
        try { lcd=Named<IMyTextPanel>("Dock LCD"); } catch(Exception e) { Echo(e.Message); }
    }
    bool delegated=false;
    try { delegated=Dashboard(); } catch(Exception) { Echo("Нет ответа интерфейса"); }
    if(!delegated && (immediate || time>=sampleAt || phase==Stage.Prepare)) {
        sampleAt=time+0.5;
        try { SampleShip(); } catch(Exception e) { statsOK=false; Echo("Датчики: "+e.Message); }
    }
    if(displayWarning!="") Echo(displayWarning);
    if(slots.Count==0) Echo("Нет экранов кабины");
    if(time<numberUntil) Echo("Экранов: "+slots.Count);
    if(lcd!=null) Render(lcd,0,-1,false);
    if(delegated) {
        // Не возвращаем старый фон поверх кадра второго блока.
        foreach(var slot in slots) slot.owned=false;
        return;
    }
    for(int i=0;i<slots.Count;i++) {
        try {
            int count;
            int page=PageFor(i,slots.Count,out count);
            // На общем дисплее проверка вылета важнее очередного слайда.
            if(mapping[2]>=0 && Math.Min(mapping[2],slots.Count-1)==i &&
               (time<checkUntil || phase==Stage.Prepare)) { page=2; count=1; subpage=Large()?1:0; }
            var slot=slots[i];
            if(page<0 && time>=numberUntil) { slot.GiveBack(); continue; }
            slot.Take();
            Render(slot.screen,page,i,count>1);
        } catch(Exception e) { Echo("Экран "+i+": "+e.Message); }
    }
}
void Render(IMyTextSurface surface,int page,int id,bool rotating) {
    try {
        if(surface==null || surface.SurfaceSize.X<=0 || surface.SurfaceSize.Y<=0) return;
        bool numbers=id>=0 && time<numberUntil;
        Begin(surface,numbers?"ЭКРАН КАБИНЫ":alarm?"ОШИБКА":pageNames[page]);
        try {
            if(numbers) {
                Text(id.ToString(),width/2,125,4.7f,ice,TextAlignment.CENTER);
                Text("Нумерация с нуля",width/2,310,0.77f,white,TextAlignment.CENTER);
                Text("Осталось "+Math.Ceiling(numberUntil-time)+" с",width/2,361,0.67f,soft,TextAlignment.CENTER);
                if(alarm) Banner(info,red);
            } else if(alarm) ErrorPage();
            else {
                if(Large() && page!=0) Right((subpage+1)+" / 2",width-19,54,0.67f,ice);
                if(page==0) Navigation();
                else if(page==1) ShipPage();
                else DiagnosticPage();
                if(displayWarning!="") Banner(displayWarning,gold);
                if(rotating) Box(0,506,width*(float)(((time-rotationStart)/interval)%1),6,ice);
            }
        } finally { frame.Dispose(); }
    } catch(Exception e) { Echo("LCD "+id+": "+e.Message); }
}
double chargePct,gasPct,shownMass,gValue,liftPct,shipSpeed;
int jetReady,gyroReady,jetGood,gyroGood,axisCount;
bool statsOK;
double[] forces=new double[6];
void SampleShip() {
    statsOK=false;
    if(seat==null) return;
    double ch=0,max=0,gas=0,vol=0;
    foreach(var b in batteries) if(Local(b) && b.IsFunctional) {
        ch+=b.CurrentStoredPower; max+=b.MaxStoredPower;
    }
    foreach(var t in tanks) if(Local(t) && t.IsFunctional) {
        gas+=t.Capacity*t.FilledRatio; vol+=t.Capacity;
    }
    chargePct=max>0?100*ch/max:-1;
    gasPct=vol>0?100*gas/vol:-1;
    shownMass=Connected() ? LocalMass() : seat.CalculateShipMass().PhysicalMass;
    gValue=seat.GetNaturalGravity().Length();
    shipSpeed=seat.GetShipSpeed();
    jetReady=gyroReady=jetGood=gyroGood=axisCount=0;
    for(int i=0;i<6;i++) forces[i]=0;
    foreach(var g in gyros) if(Local(g) && g.IsFunctional) {
        gyroGood++;
        if(g.IsWorking && g.GyroPower>0) gyroReady++;
    }
    var matrix=seat.WorldMatrix;
    foreach(var t in jets) if(Local(t) && t.IsFunctional) {
        jetGood++;
        if(!t.IsWorking || t.MaxEffectiveThrust<=0) continue;
        jetReady++;
        var dir=t.WorldMatrix.Backward;
        double x=Vector3D.Dot(dir,matrix.Right),y=Vector3D.Dot(dir,matrix.Up),z=Vector3D.Dot(dir,matrix.Forward);
        int a=Math.Abs(x)>0.999 ? (x>0?0:1) : Math.Abs(y)>0.999 ? (y>0?2:3) : (z>0?4:5);
        forces[a]+=t.MaxEffectiveThrust;
    }
    foreach(double force in forces) if(force>0) axisCount++;
    liftPct=shownMass>0 && gValue>0.05 ? 100*(forces[2]/(shownMass*gValue)-1) : 0;
    statsOK=true;
}
string Percent(double value) { return value<0?"Нет":value.ToString("0.0")+"%"; }
Color Level(double value) { return value<0?soft:value<10?red:value<25?gold:ice; }
void Item(int row,string label,string value,Color color) {
    if(!Large()) { LineInfo(95+48*row,label,value,color); return; }
    // Две подстраницы по четыре и три строки. Высота букв не зависит
    // от длины текста: длинные подписи прокручиваются отдельно от чисел.
    if(row/4!=subpage) return;
    LineInfo(100+86*(row%4),label,value,color);
}
void LineInfo(float y,string label,string value,Color color) {
    float h=Large()?71:39;
    Box(15,y,width-30,h,card);
    float room=width-68;
    float valueRoom=Math.Min(room*0.61f,Math.Max(room*0.27f,TextWidth(value,0.71f*zoom)+3));
    Text(label,25,y+h/2-11,0.62f,soft,TextAlignment.LEFT,room-valueRoom);
    Right(value,width-25,y+h/2-12,0.71f,color,valueRoom);
}
void Banner(string s,Color c) {
    Box(0,452,width,54,card); Box(0,452,6,54,c);
    Text(s,18,465,0.65f,c);
}
void ShipPage() {
    if(!statsOK) { Banner("Нет данных кабины",gold); return; }
    Item(0,Connected()?"Масса ~":"Масса",shownMass>0?Math.Round(shownMass)+" кг":"Расчёт...",white);
    Item(1,"Гравитация",F(gValue/9.81)+" g",white);
    Item(2,"Скорость",F(shipSpeed)+" м/с",white);
    Item(3,"Заряд АКБ",Percent(chargePct),Level(chargePct));
    Item(4,"Водород",Percent(gasPct),Level(gasPct));
    Item(5,"Запас тяги",shownMass<=0?"Расчёт...":gValue<=0.05?"Нет веса":jetReady==0?"Выкл.":Math.Round(liftPct)+"%",
        gValue<=0.05 || jetReady==0 ? soft : liftPct+0.001<100*(margin-1)?red:green);
    Item(6,"Гироскопы",gyroReady+" / "+gyros.Count,gyroReady>0?green:gold);
    Banner(Connected()?"Стоянка  /  WAKE перед CHECK":phase==Stage.Idle?"Ручное управление":FlightState(),ice);
}
void DiagnosticPage() {
    string link=!tower?"Автономно":waitingReply?"Жду ответ":confirmed?"Бронь активна":granted?"Жду продление":phase==Stage.Request?"Запрос":"Нет брони";
    Item(0,"Диспетчер",link,granted?green:soft);
    Item(1,"Площадка",dock==null?"Не выбрана":dock.name,ice);
    Item(2,"Разъём",plug==null || !plug.IsWorking?"Недоступен":Connected()?"Соединён":
        plug.Status==MyShipConnectorStatus.Connectable?"Захват":"Свободен",plug!=null && plug.IsWorking?green:red);
    if(!statsOK) { Banner("Нет данных кабины",gold); return; }
    Item(3,"Двигатели",jetGood+" / "+jets.Count,jetGood==jets.Count && jetGood>0?green:gold);
    Item(4,"Гироскопы",gyroGood+" / "+gyros.Count,gyroGood==gyros.Count && gyroGood>0?green:gold);
    Item(5,"Оси тяги",axisCount+" / 6",axisCount==6?green:gold);
    Item(6,"АКБ / H2",Percent(chargePct)+" / "+Percent(gasPct),chargePct==0 || gasPct==0?gold:ice);
    if(chargePct==0 || gasPct==0)
        Banner(chargePct==0?"АКБ пусты. Проверь питание":"Баки H2 пусты. Проверь тягу",gold);
    else Banner(FlightState(),ice);
}
string Advice() {
    if(neededKn>0) return "Проверь груз, тягу и топливо";
    if(info.Contains("Антенна") || info.Contains("передачи")) return "Проверь антенну и питание";
    if(info.Contains("Вещание")) return "Включи вещание антенны";
    if(info.Contains("адресного")) return "Проверь связь с диспетчером";
    if(info.Contains("Обрыв связи")) return "Стабилизируй корабль, затем LINK";
    if(info.Contains("ответа") || info.Contains("вещание")) return "Проверь антенны и базу";
    if(info.StartsWith("Подключён ")) return "Проверь второй разъём";
    if(info.Contains("Два нижних")) return "Оставь одно имя нижнего порта";
    if(info.Contains("Мало пути") || info.Contains("Торможение за")) return "Снизь скорость и повтори DOCK";
    if(info.Contains("Мало высоты")) return "Поднимись выше и повтори DOCK";
    if(info.Contains("Мало тяги")) return "Проверь груз и двигатели";
    if(info.Contains("Наклон")) return "Уменьши наклон и повтори DOCK";
    if(info.Contains("занят")) return "Жди или выбери другой порт";
    if(info.Contains("гироскоп")) return "Включи гироскопы и питание";
    if(info.Contains("захват")) return "Проверь зазор у коннектора";
    if(info.Contains("SAVE_DOCK")) return "Подключись вручную";
    if(info.Contains("Pilot")) return "Проверь имя и питание кабины";
    if(info.Contains("Connector") || info.Contains("Connecor")) return "Имя: "+BottomName;
    if(info.Contains("опор")) return "Проверь замки опор";
    if(info.Contains("ИИ")) return "Проверь Flight и Route";
    return "Проверь корабль и настройки";
}
void ErrorPage() {
    Box(15,100,width-30,77,new Color(81,27,40));
    Text(info,width/2,122,0.83f,white,TextAlignment.CENTER,width-54);
    if(neededKn>0) {
        LineInfo(188,"Нужно",F(neededKn)+" кН",white);
        LineInfo(271,"Есть",F(failedKn)+" кН",red);
    } else {
        LineInfo(188,"Разъём",Connected()?"Соединён":"Свободен",white);
        LineInfo(271,"Площадка",dock==null?"Не выбрана":dock.name,white);
    }
    Text(Advice(),width/2,382,0.73f,gold,TextAlignment.CENTER);
    Banner(releases.Count>0?"Жду снятия брони":Connected()?"Стоянка  /  WAKE, затем CHECK":"Автопилот выключен  /  CHECK",red);
}


