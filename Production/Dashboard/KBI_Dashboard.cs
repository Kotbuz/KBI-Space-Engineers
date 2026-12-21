/*
 * [KBI] KOTBUZ INDUSTRIES | Universal Dashboard v1.3.2
 * 1.3.2 — Balance|Vertical показывает избыток зелёным вверх от нуля,
 * дефицит красным вниз. Цвет шкалы определяется знаком баланса.
 * 1.3.1 — записи каждого листа распределяются поровну между столбцами.
 * Если остаются лишние записи, первые столбцы получают по одной.
 * 1.3.0 — до четырёх столбцов в списке. «Стр.» — страница в области,
 * «Лист» — часть длинного списка. Единичные счётчики скрыты.
 * 1.2.0 — масштаб списка меняет высоту строк и количество листов.
 * 1.1.0 — два ряда мощности, красный фон дефицита, оси, сетка, заливка
 * и статистика за окно. Старые одиночные Graph продолжают работать.
 * 1.0.0 — области с независимыми страницами, энергия, запасы, цели,
 * предупреждения, дуги, кольца, графики и управление касанием.
 *
 * 1. Вставь файл целиком в [KBI] Dashboard. Назови пустую LCD [KBI] Dashboard LCD.
 *    В пустые пользовательские данные этой панели запишется Example.
 *    Для других LCD и кокпитов добавь [KBI] в имя блока, скопируй раздел
 *    из KBI_Dashboard.html в Custom Data. Номер поверхности с нуля.
 *    Можно несколько разделов на одном блоке. Не назначай два скрипта
 *    одной поверхности. После правок запусти REFRESH. Ошибки смотри в ПБ.
 * 2. Grid — столбцы,строки (1..24). Window — окно прогноза в секундах.
 *    A1=столбец,строка,ширина,высота|секунды|номера страниц|базовое число строк
 *    Для списка делим базу (1..16) на масштаб страницы, округляем вниз,
 *    минимум одна строка. При базе 8 и масштабе 0.5 помещается 16 строк.
 *    Координаты с 1. Ноль секунд отключает таймер. A1..16, P1..32, T1..64
 *    без пропусков. Страницы можно использовать в нескольких областях.
 *    P1=показатель|вид|подпись|включить|исключить|группа энергии|жёлтый,красный|
 *    цвет|толщина в % радиуса,сегменты|масштаб|скрыть|фон|столбцы списка
 *    Все поля P задаются одной строкой. Столбцы (1..4, по умолчанию 1)
 *    заполняются сверху вниз, затем слева направо. Пример для двух столбцов
 *    P1=Items|List|Руда и лёд|Ore||||||1|||2
 *    P2=Balance|Vertical|Баланс сети
 *    Каждая половина столбика баланса соответствует максимальной мощности
 *    работающих источников базы. Без генерации дефицит заполняет нижнюю
 *    половину целиком, процент скрывается. Цвет из настроек не применяется.
 *    Цвета RRGGBB. Пороги в %, порядок определяет направление опасности.
 *    Скрыть — буквы T (название), P (процент), V (числа), E (прогноз).
 *    I вместо названий предметов показывает коды. Масштаб 0.25..3.
 *    Виды Arc, ArcSegments, ArcSolid, ArcSteps, Ring, Bar, Vertical, Compact,
 *    Graph, List. Для списков Items, Goals, Missing, Alerts, Summary нужен List.
 *    Cargo, Hydrogen, Oxygen с List дают детализацию по блокам.
 *    Фильтры через запятую по типу, подтипу, полному коду или имени блока.
 *    Исключения главнее. В Summary фильтруй Cargo,Hydrogen,Oxygen.
 *    T1=тип/подтип|цель. Stock показывает один код из поля включения.
 *    Цели относятся к экрану. Скрипт не управляет очередями производства.
 *    P1=Power|Graph — выработка и потребление. Красный фон означает,
 *    что потребление без зарядки АКБ превышает выработку без отдачи АКБ.
 *    Это не обязательно отключение сети. Для группы сравниваются только
 *    её блоки. Пара в поле включения задаёт две разные линии в МВт из
 *    Generation, Load, Balance, Charge, Discharge. Например,
 *    P2=Power|Graph|Батареи|Charge,Discharge
 *    На оси X секунды до последнего замера, на Y единица показателя.
 *    Внизу текущее значение, минимум, среднее замеров и максимум.
 *    Флаги скрытия для Graph — F заливка, G сетка, S статистика,
 *    V текущее значение. Window задаёт длину истории и окно прогноза.
 * 3. NEXT Main:2, PREV Main:2, PAUSE Main:2, HOME Main:2 — вперёд, назад,
 *    пауза/продолжение, первый лист. Без :2 — весь экран, без ID — все.
 *    Моды не обязательны. Для Touch=true включи TouchScreenAPI (2668820525).
 *    ЛКМ по левой/правой трети области листает, центр переключает паузу,
 *    верх центра возвращает к началу. На выделенном сервере мод отключён,
 *    в сетевой игре используй команды, для некоторых LCD нужна калибровка мода.
 * 4. База включает механические подсетки, исключает корабли на коннекторах.
 *    После слияния сетка общая. Загрузка сети без зарядки АКБ, в процентах
 *    от максимума работающих источников базы. Прогноз по чистому изменению
 *    запаса за окно, включая поставки. График показывает недавние замеры.
 */
const string Tag="[KBI]", AutoPanel="[KBI] Dashboard LCD";
const int ScanSeconds=20, SampleSeconds=2, MaxGrid=24;
const string Example=@"[KBI.Dashboard.0]
ID=Main
Grid=12,8
Touch=true
Window=60
T1=Component/SteelPlate|10000
T2=Component/Motor|1000
T3=Component/Computer|500
P1=Battery|Arc
P2=Hydrogen|ArcSegments
P3=Oxygen|ArcSolid
P4=Cargo|ArcSteps
P5=Power|Graph
P6=Load|Ring
P7=Goals|List
P8=Items|List|Руда и лёд|Ore
P9=Alerts|List|Контроль базы
A1=1,1,3,3|0|1|4
A2=4,1,3,3|0|2|4
A3=7,1,3,3|0|3|4
A4=10,1,3,3|0|4|4
A5=1,4,6,4|15|5,6|4
A6=7,4,6,4|10|7,8|4
A7=1,8,12,1|6|9|1";
const string Header="[KBI] KOTBUZ INDUSTRIES",Version="v1.3.2",Section="KBI.Dashboard.";
readonly Color bg=new Color(6,14,23), tile=new Color(15,32,46),
    track=new Color(41,63,79), ink=new Color(222,239,250),
    cyan=new Color(58,207,242), green=new Color(71,225,164),
    amber=new Color(255,185,69), red=new Color(255,100,92);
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
void Warn(string message) {
    if(notes.Length<800) notes.AppendLine(message);
}
float Scale(string value) {
    float n;
    if(value=="") return 1f;
    if(!float.TryParse(value,System.Globalization.NumberStyles.Float,
        System.Globalization.CultureInfo.InvariantCulture,out n) || !(n>=.25f && n<=3f))
        throw new Exception("Масштаб от 0.25 до 3");
    return n;
}
readonly MyDefinitionId h2=MyDefinitionId.Parse("MyObjectBuilder_GasProperties/Hydrogen"),
    o2=MyDefinitionId.Parse("MyObjectBuilder_GasProperties/Oxygen");

class Row {
    public string name,code,category,subtype;
    public double used,max;
    public int count;
}
readonly MyDefinitionId powerId=MyDefinitionId.Parse("MyObjectBuilder_GasProperties/Electricity");
class Totals {
    public long batteryIds;
    public double stored,capacity,output,maximum,load,input,maxIn,drain,maxOut;
    public int active,sources;
    public void Add(Totals t) {
        batteryIds^=t.batteryIds;
        stored+=t.stored; capacity+=t.capacity; output+=t.output; maximum+=t.maximum;
        load+=t.load; input+=t.input; maxIn+=t.maxIn; drain+=t.drain; maxOut+=t.maxOut;
        active+=t.active; sources+=t.sources;
    }
}

class Scope {
    public Totals sum=new Totals();
    public string name,error;
}
class Entry {
    public IMyTerminalBlock block;
    public Sandbox.Game.EntityComponents.MyResourceSinkComponent sink;
    public List<Scope> groups=new List<Scope>();
}
Scope basis=new Scope();
double clock;

List<Scope> scopes=new List<Scope>();
List<Panel> panels=new List<Panel>();
List<Entry> entries=new List<Entry>();
Dictionary<long,Entry> index=new Dictionary<long,Entry>();
List<IMyTerminalBlock> blocks=new List<IMyTerminalBlock>(), members=new List<IMyTerminalBlock>();
StringBuilder notes=new StringBuilder(), buffer=new StringBuilder();
List<MyInventoryItem> items=new List<MyInventoryItem>();
Dictionary<MyItemType,Row> stock=new Dictionary<MyItemType,Row>();
List<Row>[] data={new List<Row>(),new List<Row>(),new List<Row>(),new List<Row>(),new List<Row>()};
public Program() { Runtime.UpdateFrequency=UpdateFrequency.Update10; }

HashSet<string> Filter(string value) {
    var set=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    foreach(var word in value.Split(',')) if(word.Trim()!="") set.Add(word.Trim());
    return set;
}
int Setting(string value,int fallback,int min,int max,string key) {
    if(value=="") return fallback;
    int n;
    if(!int.TryParse(value,out n) || n<min || n>max)
        throw new Exception(key+" от "+min+" до "+max);
    return n;
}
int[] Sizes(string value,int count) {
    var parts=value.Split(',');
    if(parts.Length!=count) throw new Exception("Ожидается чисел: "+count);
    var a=new int[count];
    for(int i=0;i<count;i++)
        if(!int.TryParse(parts[i],out a[i]) || a[i]<1 || a[i]>MaxGrid)
            throw new Exception("Размеры и координаты от 1 до "+MaxGrid);
    return a;
}
Scope Resolve(string name) {
    if(name=="") return basis;
    foreach(var s in scopes) if(s.name==name) return s;
    var scope=new Scope{name=name};
    scopes.Add(scope);
    return scope;
}

readonly string[] kinds={"Battery","Generation","Load","Balance","Charge","Discharge","Active","Cargo","Hydrogen","Oxygen","Stock","Summary","Items","Goals","Missing","Alerts","Power"};
readonly string[] names={"Заряд АКБ","Выработка","Потребление","Баланс","Зарядка АКБ","Отдача АКБ","Источники","Контейнеры","Водород","Кислород","Запас","Хранилища","Запасы","Цели","Дефицит","Предупреждения","Мощность сети"};
const string styles=",Arc,ArcSegments,ArcSolid,ArcSteps,Ring,Graph,Vertical,Bar,Compact,List,";
class Trend {
    public string key;
    public List<Vector3D> points=new List<Vector3D>();
    public double capacity;
    public long signature;
}
class Page {
    public int first,second,columns=1;
    public int kind,warn,crit,parts,thick;
    public string title,style,code,flags,unit,eta="",problem;
    public float scale;
    public Color? tint,back;
    public Scope scope;
    public Trend trend;
    public bool list;
    public double value,limit;
    public HashSet<string> include,exclude;
    public List<Row> rows=new List<Row>();
    bool Matches(HashSet<string> set,Row r) {
        return set.Contains("*") || set.Contains(r.code) ||
            (r.category!=null && (set.Contains(r.category) || set.Contains(r.subtype)));
    }
    public void Add(Row r) {
        if((include.Count==0 || Matches(include,r)) && !Matches(exclude,r)) rows.Add(r);
    }

}
class State { public string key; public int current,move; public double start; public bool paused; }
class Area {
    public int x,y,w,h,seconds,lines;
    public List<Page> pages=new List<Page>();
    public State state;
}
class Panel {
    public IMyTerminalBlock block;
    public IMyTextSurface lcd;
    public int cols,rows,window;
    public bool touch,down;
    public object handle;
    public string id;
    public List<Page> pages=new List<Page>();
    public List<Area> areas=new List<Area>();
    public List<Row> goals=new List<Row>(),alerts=new List<Row>();
}
Dictionary<string,State> states=new Dictionary<string,State>();
Dictionary<string,Trend> trends=new Dictionary<string,Trend>();
Dictionary<string,Row> lookup=new Dictionary<string,Row>(StringComparer.OrdinalIgnoreCase);
Color? Paint(string hex) {
    if(hex=="") return null;
    int n;
    if(hex.Length!=6 || !int.TryParse(hex,System.Globalization.NumberStyles.HexNumber,null,out n))
        throw new Exception("Цвет RRGGBB");
    return new Color((n>>16)&255,(n>>8)&255,n&255);
}
int Required(string v,int lo,int hi,string key) {
    if(v=="") throw new Exception("Нет значения "+key);
    return Setting(v,lo,lo,hi,key);
}
void Layout(Panel p,MyIni ini,string section) {
    string key=p.block.EntityId+"/"+section+"/";
    p.id=ini.Get(section,"ID").ToString();
    var grid=Sizes(ini.Get(section,"Grid").ToString(),2);
    p.cols=grid[0]; p.rows=grid[1];
    p.touch=ini.Get(section,"Touch").ToBoolean(false);
    p.window=Setting(ini.Get(section,"Window").ToString(),60,10,300,"Window");
    var codes=Filter("");
    for(int i=1;i<=64;i++) {
        string line=ini.Get(section,"T"+i).ToString();
        if(line=="") break;
        var a=line.Split('|');
        var pair=a[0].Trim().Split('/');
        if(a.Length!=2 || pair.Length!=2 || pair[0]=="" || pair[1]=="" || !codes.Add(a[0].Trim()))
            throw new Exception("Проверь T"+i);
        p.goals.Add(new Row{code=a[0].Trim(),category=pair[0],subtype=pair[1],name=pair[1],
            max=Required(a[1],1,2000000000,"T"+i)});
    }
    for(int i=1;i<=32;i++) {
        string line=ini.Get(section,"P"+i).ToString();
        if(line=="") break;
        var a=(line+"||||||||||||").Split('|');
        for(int j=0;j<a.Length;j++) a[j]=a[j].Trim();
        int k=Array.IndexOf(kinds,a[0]);
        if(k<0 || a.Length>25 || !styles.Contains(","+a[1]+",") || a[1].Contains(",") || (k>=11 && a[1]!=(k==16?"Graph":"List")))
            throw new Exception("Тип или вид P"+i);
        var m=new Page{kind=k,style=a[1],title=a[2]==""?names[k]:a[2],code=a[3],
            include=Filter(a[3]),exclude=Filter(a[4]),scope=k<7 || k==16?Resolve(a[5]):basis,
            tint=Paint(a[7]),scale=Scale(a[9]),flags=a[10],back=Paint(a[11])};
        if(k==10 && !a[3].Contains("/")) throw new Exception("Нужен код предмета P"+i);
        if(k==16) {
            var series=(a[3]==""?"Generation,Load":a[3]).Split(',');
            if(series.Length!=2) throw new Exception("Две линии P"+i);
            m.first=Array.IndexOf(kinds,series[0].Trim());
            m.second=Array.IndexOf(kinds,series[1].Trim());
            if(m.first<1 || m.first>5 || m.second<1 || m.second>5 || m.first==m.second)
                throw new Exception("Две разные мощности P"+i);
        }
        m.list=(k>=11 && k!=16) || (k>=7 && k<=9 && m.style=="List");
        m.columns=Setting(a[12],1,1,4,"Столбцы P"+i);
        var limits=(a[6]!=""?a[6]:k==7 || k==2?"80,95":k==3?"0,-20":"40,15").Split(',');
        var dims=(a[8]==""?"22,6":a[8]).Split(',');
        if(limits.Length!=2 || dims.Length!=2) throw new Exception("Пара чисел P"+i);
        m.warn=Required(limits[0],-100,100,"Порог"); m.crit=Required(limits[1],-100,100,"Порог");
        m.thick=Required(dims[0],5,45,"Толщина"); m.parts=Required(dims[1],2,24,"Сегменты");
        string tk=key+"P"+i+"/"+a[0]+"/"+a[3]+"/"+a[5];
        if(!trends.TryGetValue(tk,out m.trend)) trends[tk]=m.trend=new Trend{key=tk};
        p.pages.Add(m);
    }
    for(int i=1;i<=16;i++) {
        string line=ini.Get(section,"A"+i).ToString();
        if(line=="") break;
        var a=line.Split('|');
        if(a.Length!=4) throw new Exception("Поля A"+i);
        var n=Sizes(a[0],4);
        var c=new Area{x=n[0]-1,y=n[1]-1,w=n[2],h=n[3],seconds=Required(a[1],0,86400,"Интервал"),lines=Required(a[3],1,16,"Строки")};
        if(c.x+c.w>p.cols || c.y+c.h>p.rows) throw new Exception("За границей A"+i);
        foreach(var q in p.areas) if(c.x<q.x+q.w && q.x<c.x+c.w && c.y<q.y+q.h && q.y<c.y+c.h)
            throw new Exception("Пересечение A"+i);
        foreach(var id in a[2].Split(',')) c.pages.Add(p.pages[Required(id,1,p.pages.Count,"P")-1]);
        string sk=key+"A"+i+"/"+line;
        if(!states.TryGetValue(sk,out c.state)) states[sk]=c.state=new State{start=clock,key=sk};
        p.areas.Add(c);
    }
    if(p.areas.Count==0) throw new Exception("Нет A1");
}
void Discover(IMyTerminalBlock b) {
    var provider=b as IMyTextSurfaceProvider;
    var single=b as IMyTextSurface;
    if(provider==null && single==null) return;
    if(!b.CustomName.Contains(Tag)) return;
    if(b is IMyTextPanel && b.CustomName==AutoPanel && string.IsNullOrWhiteSpace(b.CustomData))
        b.CustomData=Example;
    string config=b.CustomData;
    if(!config.Contains("["+Section)) return;
    var ini=new MyIni();
    if(!ini.TryParse(config)) { Warn(b.CustomName+" — ошибка формата INI"); return; }
    var sections=new List<string>();
    ini.GetSections(sections);
    foreach(string section in sections) {
        if(!section.StartsWith(Section)) continue;
        try {
            int id;
            if(!int.TryParse(section.Substring(Section.Length),out id) || section!=Section+id ||
                id<0 || id>=(provider==null ? 1 : provider.SurfaceCount))
                throw new Exception("Нет такого экрана");
            var p=new Panel{block=b,lcd=provider==null ? single : provider.GetSurface(id)};
            Layout(p,ini,section);
            panels.Add(p);
        } catch(Exception ex) { Warn(b.CustomName+" "+section+" — "+ex.Message); }
    }
}

void Collect(IMyTerminalBlock b) {
    if(!b.IsSameConstructAs(Me)) return;
    Discover(b);
    var e=new Entry{block=b};
    if(!(b is IMyBatteryBlock)) {
        var sink=b.Components.Get<Sandbox.Game.EntityComponents.MyResourceSinkComponent>();
        if(sink!=null) foreach(var id in sink.AcceptedResources)
            if(id==powerId) { e.sink=sink; break; }
    }
    if(!b.HasInventory && !(b is IMyGasTank) && e.sink==null && !(b is IMyPowerProducer)) return;
    entries.Add(e); index[b.EntityId]=e;
}
void Bind(Scope s) {
    var group=GridTerminalSystem.GetBlockGroupWithName(s.name);
    if(group==null) s.error="Нет группы";
    else {
        members.Clear();
        group.GetBlocks(members);
        int n=0;
        foreach(var b in members) {
            Entry e;
            if(index.TryGetValue(b.EntityId,out e)) { e.groups.Add(s); n++; }
        }
        if(n==0) s.error="Нет блоков базы";
    }
    if(s.error!=null) Warn(s.error+" — "+s.name);
}
void Sample(Entry e) {
    var b=e.block;
    if(b.Closed || !b.IsSameConstructAs(Me)) return;
    if(storageNeeded) SampleStorage(b);
    if(!powerNeeded) return;
    var t=new Totals();
    var bat=b as IMyBatteryBlock;
    var gen=b as IMyPowerProducer;
    if(bat!=null) {
        t.batteryIds=b.EntityId;
        t.stored=bat.CurrentStoredPower; t.capacity=bat.MaxStoredPower;
        t.input=bat.CurrentInput; t.maxIn=bat.MaxInput;
        t.drain=bat.CurrentOutput; t.maxOut=bat.MaxOutput;
    } else {
        if(gen!=null) {
            t.sources=1; t.output=Math.Max(0,gen.CurrentOutput);
            t.maximum=gen.IsWorking ? gen.MaxOutput : 0;
            if(t.output>0) t.active=1;
        }
        if(e.sink!=null) t.load=Math.Max(0,e.sink.CurrentInputByType(powerId));
    }
    basis.sum.Add(t);
    foreach(var s in e.groups) s.sum.Add(t);
}
void AddStorage(int k,string name,double used,double max) {
    var sum=data[4][k];
    sum.used+=used; sum.max+=max; sum.count++;
    data[k].Add(new Row{name=name,code=name,used=used,max=max,count=1});
}
void SampleStorage(IMyTerminalBlock b) {
    if(b.Closed || !b.IsSameConstructAs(Me)) return;
    var tank=b as IMyGasTank;
    if(tank!=null) {
        var sink=b.Components.Get<Sandbox.Game.EntityComponents.MyResourceSinkComponent>();
        int k=0;
        if(sink!=null) foreach(var id in sink.AcceptedResources) {
            if(id==h2) k=1;
            if(id==o2) k=2;
        }
        if(k!=0) AddStorage(k,b.CustomName,tank.Capacity*tank.FilledRatio,tank.Capacity);
        else Warn("Неизвестный газ: "+b.CustomName);
    }
    for(int i=0;i<b.InventoryCount;i++) {
        var inv=b.GetInventory(i);
        if(inv==null) continue;
        if(b is IMyCargoContainer)
            AddStorage(0,b.CustomName,(double)inv.CurrentVolume*1000,(double)inv.MaxVolume*1000);
        if(!itemsNeeded) continue;
        items.Clear(); inv.GetItems(items);
        foreach(var item in items) {
            Row r;
            var t=item.Type;
            if(!stock.TryGetValue(t,out r)) {
                string cat=t.TypeId.Replace("MyObjectBuilder_","");
                r=new Row{category=cat,subtype=t.SubtypeId,code=cat+"/"+t.SubtypeId,name=Resource(t)};
                stock.Add(t,r); lookup[r.code]=r;
                data[3].Add(r);
            }
            r.used+=(double)item.Amount;
        }
    }
}

string Unit(Row r) { return r.category=="Ore" || r.category=="Ingot"?" кг":" шт."; }
int Level(Page m,double pct) {
    if(m.warn==m.crit) return 0;
    if(m.crit>m.warn) return pct>=m.crit?2:pct>=m.warn?1:0;
    return pct<=m.crit?2:pct<=m.warn?1:0;
}
void Alert(Panel p,string name,int level) {
    if(level>0) p.alerts.Add(new Row{code=name,name=name,count=level});
}
void Targets(Panel p) {
    p.alerts.Clear();
    if(missed>0) Alert(p,"Ошибок чтения: "+missed,2);
    foreach(var r in p.goals) {
        Row found;
        r.used=lookup.TryGetValue(r.code,out found)?found.used:0;
        r.name=found==null?Resource(MyItemType.Parse("MyObjectBuilder_"+r.code)):found.name;
        if(r.used<r.max) Alert(p,r.name+"  −"+Amount(r.max-r.used)+Unit(r),1);
    }
}
double MW(Totals t,int k) {
    return k==1?t.output:k==2?t.load:k==3?t.output-t.load:k==4?t.input:t.drain;
}
bool Network(Page m) {
    return m.first==1 && m.second==2 || m.first==2 && m.second==1;
}
void Measure(Panel p,Page m) {
    var t=m.scope.sum;
    int k=m.kind;
    m.problem=m.scope.error; m.value=m.limit=0; m.unit=" МВт";
    if(k==16)m.value=MW(t,m.first);
    if(k==0){m.value=t.stored;m.limit=t.capacity;m.unit=" МВт·ч";}
    if(k==1){m.value=t.output;m.limit=t.maximum;}
    if(k==2){m.value=t.load;m.limit=basis.sum.maximum;}
    if(k==3){m.value=t.output-t.load;m.limit=m.style=="Vertical"?basis.sum.maximum:t.maximum;}
    if(k==4){m.value=t.input;m.limit=t.maxIn;}
    if(k==5){m.value=t.drain;m.limit=t.maxOut;}
    if(k==6){m.value=t.active;m.limit=t.sources;m.unit=" шт.";}
    if(k>=7 && k<=9) {
        Row r=data[4][k-7];m.value=r.used;m.limit=r.max;m.unit=" л";
    }
    if(k==10) {
        Row r;
        if(lookup.TryGetValue(m.code,out r)) m.value=r.used;
        m.unit=m.code.StartsWith("Ore/") || m.code.StartsWith("Ingot/")?" кг":" шт.";
        foreach(var g in p.goals) if(g.code.Equals(m.code,StringComparison.OrdinalIgnoreCase)) m.limit=g.max;
    }
    if(m.limit<=0 && (k==0 || k>=7 && k<10)) m.problem="Нет ёмкости";
    if(m.problem!=null){Alert(p,m.title+" · "+m.problem,1);m.trend.points.Clear();return;}
    if(m.limit>0) {
        double pct=m.value*100/m.limit;
        Alert(p,m.title+"  "+pct.ToString("0.#")+"%",Level(m,pct));
    }
    var tr=m.trend;
    var pts=tr.points;
    long sig=k==0?t.batteryIds:0;
    if(tr.signature!=sig || (k==0 || k>=7) && tr.capacity!=m.limit) pts.Clear();
    tr.signature=sig;tr.capacity=m.limit;
    if(pts.Count>0 && clock-pts[pts.Count-1].X>p.window)pts.Clear();
    pts.Add(new Vector3D(clock,m.value,k==16?MW(t,m.second):0));
    while(pts.Count>1 && pts[0].X<clock-p.window) pts.RemoveAt(0);
    m.eta="";
    if(k==16 || k!=0 && k<7) return;
    double dt=clock-pts[0].X,delta=m.value-pts[0].Y;
    if(dt<Math.Min(15,p.window*.8)){m.eta="Сбор данных";return;}
    if(Math.Abs(delta)<.000001){m.eta="Без изменений";return;}
    double seconds=(delta<0?-m.value:m.limit-m.value)*dt/delta;
    if(seconds>0) m.eta=(delta<0?"До нуля ":"До цели ")+(seconds<60?"< 1 мин":seconds<3600?(seconds/60).ToString("0")+" мин":(seconds/3600).ToString("0.#")+" ч");
}

// У мода нет терминальных действий для клика. Методы передаются через свойство ПБ.
Func<IMyCubeBlock,IMyTextSurface,object> createTouch;
Action<IMyCubeBlock,IMyTextSurface> removeTouch;
Func<object,object> mouse;
Func<object,bool> pressed,onScreen;
Func<object,Vector2> position;
void ConnectTouch() {
    createTouch=null;
    try {
        var prop=Me.GetProperty("2668820525");
        if(prop==null) return;
        var api=prop.As<IReadOnlyDictionary<string,Delegate>>().GetValue(Me);
        if(api==null) return;
        mouse=(Func<object,object>)api["TouchScreen_GetMouse1"];
        pressed=(Func<object,bool>)api["ButtonState_IsPressed"];
        onScreen=(Func<object,bool>)api["TouchScreen_IsOnScreen"];
        position=(Func<object,Vector2>)api["TouchScreen_GetCursorPosition"];
        removeTouch=(Action<IMyCubeBlock,IMyTextSurface>)api["RemoveTouchScreen"];
        createTouch=(Func<IMyCubeBlock,IMyTextSurface,object>)api["CreateTouchScreen"];
    } catch(Exception) { Warn("TouchScreenAPI несовместим"); }
}
void Move(State s,string cmd) {
    if(cmd=="HOME") s.current=s.move=0;
    else if(cmd=="PAUSE") s.paused=!s.paused;
    else s.move+=cmd=="NEXT"?1:-1;
    s.start=clock;sampleAt=0;
}
void Input(Panel p) {
    if(p.handle==null) return;
    try {
        bool hit=pressed(mouse(p.handle)) && onScreen(p.handle);
        bool edge=hit && !p.down; p.down=hit;
        if(!edge || !p.block.IsSameConstructAs(Me)) return;
        Vector2 size=p.lcd.SurfaceSize,xy=position(p.handle)-(p.lcd.TextureSize-size)/2f;
        float head=Math.Min(size.Y*.1f,size.X*.085f);
        foreach(var c in p.areas) {
            float u=(xy.X*p.cols/size.X-c.x)/c.w,v=((xy.Y-head)*p.rows/(size.Y-head)-c.y)/c.h;
            if(u>=0 && u<1 && v>=0 && v<1)
                Move(c.state,u<.333f?"PREV":u>.667f?"NEXT":v<.35f?"HOME":"PAUSE");
        }
    } catch(Exception){p.handle=null;Warn("Касания недоступны");}
}
void Command(string arg) {
    if(arg=="") return;
    int sep=arg.IndexOf(' ');
    string cmd=(sep<0?arg:arg.Substring(0,sep)).ToUpperInvariant();
    if(cmd=="REFRESH"){scanAt=sampleAt=0;return;}
    if(cmd!="NEXT" && cmd!="PREV" && cmd!="HOME" && cmd!="PAUSE"){Warn("Неизвестная команда");return;}
    string id=sep<0?"":arg.Substring(sep+1).Trim();
    int n=0;sep=id.LastIndexOf(':');
    if(sep>=0) {
        if(!int.TryParse(id.Substring(sep+1),out n) || n<1) {Warn("Проверь номер области");return;}
        id=id.Substring(0,sep);
    }
    foreach(var p in panels) if(id=="" || p.id.Equals(id,StringComparison.OrdinalIgnoreCase))
        for(int i=0;i<p.areas.Count;i++) if(n==0 || n==i+1) Move(p.areas[i].state,cmd);
}

int step,cursor,pageIndex,rowIndex,areaIndex,missed;
double sampleAt,scanAt;
bool storageNeeded,itemsNeeded,powerNeeded;
void Scan() {
    // Оставляем историю только для живых областей и страниц после перенастройки.
    states=new Dictionary<string,State>();trends=new Dictionary<string,Trend>();
    foreach(var panel in panels) {
        foreach(var a in panel.areas) states[a.state.key]=a.state;
        foreach(var m in panel.pages) trends[m.trend.key]=m.trend;
    }
    foreach(var p in panels) if(p.handle!=null) {
        try { removeTouch(p.block,p.lcd); } catch(Exception) {}
    }
    notes.Clear();panels.Clear();entries.Clear();index.Clear();blocks.Clear();scopes.Clear();
    ConnectTouch();
    GridTerminalSystem.GetBlocks(blocks);
    scanAt=clock+ScanSeconds;
    storageNeeded=itemsNeeded=powerNeeded=false;
}
void Setup(Panel p) {
    if(p.touch && createTouch!=null) {
        try { p.handle=createTouch(p.block,p.lcd); } catch(Exception){Warn("Нет касаний "+p.block.CustomName);}
    }
    itemsNeeded|=p.goals.Count>0;
    foreach(var m in p.pages) {
        powerNeeded|=m.kind<7 || m.kind==16;
        itemsNeeded|=m.kind==10 || m.kind==12;
        storageNeeded|=m.kind>=7 && m.kind<=11;
    }
    storageNeeded|=itemsNeeded;
}
// Сначала считаем числа и предупреждения, затем строим списки порциями.
bool Prepare(Panel p) {
    int count=p.pages.Count;
    if(pageIndex<count) {
        if(pageIndex==0) Targets(p);
        var m=p.pages[pageIndex++];
        m.rows.Clear();
        if(!m.list) Measure(p,m);
        return false;
    }
    if(pageIndex>=2*count) return true;
    var page=p.pages[pageIndex-count];
    if(page.list) {
        int k=page.kind;
        var list=k<10?data[k-7]:k==11?data[4]:k==12?data[3]:k==15?p.alerts:p.goals;
        int stop=Math.Min(rowIndex+32,list.Count);
        while(rowIndex<stop) {
            var r=list[rowIndex++];
            if(k!=14 || r.used<r.max) page.Add(r);
        }
        if(rowIndex<list.Count) return false;
    }
    rowIndex=0;pageIndex++;return false;
}
public void Main(string argument,UpdateType source) {
    clock+=Runtime.TimeSinceLastRun.TotalSeconds;
    Command(argument.Trim());
    foreach(var p in panels) Input(p);
    if(step==0) {
        if(clock<sampleAt && clock<scanAt) return;
        sampleAt=clock+SampleSeconds;cursor=0;
        if(clock>=scanAt){Scan();step=1;}else step=4;
    }
    while(Runtime.CurrentInstructionCount<Runtime.MaxInstructionCount*.52) {
        if(step==1) {
            if(cursor<blocks.Count){Collect(blocks[cursor++]);continue;}
            cursor=0;step=2;
        }
        if(step==2) {
            if(cursor<scopes.Count){Bind(scopes[cursor++]);continue;}
            cursor=0;step=3;
        }
        if(step==3) {
            if(cursor<panels.Count){Setup(panels[cursor++]);continue;}
            step=4;
        }
        if(step==4) {
            stock.Clear();lookup.Clear();missed=0;cursor=0;basis.sum=new Totals();
            foreach(var scope in scopes) scope.sum=new Totals();
            foreach(var list in data) list.Clear();
            for(int i=7;i<=9;i++) data[4].Add(new Row{name=names[i],code=kinds[i]});
            step=5;
        }
        if(step==5) {
            if(cursor<entries.Count) {
                try { Sample(entries[cursor++]); } catch(Exception){missed++;}
                continue;
            }
            for(int i=0;i<4;i++) data[i].Sort((a,b)=>string.CompareOrdinal(a.code,b.code));
            cursor=pageIndex=rowIndex=areaIndex=0;step=6;
        }
        if(step==6) {
            if(cursor>=panels.Count){step=0;break;}
            var panel=panels[cursor];
            try {
                if(!panel.block.Closed && panel.block.IsSameConstructAs(Me)) {
                    if(!Prepare(panel)) continue;
                    if(pending!=null){DrawBatch();continue;}
                    if(areaIndex==0) Begin(panel);
                    if(areaIndex<panel.areas.Count){DrawArea(panel,panel.areas[areaIndex++]);continue;}
                    using(var output=surface.DrawFrame()) foreach(var sprite in frame) output.Add(sprite);
                }
            } catch(Exception ex){Warn(panel.block.CustomName+" — "+ex.Message);}
            pending=null;cursor++;pageIndex=rowIndex=areaIndex=0;
        }
    }
    Echo(Header+" "+Version+"\nЭкраны: "+panels.Count+"   Блоки: "+entries.Count+
        "\nКасания: "+(createTouch==null?"нет API":"API доступен")+"   Ошибки чтения: "+missed+"\n"+notes);
}
List<MySprite> frame=new List<MySprite>();
IMyTextSurface surface;
void Box(float x,float y,float w,float h,Color color) {
    if(w<=0 || h<=0) return;
    frame.Add(new MySprite(SpriteType.TEXTURE,"SquareSimple",new Vector2(x+w/2,y+h/2),
        new Vector2(w,h),color,null,TextAlignment.CENTER));
}
void Label(string text,float x,float y,float w,float h,float scale,Color color,TextAlignment align) {
    buffer.Clear(); buffer.Append(text);
    var size=surface.MeasureStringInPixels(buffer,"Debug",1f);
    float font=Math.Min(w/Math.Max(1f,size.X),h*Math.Min(1f,.72f*scale)/Math.Max(1f,size.Y));
    var sprite=MySprite.CreateText(text,"Debug",color,font,align);
    sprite.Position=new Vector2(x,y-size.Y*font/2);
    frame.Add(sprite);
}
string Amount(double n) {
    if(n>0 && n<.01) return "<0,01";
    return n.ToString("#,0.##",System.Globalization.CultureInfo.InvariantCulture).Replace(","," ").Replace(".",",");
}

Vector2 origin,size;
float head;
void Begin(Panel p) {
    surface=p.lcd;frame.Clear();
    surface.ContentType=ContentType.SCRIPT;surface.Script="";surface.ScriptBackgroundColor=bg;
    size=surface.SurfaceSize;origin=(surface.TextureSize-size)/2f;
    head=Math.Min(size.Y*.1f,size.X*.085f);
    Box(origin.X,origin.Y,size.X,size.Y,bg);
    Label(Header,origin.X+head*.2f,origin.Y+head/2,size.X*.72f,head*.8f,1,cyan,TextAlignment.LEFT);
    Label(Version,origin.X+size.X-head*.2f,origin.Y+head/2,size.X*.2f,head*.8f,1,ink,TextAlignment.RIGHT);
}
int Lines(Area a,Page m) {return Math.Max(1,(int)(a.lines/m.scale));}
int Sheets(Area a,Page m) {
    if(!m.list)return 1;
    int capacity=Lines(a,m)*m.columns;
    return Math.Max(1,(m.rows.Count+capacity-1)/capacity);
}
string Counter(int page,int pages,int sheet,int sheets) {
    string label=pages>1?"Стр. "+(page+1)+"/"+pages:"";
    if(sheets>1)label+=(label==""?"":" · ")+"Лист "+(sheet+1)+"/"+sheets;
    return label;
}
void DrawArea(Panel p,Area a) {
    var s=a.state;
    int total=0;
    foreach(var q in a.pages) total+=Sheets(a,q);
    if(s.move!=0 || (!s.paused && a.seconds>0 && clock-s.start>=a.seconds)) {
        s.current+=s.move==0?1:s.move;s.move=0;s.start=clock;
    }
    s.current=(s.current%total+total)%total;
    int at=s.current,j=0;
    while(at>=Sheets(a,a.pages[j])){at-=Sheets(a,a.pages[j]);j++;}
    var m=a.pages[j];
    float dx=size.X/p.cols,dy=(size.Y-head)/p.rows,g=Math.Min(dx,dy)*.045f;
    float x=origin.X+a.x*dx+g,y=origin.Y+head+a.y*dy+g,w=a.w*dx-2*g,h=a.h*dy-2*g;
    Box(x,y,w,h,m.back??tile);
    bool titled=!m.flags.Contains("T");
    float cap=titled || total>1?Math.Min(h*.18f,w*.16f):0;
    int lines=Lines(a,m);
    int sheets=Sheets(a,m);
    string counter=(s.paused?"II ":"")+Counter(j,a.pages.Count,at,sheets);
    bool both=a.pages.Count>1 && sheets>1;
    if(m.kind==15 && lines==1 && m.columns==1 && w>h*4) {
        if(titled) Label(m.title,x+w*.02f,y+h*.5f,w*.2f,h*.77f,m.scale,ink,TextAlignment.LEFT);
        float right=total==1?.98f:both?.70f:.82f,left=titled?.25f:.03f;
        if(total>1) Label(counter,x+w*.98f,y+h*.5f,w*(.98f-right),h*.7f,m.scale,cyan,TextAlignment.RIGHT);
        DrawList(m,a,lines,at,x+w*left,y+h*.07f,w*(right-left-.02f),h*.86f);
        return;
    }
    if(titled) Label(m.title,x+w*.04f,y+cap/2,w*(total==1?.92f:both?.43f:.60f),cap,m.scale,ink,TextAlignment.LEFT);
    if(total>1) Label(counter,x+w*.96f,y+cap/2,w*(both?.46f:.29f),cap,m.scale,cyan,TextAlignment.RIGHT);
    x+=w*.04f;w*=.92f;y+=cap;h=(h-cap)*.96f;
    if(m.list) DrawList(m,a,lines,at*lines*m.columns,x,y,w,h);
    else Gauge(m,x,y,w,h);
}
// Большие списки отрисовываем частями с проверкой бюджета ПБ между порциями.
class ListBatch {
    public Page page;
    public int lines,start,next,end,column,row;
    public float x,y,width,height,font;
}
ListBatch pending;
void DrawList(Page m,Area a,int lines,int start,float x,float y,float w,float h) {
    if(m.rows.Count==0) {
        Label(m.kind==15?"Всё в норме":m.kind==14?"Дефицита нет":"Нет данных",x+w/2,y+h/2,w,h*.7f,m.scale,cyan,TextAlignment.CENTER);
        return;
    }
    pending=new ListBatch{page=m,lines=lines,start=start,end=Math.Min(lines*m.columns,m.rows.Count-start),
        x=x,y=y,width=w,height=h,font=m.scale*lines/a.lines};
    DrawBatch();
}
void DrawBatch() {
    var b=pending;
    var m=b.page;
    float gap=m.columns==1?0:b.width*.022f,dx=(b.width+gap)/m.columns;
    float w=dx-gap,dy=b.height/b.lines,fontScale=b.font;
    // Считаем по всему листу, сохраняя позицию между порциями отрисовки.
    int perColumn=b.end/m.columns,extra=b.end%m.columns;
    int stop=Math.Min(b.next+24,b.end);
    for(int i=b.next;i<stop;i++) {
        int col=b.column,row=b.row;
        if(++b.row==perColumn+(col<extra?1:0)){b.column++;b.row=0;}
        float x=b.x+col*dx,yy=b.y+row*dy;
        if(col>0 && row==0)Box(x-gap/2,b.y,1,b.height,track);
        Row r=m.rows[i+b.start];
        string name=m.flags.Contains("I")?r.code:r.name;
        if(m.kind==15){Label(name,x,yy+dy*.5f,w,dy,fontScale,r.count==2?red:amber,TextAlignment.LEFT);continue;}
        double pct=r.max>0?r.used*100/r.max:0;
        string unit=m.kind<=11?" л":Unit(r);
        string val=m.kind==14?"−"+Amount(r.max-r.used):Amount(r.used)+(r.max>0?" / "+Amount(r.max):"");
        if(m.flags.Contains("V")) val="";else val+=unit;
        if(r.max>0 && !m.flags.Contains("P")) val+="  "+pct.ToString("0.#")+"%";
        Color c=m.tint??cyan;
        int level=Level(m,pct);
        if(m.kind==11 && r.code=="Cargo") level=pct>=95?2:pct>=80?1:0;
        if(r.max>0 && level>0)c=level==2?red:amber;
        Label(name,x,yy+dy*.44f,w*.44f,dy*.83f,fontScale,ink,TextAlignment.LEFT);
        Label(val,x+w,yy+dy*.44f,w*.54f,dy*.83f,fontScale,c,TextAlignment.RIGHT);
        if(r.max>0){Box(x,yy+dy*.87f,w,dy*.07f,track);Box(x,yy+dy*.87f,w*(float)Math.Min(1,pct/100),dy*.07f,c);}
    }
    b.next=stop;
    if(stop==b.end)pending=null;
}
void Line(float x,float y,float xx,float yy,float thickness,Color c) {
    float dx=xx-x,dy=yy-y;
    frame.Add(new MySprite(SpriteType.TEXTURE,"SquareSimple",new Vector2((x+xx)/2,(y+yy)/2),
        new Vector2((float)Math.Sqrt(dx*dx+dy*dy),thickness),c,null,TextAlignment.CENTER,(float)Math.Atan2(dy,dx)));
}
void Arc(Page m,float cx,float cy,float radius,float ratio,Color tint) {
    bool ring=m.style=="Ring",split=m.style=="ArcSteps" || m.style=="ArcSegments";
    int count=split?m.parts:1,n=ring?64:36;
    double span=Math.PI*(ring?2:1),start=ring?-Math.PI/2:Math.PI;
    float thick=radius*m.thick/100f,r=radius-thick/2;
    for(int j=0;j<count;j++) {
        double gap=split?.055/count:0;
        double a=(double)j/count+gap,b=(double)(j+1)/count-gap;
        int steps=(int)Math.Ceiling((b-a)*n);
        for(int i=0;i<steps;i++) {
            double u=a+(b-a)*i/steps,v=a+(b-a)*(i+1)/steps;
            double mid=start+span*(u+v)/2;
            Color c=tint;
            if(m.style=="ArcSegments"){
                double f=(j+.5)/count;
                if(m.crit>m.warn) f=1-f;
                c=f<.2?red:f<.4?amber:f<.6?new Color(255,215,42):f<.8?new Color(156,214,44):green;
            }
            float len=(float)(span*(v-u)*radius*1.04);
            frame.Add(new MySprite(SpriteType.TEXTURE,"SquareSimple",
                new Vector2(cx+r*(float)Math.Cos(mid),cy+r*(float)Math.Sin(mid)),
                new Vector2(thick,len),ratio>=(u+v)/2?c:track,null,TextAlignment.CENTER,(float)mid));
        }
    }
}
class Stats {
    public double min=double.MaxValue,max=double.MinValue,sum,last;
    public void Add(double n) {
        min=Math.Min(min,n);max=Math.Max(max,n);sum+=n;last=n;
    }
}
string Short(double n) {
    return n.ToString(Math.Abs(n)>=100?"0.#":"0.##");
}
void Legend(Page m,Stats s,int series,int count,float x,float y,float w,float h,Color c) {
    string text=series==0?m.unit.Trim():names[series];
    if(!m.flags.Contains("V")) text+="  "+Short(s.last);
    if(series==0 && m.limit>0 && !m.flags.Contains("P")) text+="  "+Short(100*m.value/m.limit)+"%";
    if(!m.flags.Contains("S")) text+="    мин "+Short(s.min)+"    ср "+Short(s.sum/count)+"    макс "+Short(s.max);
    Box(x,y-h*.09f,w*.035f,h*.18f,c);
    Label(text,x+w*.05f,y,w*.95f,h,m.scale,c,TextAlignment.LEFT);
}
// Интервал, на котором разность «потребление минус выработка» положительна.
// Границу между двумя замерами находим в точке пересечения прямых.
void Shade(float x,float end,float y,float h,double d0,double d1) {
    if(d0<=0 && d1<=0) return;
    if(d0<=0 || d1<=0) {
        float cross=x+(end-x)*(float)(d0/(d0-d1));
        if(d0<=0)x=cross;else end=cross;
    }
    Box(x,y,end-x,h,new Color(106,37,48));
}
void Curve(List<Vector3D> pts,bool second,float x,float y,float w,float h,double lo,double hi,Color c,bool fill) {
    int last=pts.Count-1;
    double start=pts[0].X,dt=pts[last].X-start;
    // Ограничиваем число спрайтов. Статистика и проверка дефицита берут все отсчёты.
    int n=Math.Min(last,48);
    float px=x,py=0;
    for(int j=0;j<=n;j++) {
        var pt=pts[j*last/n];
        float xx=x+w*(float)((pt.X-start)/dt);
        float yy=y+h*(float)((hi-(second?pt.Z:pt.Y))/(hi-lo));
        if(j>0) {
            if(fill) {
                float mid=(py+yy)*.5f;
                Box(px,mid,xx-px,y+h-mid,c*.20f);
            }
            Line(px,py,xx,yy,Math.Max(1f,Math.Min(w,h)*.027f),c);
        }
        px=xx;py=yy;
    }
}
void Graph(Page m,float x,float y,float w,float h) {
    var pts=m.trend.points;
    int count=pts.Count;
    bool pair=m.kind==16,net=pair && Network(m);
    if(count<2 || pts[count-1].X<=pts[0].X) {
        Label("Сбор данных",x+w/2,y+h/2,w,h*.4f,1,cyan,TextAlignment.CENTER);return;
    }
    var a=new Stats();var b=new Stats();
    foreach(var pt in pts){a.Add(pt.Y);if(pair)b.Add(pt.Z);}
    double lo=Math.Min(a.min,b.min),hi=Math.Max(a.max,b.max);
    double pad=hi==lo?Math.Max(1,Math.Abs(hi)*.08):(hi-lo)*.09;
    lo=lo>=0?Math.Max(0,lo-pad):lo-pad;hi+=pad;
    Color first=m.tint??cyan,second=amber;
    bool eta=!pair && m.eta!="" && !m.flags.Contains("E");
    float left=x+w*.155f,span=w*.83f,top=y+h*.07f,height=h*((pair || eta) ? .46f:.59f);
    double start=pts[0].X,dt=pts[count-1].X-start;
    if(net) {
        float px=left;
        for(int i=1;i<count;i++) {
            var prev=pts[i-1];var pt=pts[i];
            float xx=left+span*(float)((pt.X-start)/dt);
            int sign=m.first==1?1:-1;
            Shade(px,xx,top,height,sign*(prev.Z-prev.Y),sign*(pt.Z-pt.Y));
            px=xx;
        }
    }
    for(int i=0;i<3;i++) {
        float yy=top+i*height/2,xx=left+i*span/2;
        if(!m.flags.Contains("G"))Box(left,yy,span,1,track);
        Label(Short(hi-(hi-lo)*i/2),left-w*.02f,yy,w*.13f,h*.135f,m.scale,ink,TextAlignment.RIGHT);
        Label(i==2?"0 с":"−"+Short(dt*(2-i)/2)+" с",xx,top+height+h*.105f,w*.24f,h*.125f,m.scale,ink,
            i==0?TextAlignment.LEFT:i==1?TextAlignment.CENTER:TextAlignment.RIGHT);
    }
    Label(m.unit.Trim(),left-w*.02f,top+height+h*.105f,w*.13f,h*.125f,m.scale,ink,TextAlignment.RIGHT);
    Box(left,top,1,height,ink);Box(left,top+height,span,1,ink);
    if(lo<0 && hi>0)Box(left,top+height*(float)(hi/(hi-lo)),span,1,ink);
    bool fill=!m.flags.Contains("F");
    Curve(pts,false,left,top,span,height,lo,hi,first,fill);
    if(pair)Curve(pts,true,left,top,span,height,lo,hi,second,fill);
    Legend(m,a,m.first,count,x,y+h*((pair || eta) ? .78f:.90f),w,h*.15f,first);
    if(eta)Label(m.eta,x,y+h*.93f,w,h*.15f,m.scale,cyan,TextAlignment.LEFT);
    if(pair)Legend(m,b,m.second,count,x,y+h*.93f,w,h*.15f,second);
}
void Gauge(Page m,float x,float y,float w,float h) {
    float cx=x+w/2;
    if(m.problem!=null){Label(m.problem,cx,y+h/2,w,h*.4f,1,amber,TextAlignment.CENTER);return;}
    if(m.style=="Graph"){Graph(m,x,y,w,h);return;}
    double pct=m.limit>0?m.value*100/m.limit:0;
    float ratio=(float)Math.Min(1,Math.Abs(pct)/100);
    int level=Level(m,pct);
    Color c=m.tint??(level==2?red:level==1?amber:green);
    bool solid=m.style=="ArcSolid" || m.style=="ArcSteps";
    if(solid)c=m.tint??cyan;
    string num=m.limit>0 && !m.flags.Contains("P")?pct.ToString("0.#")+"%":"";
    string val=m.flags.Contains("V")?"":Amount(m.value)+(m.limit>0?" / "+Amount(m.limit):"")+m.unit;
    string eta=m.flags.Contains("E")?"":m.eta;
    if(eta!=""){Label(eta,cx,y+h*.92f,w,h*.16f,m.scale,cyan,TextAlignment.CENTER);h*=.84f;}
    if(val!=""){Label(val,cx,y+h*.88f,w,h*.22f,m.scale,ink,TextAlignment.CENTER);h*=.76f;}
    float ny=y+h*.5f,nw=w,nh=h*.62f;
    if(m.style.StartsWith("Arc") || m.style=="Ring") {
        bool ring=m.style=="Ring";
        float r=Math.Min(w/2,h/(ring?2:1))*.96f,cy=y+h*.5f+(ring?0:r*.5f);
        Arc(m,cx,cy,r,ratio,c);
        nw=r*(1-m.thick/100f)*1.6f;nh=nw*.44f;ny=cy-(ring?0:nh*.45f);
    } else if(m.style=="Vertical") {
        float width=w*.18f;
        Box(x,y,width,h,track);
        if(m.kind==3) {
            float zero=y+h/2;
            if(m.value!=0) {
                float length=h*.5f*(m.limit>0?ratio:1f);
                bool surplus=m.value>0;
                Box(x,surplus?zero-length:zero,width,length,surplus?green:red);
            }
            Box(x,zero-1,width,2,ink);
        } else Box(x,y+h*(1-ratio),width,h*ratio,c);
        cx+=w*.1f;nw=w*.75f;
    } else if(m.style=="Bar" || m.style=="List") {
        Box(x,y+h*.73f,w,h*.2f,track);Box(x,y+h*.73f,w*ratio,h*.2f,c);ny=y+h*.35f;
    }
    if(num!="") Label(num,cx,ny,nw,nh,m.scale,ink,TextAlignment.CENTER);
}
