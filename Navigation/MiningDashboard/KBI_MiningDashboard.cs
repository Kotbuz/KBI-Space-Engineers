/*
 * [KBI] KOTBUZ INDUSTRIES | Mining Dashboard v1.3.0
 * 1.3.0 — диагностика и управление маршрутом Navigation 1.2 на странице 7.
 * 1.2.0 — страница 7 для [KBI] Navigation 1.1.0, сенсор через TouchScreenAPI.
 * Пример для кабины: Screens=2,3|7|1,4,5 и NavScreen=1.
 * В [KBI.Navigation] корабельного ПБ Navigation задай Touch=true.
 * Во время полёта и выбора руды страница закреплена, после касания пауза 10 с.
 * Мод 2668820525 необязателен. В сети возможна задержка, оставь ABORT на панели.
 * [KBI] Nav LCD остаётся у Navigation. Подробности в KBI_Navigation.md.
 * 1.1.0 — отдельные LCD со своими страницами, работа с ДУ без кабины.
 * 1.0.0 — приборы бурового корабля, статистика рейса, навигация AutoDock.
 *
 * Установка на одной малой или большой сетке без подвижных частей.
 * 1. Отдельный программируемый блок назови [KBI] Mining Dashboard.
 *    Вставь скрипт целиком. Кабина — [KBI] Pilot. Если Pilot является
 *    блоком ДУ, дополнительную кабину с дисплеями назови [KBI] Cockpit.
 *    Для внешних LCD достаточно ДУ [KBI] Pilot. Моды не нужны.
 * 2. Для интеграции обнови корабельный AutoDock до 1.8.0. Связь между
 *    блоками локальная. Без AutoDock доступны все приборы, кроме навигации.
 *    Диспетчерская и внешний экран AutoDock остаются без изменений.
 * 3. SCREENS показывает номера дисплеев на 10 с. В Custom Data этого блока
 *    укажи страницы в порядке экранов с нуля, разделяя экраны знаком |.
 *    Пример Screens=2,3|1,4|5,6. Одна цифра закрепляет страницу, знак -
 *    пропускает экран. На одной панели удобно Screens=1,2,3,4,5,6.
 *    Если экранов меньше, лишние списки объединяются на последнем.
 *    1 Обзор, 2 Груз, 3 Добыча, 4 Тяга, 5 Энергия, 6 AutoDock, 7 Navigation (кабина).
 *    NavScreen — временная навигация при DOCK и UNDOCK (нумерация с 0).
 *    При недоступном номере используется последний задействованный экран.
 * 4. NEXT / PREV листают все экраны, NEXT 1 / PREV 1 — только экран 1.
 *    RESET начинает статистику заново, ACK сворачивает окно ошибки,
 *    REFRESH перечитывает блоки. Настройки применяются автоматически.
 * 5. Объедини отдельные LCD своей сетки в группу [KBI] Mining LCD.
 *    Оставь Custom Data панели пустым для обзора или вставь, например:
 *    [KBI.Mining]
 *    Pages=2,3
 *    PageInterval=8
 *    FontScale=1
 *    Pages — страницы 1–6 через запятую, по умолчанию 1. Интервал 1–300 с,
 *    масштаб 0.8–1.3. Проверка каждые 5 с или по REFRESH. Номера LCD идут
 *    после экранов кабины. При изменении группы проверь их через SCREENS.
 *    Screens=- отключает страницы кабины. NavScreen относится к кабине,
 *    на LCD назначай навигацию через Pages=6. Не добавляй [KBI] Dock LCD.
 *
 * Учитываются все инвентари этой сетки. Объём общий, отдельные блоки
 * принимают только определённые предметы. Масса на стоянке приближённая:
 * корпус, инвентари и 150 кг на занятое кресло. В полёте — физическая.
 * Грузоподъёмность оценена для горизонтального корабля с заданным запасом
 * тяги. Не учитываются будущие изменения атмосферы и расход топлива.
 * Добыча — прирост массы руды на борту вне стоянки. Выброс, переработка
 * и перенос груза меняют оценку. Время работы — прогноз при текущем расходе.
 * Рейс от расстыковки до стыковки. При перезапуске статистика обнуляется.
 * Только визуальные уведомления. Управление системами остаётся за пилотом
 * и AutoDock. Не назначай на эти же дисплеи сторонние скрипты.
 */
const string VersionNo="1.3.0", Section="KBI.Mining", Bus="KBI.MINING.1";
const string LcdGroup="[KBI] Mining LCD";
const string Defaults=@"[KBI.Mining]
; Списки страниц слева направо по номерам экранов с нуля
Screens=2,3|1,4|5,6
NavScreen=1
; Интервал страниц и длительность всплывающего сообщения в секундах
PageInterval=8
NoticeSeconds=8
; Резерв подъёмной тяги в процентах. Согласуй с LiftMargin в AutoDock
LiftMargin=20
; Предупреждения в процентах
CargoWarning=90
LowBattery=20
LowHydrogen=15
; Масштаб текста от 0.8 до 1.3
FontScale=1
";
const double SampleSeconds=1, ScanSeconds=5, RateWindow=20;
double now,interval=8,noticeSeconds=8,margin=1.2,cargoWarning=90,lowBattery=20,lowHydrogen=15;
float fontScale=1;
int navIndex=1;
string config="",configError="";
List<List<int>> plan=new List<List<int>>();
IMyShipController controller;
IMyCockpit cab;
List<IMyTerminalBlock> blocks=new List<IMyTerminalBlock>();
List<IMyTerminalBlock> stores=new List<IMyTerminalBlock>();
List<IMyShipConnector> plugs=new List<IMyShipConnector>();
List<IMyShipDrill> drills=new List<IMyShipDrill>();
List<IMyThrust> jets=new List<IMyThrust>();
List<IMyBatteryBlock> batteries=new List<IMyBatteryBlock>();
List<IMyGasTank> tanks=new List<IMyGasTank>();
double nextScan,nextSample,nextClaim,numbersUntil;
bool rebind=true;
void Require(bool ok,string why) { if(!ok) throw new Exception(why); }
double Num(MyIni ini,string key,double fallback,double min,double max) {
    double n=ini.Get(Section,key).ToDouble(ini.ContainsKey(Section,key)?double.NaN:fallback);
    Require(n>=min && n<=max,"Проверь "+key);
    return n;
}
List<int> PageIds(string value,bool cockpit=false) {
    var ids=new List<int>();
    foreach(string raw in value.Split(',')) {
        int id;
        Require(int.TryParse(raw.Trim(),out id) && id>=1 && id<=(cockpit?7:6),cockpit?"Страницы от 1 до 7":"На LCD страницы от 1 до 6");
        if(!ids.Contains(id)) ids.Add(id);
    }
    return ids;
}
void Settings() {
    var ini=new MyIni();
    Require(ini.TryParse(Me.CustomData) && ini.ContainsSection(Section),"Проверь [KBI.Mining]");
    var lists=new List<List<int>>();
    foreach(string group in ini.Get(Section,"Screens").ToString("2,3|1,4|5,6").Split('|')) {
        lists.Add(group.Trim()=="-"?new List<int>():PageIds(group,true));
    }
    int index=ini.Get(Section,"NavScreen").ToInt32(ini.ContainsKey(Section,"NavScreen")?-1:1);
    Require(index>=0 && index<100,"Проверь NavScreen");
    interval=Num(ini,"PageInterval",8,1,300);
    noticeSeconds=Num(ini,"NoticeSeconds",8,2,60);
    margin=1+Num(ini,"LiftMargin",20,0,100)/100;
    cargoWarning=Num(ini,"CargoWarning",90,1,100);
    lowBattery=Num(ini,"LowBattery",20,0,100);
    lowHydrogen=Num(ini,"LowHydrogen",15,0,100);
    fontScale=(float)Num(ini,"FontScale",1,0.8,1.3);
    plan=lists; navIndex=index; rebind=true; nextScan=0;
}
void Scan() {
    nextScan=now+ScanSeconds;
    GridTerminalSystem.GetBlocksOfType<IMyTerminalBlock>(blocks,b=>b.CubeGrid==Me.CubeGrid);
    stores.Clear(); jets.Clear(); batteries.Clear(); tanks.Clear(); drills.Clear(); plugs.Clear();
    IMyShipController pilot=null;
    IMyCockpit screen=null;
    IMyProgrammableBlock client=null;
    int pilots=0,screens=0,clients=0;
    foreach(var b in blocks) {
        if(b.HasInventory) stores.Add(b);
        if(b is IMyProgrammableBlock && b.CustomName=="[KBI] Navigation"){
            client=(IMyProgrammableBlock)b;clients++;
        }
        if(b is IMyShipController && b.CustomName=="[KBI] Pilot") {
            pilot=(IMyShipController)b; pilots++;
        }
        if(b is IMyCockpit && b.CustomName=="[KBI] Cockpit") {
            screen=(IMyCockpit)b; screens++;
        }
        if(b is IMyThrust) jets.Add((IMyThrust)b);
        if(b is IMyBatteryBlock) batteries.Add((IMyBatteryBlock)b);
        if(b is IMyGasTank) tanks.Add((IMyGasTank)b);
        if(b is IMyShipDrill) drills.Add((IMyShipDrill)b);
        if(b is IMyShipConnector) plugs.Add((IMyShipConnector)b);
    }
    if(clients>1){client=null;Echo("Два блока [KBI] Navigation");}
    if(navigator!=client){navigator=client;view=null;watchAt=0;}
    controller=screens>1 || (screens==0 && pilots>1)?null:screen??pilot;
    var selected=controller as IMyCockpit;
    // В начале списка всегда остаются штатные номера поверхностей кабины.
    panels.RemoveRange(cabinCount,panels.Count-cabinCount);
    if(selected!=cab || rebind) {
        cab=selected; Bind(); rebind=false; nextClaim=0;
    }
    cabinCount=panels.Count;
    BindLcd();
    Require(screens<=1 && (screens>0 || pilots<=1),"Повтор имени контроллера");
}
bool Docked() {
    foreach(var p in plugs) if(p.CubeGrid==Me.CubeGrid && p.Status==MyShipConnectorStatus.Connected) return true;
    return false;
}
// На стоянке физическая масса может включать базу. Сканируем корпус частями,
// один многоклеточный блок считаем один раз. В полёте обход не нужен.
Vector3I corner,edge,cell;
double hull,partialHull,nextHull;
bool weighing;
void Weigh() {
    var grid=Me.CubeGrid;
    if(!weighing) {
        if(now<nextHull) return;
        corner=grid.Min; edge=grid.Max; cell=corner; partialHull=0; weighing=true;
    }
    int budget=500;
    while(budget-->0 && Runtime.CurrentInstructionCount<Runtime.MaxInstructionCount*0.32) {
        var part=grid.GetCubeBlock(cell);
        if(part!=null && part.Position==cell) partialHull+=part.Mass;
        if(++cell.X<=edge.X) continue;
        cell.X=corner.X;
        if(++cell.Y<=edge.Y) continue;
        cell.Y=corner.Y;
        if(++cell.Z<=edge.Z) continue;
        hull=partialHull; weighing=false; nextHull=now+25; break;
    }
}
double ShipMass() {
    if(!parked) return controller.CalculateShipMass().PhysicalMass;
    if(hull<=0) return 0;
    double m=hull+cargoMass;
    foreach(var b in blocks) {
        var seat=b as IMyShipController;
        if(seat!=null && seat.IsUnderControl) m+=150;
    }
    return m;
}
class Material {
    public string key,label;
    public double kg,last,rate,total;
    public bool ore;
}
Dictionary<string,Material> materials=new Dictionary<string,Material>();
List<Material> cargo=new List<Material>(),ores=new List<Material>();
List<MyInventoryItem> items=new List<MyInventoryItem>();
string Resource(MyItemType type) {
    string n=type.SubtypeId;
    bool ore=type.TypeId=="MyObjectBuilder_Ore",ingot=type.TypeId=="MyObjectBuilder_Ingot";
    switch(n) {
        case "Iron": n="Железо"; break;
        case "Nickel": n="Никель"; break;
        case "Cobalt": n="Кобальт"; break;
        case "Magnesium": n="Магний"; break;
        case "Silicon": n="Кремний"; break;
        case "Silver": n="Серебро"; break;
        case "Gold": n="Золото"; break;
        case "Platinum": n="Платина"; break;
        case "Uranium": n="Уран"; break;
        case "Stone": return ingot?"Гравий":"Камень";
        case "Ice": return "Лёд";
        case "Scrap": return "Металлолом";
        case "Organic": return "Органика";
        case "SteelPlate": return "Стальные пластины";
        case "Construction": return "Стройкомпоненты";
        case "InteriorPlate": return "Внутренние пластины";
        case "Motor": return "Моторы";
        case "Computer": return "Компьютеры";
        case "SmallTube": return "Малые трубы";
        case "LargeTube": return "Большие трубы";
        case "MetalGrid": return "Решётки";
        case "Display": return "Дисплеи";
        case "BulletproofGlass": return "Бронестекло";
        case "PowerCell": return "Энергоячейки";
        case "MetalGridComponent": return "Решётки";
        case "BulletproofGlassComponent": return "Бронестекло";
        case "Reactor": return "Компоненты реактора";
        case "Thrust": return "Компоненты двигателя";
        case "GravityGenerator": return "Гравикомпоненты";
        case "Medical": return "Медкомпоненты";
        case "RadioCommunication": return "Радиодетали";
        case "Detector": return "Детекторы";
        case "Explosives": return "Взрывчатка";
        case "SolarCell": return "Солнечные ячейки";
        case "Superconductor": return "Сверхпроводники";
        case "ZoneChip": return "Чипы зоны";
        case "Canvas": return "Парусина";
        case "HydrogenBottle": return "Баллон H2";
        case "OxygenBottle": return "Баллон O2";
    }
    return n+(ingot?" / слиток":ore?" / руда":"");
}
double used,capacity,cargoMass,stone,volumeRate;
double tripTime,tripKg,oreRate,lastSample=-1;
bool parked,started,resetTrip;
void SampleCargo(double dt,bool reset,bool freeze) {
    double prev=used;
    used=capacity=cargoMass=stone=0;
    foreach(var m in materials.Values) { m.last=m.kg; m.kg=0; }
    foreach(var b in stores) {
        if(b.CubeGrid!=Me.CubeGrid) continue;
        for(int i=0;i<b.InventoryCount;i++) {
            var inv=b.GetInventory(i);
            used+=(double)inv.CurrentVolume*1000;
            capacity+=(double)inv.MaxVolume*1000;
            cargoMass+=(double)inv.CurrentMass;
            items.Clear(); inv.GetItems(items);
            foreach(var item in items) {
                var t=item.Type;
                string key=t.ToString();
                Material m;
                if(!materials.TryGetValue(key,out m)) {
                    m=new Material{key=key,label=Resource(t),ore=t.TypeId=="MyObjectBuilder_Ore"};
                    materials.Add(key,m);
                }
                double kg=(double)item.Amount*t.GetItemInfo().Mass;
                m.kg+=kg;
                if(m.ore && t.SubtypeId=="Stone") stone+=kg;
            }
        }
    }
    // Суммируем ДО сравнения, чтобы конвейер между буром и контейнером
    // не засчитывал одну и ту же партию руды дважды.
    double alpha=dt/Math.Min(RateWindow,Math.Max(dt,tripTime));
    volumeRate=reset || freeze ? 0 : volumeRate*(1-alpha)+alpha*(used-prev)/dt;
    cargo.Clear(); ores.Clear(); oreRate=0;
    foreach(var m in materials.Values) {
        if(m.kg>0) cargo.Add(m);
        if(!m.ore) continue;
        if(reset) m.total=0;
        double gain=reset || freeze?0:Math.Max(0,m.kg-m.last);
        m.total+=gain; tripKg+=gain;
        m.rate=reset || freeze ? 0 : m.rate*(1-alpha)+alpha*gain*60/dt;
        if(m.rate<0.01) m.rate=0;
        oreRate+=m.rate;
        if(m.total>0 || m.kg>0) ores.Add(m);
    }
    cargo.Sort((a,b)=>b.kg.CompareTo(a.kg));
    ores.Sort((a,b)=>b.total.CompareTo(a.total));
}

// Запасы в МВт·ч и литрах. Прогноз по изменению баланса за последние замеры.
class Reserve {
    public double value,max,drain,previous;
    public void Begin() { previous=value; value=max=0; }
    public void Finish(double dt,bool reset) {
        double a=Math.Min(1,dt/RateWindow);
        drain=reset || max<=0?0:drain*(1-a)+(previous-value)/dt*a;
        if(value>=previous && drain<max/1000000) drain=0;
    }
    public double Pct() { return max<=0?-1:100*value/max; }
}
Reserve power=new Reserve(),hydrogen=new Reserve(),oxygen=new Reserve();
double netMW;
void SamplePower(double dt,bool reset) {
    power.Begin(); hydrogen.Begin(); oxygen.Begin(); netMW=0;
    foreach(var b in batteries) {
        if(b.CubeGrid!=Me.CubeGrid) continue;
        power.value+=b.CurrentStoredPower; power.max+=b.MaxStoredPower;
        netMW+=b.CurrentOutput-b.CurrentInput;
    }
    foreach(var t in tanks) {
        if(t.CubeGrid!=Me.CubeGrid) continue;
        var r=t.BlockDefinition.SubtypeName.IndexOf("Hydrogen",StringComparison.OrdinalIgnoreCase)>=0?hydrogen:oxygen;
        r.value+=t.Capacity*t.FilledRatio; r.max+=t.Capacity;
    }
    power.Finish(dt,reset); hydrogen.Finish(dt,reset); oxygen.Finish(dt,reset);
    // АКБ отдают мгновенный баланс мощности, в том числе при полной зарядке.
    power.drain=netMW/3600;
}
double mass,gravity,velocity,maxMass,spare,liftPct;
double[] forces=new double[6];
string[] directions={"Вверх","Вниз","Вперёд","Назад","Влево","Вправо"};
int workingJets,activeDrills,goodDrills;
bool liftKnown;
void SampleFlight() {
    var m=controller.WorldMatrix;
    Vector3D[] axes={m.Up,m.Down,m.Forward,m.Backward,m.Left,m.Right};
    workingJets=activeDrills=goodDrills=0;
    for(int i=0;i<6;i++) forces[i]=0;
    foreach(var t in jets) {
        if(!t.IsWorking || t.CubeGrid!=Me.CubeGrid) continue;
        workingJets++;
        for(int i=0;i<6;i++) if(Vector3D.Dot(axes[i],t.WorldMatrix.Backward)>0.999) {
            forces[i]+=t.MaxEffectiveThrust; break;
        }
    }
    foreach(var d in drills) {
        if(d.CubeGrid!=Me.CubeGrid) continue;
        if(d.IsFunctional) goodDrills++;
        if(d.IsWorking && d.IsActivated) activeDrills++;
    }
    mass=ShipMass(); gravity=controller.GetNaturalGravity().Length(); velocity=controller.GetShipSpeed();
    liftKnown=gravity>0.05 && mass>0 && (!parked || forces[0]>0);
    if(liftKnown) {
        maxMass=forces[0]/(gravity*margin);
        spare=maxMass-mass;
        liftPct=100*(forces[0]/(mass*gravity)-1);
    }
}
void Sample() {
    bool dock=Docked();
    bool change=started && dock!=parked;
    bool reset=!started || resetTrip || (change && !dock);
    double dt=Math.Max(0.05,now-lastSample);
    if(change || !started) { nextHull=0; weighing=false; hull=0; }
    parked=dock;
    if(reset) tripTime=tripKg=0;
    else if(!parked || change) tripTime+=dt;
    SampleCargo(dt,reset,parked);
    SamplePower(dt,reset || change);
    SampleFlight();
    started=true; resetTrip=false; lastSample=now; nextSample=now+SampleSeconds;
}
double LoadPct() { return capacity<=0?-1:100*used/capacity; }
List<string> alerts=new List<string>();
bool critical;
void Warnings() {
    alerts.Clear(); critical=false;
    if(!parked && liftKnown && spare<=0) {
        critical=true;
        alerts.Add(liftPct<0?"Не хватает тяги вверх":"Исчерпан запас тяги");
    }
    if(LoadPct()>=cargoWarning) {
        if(LoadPct()>=99.5) critical=true;
        alerts.Add("Груз "+Pct(LoadPct()));
    }
    if(!parked && liftKnown && spare>0 && spare<maxMass*0.1) alerts.Add("Осталось "+Kg(spare));
    if(goodDrills<drills.Count) alerts.Add("Повреждены буры");
    if(drills.Count==0) alerts.Add("Буры не найдены");
    if(!parked && power.max>0 && power.Pct()<=lowBattery) alerts.Add("АКБ "+Pct(power.Pct()));
    if(!parked && hydrogen.max>0 && hydrogen.Pct()<=lowHydrogen) alerts.Add("Водород "+Pct(hydrogen.Pct()));
    if(!parked && oxygen.max>0 && oxygen.Pct()<10) alerts.Add("Кислород "+Pct(oxygen.Pct()));
}
// Приборная панель не трогает команды автопилота. Локальный запрос содержит
// идентификатор кабины, предмет обмена — только состояние и координаты.
int mode;
string dockState="",port="",link="",hint="",connector="",popup="";
double lastNav=-100,popupUntil,navHeight,offset,side,forward,mult,needed,available;
bool seenDock;
bool Online() { return now-lastNav<3; }
bool Navigating() { return Online() && (mode==1 || mode==3); }
bool Fault() { return Online() && mode==2; }
Vector3D ReadVector(string raw) {
    string[] p=raw.Split(',');
    return new Vector3D(long.Parse(p[0]),long.Parse(p[1]),long.Parse(p[2]))/1000;
}
void Receive() {
    int left=16;
    while(IGC.UnicastListener.HasPendingMessage && left-->0) {
        var msg=IGC.UnicastListener.AcceptMessage();
        if(msg.Tag==UiBus){ReadView(msg);continue;}
        if(msg.Tag!=Bus || !(msg.Data is string)) continue;
        var from=GridTerminalSystem.GetBlockWithId(msg.Source) as IMyProgrammableBlock;
        if(from==null || from.CubeGrid!=Me.CubeGrid) continue;
        try {
            var f=((string)msg.Data).Split('|'); int next;
            if(f.Length!=9 || !int.TryParse(f[0],out next) || next<0 || next>3) continue;
            var data=ReadVector(f[3]); var shift=ReadVector(f[4]); var force=ReadVector(f[8]);
            bool changed=next!=mode || dockState!=f[1] || !Online();
            if(changed && (next==2 || (next==0 && (Navigating() || f[1]!="Готово")))) {
                popup=f[1]; popupUntil=now+noticeSeconds;
            } else if(changed && (next==1 || next==3)) popupUntil=0;
            mode=next; dockState=f[1]; port=f[2]; navHeight=data.X; offset=data.Y; mult=data.Z;
            side=shift.X; forward=shift.Y; link=f[5]; hint=f[6]; connector=f[7];
            needed=force.X; available=force.Y; lastNav=now; seenDock=true;
        } catch(Exception) { Echo("Неверные данные AutoDock"); }
    }
}
// У каждого экрана свой список и независимый таймер. Длинные списки груза
// и добычи делятся на подстраницы до перехода к следующему разделу.
class Panel {
    public IMyTextSurface screen;
    public ContentType original;
    public string script;
    public Color background;
    public List<int> ids=new List<int>();
    public int current,sub;
    public double since,seconds;
    public float scale;
    public IMyTextPanel lcd;
    public string settings;
    public bool owned;
    public IMyCockpit owner;
    public object handle;
    public bool down;
    public double retry;
    public string[] picture;
    public Vector2 corner;
    public float unit,width;
    public void Restore() {
        if(!owned) return;
        screen.ScriptBackgroundColor=background;
        screen.Script=script; screen.ContentType=original; owned=false;
    }
}
List<Panel> panels=new List<Panel>();
int nav=-1,cabinCount;
string lcdErrors="";
List<IMyTextPanel> lcds=new List<IMyTextPanel>();
Dictionary<long,Panel> external=new Dictionary<long,Panel>();
void BindLcd() {
    lcdErrors="";
    lcds.Clear();
    var group=GridTerminalSystem.GetBlockGroupWithName(LcdGroup);
    if(group!=null) group.GetBlocksOfType<IMyTextPanel>(lcds,
        b=>b.CubeGrid==Me.CubeGrid && b.CustomName!="[KBI] Dock LCD" && b.CustomName!="[KBI] Nav LCD");
    // Порядок блоков в группе может меняться. Сохраняем таймеры по EntityId.
    lcds.Sort((a,b)=>a.EntityId.CompareTo(b.EntityId));
    var active=new Dictionary<long,Panel>();
    foreach(var lcd in lcds) {
        try {
            Panel p;
            string data=lcd.CustomData;
            if(!external.TryGetValue(lcd.EntityId,out p) || p.lcd!=lcd)
                p=new Panel{lcd=lcd,screen=lcd};
            if(p.settings!=data) {
                var ini=new MyIni();
                if(!string.IsNullOrWhiteSpace(data))
                    Require(ini.TryParse(data) && ini.ContainsSection(Section),"Проверь [KBI.Mining]");
                p.ids=PageIds(ini.Get(Section,"Pages").ToString("1"));
                p.seconds=Num(ini,"PageInterval",8,1,300);
                p.scale=(float)Num(ini,"FontScale",1,0.8,1.3);
                p.settings=data; p.current=p.sub=0; p.since=now;
            }
            active.Add(lcd.EntityId,p);
            panels.Add(p);
        } catch(Exception e) { lcdErrors+=lcd.CustomName+" — "+e.Message+"\n"; }
    }
    foreach(var old in external.Values) {
        if(old.lcd.CubeGrid!=Me.CubeGrid || active.ContainsKey(old.lcd.EntityId)) continue;
        try { old.Restore(); } catch(Exception) { }
    }
    external=active;
}
void Bind() {
    foreach(var old in panels) try { Detach(old);old.Restore(); } catch(Exception) { }
    watchAt=0;
    panels.Clear(); nav=-1;
    var provider=cab as IMyTextSurfaceProvider;
    if(provider==null || provider.SurfaceCount==0 || (plan.Count==1 && plan[0].Count==0)) return;
    for(int i=0;i<provider.SurfaceCount;i++)
        panels.Add(new Panel{screen=provider.GetSurface(i),since=now,seconds=interval,scale=fontScale});
    for(int i=0;i<plan.Count;i++) {
        var list=panels[Math.Min(i,panels.Count-1)].ids;
        foreach(int id in plan[i]) if(!list.Contains(id)) list.Add(id);
    }
    for(int i=0;i<panels.Count;i++) if(panels[i].ids.Count>0) nav=i;
    if(navIndex<panels.Count && panels[navIndex].ids.Count>0) nav=navIndex;
}
int Parts(int id) {
    if(id==2) return Math.Max(1,(cargo.Count+3)/4);
    if(id==3) return Math.Max(1,(ores.Count+2)/3);
    return 1;
}
void Turn(Panel panel,int direction) {
    int count=panel.ids.Count;
    if(count==0) return;
    panel.sub+=direction;
    if(panel.sub>=Parts(panel.ids[panel.current])) {
        panel.current=(panel.current+1)%count; panel.sub=0;
    } else if(panel.sub<0) {
        panel.current=(panel.current+count-1)%count;
        panel.sub=Parts(panel.ids[panel.current])-1;
    }
    panel.since=now;
}
void Command(string arg) {
    string[] words=arg.Trim().ToUpperInvariant().Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);
    if(words.Length==0) return;
    var cmd=words[0];
    if(cmd=="RESET") { resetTrip=true; nextSample=0; }
    else if(cmd=="REFRESH") { nextScan=nextSample=0; nextHull=0; }
    else if(cmd=="ACK") popupUntil=0;
    else if(cmd=="SCREENS") numbersUntil=now<numbersUntil?0:now+10;
    else if(cmd=="NEXT" || cmd=="PREV") {
        int id=-1;
        if(words.Length>1) Require(int.TryParse(words[1],out id) && id>=0 && id<panels.Count,"Проверь номер экрана");
        for(int i=0;i<panels.Count;i++) if(i==id || id<0) Turn(panels[i],cmd=="NEXT"?1:-1);
    } else Echo("Команды SCREENS, NEXT, PREV, RESET, ACK, REFRESH");
}

// Разметка в условных 512 единицах. Учитываем смещение рабочей области
// внутри текстуры и фактическую ширину надписей в игровом шрифте.
Color bg=new Color(12,15,18),card=new Color(33,38,43),rail=new Color(59,64,67),
    yellow=new Color(255,201,23),amber=new Color(255,139,25),red=new Color(255,73,53),
    green=new Color(123,222,141),white=new Color(250,248,238),soft=new Color(181,189,193);
MySpriteDrawFrame frame;
IMyTextSurface output;
Vector2 origin;
float unit,w,textScale;
StringBuilder buf=new StringBuilder();
Vector2 At(float x,float y) { return origin+new Vector2(x,y)*unit; }
void Box(float x,float y,float a,float b,Color c,float angle=0) {
    if(a<=0 || b<=0) return;
    frame.Add(new MySprite(SpriteType.TEXTURE,"SquareSimple",At(x+a/2,y+b/2),
        new Vector2(a,b)*unit,c,null,TextAlignment.CENTER,angle));
}
void Dot(float x,float y,float d,Color c) {
    frame.Add(new MySprite(SpriteType.TEXTURE,"Circle",At(x,y),new Vector2(d*unit),c));
}
void Txt(string s,float x,float y,float size,Color color,float room,TextAlignment align=TextAlignment.LEFT) {
    if(string.IsNullOrEmpty(s) || room<=0) return;
    float scale=size*unit*textScale;
    buf.Clear(); buf.Append(s);
    var px=output.MeasureStringInPixels(buf,"Debug",scale);
    float fit=Math.Min(1,room*unit/Math.Max(1,px.X));
    var t=MySprite.CreateText(s,"Debug",color,scale*fit,align);
    t.Position=At(x,y)-new Vector2(0,px.Y*fit/2);
    frame.Add(t);
}
void Right(string s,float x,float y,float size,Color c,float room) {
    Txt(s,x,y,size,c,room,TextAlignment.RIGHT);
}
void Mid(string s,float x,float y,float size,Color c,float room) {
    Txt(s,x,y,size,c,room,TextAlignment.CENTER);
}
void Tape(float x,float y,int count) {
    for(int i=0;i<count;i++) Box(x+i*15,y,8,21,bg,0.44f);
}
void Bar(float x,float y,float width,float h,double ratio,Color c) {
    float part=(float)Math.Min(1,Math.Max(0,ratio));
    Box(x,y,width,h,rail); Box(x,y,width*part,h,c);
    if(h>10) for(int i=1;i<10;i++) Box(x+i*width/10-1,y,2,h,bg);
}
void Pair(float y,string label,string value,Color color) {
    Box(15,y,w-30,44,card);
    Txt(label,26,y+22,0.86f,soft,(w-54)*0.51f);
    Right(value,w-26,y+22,0.99f,color,(w-54)*0.47f);
}
string Pct(double n) { return n<0?"—":n.ToString("0.#")+"%"; }
string Kg(double kg) {
    return Math.Abs(kg)>=1000 ? (kg/1000).ToString("0.##")+" т":kg.ToString("0.#")+" кг";
}
string Litres(double n) { return n>=10000?(n/1000).ToString("0.#")+" м³":Math.Round(n)+" л"; }
string Force(double n) { return n>=1000000?(n/1000000).ToString("0.##")+" МН":(n/1000).ToString("0.#")+" кН"; }
string Clock(double s) {
    if(s<0 || double.IsNaN(s)) return "—";
    if(s>359999) return ">99 ч";
    int v=(int)s;
    return v>=3600?v/3600+" ч "+(v/60%60)+" мин":v/60+" мин "+(v%60)+" с";
}
string LeftTime(Reserve r) {
    if(r.max<=0) return "Нет блоков";
    if(r.value<=0) return "Пусто";
    if(r.drain<0) return "Пополнение";
    if(r.drain<=r.max/1000000) return "Нет расхода";
    return Clock(r.value/r.drain);
}
string SpareText() {
    if(gravity<=0.05) return "Невесомость";
    if(!liftKnown) return parked && forces[0]<=0?"Тяга выкл.":"Расчёт";
    return Kg(spare);
}
Color LoadColor() { return LoadPct()>=99.5?red:LoadPct()>=cargoWarning?amber:yellow; }
Color LiftColor() { return !liftKnown?soft:spare<0?red:spare<maxMass*0.1?amber:green; }
string[] titles={"ЭКРАН","ОБЗОР","ГРУЗ","ДОБЫЧА","ТЯГА","ЭНЕРГИЯ","АВТОСТЫКОВКА","НАВИГАЦИЯ"};
void Header(int id,int sub,int parts) {
    Box(0,0,w,512,bg); Box(0,0,w,40,yellow);
    Txt("[KBI] KOTBUZ INDUSTRIES",14,20,0.74f,bg,w-190);
    Tape(w-164,9,4);
    Right("v"+VersionNo,w-12,20,0.7f,bg,94);
    Txt(titles[id],16,69,1.15f,yellow,w-175);
    Right(parts>1?(sub+1)+" / "+parts:"0"+id+" / 07",w-17,69,0.83f,soft,134);
    Box(15,93,w-30,2,rail);
}
void Footer() {
    string s=parked?"Стоянка":"Рейс  "+Clock(tripTime);
    Color c=yellow;
    if(seenDock && !Online()) { s="Нет данных AutoDock"; c=amber; }
    if(now<popupUntil) { s=popup; c=green; }
    if(alerts.Count>0 && (critical || now>=popupUntil)) {
        s=alerts[(int)(now/3)%alerts.Count]; c=critical?red:amber;
    }
    if(mode==3 && Online()) { s=dockState; c=amber; }
    if(Fault()) { s=dockState; c=red; }
    if(configError!="") { s=configError; c=red; }
    Box(0,458,w,54,c); Tape(13,474,3);
    Txt(s,69,484,0.99f,bg,w-85);
}
void Overview() {
    Txt("ЗАГРУЗКА",16,136,0.85f,soft,w*0.46f);
    Right(Pct(LoadPct()),w-15,133,1.6f,LoadColor(),w*0.48f);
    Bar(16,164,w-32,19,LoadPct()/100,LoadColor());
    Pair(197,"Масса"+(parked?" ~":""),mass>0?Kg(mass):"Расчёт",white);
    Pair(247,"Можно взять",SpareText(),LiftColor());
    Pair(297,"Буры в работе",activeDrills+" / "+drills.Count,activeDrills>0?green:soft);
    Pair(347,"АКБ  /  H2",Pct(power.Pct())+" / "+Pct(hydrogen.Pct()),yellow);
    Pair(397,"Скорость",velocity.ToString("0.0")+" м/с",white);
}
void CargoPage(int sub) {
    Txt(Litres(used)+" / "+Litres(capacity),16,122,0.95f,white,w-172);
    Right(Pct(LoadPct()),w-16,122,1.05f,LoadColor(),135);
    Bar(16,144,w-32,12,LoadPct()/100,LoadColor());
    Txt("Свободно "+Litres(Math.Max(0,capacity-used)),16,178,0.74f,soft,w*0.52f);
    Right("Груз "+Kg(cargoMass),w-16,178,0.74f,soft,w*0.4f);
    if(cargo.Count==0) Mid("Нет груза",w/2,300,1.1f,soft,w-44);
    for(int i=0;i<4 && sub*4+i<cargo.Count;i++) {
        var m=cargo[sub*4+i]; float y=202+i*61;
        Box(15,y,w-30,55,card);
        Txt(m.label,25,y+21,0.9f,white,w*0.55f);
        Right(Kg(m.kg),w-24,y+21,0.97f,yellow,w*0.33f);
        Bar(24,y+43,w-48,5,m.kg/Math.Max(0.001,cargoMass),m.ore?yellow:soft);
    }
}
void Mining(int sub) {
    Txt("Буры  "+activeDrills+" в работе",16,123,0.87f,white,w*0.46f);
    Right("Исправны "+goodDrills+"/"+drills.Count,w-16,123,0.8f,goodDrills<drills.Count?red:green,w*0.45f);
    Txt("Рейс  "+Clock(tripTime),16,162,0.8f,soft,w*0.46f);
    Right(Kg(tripKg)+"  /  "+Kg(oreRate)+"/мин",w-16,162,0.83f,yellow,w*0.46f);
    string eta=capacity<=0?"—":used>=capacity?"Заполнен":volumeRate>0.01?Clock((capacity-used)/volumeRate):"—";
    Txt("До полного  "+eta,16,198,0.75f,soft,w*0.53f);
    Right("Камень  "+Pct(cargoMass>0?100*stone/cargoMass:0),w-16,198,0.75f,amber,w*0.39f);
    if(ores.Count==0) Mid("Нет добытой руды",w/2,322,1,soft,w-40);
    for(int i=0;i<3 && sub*3+i<ores.Count;i++) {
        var m=ores[sub*3+i]; float y=223+76*i;
        Box(15,y,w-30,68,card);
        Txt(m.label,25,y+21,0.83f,white,w*0.5f);
        Right(Kg(m.rate)+"/мин",w-25,y+21,0.87f,yellow,w*0.38f);
        Txt("За рейс  "+Kg(m.total),25,y+50,0.68f,soft,w*0.46f);
        Bar(w*0.54f,y+46,w*0.46f-26,8,m.total/Math.Max(0.001,tripKg),yellow);
    }
}
void Thrust() {
    Txt("Двигатели "+workingJets+"/"+jets.Count,16,122,0.82f,white,w*0.55f);
    Right((gravity/9.81).ToString("0.00")+" g",w-16,122,0.94f,yellow,w*0.36f);
    // Условный вид сверху. Нос корабля направлен к верхней кромке экрана.
    float cx=w/2;
    Box(cx-1,151,2,155,rail);
    Box(cx-8,153,6,18,yellow,0.65f); Box(cx+2,153,6,18,yellow,-0.65f);
    Box(cx-12,190,24,80,soft); Box(cx-8,194,16,24,yellow);
    Box(cx-8,223,16,41,card);
    for(int k=-1;k<=1;k+=2) {
        float px=cx+22*k;
        Box(px-5,207,10,47,soft); Box(px-4,212,8,26,card);
        Box(px-5,258,10,5,yellow);
        Box(px-5,268,10,4,amber);
    }
    Dot(cx,241,12,yellow); Dot(cx,241,6,card);
    double peak=1;
    for(int i=0;i<6;i++) peak=Math.Max(peak,forces[i]);
    for(int i=0;i<6;i++) {
        float a=(w-102)/2,x=15+i%2*(a+72),y=149+55*(i/2);
        Box(x,y,a,49,card);
        Txt(directions[i],x+9,y+19,0.78f,soft,a*0.4f);
        Right(Force(forces[i]),x+a-9,y+19,0.81f,forces[i]<=0?amber:white,a*0.5f);
        Bar(x+9,y+39,a-18,5,forces[i]/peak,i==0?yellow:soft);
    }
    Pair(316,"Запас тяги",liftKnown?liftPct.ToString("+0.#;-0.#;0")+"%":"—",LiftColor());
    Pair(364,"Макс. масса",liftKnown?Kg(maxMass):"—",white);
    Box(15,414,w-30,35,card);
    Txt("Можно взять",26,431,0.77f,soft,w*0.45f);
    Right(SpareText(),w-25,431,0.85f,LiftColor(),w*0.42f);
}
void EnergyRow(float y,string label,Reserve r,double threshold,string amount) {
    Color c=r.max<=0?soft:r.Pct()<=threshold?amber:yellow;
    Box(15,y,w-30,106,card);
    Txt(label,26,y+23,0.9f,white,w*0.58f);
    Right(Pct(r.Pct()),w-26,y+23,1.05f,c,w*0.29f);
    Bar(26,y+48,w-52,14,r.Pct()/100,c);
    Txt(r.max<=0?"—":amount,26,y+84,0.74f,soft,w*0.43f);
    Right(LeftTime(r),w-26,y+84,0.74f,white,w*0.43f);
}
void Energy() {
    EnergyRow(106,"Аккумуляторы",power,lowBattery,power.value.ToString("0.##")+" МВт·ч");
    EnergyRow(222,"Водород",hydrogen,lowHydrogen,Litres(hydrogen.value));
    EnergyRow(338,"Кислород",oxygen,10,Litres(oxygen.value));
}
void Navigation() {
    if(!Online()) {
        Mid(seenDock?"Данные устарели":"Нет данных AutoDock",w/2,237,1.05f,amber,w-48);
        Mid("Нужен AutoDock v1.8.0 или новее",w/2,294,0.8f,soft,w-44);
        return;
    }
    Txt(dockState,16,124,0.95f,mode==3?amber:yellow,w*0.62f);
    Right(port==""?"—":port,w-16,124,0.85f,white,w*0.29f);
    if(port=="") { Mid("Сначала SAVE_DOCK",w/2,270,1,soft,w-42); return; }
    float x=w*0.26f,y=277,r=101;
    double range=Math.Max(0.5,Math.Pow(10,Math.Ceiling(Math.Log10(Math.Max(offset,0.01)))));
    for(int i=3;i>0;i--) {
        float d=r*2*i/3;
        Dot(x,y,d,rail); Dot(x,y,d-3,bg);
    }
    Box(x-r-6,y-1,2*r+12,2,rail); Box(x-1,y-r-6,2,2*r+12,rail);
    Dot(x,y,15,green); Dot(x,y,9,bg);
    float tx=x+r*(float)(side/range),ty=y-r*(float)(forward/range);
    Dot(tx,ty,21,bg); Dot(tx,ty,14,yellow);
    Mid("Радиус "+range.ToString("0.#")+" м",x,407,0.71f,soft,w*0.45f);
    float col=w*0.52f,room=w-col-16;
    Txt("ВЫСОТА",col,172,0.68f,soft,room);
    Txt(navHeight.ToString("0.00")+" м",col,209,1.07f,white,room);
    Txt("СМЕЩЕНИЕ",col,255,0.68f,soft,room);
    Txt(offset.ToString("0.00")+" м",col,292,1.07f,yellow,room);
    Txt(mult>0?"СКОРОСТЬ  x"+mult.ToString("0.00"):"СКОРОСТЬ",col,338,0.67f,soft,room);
    Txt(velocity.ToString("0.00")+" м/с",col,375,1.05f,white,room);
    Txt(connector+" / "+link,col,421,0.71f,soft,room);
}
void ErrorCard() {
    Box(0,43,w,411,bg);
    Box(15,76,w-30,55,red);
    Mid("АВТОСТЫКОВКА",w/2,104,1.04f,bg,w-60);
    Mid(dockState,w/2,190,1.25f,white,w-46);
    if(needed>0) {
        Pair(246,"Нужно",Force(needed*1000),white);
        Pair(298,"Доступно",Force(available*1000),red);
    } else {
        Pair(246,"Площадка",port,white);
        Pair(298,"Разъём",connector,white);
    }
    Mid(hint,w/2,393,0.97f,yellow,w-40);
}
// На кабину пишет только Dashboard. Даже во время ошибки AutoDock
// внешняя панель Navigation остаётся под управлением второго ПБ.
const string UiBus="KBI.NAV.UI.1";
IMyProgrammableBlock navigator;
string[] view;
double viewUntil,watchAt,touchRetry,holdUntil;
bool ViewOnline(){
    return view!=null && now<viewUntil && navigator!=null && navigator.IsWorking &&
        navigator.CubeGrid==Me.CubeGrid && navigator.CustomName=="[KBI] Navigation";
}
void Watch(){
    if(now<watchAt||navigator==null||!navigator.IsWorking||navigator.CubeGrid!=Me.CubeGrid)return;
    for(int i=0;i<cabinCount;i++)if(panels[i].ids.Contains(7)){
        IGC.SendUnicastMessage(navigator.EntityId,UiBus,"WATCH");watchAt=now+.9;return;
    }
}
void ReadView(MyIGCMessage msg){
    if(navigator==null||msg.Source!=navigator.EntityId||!(msg.Data is string))return;
    string[] a=((string)msg.Data).Split('|');
    if(a.Length!=33 || (a[0]!="M" && a[0]!="F" && a[0]!="O" && a[0]!="P" && a[0]!="D"))return;
    view=a;viewUntil=now+2.5;
}
Func<IMyCubeBlock,IMyTextSurface,object> createTouch;
Action<IMyCubeBlock,IMyTextSurface> removeTouch;
Func<object,object> mouse;
Func<object,bool> pressed,inside;
Func<object,Vector2> cursorXY;
bool LoadTouch(){
    if(createTouch!=null)return true;
    if(now<touchRetry)return false;
    touchRetry=now+5;
    var prop=Me.GetProperty("2668820525");
    var typed=prop==null?null:prop.As<IReadOnlyDictionary<string,Delegate>>();
    var api=typed==null?null:typed.GetValue(Me);
    if(api==null)return false;
    mouse=(Func<object,object>)api["TouchScreen_GetMouse1"];
    pressed=(Func<object,bool>)api["ButtonState_IsPressed"];
    inside=(Func<object,bool>)api["TouchScreen_IsOnScreen"];
    cursorXY=(Func<object,Vector2>)api["TouchScreen_GetCursorPosition"];
    removeTouch=(Action<IMyCubeBlock,IMyTextSurface>)api["RemoveTouchScreen"];
    createTouch=(Func<IMyCubeBlock,IMyTextSurface,object>)api["CreateTouchScreen"];
    return true;
}
void Detach(Panel p){
    if(p.handle!=null)try{removeTouch(p.owner,p.screen);}catch(Exception){}
    p.owner=null;p.handle=null;p.picture=null;
}
void Attach(Panel p){
    if(view[1]!="1"){Detach(p);return;}
    if(p.handle!=null||now<p.retry)return;
    try{
        if(!LoadTouch())return;
        p.owner=cab;p.handle=createTouch(cab,p.screen);
        // Не переносим удерживаемую кнопку с предыдущей страницы.
        p.down=p.handle!=null && pressed(mouse(p.handle));
    }catch(Exception){Detach(p);}
    if(p.handle==null)p.retry=now+5;
}
string[] navActions={"PREV","FILTER","NEXT","ADD","SHARE","SCAN","GO","HOME","ABORT"};
string[] navLabels={"Назад","","Далее","Метка","Поделиться","Поиск","Старт","Домой","Стоп"};
// Координаты привязаны к последнему кадру именно этого дисплея.
string FlightAction(string[] a,int i){
    if(i==8)return "ABORT";
    if(a[4].StartsWith("F"))return i==6?"PAUSE":i==7&&a[4].StartsWith("F1")?"HOLD":"";
    return i==6&&a[4].StartsWith("P")?"RESUME":i==7?"HOLD":i==0?"CHECK":"";
}
string FlightLabel(string[] a,int i){
    string cmd=FlightAction(a,i);
    return cmd=="ABORT"?"Стоп":cmd=="PAUSE"?"Пауза":cmd=="HOLD"?(a[4]=="F11"?"Отпустить":"Держать"):
        cmd=="RESUME"?"Продолжить":cmd=="CHECK"?"Проверка":"";
}
string Hit(string[] a,float x,float y,float width){
    if(x<0||x>=width||y<0||y>=512)return "";
    if(a[0]=="O"){
        if(y>=425)return "CANCEL";
        if(y<70||y>=420)return "";
        return "ORE "+a[23+(int)((y-70)/70)*2+(x>=width/2?1:0)];
    }
    if(a[0]=="M"&&y>=40&&y<78)return x<width/2?"HOLD":"CHECK";
    if(y>=78&&y<258&&a[0]=="M"){
        string key=a[11+(int)((y-78)/45)*3];
        return key==""?"":"PIN "+key;
    }
    if(y<350)return "";
    int i=(int)((y-350)/54)*3+Math.Min(2,(int)(x*3/width));
    return a[0]=="M"?navActions[i]:FlightAction(a,i);
}
void TouchInput(){
    if(!ViewOnline()||view[1]!="1"||now<numbersUntil||Fault()&&now<popupUntil)return;
    for(int i=0;i<cabinCount;i++){
        var p=panels[i];
        if(p.handle==null||p.picture==null||p.owner!=cab)continue;
        try{
            bool down=pressed(mouse(p.handle)),edge=down&&!p.down;p.down=down;
            if(!edge||!inside(p.handle))continue;
            var xy=(cursorXY(p.handle)-p.corner)/p.unit;
            var a=p.picture;string action=Hit(a,xy.X,xy.Y,p.width);
            if(Navigating()&&action!="PAUSE"&&action!="ABORT")continue;
            if(action=="")continue;
            holdUntil=now+10;
            IGC.SendUnicastMessage(navigator.EntityId,UiBus,"TAP|"+a[0]+"|"+a[5]+"|"+action);
            return;
        }catch(Exception){Detach(p);p.retry=now+5;}
    }
}
// При взлёте, стыковке и ошибке отдаём приоритет штатным страницам.
// После завершения показываем 7 целый интервал, даже если на ней есть соседи.
int CurrentPage(Panel p,bool numbers,bool focus,bool alert){
    int slot=p.ids.IndexOf(7);
    if(slot>=0){
        bool live=ViewOnline();
        if(focus || (live && view[0]!="M")){
            p.current=slot;p.sub=0;
        }
        if(numbers||focus||alert||(p.current==slot&&
           (now<holdUntil || live&&(view[0]!="M"||view[2]=="1"))))p.since=now;
    }
    if(!numbers&&!focus&&now-p.since>=p.seconds)Turn(p,1);
    return numbers?0:focus?6:p.ids[p.current];
}
void NavPage(Panel p){
    Box(0,0,w,512,bg);Box(0,0,w,40,yellow);
    Txt("[KBI] KOTBUZ INDUSTRIES",12,20,.78f,bg,w-150);
    Right("v"+VersionNo,w-12,20,.7f,bg,110);
    if(!ViewOnline()){
        Mid("Нет данных Navigation",w/2,209,1,yellow,w-40);
        Mid("Проверь [KBI] Navigation 1.2",w/2,267,.78f,white,w-40);
        return;
    }
    Attach(p);
    var a=view;
    if(a[0]=="O"){
        Mid("Поиск руды",w/2,55,.74f,yellow,w-30);
        for(int i=0;i<10;i++){
            float x=i%2*w/2,y=70+i/2*70;
            Box(x+3,y,w/2-6,65,card);Mid(a[23+i],x+w/4,y+32,1,white,w/2-24);
        }
        Mid("Отмена",w/2,460,1,yellow,w-30);
    }else{
        Txt(a[0]=="M"?"Держать":a[3],12,57,.73f,yellow,w*.46f);
        Right(a[0]=="M"?"Проверка":"Навигация  /  07",w-12,57,.72f,soft,w*.48f);
        if(a[0]=="D"){
            for(int j=0;j<6;j++)Txt(a[11+j],12,96+j*37,.8f,j>=4?yellow:white,w-24);
        }else if(a[0]=="P"){
            Txt(a[7],12,112,1,yellow,w-24);Txt(a[8],12,172,.95f,white,w-24);
            Txt("Ручное управление",12,240,.85f,white,w-24);
        }else if(a[0]=="M"){
            for(int i=0;i<4;i++){
                int k=11+i*3;if(a[k]=="")continue;
                bool sel=a[k]==a[5];float y=78+i*45;
                Box(5,y,w-10,41,sel?yellow:card);
                Txt(a[k+1],13,y+20,.86f,sel?bg:white,w*.64f);
                Right(a[k+2],w-14,y+20,.83f,sel?bg:white,w*.29f);
            }
            Txt(a[7],12,281,.77f,yellow,w-115);Right(a[10]+" шт.",w-12,281,.71f,soft,95);
        }else{
            Txt(a[7],12,109,1.08f,yellow,w-24);Txt(a[8],12,165,.97f,white,w-24);
            Txt((a[4]=="F11"?"":"По дуге   ")+a[9],12,219,.86f,white,w-24);Txt(a[10],12,274,.85f,yellow,w-24);
        }
        Txt(a[6],12,324,.76f,white,w-24);
        for(int i=0;i<9;i++){
            float x=i%3*w/3,y=350+i/3*54;
            bool disabled=a[0]!="M"&&FlightAction(a,i)=="";
            Box(x+3,y,w/3-6,49,i==8?red:disabled?bg:i>=6?yellow:card);
            Mid(a[0]!="M"?FlightLabel(a,i):i==1?a[4]:navLabels[i],x+w/6,y+24,.81f,disabled?rail:i>=6?bg:white,w/3-18);
        }
    }
    p.picture=a;p.corner=origin;p.unit=unit;p.width=w;
}

void Draw(Panel p,int index) {
    if(p.lcd!=null && p.lcd.CubeGrid!=Me.CubeGrid) return;
    var s=p.screen;
    if(s==null || s.SurfaceSize.X<=0 || s.SurfaceSize.Y<=0) return;
    bool numbers=now<numbersUntil;
    bool focus=(index==nav || p.ids.Contains(7)) && Navigating();
    bool alert=Fault() && now<popupUntil;
    if(p.ids.Count==0 && !numbers) { p.Restore(); return; }
    if(!p.owned) {
        p.original=s.ContentType; p.script=s.Script; p.background=s.ScriptBackgroundColor; p.owned=true;
    }
    if(s.ContentType!=ContentType.SCRIPT) s.ContentType=ContentType.SCRIPT;
    if(!string.IsNullOrEmpty(s.Script)) s.Script="";
    if(s.ScriptBackgroundColor!=bg) s.ScriptBackgroundColor=bg;
    output=s; textScale=p.scale;
    unit=Math.Min(s.SurfaceSize.X,s.SurfaceSize.Y)/512f;
    w=Math.Min(1024,s.SurfaceSize.X/unit);
    origin=(s.TextureSize-new Vector2(w,512)*unit)*0.5f;
    int id=CurrentPage(p,numbers,focus,alert);
    bool managed=focus&&id==6&&ViewOnline()&&view[0]=="F"&&p.ids.Contains(7)&&!alert;
    if((id!=7&&!managed) || alert || !ViewOnline())Detach(p);
    int parts=Parts(id);
    if(!focus && !numbers && p.sub>=parts) p.sub=0;
    frame=s.DrawFrame();
    try {
        if(id==7 && !alert){NavPage(p);return;}
        Header(id,focus?0:p.sub,parts);
        if(numbers) {
            Mid(index.ToString(),w/2,239,4.4f,yellow,w-60);
            Mid("Номер дисплея",w/2,371,0.94f,soft,w-50);
        } else if(Fault() && now<popupUntil) ErrorCard();
        else {
            if(id==1) Overview();
            if(id==2) CargoPage(p.sub);
            if(id==3) Mining(p.sub);
            if(id==4) Thrust();
            if(id==5) Energy();
            if(id==6) Navigation();
        }
        Footer();
        if(managed){
            Attach(p);p.picture=view;p.corner=origin;p.unit=unit;p.width=w;
            Box(0,458,w/3,54,yellow);Mid("Пауза",w/6,485,.81f,bg,w/3-14);
            Box(w*2/3,458,w/3,54,red);Mid("Стоп",w*5/6,485,.81f,white,w/3-14);
        }
        if(!numbers && !focus && (p.ids.Count>1 || parts>1))
            Box(0,452,w*(float)Math.Min(1,(now-p.since)/p.seconds),4,yellow);
    } finally { frame.Dispose(); }
}
public Program() {
    Runtime.UpdateFrequency=UpdateFrequency.Update10;
    if(string.IsNullOrWhiteSpace(Me.CustomData)) Me.CustomData=Defaults;
}
public void Main(string argument,UpdateType source) {
    now+=Runtime.TimeSinceLastRun.TotalSeconds;
    // Между кадрами проверяем только нажатия. Сбор статистики остаётся на Update10.
    if(Me.CustomName=="[KBI] Mining Dashboard" && config==Me.CustomData)TouchInput();
    if(source==UpdateType.Update1 && string.IsNullOrEmpty(argument))return;
    Echo("[KBI] KOTBUZ INDUSTRIES  v"+VersionNo);
    if(Me.CustomName!="[KBI] Mining Dashboard") {
        Echo("Назови блок [KBI] Mining Dashboard"); return;
    }
    if(config!=Me.CustomData || plan.Count==0) {
        config=Me.CustomData;
        try { Settings(); configError=""; }
        catch(Exception e) { configError=e.Message; }
    }
    if(configError!="") Echo(configError);
    if(plan.Count==0) return;
    try {
        bool refresh=string.Equals((argument??"").Trim(),"REFRESH",StringComparison.OrdinalIgnoreCase);
        if(refresh) Command("REFRESH");
        if(now>=nextScan) Scan();
        if(lcdErrors!="") Echo(lcdErrors);
        if(controller==null || controller.CubeGrid!=Me.CubeGrid) { Echo("Нужен [KBI] Pilot или [KBI] Cockpit"); return; }
        if(panels.Count==0) { Echo("Нет экранов. Проверь Screens и группу "+LcdGroup); return; }
        Receive();Watch();
        if(!refresh) try { Command(argument??""); } catch(Exception e) { Echo(e.Message); }
        if(now>=nextSample) { Sample(); Warnings(); }
        if(parked) Weigh();
        Echo("Экранов "+panels.Count+"   Груз "+Pct(LoadPct()));
        Echo("AutoDock  "+(Online()?dockState:"Нет данных"));
        if(nav<0 && external.Count==0) { Echo("Назначь страницы в Screens"); return; }
        if(now>=nextClaim) {
            // Ноль запрашивает телеметрию без захвата дисплеев AutoDock.
            IGC.SendBroadcastMessage(Bus,nav<0?0L:cab.EntityId,TransmissionDistance.CurrentConstruct);
            nextClaim=now+0.9;
        }
        bool interactive=false;
        for(int i=0;i<panels.Count;i++) {
            try { Draw(panels[i],i); } catch(Exception e) { Detach(panels[i]);Echo("Экран "+i+"  "+e.Message); }
            if(panels[i].handle!=null)interactive=true;
        }
        var frequency=interactive?UpdateFrequency.Update1|UpdateFrequency.Update10:UpdateFrequency.Update10;
        if(Runtime.UpdateFrequency!=frequency)Runtime.UpdateFrequency=frequency;
    } catch(Exception e) {
        nextScan=now+1;
        Echo("Проверка блоков  "+e.Message);
    }
}
