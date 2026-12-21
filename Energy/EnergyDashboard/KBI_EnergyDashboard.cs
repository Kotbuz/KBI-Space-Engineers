/*
 * [KBI] KOTBUZ INDUSTRIES | Energy Dashboard v2.1.0
 * 2.1.0 — прогноз в Battery по изменению запаса за последние 30 секунд.
 * После запуска и изменения состава АКБ дождись накопления показаний.
 * 2.0.0 — развитие Energy Monitor 1.0.0. Независимые сетки LCD и кокпитов,
 * виджеты по группам, автоподгонка текста и прямой замер нагрузки базы.
 *
 * 1. Вставь файл целиком в [KBI] Energy Dashboard на базе. Для быстрого
 *    старта назови пустую LCD [KBI] Power LCD. Пример запишется в пустые
 *    пользовательские данные этой панели. Существующий текст не заменяется.
 * 2. Для своих раскладок добавь [KBI] в имя блока, например [KBI] Power Seat.
 *    В его пользовательские данные скопируй раздел из Example ниже.
 *    Для LCD индекс 0, для кокпита — от 0 в порядке экранов в терминале.
 *    Повтори раздел с другим номером, например [KBI.Power.1]. Остальные
 *    экраны скрипт не трогает. Отключи другие скрипты на выбранных экранах.
 * 3. Grid=столбцы,строки. Scale — масштаб текста (0.25..3, дроби через точку).
 *    W1, W2 ... без пропусков. Одна строка на виджет, поля через | :
 *    показатель | столбец,строка,ширина,высота | группа | подпись | масштаб | вид | цвет
 *    Координаты с 1 от левого верхнего угла. Обязательны только первые два поля.
 *    Bar — полоса, Vertical — столбик, Compact — крупное число без полосы.
 *    Цвет полосы и процентов задаётся как R,G,B (0..255). По умолчанию
 *    заряд и запас мощности окрашиваются плавно от красного к зелёному.
 *    Для Balance шкала симметрична, её предел — максимум генерации базы.
 *    Шрифт уменьшается до границ ячейки. Для крупного текста расширь виджет.
 *    Пример отдельной поверхности с одной полосой без группы:
 *    [KBI.Power.1]
 *    Grid=1,1
 *    Scale=1.2
 *    W1=Load|1,1,1,1||Нагрузка базы
 *
 *    Battery — заряд по суммарной ёмкости. Charge / Discharge — вход / выход АКБ.
 *    Generation — выработка относительно суммы MaxOutput работающих источников.
 *    Load — вход оборудования без АКБ относительно максимума генерации ВСЕЙ базы.
 *    Balance — выработка минус нагрузка выбранных блоков, ноль по центру шкалы.
 *    Active — число источников с ненулевой отдачей из всех установленных.
 *    АКБ не входят в генерацию. При нулевом максимуме выводится значение без %.
 *    Показания зависят от доступных игре электрических входов и MaxOutput.
 *    Обмен через коннектор может менять отдачу генераторов и баланс базы.
 *
 * 4. Пустая группа = база с механическими подсетками. Даже в явных группах
 *    корабли на коннекторах исключаются. После Merge Block сетка общая.
 *    Создай группы [KBI] Wind и [KBI] Reactors или замени две последние строки
 *    примера своими. Для ручного обновления запусти с аргументом REFRESH.
 *    Ошибки смотри в терминале программируемого блока.
 */
const string Tag="[KBI]", AutoPanel="[KBI] Power LCD";
const int ScanSeconds=15, MaxWidgets=24, MaxGrid=24, ForecastSeconds=30;
const string Example=@"[KBI.Power.0]
Grid=2,3
Scale=1
W1=Battery|1,1,2,1||Заряд базы|1.1
W2=Generation|1,2,1,1
W3=Load|2,2,1,1
W4=Generation|1,3,1,1|[KBI] Wind|Ветряки|1|Vertical|78,205,255
W5=Generation|2,3,1,1|[KBI] Reactors|Реакторы|1|Vertical|183,154,255";
readonly Color bg=new Color(6,14,23), tile=new Color(15,32,46),
    track=new Color(41,63,79), ink=new Color(222,239,250),
    cyan=new Color(58,207,242), green=new Color(71,225,164),
    amber=new Color(255,185,69), red=new Color(255,100,92);

const string Header="[KBI] KOTBUZ INDUSTRIES", Version="v2.1.0", Section="KBI.Power.";
readonly MyDefinitionId powerId=MyDefinitionId.Parse("GasProperties/Electricity");
readonly string[] keys={"Battery","Generation","Load","Balance","Charge","Discharge","Active"};
readonly string[] titles={"Заряд АКБ","Выработка","Потребление","Баланс","Зарядка АКБ","Отдача АКБ","Источники"};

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
    public List<Vector2D> history=new List<Vector2D>();
    public double capacity;
    public long batteryIds;
    public string eta="Расчёт…";
    public Totals sum=new Totals();
    public string name,error;
}
class Meter {
    public string style;
    public Color? tint;
    public int kind,x,y,w,h;
    public float scale;
    public string title;
    public Scope scope;
}
class Panel {
    public IMyTerminalBlock block;
    public IMyTextSurface lcd;
    public int cols,rows;
    public float scale;
    public List<Meter> meters=new List<Meter>();
}
class Entry {
    public IMyTerminalBlock block;
    public Sandbox.Game.EntityComponents.MyResourceSinkComponent sink;
    public List<Scope> groups=new List<Scope>();
}
Scope basis=new Scope();
double clock;
Dictionary<string,Scope> previous=new Dictionary<string,Scope>();
List<Scope> scopes=new List<Scope>();
List<Panel> panels=new List<Panel>();
List<Entry> entries=new List<Entry>();
Dictionary<long,Entry> index=new Dictionary<long,Entry>();
List<IMyTerminalBlock> blocks=new List<IMyTerminalBlock>(), members=new List<IMyTerminalBlock>();
StringBuilder notes=new StringBuilder(), buffer=new StringBuilder();
int step,cursor,missed;
double age;
bool refresh=true;

public Program() { Runtime.UpdateFrequency=UpdateFrequency.Update10; }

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
    Scope scope;
    if(!previous.TryGetValue(name,out scope)) scope=new Scope{name=name};
    scope.error=null;
    scopes.Add(scope);
    return scope;
}
void Layout(Panel p,MyIni ini,string section) {
    var size=Sizes(ini.Get(section,"Grid").ToString(),2);
    p.cols=size[0]; p.rows=size[1];
    p.scale=Scale(ini.Get(section,"Scale").ToString().Trim());
    for(int i=1;i<=MaxWidgets;i++) {
        string key="W"+i;
        if(!ini.ContainsKey(section,key)) continue;
        var f=ini.Get(section,key).ToString().Split('|');
        if(f.Length<2 || f.Length>7) throw new Exception(key+" — проверь поля");
        var m=new Meter();
        m.style=f.Length>5 ? f[5].Trim() : "";
        if(m.style!="" && m.style!="Bar" && m.style!="Vertical" && m.style!="Compact")
            throw new Exception(key+" — вид Bar, Vertical или Compact");
        if(f.Length>6 && f[6].Trim()!="") {
            var rgb=f[6].Split(',');
            byte r,g,bv;
            if(rgb.Length!=3 || !byte.TryParse(rgb[0],out r) || !byte.TryParse(rgb[1],out g)
                || !byte.TryParse(rgb[2],out bv)) throw new Exception(key+" — цвет R,G,B");
            m.tint=new Color(r,g,bv);
        }
        m.kind=Array.IndexOf(keys,f[0].Trim());
        if(m.kind<0) throw new Exception(key+" — неизвестный показатель");
        var a=Sizes(f[1],4);
        m.x=a[0]-1; m.y=a[1]-1; m.w=a[2]; m.h=a[3];
        if(m.x+m.w>p.cols || m.y+m.h>p.rows) throw new Exception(key+" вне сетки");
        foreach(var b in p.meters)
            if(m.x<b.x+b.w && b.x<m.x+m.w && m.y<b.y+b.h && b.y<m.y+m.h)
                throw new Exception(key+" пересекает другой виджет");
        m.scope=Resolve(f.Length>2 ? f[2].Trim() : "");
        m.title=f.Length>3 && f[3].Trim()!="" ? f[3].Trim() : titles[m.kind];
        m.scale=f.Length>4 ? Scale(f[4].Trim()) : 1f;
        p.meters.Add(m);
    }
    if(p.meters.Count==0 || ini.ContainsKey(section,"W"+(MaxWidgets+1)))
        throw new Exception("Используй W1..W"+MaxWidgets);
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
    if(e.sink==null && !(b is IMyPowerProducer)) return;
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

// Время в секундах, энергия в МВт·ч. История сохраняется при повторном поиске групп.
void Forecast(Scope s) {
    var t=s.sum;
    var a=s.history;
    if(t.capacity!=s.capacity || t.batteryIds!=s.batteryIds || t.capacity<=0 ||
        (a.Count>0 && clock-a[a.Count-1].X>ForecastSeconds)) {
        a.Clear(); s.eta="Расчёт…";
        s.capacity=t.capacity; s.batteryIds=t.batteryIds;
    }
    if(t.capacity<=0 || (a.Count>0 && clock-a[a.Count-1].X<1)) return;
    a.Add(new Vector2D(clock,t.stored));
    double start=clock-ForecastSeconds;
    while(a.Count>2 && a[1].X<=start) a.RemoveAt(0);
    if(a.Count<2 || a[0].X>start) return;
    double before=a[0].Y+(a[1].Y-a[0].Y)*(start-a[0].X)/(a[1].X-a[0].X);
    double delta=t.stored-before;
    if(Math.Abs(delta)<0.0000001) {
        s.eta=t.stored>=t.capacity ? "Полный заряд" : t.stored<=0 ? "Разряжено" : "Заряд стабилен";
        return;
    }
    double left=delta>0 ? t.capacity-t.stored : t.stored;
    if(left<=0) { s.eta=delta>0 ? "Полный заряд" : "Разряжено"; return; }
    double minutes=Math.Ceiling(left*ForecastSeconds/(60*Math.Abs(delta)));
    s.eta=(delta>0 ? "До полного заряда: " : "До разрядки: ")+
        (minutes>=60 ? Math.Floor(minutes/60).ToString("0")+" ч " : "")+
        (minutes%60).ToString("0")+" мин";
}

// Обход и отрисовка разбиты на части. Один набор показаний для всех экранов.
public void Main(string argument,UpdateType source) {
    age+=Runtime.TimeSinceLastRun.TotalSeconds;
    clock+=Runtime.TimeSinceLastRun.TotalSeconds;
    if(argument.Trim().ToUpperInvariant()=="REFRESH") refresh=true;
    if(step==0) {
        if(refresh || age>=ScanSeconds) {
            age=0; refresh=false; notes.Clear(); panels.Clear(); entries.Clear();
            previous.Clear();
            foreach(var s in scopes) previous[s.name]=s;
            index.Clear(); scopes.Clear(); blocks.Clear();
            GridTerminalSystem.GetBlocks(blocks);
            step=1;
        } else step=3;
        cursor=0;
    }
    while(Runtime.CurrentInstructionCount<Runtime.MaxInstructionCount*.6) {
        if(step==1) {
            if(cursor<blocks.Count) { Collect(blocks[cursor++]); continue; }
            step=2; cursor=0;
        }
        if(step==2) {
            if(cursor<scopes.Count) { Bind(scopes[cursor++]); continue; }
            step=3; cursor=0;
        }
        if(step==3) {
            basis.sum=new Totals(); missed=0;
            foreach(var s in scopes) s.sum=new Totals();
            step=4;
        }
        if(step==4) {
            if(cursor<entries.Count) {
                try { Sample(entries[cursor++]); } catch(Exception) { missed++; }
                continue;
            }
            Forecast(basis);
            foreach(var s in scopes) Forecast(s);
            step=5; cursor=0;
        }
        if(step==5) {
            if(cursor>=panels.Count) { step=0; break; }
            var p=panels[cursor++];
            if(!p.block.Closed && p.block.IsSameConstructAs(Me)) {
                try { Draw(p); } catch(Exception ex) { Warn(p.block.CustomName+" — "+ex.Message); }
            }
        }
    }
    Echo(Header+" "+Version+"\nЭкранов: "+panels.Count+"   Блоков: "+entries.Count+
        "\nПропущено при чтении: "+missed+"\n"+notes);
}

MySpriteDrawFrame frame;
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
string Number(double n) { return n.ToString(Math.Abs(n)<10 ? "0.##" : "0.#"); }
void Gauge(Meter m,float x,float y,float w,float h,float scale) {
    var t=m.scope.sum;
    double v=0,limit=0;
    Color color=cyan;
    string unit=" МВт";
    bool signed=m.kind==3;
    switch(m.kind) {
        case 0: v=t.stored; limit=t.capacity; unit=" МВт·ч"; color=green; break;
        case 1: v=t.output; limit=t.maximum; break;
        case 2: v=t.load; limit=basis.sum.maximum; color=amber; break;
        case 3: v=t.output-t.load; limit=basis.sum.maximum; color=v<0 ? red : green; break;
        case 4: v=t.input; limit=t.maxIn; color=green; break;
        case 5: v=t.drain; limit=t.maxOut; color=amber; break;
        case 6: v=t.active; limit=t.sources; unit=" шт."; break;
    }
    double ratio=limit>0 ? v/limit : 0;
    if(m.kind==0 || m.kind==2) {
        double good=m.kind==0 ? ratio : (limit>0 ? 1-ratio : 0);
        float level=(float)Math.Max(0,Math.Min(1,good));
        color=level<.5f ? Color.Lerp(red,amber,level*2) : Color.Lerp(amber,green,level*2-1);
    }
    if(m.tint.HasValue) color=m.tint.Value;
    Box(x,y,w,h,tile);
    float pad=Math.Min(w*.055f,h*.09f);
    x+=pad; w-=2*pad;
    scale*=m.scale;
    string error=m.scope.error;
    if(error==null && (m.kind==0 || m.kind==4 || m.kind==5) && t.capacity<=0) error="Нет АКБ";
    if(error==null && (m.kind==1 || m.kind==6) && t.sources==0) error="Нет источников";
    string pct=limit>0 && !signed && error==null ? (ratio*100).ToString("0")+"%" : "";
    bool wide=m.style=="Vertical" || m.style=="Compact";
    if(m.kind==0 && error==null) {
        Label(m.scope.eta,x,y+h*.89f,w,h*.20f,scale,ink,TextAlignment.LEFT);
        h*=.78f;
    }
    if(m.style=="Vertical" && error==null) {
        float bw=Math.Min(w*.16f,h*.18f), bh=h*.8f, top=y+h*.1f;
        Box(x,top,bw,bh,track);
        float length=(float)Math.Min(1,Math.Abs(ratio))*bh;
        if(signed) {
            Box(x,top+bh/2-(v>0 ? length/2 : 0),bw,length/2,color);
            Box(x,top+bh/2-1,bw,2,ink);
        } else Box(x,top+bh-length,bw,length,color);
        x+=bw+pad; w-=bw+pad;
    }
    Label(m.title,x,y+.21f*h,w*(pct=="" || wide ? 1f : .65f),.32f*h,scale,ink,TextAlignment.LEFT);
    if(error!=null) {
        Label(error,x,y+.67f*h,w,.38f*h,scale,amber,TextAlignment.LEFT);
        return;
    }
    string value=(signed && v>0 ? "+" : "")+Number(v);
    if(!signed && limit>0) value+=" / "+Number(limit);
    if(wide) {
        Label(pct=="" ? value+unit : pct,x,y+(pct=="" ? .64f : .51f)*h,w,
            (pct=="" ? .48f : .34f)*h,scale*1.3f,color,TextAlignment.LEFT);
        if(pct!="") Label(value+unit,x,y+.82f*h,w,h*.26f,scale,ink,TextAlignment.LEFT);
        return;
    }
    if(pct!="") Label(pct,x+w,y+.21f*h,w*.32f,.32f*h,scale,color,TextAlignment.RIGHT);
    float bar=y+h*.45f;
    Box(x,bar,w,h*.13f,track);
    float fill=(float)Math.Min(1,Math.Abs(ratio))*w;
    if(signed) {
        Box(x+w/2-(v<0 ? fill/2 : 0),bar,fill/2,h*.13f,color);
        Box(x+w/2-1,bar-h*.03f,2,h*.19f,ink);
    } else Box(x,bar,fill,h*.13f,color);
    Label(value+unit,x,y+h*.78f,w,h*.33f,scale,ink,TextAlignment.LEFT);
}
void Draw(Panel p) {
    surface=p.lcd;
    surface.ContentType=ContentType.SCRIPT;
    surface.Script="";
    surface.ScriptBackgroundColor=bg;
    Vector2 size=surface.SurfaceSize, origin=(surface.TextureSize-size)/2f;
    float gap=Math.Min(size.X/(p.cols+1),size.Y/(p.rows+1))*.045f;
    float head=Math.Min(size.Y*.14f,size.X*.095f);
    float dx=(size.X-gap)/p.cols, dy=(size.Y-head-gap)/p.rows;
    frame=surface.DrawFrame();
    try {
        Box(origin.X,origin.Y,size.X,size.Y,bg);
        Label(Header,origin.X+gap,origin.Y+head/2,size.X*.72f,head*.8f,1,cyan,TextAlignment.LEFT);
        Label(Version,origin.X+size.X-gap,origin.Y+head/2,size.X*.2f,head*.8f,1,ink,TextAlignment.RIGHT);
        foreach(var m in p.meters)
            Gauge(m,origin.X+gap+m.x*dx,origin.Y+head+gap+m.y*dy,
                dx*m.w-gap,dy*m.h-gap,p.scale);
    } finally { frame.Dispose(); }
}
