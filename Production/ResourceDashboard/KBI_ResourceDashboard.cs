/*
 * [KBI] KOTBUZ INDUSTRIES | Resource Dashboard v1.1.0
 * 1.1.0 — до четырёх независимых колонок с отдельными таймерами и командами.
 * 1.0.0 — запасы базы, заполненность хранилищ, фильтры и страницы LCD.
 *
 * 1. Вставь файл целиком в программируемый блок [KBI] Resource Dashboard.
 *    Назови пустую панель [KBI] Resource LCD. Скрипт запишет Example в её
 *    пустые пользовательские данные. Для остальных блоков добавь [KBI] в имя
 *    и скопируй раздел вручную в Custom Data. Для кокпита замени 0 номером
 *    экрана с нуля. Можно добавить несколько разделов с разными номерами.
 *    Выдели каждому скрипту отдельную поверхность. После правок запусти REFRESH.
 * 2. P1, P2 ... подряд задают порядок страниц. Удали ненужные и перенумеруй.
 *    Формат: модуль | заголовок | включить | исключить. Нужен только модуль.
 *    Summary — итоги. Доступны Cargo, Hydrogen, Oxygen.
 *    Эти же три модуля как отдельные страницы дают детализацию по блокам.
 *    Items — сумма по всем доступным инвентарям, включая вход и выход
 *    производства, реакторы и механические подсетки. Корабли на коннекторах
 *    исключены. После слияния через Merge Block сетка считается общей.
 *    Объём Cargo относится только к грузовым контейнерам. Баки — газ без баллонов.
 * 3. Списки через запятую. Пустое включение или * означает всё, исключение
 *    главнее. Для Items укажи тип, подтип или тип/подтип без MyObjectBuilder_.
 *    Примеры (регистр не важен):
 *    P1=Summary|Хранилища|Cargo,Hydrogen
 *    P2=Items|Сырьё|Ore,Ingot|Ore/Stone,Ice
 *    P3=Items|Для сварки|Component/SteelPlate,Motor,Computer
 *    P4=Cargo|Склад|[KBI] Cargo A,[KBI] Cargo B
 *    P5=Hydrogen
 *    P6=Oxygen
 *    В детализации фильтры задают полные имена блоков и не меняют сводку.
 *    IDs=true покажет коды предметов для фильтра. Для неизвестных предметов виден подтип.
 *    Можно задать до MaxPages страниц на экран (по умолчанию 24).
 * 4. Rows — строк на листе (1..16), длинные списки делятся автоматически.
 *    Scale — масштаб текста от 0.25 до 3. Seconds — секунд на лист, 0 вручную.
 *    NEXT и PREV листают все экраны. NEXT Main или PREV Main — только экраны
 *    с ID=Main. Ручной переход заново запускает отсчёт. Ошибки смотри в ПБ.
 * 5. По умолчанию одна колонка со всеми страницами. Для нескольких колонок
 *    задай Columns (1..4), затем C1, C2 ... со списками номеров страниц.
 *    Seconds1, Seconds2 ... заменяют Seconds для конкретной колонки.
 *    Пример для широкого экрана (вместо Example):
 *    [KBI.Resources.0]
 *    ID=Main
 *    Columns=2
 *    C1=1
 *    Seconds1=0
 *    C2=2,3
 *    Seconds2=10
 *    P1=Summary|Хранилища
 *    P2=Items|Руда|Ore
 *    P3=Items|Слитки|Ingot
 *    NEXT Main:2 и PREV Main:2 листают только вторую колонку. Не используй
 *    двоеточие в ID. Длинные списки делятся на листы внутри своей колонки.
 */
const string Tag="[KBI]", AutoPanel="[KBI] Resource LCD";
const int ScanSeconds=15, SampleSeconds=2, MaxPages=24;
const string Example=@"[KBI.Resources.0]
ID=Main
Seconds=10
Rows=8
Scale=1
IDs=false
P1=Summary|Хранилища
P2=Items|Руда и лёд|Ore
P3=Items|Слитки и порошки|Ingot
P4=Items|Компоненты|Component
P5=Items|Прочие запасы||Ore,Ingot,Component";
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
const string Header="[KBI] KOTBUZ INDUSTRIES", Version="v1.1.0", Section="KBI.Resources.";
readonly string[] modules={"Cargo","Hydrogen","Oxygen","Items","Summary"};
readonly string[] titles={"Контейнеры","Водород","Кислород","Запасы","Хранилища"};
readonly MyDefinitionId h2=MyDefinitionId.Parse("GasProperties/Hydrogen"),
    o2=MyDefinitionId.Parse("GasProperties/Oxygen");

class Row {
    public string name,code,category,subtype;
    public double used,max;
    public int count;
}
class Page {
    public int kind;
    public string title;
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
class State {
    public int current,move;
    public double start;
}
class Column {
    public State state;
    public int seconds;
    public List<Page> pages=new List<Page>();
}
class Panel {
    public IMyTerminalBlock block;
    public IMyTextSurface lcd;
    public string id;
    public int seconds,lines;
    public float scale;
    public bool ids;
    public List<Column> columns=new List<Column>();
    public List<Page> pages=new List<Page>();
}
List<Panel> panels=new List<Panel>();
Dictionary<string,State> states=new Dictionary<string,State>();
List<IMyTerminalBlock> blocks=new List<IMyTerminalBlock>(), entries=new List<IMyTerminalBlock>();
List<MyInventoryItem> items=new List<MyInventoryItem>();
Dictionary<MyItemType,Row> stock=new Dictionary<MyItemType,Row>();
List<Row>[] data={new List<Row>(),new List<Row>(),new List<Row>(),new List<Row>(),new List<Row>()};
StringBuilder notes=new StringBuilder(), buffer=new StringBuilder();
double clock,scanAt,sampleAt;
int step,cursor,missed;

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
void Layout(Panel p,MyIni ini,string section) {
    p.id=ini.Get(section,"ID").ToString().Trim();
    p.seconds=Setting(ini.Get(section,"Seconds").ToString(),10,0,86400,"Seconds");
    p.lines=Setting(ini.Get(section,"Rows").ToString(),8,1,16,"Rows");
    p.scale=Scale(ini.Get(section,"Scale").ToString());
    p.ids=ini.Get(section,"IDs").ToBoolean(false);
    for(int i=1;i<=MaxPages;i++) {
        string line=ini.Get(section,"P"+i).ToString();
        if(line=="") break;
        var a=line.Split('|');
        int k=0;
        while(k<modules.Length && !modules[k].Equals(a[0].Trim(),StringComparison.OrdinalIgnoreCase)) k++;
        if(k==modules.Length || a.Length>4) throw new Exception("Ошибка строки P"+i);
        p.pages.Add(new Page{kind=k,title=a.Length>1 && a[1].Trim()!="" ? a[1].Trim() : titles[k],
            include=Filter(a.Length>2?a[2]:""),exclude=Filter(a.Length>3?a[3]:"")});
    }
    if(p.pages.Count==0) throw new Exception("Нет P1");
    int count=Setting(ini.Get(section,"Columns").ToString(),1,1,4,"Columns");
    for(int i=1;i<=count;i++) {
        var c=new Column();
        c.seconds=Setting(ini.Get(section,"Seconds"+i).ToString(),p.seconds,0,86400,"Seconds"+i);
        string order=ini.Get(section,"C"+i).ToString().Trim();
        if(count==1 && order=="") c.pages.AddRange(p.pages);
        else foreach(string part in order.Split(',')) {
            int n=Setting(part.Trim(),0,1,p.pages.Count,"C"+i);
            if(n==0) throw new Exception("Заполни C"+i);
            c.pages.Add(p.pages[n-1]);
        }
        string key=p.block.EntityId+"/"+section+"/"+i;
        if(!states.TryGetValue(key,out c.state)) states[key]=c.state=new State{start=clock};
        p.columns.Add(c);
    }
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

void Storage(int k,string name,double used,double max) {
    var sum=data[4][k];
    sum.used+=used; sum.max+=max; sum.count++;
    data[k].Add(new Row{name=name,code=name,used=used,max=max,count=1});
}
void Sample(IMyTerminalBlock b) {
    if(b.Closed || !b.IsSameConstructAs(Me)) return;
    var tank=b as IMyGasTank;
    if(tank!=null) {
        var sink=b.Components.Get<Sandbox.Game.EntityComponents.MyResourceSinkComponent>();
        int k=0;
        if(sink!=null) foreach(var id in sink.AcceptedResources) {
            if(id==h2) k=1;
            if(id==o2) k=2;
        }
        if(k!=0) Storage(k,b.CustomName,tank.Capacity*tank.FilledRatio,tank.Capacity);
        else Warn("Неизвестный газ: "+b.CustomName);
    }
    for(int i=0;i<b.InventoryCount;i++) {
        var inv=b.GetInventory(i);
        if(inv==null) continue;
        if(b is IMyCargoContainer)
            Storage(0,b.CustomName,(double)inv.CurrentVolume*1000,(double)inv.MaxVolume*1000);
        items.Clear(); inv.GetItems(items);
        foreach(var item in items) {
            Row r;
            var t=item.Type;
            if(!stock.TryGetValue(t,out r)) {
                string cat=t.TypeId.Replace("MyObjectBuilder_","");
                r=new Row{category=cat,subtype=t.SubtypeId,code=cat+"/"+t.SubtypeId,name=Resource(t)};
                stock.Add(t,r);
                data[3].Add(r);
            }
            r.used+=(double)item.Amount;
        }
    }
}
void Command(string arg) {
    if(arg=="") return;
    sampleAt=0;
    if(arg.Equals("REFRESH",StringComparison.OrdinalIgnoreCase)) { scanAt=0; return; }
    int space=arg.IndexOf(' ');
    string cmd=(space<0?arg:arg.Substring(0,space)).ToUpperInvariant();
    string id=space<0?"":arg.Substring(space+1).Trim();
    if(cmd!="NEXT" && cmd!="PREV") { Warn("Команды: REFRESH, NEXT, PREV"); return; }
    int col=0, sep=id.LastIndexOf(':');
    if(sep>=0) {
        if(!int.TryParse(id.Substring(sep+1),out col) || col<1 || col>4) { Warn("Колонка от 1 до 4"); return; }
        id=id.Substring(0,sep).Trim();
    }
    foreach(var p in panels) if(id=="" || p.id.Equals(id,StringComparison.OrdinalIgnoreCase))
        for(int i=0;i<p.columns.Count;i++) if(col==0 || i+1==col)
            p.columns[i].state.move+=cmd=="NEXT"?1:-1;
}

int pageIndex,rowIndex;
public void Main(string argument,UpdateType source) {
    clock+=Runtime.TimeSinceLastRun.TotalSeconds;
    Command(argument.Trim());
    if(step==0) {
        if(clock<sampleAt && clock<scanAt) return;
        sampleAt=clock+SampleSeconds;
        cursor=0;
        if(clock>=scanAt) {
            scanAt=clock+ScanSeconds;
            panels.Clear(); notes.Clear(); entries.Clear(); blocks.Clear();
            GridTerminalSystem.GetBlocks(blocks);
            step=1;
        } else step=2;
    }
    // Разносим обход базы и фильтрацию длинных списков по вызовам ПБ.
    while(Runtime.CurrentInstructionCount<Runtime.MaxInstructionCount*.55) {
        if(step==1) {
            if(cursor<blocks.Count) {
                var b=blocks[cursor++];
                if(!b.Closed && b.IsSameConstructAs(Me)) {
                    Discover(b);
                    if(b.HasInventory || b is IMyGasTank) entries.Add(b);
                }
                continue;
            }
            step=2;
        }
        if(step==2) {
            stock.Clear(); missed=0; cursor=0;
            foreach(var list in data) list.Clear();
            for(int i=0;i<3;i++) data[4].Add(new Row{name=titles[i],code=modules[i]});
            step=3;
        }
        if(step==3) {
            if(cursor<entries.Count) {
                try { Sample(entries[cursor++]); } catch(Exception) { missed++; }
                continue;
            }
            for(int i=0;i<4;i++) data[i].Sort((a,b)=>string.CompareOrdinal(a.code,b.code));
            cursor=pageIndex=rowIndex=0;
            step=4;
        }
        if(step==4) {
            if(cursor>=panels.Count) { step=0; break; }
            var p=panels[cursor];
            if(pageIndex<p.pages.Count) {
                var page=p.pages[pageIndex];
                var list=data[page.kind];
                if(rowIndex==0) page.rows.Clear();
                int end=Math.Min(list.Count,rowIndex+32);
                while(rowIndex<end) page.Add(list[rowIndex++]);
                if(rowIndex==list.Count) { rowIndex=0; pageIndex++; }
                continue;
            }
            if(!p.block.Closed && p.block.IsSameConstructAs(Me)) {
                try { Draw(p); } catch(Exception ex) { Warn(p.block.CustomName+" — "+ex.Message); }
            }
            cursor++; pageIndex=0;
        }
    }
    Echo(Header+" "+Version+"\nЭкранов: "+panels.Count+"   Блоков: "+entries.Count+
        "\nВидов предметов: "+stock.Count+"   Ошибок чтения: "+missed+"\n"+notes);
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
string Amount(double n) {
    if(n>0 && n<.01) return "<0,01";
    return n.ToString("#,0.##",System.Globalization.CultureInfo.InvariantCulture).Replace(","," ").Replace(".",",");
}
int Sheets(Panel p,Page page) {
    return page.kind==4?1:Math.Max(1,(page.rows.Count+p.lines-1)/p.lines);
}
void Draw(Panel p) {
    surface=p.lcd;
    surface.ContentType=ContentType.SCRIPT;
    surface.Script="";
    surface.ScriptBackgroundColor=bg;
    Vector2 size=surface.SurfaceSize, origin=(surface.TextureSize-size)/2f;
    float w=size.X,h=size.Y,g=Math.Min(w,h)*.014f,x=origin.X,y=origin.Y;
    float head=Math.Min(h*.11f,w*.095f);

    frame=surface.DrawFrame();
    try {
        Box(x,y,w,h,bg);
        Label(Header,x+g,y+head/2,w*.72f,head*.8f,1,cyan,TextAlignment.LEFT);
        Label(Version,x+w-g,y+head/2,w*.2f,head*.8f,1,ink,TextAlignment.RIGHT);
        float width=w/p.columns.Count;
        for(int i=0;i<p.columns.Count;i++)
            DrawColumn(p,p.columns[i],x+i*width,y,width,h,head);
    } finally { frame.Dispose(); }
}
void DrawColumn(Panel p,Column c,float x,float y,float w,float h,float head) {
    int total=0;
    foreach(var part in c.pages) total+=Sheets(p,part);
    var s=c.state;
    if(s.move!=0 || (c.seconds>0 && clock-s.start>=c.seconds)) {
        s.current+=s.move==0?1:s.move;
        s.move=0; s.start=clock;
    }
    s.current=(s.current%total+total)%total;
    int index=0,offset=s.current;
    while(offset>=Sheets(p,c.pages[index])) {
        offset-=Sheets(p,c.pages[index]);
        index++;
    }
    var page=c.pages[index];
    int first=offset*p.lines, lines=page.kind==4?Math.Max(1,page.rows.Count):p.lines;
    float g=Math.Min(w,h)*.014f,top=y+head*2+g,dy=(h-head*2-g)/lines;
    Box(x+g,y+head,w-2*g,head,track);
    Label(page.title,x+2*g,y+head*1.5f,w*.69f,head,p.scale,ink,TextAlignment.LEFT);
    Label((s.current+1)+" / "+total,x+w-2*g,y+head*1.5f,w*.22f,head,1,cyan,TextAlignment.RIGHT);
    if(page.rows.Count==0)
        Label("Нет данных",x+w/2,top+dy*lines/2,w*.9f,head,1,amber,TextAlignment.CENTER);
    for(int i=0;i<lines && first+i<page.rows.Count;i++) {
        var r=page.rows[first+i];
        float yy=top+i*dy, rh=dy*.92f;
        Box(x+g,yy,w-2*g,rh,tile);
        if(page.kind==3) {
            string unit=r.category=="Ore" || r.category=="Ingot" ? " кг":" шт.";
            Label(p.ids?r.code:r.name,x+2*g,yy+rh/2,w*.57f,rh,p.scale,ink,TextAlignment.LEFT);
            Label(Amount(r.used)+unit,x+w-2*g,yy+rh/2,w*.36f,rh,p.scale,cyan,TextAlignment.RIGHT);
            continue;
        }
        double ratio=r.max>0?Math.Min(1,Math.Max(0,r.used/r.max)):0;
        bool cargo=page.kind==0 || (page.kind==4 && r.code==modules[0]);
        double risk=cargo?ratio:1-ratio;
        Color tint=r.max<=0?track:risk>=.95?red:risk>=.8?amber:green;
        string name=r.name+(page.kind==4?" ("+r.count+")":"");
        string volume=r.max>0?Amount(r.used)+" / "+Amount(r.max)+" л":"Нет ёмкости";
        Label(name,x+2*g,yy+rh*.23f,w*.65f,rh*.45f,p.scale,ink,TextAlignment.LEFT);
        Label(volume,x+2*g,yy+rh*.62f,w*.68f,rh*.39f,p.scale,cyan,TextAlignment.LEFT);
        Label(r.max>0?(ratio*100).ToString("0.#")+"%":"—",x+w-2*g,yy+rh*.42f,w*.23f,rh*.7f,p.scale,tint,TextAlignment.RIGHT);
        Box(x+2*g,yy+rh*.84f,w-4*g,rh*.1f,track);
        Box(x+2*g,yy+rh*.84f,(w-4*g)*(float)ratio,rh*.1f,tint);
    }
}

