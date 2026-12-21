/*
 * ================================================================
 * [KBI] KOTBUZ INDUSTRIES  |  Energy Monitor v1.0.0
 * 1.0.0 — шесть экранов, учёт по блокам и системам, журнал за час.
 * ================================================================
 * 1. Установи на базе программируемый блок [KBI] Energy Monitor.
 *    Вставь весь файл и сохрани. Скрипт управляет только своими экранами.
 *    После первой компиляции меняй параметры в «Пользовательские данные»
 *    программируемого блока. Текст Defaults ниже — только начальный шаблон.
 * 2. Назови отдельные квадратные или широкие LCD (любые из шести):
 *    [KBI] Energy Overview     общая мощность, баланс и запас
 *    [KBI] Energy Production   источники, мощность и доли
 *    [KBI] Energy Consumption  потребители и подключённые корабли
 *    [KBI] Energy History      графики базы за 5, 15, 30 или 60 минут
 *    [KBI] Energy Batteries    накопители и прогноз
 *    [KBI] Energy Flow         анимированная схема распределения
 *    Режим и оформление этих панелей заменяются автоматически.
 * 3. Для учёта цехов создай группы вида [KBI] System Refinery,
 *    [KBI] System Hangar и т. п. Группы и имена с [KBI-D01], [KBI-D02]
 *    распознаются автоматически. При пересечении явная группа важнее
 *    буровой, среди равных берётся первая по алфавиту. Двойного учёта нет.
 * 4. Назначь кнопкам действие «Запустить» с нужным аргументом:
 *    MODE — следующий вид потребления. TYPES / BLOCKS / SYSTEMS / SHIPS
 *    выбирают типы, блоки, комплексы или отдельные пристыкованные корабли.
 *    NEXT / PREV — страницы текущего вида. BAT+ / BAT- — страницы АКБ.
 *    POWER+ / POWER- — страницы отдельных генераторов, POWER — сводка.
 *    TIME — смена интервала истории. TIME 5 / TIME 15 / TIME 30 / TIME 60.
 *    REFRESH — перечитать настройки, группы и LCD. Пересборка также автоматическая.
 * 5. В баланс базы входят механические подсетки. Остальные видимые через
 *    терминал конструкции выводятся в SHIPS. Объединённые соединительным
 *    блоком Merge Block сетки игра считает одной конструкцией.
 *    Нагрузка — фактический электрический вход оборудования, без зарядки АКБ.
 *    Блоки без доступного электрического входа не получают выдуманную мощность.
 *    В списке блоков показаны потребители с ненулевой нагрузкой.
 *    Баланс = генерация минус нагрузка базы. При обмене с кораблями он может
 *    отличаться от изменения запаса. Схема потоков условная, кабели не отслеживает.
 *    Прогноз основан на изменении запаса за время наблюдения, без кораблей.
 *    История хранится в Storage при сохранении мира, шаг около 10 игровых секунд.
 */
const string Defaults=@"[KBI.Energy]
; Префикс имён экранов (к нему прибавляется пробел и английское имя)
Prefix=[KBI] Energy
; Предупреждение и критический заряд в процентах
Warning=30
Critical=15
; Период повторного поиска блоков и групп в секундах
ScanSeconds=15
; Интервал при первом запуске или после изменения этого параметра
Minutes=30
";
const string VersionNo="1.0.0", Section="KBI.Energy";
const int Capacity=360, PageSize=6;
readonly string[] names={"Overview","Production","Consumption","History","Batteries","Flow"};
readonly string[] titles={"ЭНЕРГОСИСТЕМА","ПРОИЗВОДСТВО","ПОТРЕБЛЕНИЕ","ИСТОРИЯ БАЗЫ","АККУМУЛЯТОРЫ","ПОТОКИ ЭНЕРГИИ"};
readonly string[] modes={"ПО ТИПАМ","ПО БЛОКАМ","ПО СИСТЕМАМ","КОРАБЛИ"};
readonly int[] periods={5,15,30,60};
readonly MyDefinitionId powerId=MyDefinitionId.Parse("GasProperties/Electricity");
IMyTextPanel[] lcd=new IMyTextPanel[6];
string prefix,settings,message="";
double warning,critical,scanSeconds,scanAge=999,clock,logTime;
double animationTime,sampleTime;
bool animated;
int period=2,configured,mode,page,batPage,genPage=-1,screen;
bool refresh=true,hasData;
class Row {
    public string name;
    public double value,max,charge,discharge;
    public int count,active;
    public Row(string label) { name=label; }
}
class Data {
    public double supply,limit,load,input,output,stored,capacity,shipLoad,shipGen;
    public int unseen;
    public List<Row> types=new List<Row>(),systems=new List<Row>(),blocks=new List<Row>(),
        sources=new List<Row>(),units=new List<Row>(),bats=new List<Row>(),ships=new List<Row>();
    public Dictionary<string,Row> lookup=new Dictionary<string,Row>();
    public double Percent { get { return capacity>0 ? stored*100/capacity : -1; } }
    public Row Bucket(string key,string label,List<Row> list) {
        Row r;
        if(!lookup.TryGetValue(key,out r)) {
            r=new Row(label); list.Add(r); lookup.Add(key,r);
        }
        return r;
    }
}
Data data=new Data(),next=new Data();
class Entry {
    public IMyTerminalBlock block;
    public string system,kind,ship,shipName;
    public Sandbox.Game.EntityComponents.MyResourceSinkComponent sink;
}
List<Entry> entries=new List<Entry>();
List<IMyTerminalBlock> all=new List<IMyTerminalBlock>(),members=new List<IMyTerminalBlock>();
List<IMyBlockGroup> groups=new List<IMyBlockGroup>();
Dictionary<long,string> assigned=new Dictionary<long,string>();
Dictionary<long,IMyTerminalBlock> grids=new Dictionary<long,IMyTerminalBlock>();
List<IMyTerminalBlock> visitors=new List<IMyTerminalBlock>();
int cursor,groupCursor;
bool indexing;
double rate,referenceEnergy,referenceCapacity,rateTime;
bool trend;
public Program()
{
    if(string.IsNullOrWhiteSpace(Me.CustomData)) Me.CustomData=Defaults;
    Restore();
    Runtime.UpdateFrequency=UpdateFrequency.Update10;
}
void Settings()
{
    var ini=new MyIni();
    if(!ini.TryParse(Me.CustomData)) throw new Exception("Ошибка Custom Data");
    string p=ini.Get(Section,"Prefix").ToString().Trim();
    double w=ini.Get(Section,"Warning").ToDouble(-1),c=ini.Get(Section,"Critical").ToDouble(-1);
    int sec=ini.Get(Section,"ScanSeconds").ToInt32(0),m=ini.Get(Section,"Minutes").ToInt32(0);
    int k=Array.IndexOf(periods,m);
    if(p=="" || !(c>=0 && c<w && w<=100) || sec<5 || sec>600 || k<0)
        throw new Exception("Проверь Prefix, пороги, ScanSeconds (5..600) и Minutes");
    prefix=p; warning=w; critical=c; scanSeconds=sec;
    if(configured!=m) { configured=m; period=k; }
    settings=Me.CustomData;
}
void Command(string cmd)
{
    if(cmd=="") return;
    if(cmd=="REFRESH") { refresh=true; return; }
    if(cmd=="MODE" || cmd=="TYPES" || cmd=="BLOCKS" || cmd=="SYSTEMS" || cmd=="SHIPS") {
        mode=cmd=="MODE" ? (mode+1)%4 : cmd=="TYPES" ? 0 : cmd=="BLOCKS" ? 1 : cmd=="SYSTEMS" ? 2 : 3;
        page=0; screen=2;
    } else if(cmd=="NEXT" || cmd=="PREV") { page+=cmd=="NEXT"?1:-1; screen=2; }
    else if(cmd=="BAT+" || cmd=="BAT-") { batPage+=cmd=="BAT+"?1:-1; screen=4; }
    else if(cmd=="POWER" || cmd=="POWER+" || cmd=="POWER-") {
        genPage=cmd=="POWER" ? -1 : genPage<0 ? 0 : WrapPage(genPage+(cmd=="POWER+"?1:-1),data.units.Count);
        screen=1;
    } else if(cmd=="TIME" || cmd.StartsWith("TIME ")) {
        if(cmd=="TIME") period=(period+1)%4;
        else {
            int m;
            if(!int.TryParse(cmd.Substring(5),out m) || Array.IndexOf(periods,m)<0) {
                message="TIME 5 / 15 / 30 / 60"; return;
            }
            period=Array.IndexOf(periods,m);
        }
        screen=3;
    } else message="Неизвестная команда";
}
int Pages(int n) { return Math.Max(1,(n+PageSize-1)/PageSize); }
int WrapPage(int p,int n) { int count=Pages(n); return (p%count+count)%count; }
string DrillTag(string s)
{
    int at=s.IndexOf("[KBI-D",StringComparison.OrdinalIgnoreCase);
    if(at<0) return "";
    int end=s.IndexOf(']',at);
    if(end<at+7 || end>at+12) return "";
    int number;
    return int.TryParse(s.Substring(at+6,end-at-6),out number) ?
        "Буровая "+s.Substring(at+5,end-at-5).ToUpperInvariant() : "";
}
const string SystemTag="[KBI] System ";
int Priority(string name) { return name.StartsWith(SystemTag) ? 0 : 1; }
void BeginScan()
{
    Settings(); refresh=false; indexing=true; scanAge=0; groupCursor=cursor=0;
    assigned.Clear(); entries.Clear(); grids.Clear(); visitors.Clear();
    all.Clear(); groups.Clear();
    GridTerminalSystem.GetBlocks(all);
    GridTerminalSystem.GetBlockGroups(groups);
    groups.Sort((a,b)=> {
        int n=Priority(a.Name)-Priority(b.Name);
        return n==0 ? string.CompareOrdinal(a.Name,b.Name) : n;
    });
    for(int i=0;i<6;i++) {
        var panel=GridTerminalSystem.GetBlockWithName(prefix+" "+names[i]) as IMyTextPanel;
        lcd[i]=panel!=null && panel.IsSameConstructAs(Me) ? panel : null;
    }
    if(animated!=(lcd[5]!=null)) {
        animated=lcd[5]!=null;
        Runtime.UpdateFrequency=animated ? UpdateFrequency.Update1 | UpdateFrequency.Update10 : UpdateFrequency.Update10;
    }
}
void Assign(IMyBlockGroup g)
{
    string label=Priority(g.Name)==0 ? g.Name.Substring(SystemTag.Length).Trim() : DrillTag(g.Name);
    if(label=="") return;
    members.Clear(); g.GetBlocks(members);
    foreach(var b in members) if(!assigned.ContainsKey(b.EntityId)) assigned.Add(b.EntityId,label);
}
string Source(IMyTerminalBlock b)
{
    string type=b.BlockDefinition.TypeIdString;
    if(type.Contains("HydrogenEngine")) return "Двигатели H2";
    if(type.Contains("WindTurbine")) return "Ветряки";
    if(b is IMySolarPanel) return "Солнечные";
    if(b is IMyReactor) return "Реакторы";
    return "Прочие";
}
string Kind(IMyTerminalBlock b)
{
    if(b is IMyRefinery) return "Очистители";
    if(b is IMyAssembler) return "Сборщики";
    if(b is IMyShipDrill) return "Буры";
    if(b is IMyGasGenerator) return "Генераторы O2/H2";
    if(b is IMyPistonBase) return "Поршни";
    if(b is IMyMotorStator) return "Роторы и шарниры";
    if(b is IMyThrust) return "Двигатели тяги";
    if(b is IMyLightingBlock) return "Освещение";
    if(b is IMyTextPanel) return "Экраны";
    return b.DefinitionDisplayNameText;
}
void Register(IMyTerminalBlock b)
{
    IMyTerminalBlock root;
    long grid=b.CubeGrid.EntityId;
    if(!grids.TryGetValue(grid,out root)) {
        if(b.IsSameConstructAs(Me)) root=Me;
        else {
            foreach(var v in visitors) if(b.IsSameConstructAs(v)) { root=v; break; }
            if(root==null) { root=b; visitors.Add(b); }
        }
        grids.Add(grid,root);
    }
    var e=new Entry(); e.block=b;
    if(root!=Me) { e.ship="V"+root.CubeGrid.EntityId; e.shipName=root.CubeGrid.CustomName; }
    if(!assigned.TryGetValue(b.EntityId,out e.system)) e.system=DrillTag(b.CustomName);
    if(e.system=="") e.system="Без группы";
    e.kind=Kind(b);
    if(!(b is IMyBatteryBlock)) {
        e.sink=b.Components.Get<Sandbox.Game.EntityComponents.MyResourceSinkComponent>();
        if(e.sink!=null) {
            bool electric=false;
            foreach(var id in e.sink.AcceptedResources) if(id==powerId) { electric=true; break; }
            if(!electric) e.sink=null;
        }
    }
    if(e.sink!=null || b is IMyPowerProducer || e.ship!=null) entries.Add(e);
}
// Снимаем показания по частям. На дисплеи попадает только полный обход.
void Read(Entry e)
{
    var b=e.block;
    var bat=b as IMyBatteryBlock;
    var gen=b as IMyPowerProducer;
    double load=0,produced=0;
    if(e.sink!=null) {
        try { load=Math.Max(0,e.sink.CurrentInputByType(powerId)); }
        catch(Exception) { next.unseen++; }
    }
    if(gen!=null && bat==null) produced=Math.Max(0,gen.CurrentOutput);
    if(e.ship!=null) {
        Row ship=next.Bucket(e.ship,e.shipName,next.ships);
        ship.value+=load; ship.max+=produced;
        if(bat!=null) { ship.charge+=bat.CurrentInput; ship.discharge+=bat.CurrentOutput; }
        next.shipGen+=produced; next.shipLoad+=load;
        return;
    }
    if(bat!=null) {
        next.input+=bat.CurrentInput; next.output+=bat.CurrentOutput;
        next.stored+=bat.CurrentStoredPower; next.capacity+=bat.MaxStoredPower;
        next.bats.Add(new Row((bat.IsWorking ? "" : "[Выкл] ")+b.CustomName){value=bat.CurrentStoredPower,max=bat.MaxStoredPower,
            charge=bat.CurrentInput,discharge=bat.CurrentOutput});
        return;
    }
    if(gen!=null) {
        string type=Source(b);
        Row src=next.Bucket("G"+type,type,next.sources);
        double available=gen.IsWorking ? gen.MaxOutput : 0;
        src.value+=produced; src.max+=available; src.count++;
        if(produced>0) src.active++;
        next.supply+=produced; next.limit+=available;
        next.units.Add(new Row((gen.IsWorking ? "" : "[Выкл] ")+b.CustomName){value=produced,max=available});
    }
    if(load<=0) return;
    next.load+=load;
    next.Bucket("T"+e.kind,e.kind,next.types).value+=load;
    next.Bucket("S"+e.system,e.system,next.systems).value+=load;
    next.blocks.Add(new Row(b.CustomName){value=load});
}
int Desc(Row a,Row b) {
    int diff=b.value.CompareTo(a.value);
    return diff!=0 ? diff : string.CompareOrdinal(a.name,b.name);
}
void Finish()
{
    next.sources.Sort(Desc); next.units.Sort(Desc); next.types.Sort(Desc);
    next.systems.Sort(Desc); next.blocks.Sort(Desc); next.ships.Sort(Desc);
    next.bats.Sort((a,b)=>string.CompareOrdinal(a.name,b.name));
    data=next; next=new Data(); hasData=true;
    if(referenceCapacity!=data.capacity || rateTime==0) {
        trend=false; referenceCapacity=data.capacity; referenceEnergy=data.stored; rateTime=clock;
    } else if(clock-rateTime>=20) {
        rate=(data.stored-referenceEnergy)*3600/(clock-rateTime);
        trend=true; referenceEnergy=data.stored; rateTime=clock;
    }
}
void Collect()
{
    if(refresh || settings!=Me.CustomData || (!indexing && cursor==0 && scanAge>=scanSeconds)) BeginScan();
    if(indexing) {
        int batches=0;
        while(groupCursor<groups.Count && batches++<8 && Budget()) Assign(groups[groupCursor++]);
        if(groupCursor<groups.Count) return;
        int stop=Math.Min(all.Count,cursor+75);
        while(cursor<stop && Budget()) Register(all[cursor++]);
        if(cursor<all.Count) return;
        indexing=false; cursor=0; next=new Data();
    }
    int end=Math.Min(entries.Count,cursor+75);
    while(cursor<end && Budget()) Read(entries[cursor++]);
    if(cursor==entries.Count) { Finish(); cursor=0; }
}
// Оставляем запас лимита программируемого блока на сортировку и графику.
bool Budget() { return Runtime.CurrentInstructionCount<Runtime.MaxInstructionCount*0.45; }

// Кольцевой журнал. Храним целые ватты и сотые доли процента,
// чтобы сохранения не зависели от разделителя дробной части в Windows.
struct Sample {
    public double gen,use,pct;
    public Sample(double g,double u,double p) { gen=g; use=u; pct=p; }
}
Sample[] history=new Sample[Capacity];
int head,count;
void Record(Sample point) {
    history[head]=point; head=(head+1)%Capacity; count=Math.Min(count+1,Capacity);
}
Sample Ago(int age) { return history[(head+Capacity-1-age)%Capacity]; }
public void Save()
{
    var s=new StringBuilder();
    s.Append("K1|").Append(period).Append('|').Append(configured).Append('|').Append(mode);
    for(int i=count-1;i>=0;i--) {
        Sample a=Ago(i);
        s.Append('|').Append((long)Math.Round(a.gen*1000000)).Append(',')
         .Append((long)Math.Round(a.use*1000000)).Append(',').Append((int)Math.Round(a.pct*100));
    }
    Storage=s.ToString();
}
void Restore()
{
    if(string.IsNullOrEmpty(Storage)) return;
    try {
        string[] fields=Storage.Split('|');
        if(fields.Length<4 || fields[0]!="K1") return;
        period=int.Parse(fields[1]); configured=int.Parse(fields[2]); mode=int.Parse(fields[3]);
        if(period<0 || period>3 || mode<0 || mode>3) throw new Exception();
        for(int i=Math.Max(4,fields.Length-Capacity);i<fields.Length;i++) {
            string[] v=fields[i].Split(',');
            Record(new Sample(long.Parse(v[0])/1000000.0,long.Parse(v[1])/1000000.0,int.Parse(v[2])/100.0));
        }
    } catch(Exception) { head=count=configured=mode=0; period=2; message="Журнал повреждён"; }
}
public void Main(string argument,UpdateType source)
{
    double dt=Math.Max(0,Runtime.TimeSinceLastRun.TotalSeconds);
    clock+=dt; scanAge+=dt; animationTime+=dt; sampleTime+=dt;
    // До 15 кадров в секунду только при наличии экрана потоков.
    // Дополнительные кадры не запускают новый опрос всей базы.
    bool paint=animated && hasData && animationTime>=0.066;
    if(source==UpdateType.Update1 && string.IsNullOrEmpty(argument)) {
        if(paint) { Draw(5); animationTime=0; }
        return;
    }
    dt=sampleTime; sampleTime=0;
    string cmd=(argument??"").Trim().ToUpperInvariant();
    if(cmd!="") { message=""; Command(cmd); }
    try {
        Collect();
        if(!hasData) { Echo("Поиск блоков базы..."); return; }
        logTime+=dt;
        if(logTime>=10 || count==0) {
            Record(new Sample(data.supply,data.load,data.Percent));
            logTime=logTime>=10 ? logTime%10 : 0;
        }
    } catch(Exception ex) {
        refresh=true; Echo("Ошибка сбора: "+ex.Message); return;
    }
    Echo("[KBI] Энергосистема v"+VersionNo+"\nВыработка "+MW(data.supply)+
        "\nНагрузка "+MW(data.load)+"\nАКБ "+Pct(data.Percent)+"   "+Status()+
        "\n"+modes[mode]+"   "+periods[period]+" мин\n"+message);
    // Обновляем обычные панели по очереди.
    for(int i=0;i<5 && Runtime.CurrentInstructionCount<Runtime.MaxInstructionCount*0.65;i++) {
        int n=screen; screen=(screen+1)%5;
        if(lcd[n]==null) continue;
        Draw(n); break;
    }
    if(paint && animated && Runtime.CurrentInstructionCount<Runtime.MaxInstructionCount*0.78) {
        Draw(5); animationTime=0;
    }
}
string F(double v) { return v.ToString("0.##"); }
string MW(double n) {
    double a=Math.Abs(n);
    return a>=1000 ? F(n/1000)+" ГВт" : a>=1 ? F(n)+" МВт" :
        a>=0.001 ? F(n*1000)+" кВт" : Math.Round(n*1000000)+" Вт";
}
string Signed(double v) { return (v>0 ? "+" : "")+MW(v); }
string Pct(double v) { return v<0 ? "нет АКБ" : v.ToString("0.0")+"%"; }
string Cut(string s,int max) {
    if(string.IsNullOrEmpty(s)) return "Без имени";
    s=s.Replace('\n',' ').Replace('\r',' ');
    return s.Length<=max ? s : s.Substring(0,max-2)+"..";
}
string Forecast()
{
    if(data.capacity<=0) return "Нет аккумуляторов";
    if(!trend) return "Сбор данных для прогноза";
    if(Math.Abs(rate)<0.00001) return "Заряд стабилен";
    double h=rate>0 ? (data.capacity-data.stored)/rate : -data.stored/rate;
    string time=h>999 ? "> 999 ч" : h<1.0/60 ? "< 1 мин" :
        ((int)h)+" ч "+((int)(h*60)%60)+" мин";
    return (rate>0 ? "До заряда   " : "До разряда   ")+time;
}
double Net() { return data.supply-data.load; }
int Severity() {
    double pct=data.Percent;
    if(pct>=0 && pct<critical) return 3;
    if(pct>=0 && pct<warning) return 2;
    return Net() < -0.000001 ? 1 : 0;
}
string Status() {
    int s=Severity();
    return s==3 ? "Критический заряд" : s==2 ? "Низкий заряд" : s==1 ? "Дефицит мощности" : "Штатный режим";
}

// Макет в условных координатах 512 x 512. На широком экране справа
// дополнительно видна сводка, независимо от выбранной страницы.
Color bg=new Color(5,15,27),card=new Color(12,31,49),grid=new Color(31,60,78),
    white=new Color(230,244,251),soft=new Color(150,185,203),cyan=new Color(69,205,252),
    mint=new Color(58,226,163),red=new Color(255,97,107),gold=new Color(255,211,91),
    amber=new Color(255,146,69),purple=new Color(173,153,252);
Color Alert() { int s=Severity();return s==3?red:s==2?amber:s==1?gold:mint; }
Color Palette(int i) { return i==0?mint:i==1?cyan:i==2?gold:i==3?purple:amber; }
MySpriteDrawFrame frame;
Vector2 offset;
float scale,width,body;
bool wide;
Vector2 V(double x,double y) { return new Vector2((float)x,(float)y); }
void Shape(string name,Vector2 p,float w,float h,Color c,float rot=0) {
    frame.Add(new MySprite(SpriteType.TEXTURE,name,offset+p*scale,V(w,h)*scale,c,null,TextAlignment.CENTER,rot));
}
void Rect(float x,float y,float w,float h,Color c) { Shape("SquareSimple",V(x+w/2,y+h/2),w,h,c); }
void Dot(Vector2 p,float size,Color c) { Shape("Circle",p,size,size,c); }
void Line(Vector2 p,Vector2 q,float thick,Color c) {
    Vector2 d=q-p;
    if(d.LengthSquared()>0.01f) Shape("SquareSimple",(p+q)*0.5f,d.Length()+0.5f,thick,c,(float)Math.Atan2(d.Y,d.X));
}
void Text(string s,float x,float y,float size,Color c,TextAlignment align=TextAlignment.LEFT) {
    var t=MySprite.CreateText(s,"Debug",c,size*scale,align);
    t.Position=offset+V(x,y)*scale; frame.Add(t);
}
void Center(string s,float x,float y,float size,Color c) { Text(s,x,y,size,c,TextAlignment.CENTER); }
void Right(string s,float x,float y,float size,Color c) { Text(s,x,y,size,c,TextAlignment.RIGHT); }
void Bar(float x,float y,float w,float h,double fraction,Color c) {
    Rect(x,y,w,h,grid);
    float v=w*(float)Math.Min(1,Math.Max(0,fraction));
    if(v>0) Rect(x,y,v,h,c);
}
void Pair(string label,string value,float y,Color c) {
    Text(label,22,y,0.65f,soft); Right(value,body-22,y,0.69f,c);
}
void Draw(int n)
{
    try {
        var p=lcd[n];
        if(p.ContentType!=ContentType.SCRIPT) p.ContentType=ContentType.SCRIPT;
        if(!string.IsNullOrEmpty(p.Script)) p.Script="";
        if(p.ScriptBackgroundColor!=bg) p.ScriptBackgroundColor=bg;
        scale=Math.Min(p.SurfaceSize.X,p.SurfaceSize.Y)/512;
        if(scale<=0) return;
        width=p.SurfaceSize.X/scale; wide=width>=790; body=wide ? width-278 : width;
        offset=(p.TextureSize-V(width,512)*scale)*0.5f;
        frame=p.DrawFrame();
        try {
            Rect(0,0,width,38,card); Rect(0,0,5,38,cyan);
            Text("[KBI] KOTBUZ INDUSTRIES",17,7,0.64f,cyan);
            Right("v"+VersionNo,width-17,8,0.58f,soft);
            Text(titles[n],17,49,0.79f,white);
            Right("0"+(n+1)+" / 06",body-18,53,0.56f,soft);
            Rect(16,85,body-32,1,grid);
            if(n==0) Overview();
            if(n==1) Production();
            if(n==2) Consumption();
            if(n==3) Chart();
            if(n==4) Batteries();
            if(n==5) Flow();
            if(wide) Sidebar();
            Rect(0,473,width,39,card); Dot(V(21,492),10,Alert());
            Text(Status(),34,481,0.61f,Alert());
            Right(data.unseen>0 ? "Нет данных: "+data.unseen : "Баланс  "+Signed(Net()),width-16,481,0.61f,white);
        } finally { frame.Dispose(); }
    } catch(Exception e) { Echo(names[n]+" LCD: "+e.Message); }
}
void Sidebar()
{
    float l=body+19;
    Rect(body,51,1,404,grid);
    Text("БАЗА",l,54,0.65f,soft);
    Text("Генерация",l,97,0.57f,soft); Text(MW(data.supply),l,117,0.94f,mint);
    Text("Потребление",l,167,0.57f,soft); Text(MW(data.load),l,187,0.94f,red);
    Text("Заряд АКБ",l,239,0.57f,soft); Text(Pct(data.Percent),l,260,0.94f,cyan);
    Bar(l,304,231,7,data.Percent/100,cyan);
    Text("Корабли   "+data.ships.Count,l,343,0.63f,soft);
    Text("Ген.   "+MW(data.shipGen),l,375,0.61f,mint);
    Text("Расх.  "+MW(data.shipLoad),l,407,0.61f,red);
}
void Overview()
{
    float half=body/2;
    double max=Math.Max(0.000001,Math.Max(data.limit,data.load));
    for(int i=0;i<2;i++) {
        float x=16+i*(half-2),w=half-30;
        Color c=i==0?mint:red;
        double val=i==0?data.supply:data.load;
        Rect(x,103,w,110,card); Text(i==0?"ГЕНЕРАЦИЯ":"НАГРУЗКА",x+13,115,0.59f,soft);
        Text(MW(val),x+13,143,0.95f,c); Bar(x+13,192,w-26,6,val/max,c);
    }
    Pair("Резерв генерации",MW(Math.Max(0,data.limit-data.supply)),227,white);
    Pair("Заряд АКБ",Pct(data.Percent),269,cyan);
    Bar(22,303,body-44,13,data.Percent/100,cyan);
    Pair("Запас",F(data.stored)+" / "+F(data.capacity)+" МВт·ч",331,white);
    Pair("Вход / выход АКБ",MW(data.input)+" / "+MW(data.output),367,white);
    Center(Forecast(),half,403,0.65f,cyan);
    Center("Корабли   "+data.ships.Count+"     Ген. "+MW(data.shipGen)+"    Расх. "+MW(data.shipLoad),half,440,0.54f,soft);
}
void Production()
{
    if(genPage>=0) {
        genPage=WrapPage(genPage,data.units.Count);
        Rows(data.units,genPage,"ГЕНЕРАТОРЫ",1); return;
    }
    float cx=body*0.235f,cy=234,r=body>600?102:82;
    double part=0; int k=0;
    for(int i=0;i<80;i++) {
        double f=(i+0.5)/80;
        while(k<data.sources.Count && part+data.sources[k].value<=data.supply*f)
            part+=data.sources[k++].value;
        double a=i*Math.PI/40;
        Shape("SquareSimple",V(cx+r*Math.Sin(a),cy-r*Math.Cos(a)),r*0.075f,18,
            data.supply>0 && k<data.sources.Count ? Palette(k) : grid,(float)a);
    }
    Center("ВЫРАБОТКА",cx,211,0.48f,soft); Center(MW(data.supply),cx,233,0.65f,white);
    float left=body*0.467f;
    if(data.sources.Count==0) Text("Нет генераторов",left,181,0.65f,soft);
    for(int i=0;i<data.sources.Count;i++) {
        Row s=data.sources[i]; float y=105+i*55;
        Dot(V(left-10,y+11),8,Palette(i));
        Text(s.name+"  "+s.active+"/"+s.count,left,y,0.55f,white);
        Right(data.supply>0 ? Math.Round(s.value*100/data.supply)+"%" : "-",body-15,y,0.55f,Palette(i));
        Text(MW(s.value)+" / "+MW(s.max),left,y+22,0.51f,soft);
    }
    Pair("Доступная мощность",MW(data.limit),388,white);
    Pair("Отдача АКБ отдельно",MW(data.output),429,cyan);
}

// Общая пагинация. Мощность в режиме кораблей относится только к
// оборудованию корабля. Потоки АКБ показаны самостоятельной строкой.
void Rows(List<Row> list,int current,string title,int style)
{
    Text(title,18,98,0.61f,cyan);
    Right((current+1)+" / "+Pages(list.Count),body-18,98,0.58f,soft);
    if(list.Count==0) { Center(style==3 ? "Нет подключённых кораблей" : "Нет показаний",body/2,240,0.7f,soft); return; }
    for(int j=0;j<PageSize && current*PageSize+j<list.Count;j++) {
        Row b=list[current*PageSize+j]; float y=132+j*55;
        if(j%2==0) Rect(15,y,body-30,52,card);
        int chars=(int)((body-(style==1 || style==3 ? 275 : 194))/12);
        Text(Cut(b.name,chars),24,y+3,0.61f,white);
        if(style==3) {
            Right(MW(b.max)+" / "+MW(b.value),body-24,y+3,0.56f,mint);
            Text("Ген. / расход",24,y+26,0.49f,soft);
            Right("АКБ  +"+MW(b.charge)+"  -"+MW(b.discharge),body-24,y+26,0.49f,cyan);
        } else if(style==2) {
            Right(b.max>0 ? Pct(100*b.value/b.max) : "-",body-24,y+3,0.6f,cyan);
            Bar(24,y+34,body*0.37f,6,b.max>0 ? b.value/b.max : 0,cyan);
            Right("Вход "+MW(b.charge)+"   Выход "+MW(b.discharge),body-24,y+25,0.47f,soft);
        } else {
            Right(style==1 ? MW(b.value)+" / "+MW(b.max) : MW(b.value),body-24,y+3,0.58f,style==1?mint:white);
            double max=style==1 ? b.max : list[0].value;
            Bar(24,y+35,body-48,5,max>0 ? b.value/max : 0,style==1?mint:amber);
        }
    }
}
void Consumption()
{
    var list=mode==0?data.types:mode==1?data.blocks:mode==2?data.systems:data.ships;
    page=WrapPage(page,list.Count);
    Rows(list,page,modes[mode],mode==3 ? 3 : 0);
}
void Batteries()
{
    batPage=WrapPage(batPage,data.bats.Count);
    Rows(data.bats,batPage,"ЗАРЯД  "+Pct(data.Percent)+"    "+data.bats.Count+" шт.",2);
}
// Объединяем выборки в столбцы, чтобы час истории не перегрузил LCD.
Sample[] columns=new Sample[90];
void Chart()
{
    int total=periods[period]*6,group=(total+89)/90;
    int n=Math.Min(total,count),length=(n+group-1)/group;
    double peak=0.000001;
    for(int i=0;i<length;i++) {
        double g=0,u=0,p=0; int size=0,valid=0;
        for(int j=i*group;j<Math.Min(n,(i+1)*group);j++) {
            Sample s=Ago(j); g+=s.gen; u+=s.use; size++;
            if(s.pct>=0) { p+=s.pct; valid++; }
        }
        columns[i]=new Sample(g/size,u/size,valid>0?p/valid:-1);
        peak=Math.Max(peak,Math.Max(g/size,u/size));
    }
    float left=93,right=body-54,top=148,h=228;
    Text("Выработка",18,100,0.55f,mint); Text("Расход",133,100,0.55f,red);
    Text("АКБ",217,100,0.55f,cyan); Text("Дефицит",274,100,0.55f,amber);
    Right(periods[period]+" мин",body-18,100,0.6f,white);
    for(int i=0;i<=4;i++) {
        float y=top+h*i/4;
        Rect(left,y,right-left,1,grid); Rect(left+(right-left)*i/4,top,1,h,grid);
        Right(MW(peak*(4-i)/4),left-6,y-9,0.45f,soft);
        Text((100-i*25)+"%",right+6,y-9,0.45f,cyan);
    }
    float step=(right-left)/Math.Max(1,(total+group-1)/group-1);
    for(int i=0;i<length;i++) {
        Sample a=columns[i],b=columns[Math.Max(0,i-1)];
        float x=right-i*step,prev=i==0?right-2:x+step;
        if(a.use-a.gen>0.000001) Rect(x,top+h+3,Math.Max(2,prev-x),4,amber);
        Line(V(prev,top+h*(1-b.gen/peak)),V(x,top+h*(1-a.gen/peak)),2.6f,mint);
        Line(V(prev,top+h*(1-b.use/peak)),V(x,top+h*(1-a.use/peak)),1.9f,red);
        if(a.pct>=0 && b.pct>=0)
            Line(V(prev,top+h*(1-b.pct/100)),V(x,top+h*(1-a.pct/100)),2,cyan);
    }
    Text("-"+periods[period]+" мин",left,389,0.51f,soft); Right("Сейчас",right,389,0.51f,soft);
    Center("Шаг  "+(group*10)+" с     •     Замеров  "+n+" / "+total,body/2,432,0.56f,white);
}
void Pipe(Vector2 a,Vector2 b,double mw,Color color)
{
    Line(a,b,2,grid);
    if(Math.Abs(mw)<0.000001) return;
    double speed=0.35+0.65*Math.Min(1,Math.Abs(mw)/Math.Max(0.001,Math.Max(data.load,data.supply)));
    float t=(float)((clock*speed)%1);
    if(mw<0) t=1-t;
    Dot(a+(b-a)*t,6,color);
}
void Node(float x,float y,float w,string name,string val,Color color)
{
    Rect(x,y,w,54,card); Rect(x,y,3,54,color);
    Center(Cut(name,(int)(w/10)),x+w/2,y+5,0.51f,soft);
    Center(val,x+w/2,y+25,0.62f,color);
}
void Flow()
{
    float w=body*0.30f,c=body/2;
    Text("ИСТОЧНИКИ",18,100,0.54f,mint);
    Right("ПОТРЕБИТЕЛИ",body-18,100,0.54f,amber);
    Line(V(c,149),V(c,411),4,grid);
    for(int i=0;i<5;i++) {
        float y=132+65*i;
        if(i<data.sources.Count) {
            Row s=data.sources[i];
            Pipe(V(14+w,y+27),V(c,y+27),s.value,mint);
            Node(14,y,w,s.name,MW(s.value),mint);
        }
        if(i<data.types.Count) {
            Row r=data.types[i]; double value=r.value;
            bool rest=i==4 && data.types.Count>5;
            if(rest) for(int j=5;j<data.types.Count;j++) value+=data.types[j].value;
            Pipe(V(c,y+27),V(body-w-14,y+27),value,amber);
            Node(body-w-14,y,w,rest?"Прочие":r.name=="Генераторы O2/H2"?"O2 / H2":r.name,MW(value),amber);
        }
    }
    double battery=data.input-data.output;
    Pipe(V(c,310),V(c,384),battery,cyan);
    Node(c-57,384,114,battery<0?"Отдача АКБ":"Заряд АКБ",MW(Math.Abs(battery)),cyan);
    Node(c-51,237,102,"Баланс",Signed(Net()),white);
}

