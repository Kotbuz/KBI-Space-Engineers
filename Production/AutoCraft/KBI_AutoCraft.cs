/*
 * [KBI] KOTBUZ INDUSTRIES | Auto Craft v1.0.0
 * 1.0.0 — пополнение резервов Dashboard с учётом очередей, слитков и лимитов.
 *
 * 1. Вставь весь файл в один ПБ [KBI] Auto Craft на базе. Первый запуск
 *    заполнит пустые Custom Data ПБ образцом и выполнит PREVIEW.
 * 2. Укажи точное имя панели Dashboard и раздел с T1…T64. Например,
 *    T1=Component/Motor|1000. Другие категории только проверяются.
 *    Старые панели и их Custom Data не меняются. Для отчёта можно выделить
 *    отдельную текстовую панель [KBI] Auto Craft LCD (режим «Текст и изображения»).
 * 3. В группу [KBI] Auto Assemblers добавь [KBI] Master Assembler
 *    (сборка, без повтора и кооперации) и помощников (сборка, кооперация,
 *    без повтора). Включи конвейеры. Режимы скрипт не меняет. Игра выбирает
 *    источники работы по конвейерам, возможен захват чужих заказов вне группы.
 * 4. PREVIEW — расчёт, RUN — один цикл, ON — сразу и далее по таймеру,
 *    OFF — отменить остаток цикла и остановить таймер. Очереди сохраняются.
 *    PREVIEW и RUN заменяют текущий цикл, сохраняя состояние таймера.
 *    После загрузки ON продолжает работу с новым сканированием.
 *    Длинный отчёт автоматически листается примерно раз в 5 секунд.
 * 5. CheckInterval в секундах. MinDeficit проверяется до ограничения партии.
 *    Цели меньше порога никогда не сработают. В BatchLimits указывай подтип
 *    и лимит в штуках за цикл. Удали строку для применения DefaultBatchLimit.
 *    При равной обеспеченности первым идёт меньший номер T.
 *
 * Моды не нужны. Расход взят из Blueprints.sbc при эффективности мира x1.
 * При изменённых рецептах или эффективности проверь таблицу перед включением.
 * В мультиплеере нужны скрипты, доступ ПБ к блокам и один контроллер на группу.
 * Учёт как в Dashboard — вся конструкция с механическими подсетками.
 * Коннекторы не объединяют запасы, Merge Block объединяет. Сумма слитков
 * не гарантирует доставку через сортировщики и из раздельных сетей.
 * Очереди отключённых блоков тоже резервируют ресурсы. Неизвестная очередь
 * блокирует расчёт до её завершения. Повтор резервирует все нужные ему слитки.
 * При большой базе следи за лимитом инструкций. Каждая запись требует
 * полного снимка базы за один вызов ПБ, чтобы не смешивать разные моменты.
 */
const string Example = @"[AutoCraft]
TargetBlock=[KBI] Dashboard LCD
TargetSection=KBI.Dashboard.0
AssemblerGroup=[KBI] Auto Assemblers
MasterAssembler=[KBI] Master Assembler
StatusLCD=[KBI] Auto Craft LCD

[Production]
CheckInterval=30
MinDeficit=10
DefaultBatchLimit=500

[BatchLimits]
SteelPlate=2000
Construction=1000
InteriorPlate=1000
Motor=300
Computer=500
LargeTube=100
SmallTube=300
Reactor=50
Thrust=100
GravityGenerator=20";

const string Header = "[KBI] KOTBUZ INDUSTRIES\nAUTO CRAFT v1.0.0  ";
const string Prefix = "MyObjectBuilder_BlueprintDefinition/";
class Recipe {
    public string product;
    public int output;
    public Dictionary<string,double> cost = new Dictionary<string,double>();
}
class Goal {
    public string name;
    public int index, target, limit;
    public double stock, queued;
    public double Ratio { get { return (stock+queued)/target; } }
}
readonly Dictionary<string,Recipe> recipes = new Dictionary<string,Recipe>();
readonly Dictionary<string,string> blueprints = new Dictionary<string,string>();
readonly Dictionary<string,double> ingots = new Dictionary<string,double>();
readonly HashSet<string> repeating = new HashSet<string>();
readonly List<Goal> goals = new List<Goal>();
readonly Dictionary<string,Goal> byName = new Dictionary<string,Goal>();
readonly List<IMyTerminalBlock> blocks = new List<IMyTerminalBlock>();
readonly List<IMyTerminalBlock> members = new List<IMyTerminalBlock>();
readonly List<MyInventoryItem> items = new List<MyInventoryItem>();
readonly List<MyProductionItem> queue = new List<MyProductionItem>();
readonly StringBuilder report = new StringBuilder();
readonly StringBuilder notices = new StringBuilder();
IMyTextPanel lcd;
IMyAssembler master;
IMyTerminalBlock source;
string settings, targets, section, sourceName, groupName, masterName, lcdName;
long sourceId, masterId;
bool automatic, running, first = true;
double elapsed;
int interval = 30, minimum, added;
const int PageSize=12;
string[] lines=new string[0];
string heading;
int page;
double pageTime;

public Program() {
    automatic = Storage=="ON";
    if(string.IsNullOrWhiteSpace(Me.CustomData)) Me.CustomData=Example;
    LoadRecipes();
    Runtime.UpdateFrequency=UpdateFrequency.Once;
}

public void Save() { Storage=automatic?"ON":"OFF"; }

public void Main(string argument, UpdateType updateSource) {
    elapsed+=Runtime.TimeSinceLastRun.TotalSeconds;
    pageTime+=Runtime.TimeSinceLastRun.TotalSeconds;
    string cmd=argument.Trim().ToUpperInvariant();
    if(first && cmd=="") cmd=automatic?"ON":"PREVIEW";
    first=false;
    try {
        if(cmd=="OFF") {
            automatic=running=false;
            Save();
            notices.Clear();
            report.Clear();
            Show("Остановлено. Очереди сохранены.");
            return;
        }
        if(cmd=="ON") { automatic=true; Save(); }
        if(cmd!="" && cmd!="ON" && cmd!="RUN" && cmd!="PREVIEW") {
            Echo("Команды: PREVIEW, RUN, ON, OFF");
            return;
        }
        if(cmd!="" || !running) {
            if(cmd=="" && (!automatic || elapsed<interval)) {
                if(lines.Length>PageSize && pageTime>=4.9) {
                    page=(page+1)%Pages();
                    DrawPage();
                }
                return;
            }
            running=false;
            elapsed=0;
            added=0;
            report.Clear();
            notices.Clear();
            lcd=null;
            settings=Me.CustomData;
            ReadSettings();
            Discover(true);
            ReadGoals();
            running=cmd!="PREVIEW";
        } else {
            notices.Clear();
            Require(Me.CustomData==settings,"Настройки изменились. Повтори цикл.");
            Discover(false);
        }
        Scan();
        Plan();
    } catch(Exception e) {
        running=false;
        Show("Пауза: "+e.Message+"\nДобавлено позиций: "+added);
    } finally {
        Runtime.UpdateFrequency=running?UpdateFrequency.Once:
            (automatic || lines.Length>PageSize?UpdateFrequency.Update100:UpdateFrequency.None);
    }
}

void Require(bool ok,string message) {
    if(!ok) throw new Exception(message);
}
void Budget() {
    Require(Runtime.CurrentInstructionCount<Runtime.MaxInstructionCount*0.85,
        "Недостаточно инструкций ПБ для полного расчёта");
}
int Pages() { return Math.Max(1,(lines.Length+PageSize-1)/PageSize); }
void Show(string status) {
    heading=Header+(automatic?"АВТО":"ВЫКЛ")+"\n"+status;
    lines=(notices.ToString()+report).TrimEnd().Split('\n');
    page=0;
    DrawPage();
}
void DrawPage() {
    pageTime=0;
    var output=new StringBuilder(heading);
    if(Pages()>1) output.Append("  ").Append(page+1).Append("/").Append(Pages());
    for(int i=page*PageSize;i<Math.Min(lines.Length,(page+1)*PageSize);i++)
        output.Append('\n').Append(lines[i].TrimEnd());
    string text=output.ToString();
    Echo(text);
    Screen(Me.GetSurface(0),text);
    if(lcd!=null && !lcd.Closed && lcd.CustomName==lcdName && lcd.IsSameConstructAs(Me)
        && Me.CustomData==settings) Screen(lcd,text);
}
void Screen(IMyTextSurface screen,string text) {
    try {
        screen.ContentType=ContentType.TEXT_AND_IMAGE;
        screen.Font="Monospace";
        screen.FontSize=0.65f;
        screen.Alignment=TextAlignment.LEFT;
        if(!screen.WriteText(text)) Echo("Экран занят");
    } catch(Exception e) { Echo("Ошибка экрана: "+e.Message); }
}

int Number(string value,string label) {
    int n;
    Require(int.TryParse(value,out n) && n>0 && n<=2000000000,"Проверь "+label);
    return n;
}
MyIni Parse(string data,string label) {
    var ini=new MyIni();
    MyIniParseResult error;
    if(!ini.TryParse(data,out error)) throw new Exception(label+" "+error.ToString());
    return ini;
}
readonly Dictionary<string,int> limits=new Dictionary<string,int>();
int defaultLimit;
void ReadSettings() {
    var ini=Parse(settings,"Настройки ПБ");
    section=ini.Get("AutoCraft","TargetSection").ToString().Trim();
    sourceName=ini.Get("AutoCraft","TargetBlock").ToString().Trim();
    groupName=ini.Get("AutoCraft","AssemblerGroup").ToString().Trim();
    masterName=ini.Get("AutoCraft","MasterAssembler").ToString().Trim();
    lcdName=ini.Get("AutoCraft","StatusLCD").ToString().Trim();
    Require(section!="" && sourceName!="" && groupName!="" && masterName!="","Заполни [AutoCraft]");
    Require(lcdName!=sourceName,"Для статуса нужен отдельный LCD");
    interval=Number(ini.Get("Production","CheckInterval").ToString(),"CheckInterval");
    minimum=Number(ini.Get("Production","MinDeficit").ToString(),"MinDeficit");
    defaultLimit=Number(ini.Get("Production","DefaultBatchLimit").ToString(),"DefaultBatchLimit");
    limits.Clear();
    var keys=new List<MyIniKey>();
    ini.GetKeys("BatchLimits",keys);
    foreach(var key in keys) limits.Add(key.Name,Number(ini.Get(key).ToString(),key.Name));
}

void ReadGoals() {
    var ini=Parse(targets,"Панель");
    var keys=new List<MyIniKey>();
    ini.GetKeys(section,keys);
    int count=0;
    foreach(var k in keys) {
        string key=k.Name.ToUpperInvariant();
        if(!key.StartsWith("T") || key=="TOUCH") continue;
        int n=Number(key.Substring(1),key);
        Require(n<=64 && key=="T"+n,"Неверный номер "+key);
        count++;
    }
    Require(count>0,"Нет целей в ["+section+"]");
    goals.Clear();
    byName.Clear();
    var seen=new HashSet<string>();
    for(int i=1;i<=count;i++) {
        string key="T"+i;
        var pair=ini.Get(section,key).ToString().Split('|');
        string code=pair[0].Trim();
        var parts=code.Split('/');
        Require(pair.Length==2 && parts.Length==2 && parts[0]!="" && parts[1]!=""
            && parts[0]==parts[0].Trim() && parts[1]==parts[1].Trim()
            && !code.Contains(",") && !code.StartsWith("MyObjectBuilder_"),"Пропуск или ошибка "+key);
        Require(seen.Add(code.ToUpperInvariant()),"Повтор "+code);
        int target=Number(pair[1],key);
        if(parts[0]!="Component") continue;
        int limit;
        if(!limits.TryGetValue(parts[1],out limit)) limit=defaultLimit;
        var goal=new Goal{name=parts[1],target=target,index=i,limit=limit};
        byName.Add(goal.name,goal);
        goals.Add(goal);
    }
    Require(goals.Count>0,"Нет целей Component");
}

void Discover(bool start) {
    blocks.Clear();
    GridTerminalSystem.GetBlocksOfType<IMyTerminalBlock>(blocks,b=>{
        Budget();
        string name=b.CustomName;
        return (b.HasInventory || b is IMyAssembler || name==sourceName ||
            name==masterName || name==lcdName) && b.IsSameConstructAs(Me);
    });
    int panels=0, leaders=0, screens=0;
    source=null;
    master=null;
    lcd=null;
    foreach(var b in blocks) {
        Budget();
        Require(!b.Closed,"Блок отсоединён");
        string name=b.CustomName;
        if(name==sourceName) { panels++; source=b; }
        if(name==masterName) { leaders++; master=b as IMyAssembler; }
        if(name==lcdName && lcdName!="") { screens++; lcd=b as IMyTextPanel; }
    }
    if(screens>1 || (screens==1 && lcd==null)) {
        lcd=null;
        notices.AppendLine("Проверь отдельный LCD статуса");
    }
    Require(panels==1,"Найдено "+panels+" блоков "+sourceName);
    Require(leaders==1 && master!=null,"Нужен один сборщик "+masterName);
    if(start) {
        targets=source.CustomData;
        sourceId=source.EntityId;
        masterId=master.EntityId;
    } else Require(sourceId==source.EntityId && masterId==master.EntityId &&
        targets==source.CustomData,"Изменился ведущий или источник целей");
    var group=GridTerminalSystem.GetBlockGroupWithName(groupName);
    Require(group!=null && group.Name==groupName,"Нет группы "+groupName);
    members.Clear();
    group.GetBlocks(members);
    Require(members.Contains(master),"Ведущий вне группы");
    Require(master.IsWorking && master.Mode==MyAssemblerMode.Assembly &&
        !master.Repeating && !master.CooperativeMode,"Проверь питание и режим ведущего");
    if(!master.UseConveyorSystem) notices.AppendLine("Конвейеры ведущего выключены");
    foreach(var b in members) {
        var a=b as IMyAssembler;
        if(a==null || a==master || !a.IsSameConstructAs(Me)) continue;
        if(!a.IsWorking || !a.CooperativeMode || a.Repeating || a.Mode!=MyAssemblerMode.Assembly)
            notices.AppendLine("Проверь помощника "+a.CustomName);
    }
}

double Available(string metal) {
    double value;
    ingots.TryGetValue(metal,out value);
    return value;
}
void Reserve(Recipe r,double operations,bool repeat) {
    foreach(var cost in r.cost)
        ingots[cost.Key]=repeat?double.NegativeInfinity:Available(cost.Key)-cost.Value*operations;
}

void Scan() {
    ingots.Clear();
    repeating.Clear();
    foreach(var g in goals) g.stock=g.queued=0;
    foreach(var b in blocks) {
        Budget();
        Require(!b.Closed && b.IsSameConstructAs(Me),"Состав базы изменился");
        int count=b.InventoryCount;
        Require(!b.HasInventory || count>0,"Не читается склад "+b.CustomName);
        for(int i=0;i<count;i++) {
            var inv=b.GetInventory(i);
            Require(inv!=null,"Нет инвентаря "+b.CustomName);
            items.Clear();
            inv.GetItems(items);
            foreach(var item in items) {
                Budget();
                string id=item.Type.SubtypeId;
                Goal g;
                if(item.Type.TypeId=="MyObjectBuilder_Ingot")
                    ingots[id]=Available(id)+(double)item.Amount;
                else if(item.Type.TypeId=="MyObjectBuilder_Component" && byName.TryGetValue(id,out g))
                    g.stock+=(double)item.Amount;
            }
        }
        var a=b as IMyAssembler;
        if(a==null || a.Mode!=MyAssemblerMode.Assembly) continue;
        queue.Clear();
        a.GetQueue(queue);
        Require(a.IsQueueEmpty==(queue.Count==0),"Очередь изменилась: "+a.CustomName);
        // Обычная кооперация переносит операции между очередями.
        // В работе первая операция остаётся в очереди до выпуска.
        foreach(var q in queue) {
            Budget();
            string id=q.BlueprintId.ToString();
            Recipe r;
            Require(recipes.TryGetValue(id,out r),"Неизвестная очередь "+a.CustomName+" "+id);
            double ops=(double)q.Amount;
            Require(ops>0,"Некорректная очередь "+a.CustomName);
            if(a.Repeating) repeating.Add(r.product);
            Goal g;
            if(byName.TryGetValue(r.product,out g)) g.queued+=ops*r.output;
            Reserve(r,ops,a.Repeating);
        }
    }
    if(repeating.Count>0) notices.AppendLine("Повтор: общие слитки зарезервированы");
    goals.Sort((x,y)=>x.Ratio==y.Ratio?x.index.CompareTo(y.index):x.Ratio.CompareTo(y.Ratio));
}

int Batch(Goal goal,Recipe r,double shortage,out string reason) {
    // Порог относится к дефициту. Сырья может хватить даже на одну деталь.
    int ops=Math.Min(goal.limit/r.output,(int)Math.Ceiling(shortage/r.output));
    reason=ops==0?"лимит меньше выхода":"";
    foreach(var cost in r.cost) {
        double possible=Math.Floor(Math.Max(0,Available(cost.Key))/cost.Value+0.0000001);
        if(possible<ops) {
            ops=(int)possible;
            reason="не хватает: "+Label(cost.Key);
        }
    }
    return ops;
}

string Label(string n) {
    switch(n) {
        case "Iron": return "Железо";
        case "Nickel": return "Никель";
        case "Cobalt": return "Кобальт";
        case "Magnesium": return "Магний";
        case "Silicon": return "Кремний";
        case "Silver": return "Серебро";
        case "Gold": return "Золото";
        case "Platinum": return "Платина";
        case "Uranium": return "Уран";
        case "Stone": return "Гравий";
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
        case "Girder": return "Балки";
        case "PrototechScrap": return "Лом прототеха";
        case "PrototechPanel": return "Панели прототеха";
        case "PrototechCircuitry": return "Схемы прототеха";
        case "PrototechMachinery": return "Механизмы прототеха";
        case "PrototechCoolingUnit": return "Охладители прототеха";
        case "PrototechCapacitor": return "Конденсаторы прототеха";
        case "PrototechPropulsionUnit": return "Двигатели прототеха";
    }
    return n;
}

void Plan() {
    for(int i=0;i<goals.Count;i++) {
        Budget();
        var g=goals[i];
        double shortage=Math.Max(0,g.target-g.stock-g.queued);
        string reason="", id;
        int quantity=0;
        if(!blueprints.TryGetValue(g.name,out id)) reason="нет рецепта";
        else if(repeating.Contains(g.name)) reason="повтор";
        else if(shortage<minimum) reason=shortage==0?"норма":"ниже порога";
        else {
            var recipe=recipes[id];
            var bp=MyDefinitionId.Parse(id);
            if(!master.CanUseBlueprint(bp)) reason="несовместим";
            else {
                int ops=Batch(g,recipe,shortage,out reason);
                if(ops>0) {
                    Budget();
                    if(running) {
                        master.AddQueueItem(bp,(double)ops);
                        added++;
                    }
                    quantity=ops*recipe.output;
                    Reserve(recipe,ops,false);
                }
            }
        }
        report.Append(Label(g.name)).Append(" ").Append(g.stock).Append("+").Append(g.queued)
            .Append("/").Append(g.target).Append(" → ").Append(quantity).Append(" ").AppendLine(reason);
        g.queued+=quantity;
        if(running && quantity>0) {
            // До следующей записи перечитываем даже ручные очереди и запасы.
            // Уже рассмотренные позиции больше не получают партию в этом цикле.
            goals.RemoveRange(0,i+1);
            if(goals.Count>0) return;
            break;
        }
    }
    string title=running?"Добавлено позиций: "+added:"ПРОСМОТР без записи";
    running=false;
    Show(title+"\nЕсть + очередь / цель → партия");
}

// Таблица из Content/Data/Blueprints.sbc. Пустое имя продукта у ручных
// заказов означает, что учитываем только расход слитков. Единицы — кг.
void Add(string blueprint,string product,int output,params object[] inputs) {
    var r=new Recipe{product=product,output=output};
    for(int i=0;i<inputs.Length;i+=2) r.cost.Add((string)inputs[i],(double)inputs[i+1]);
    recipes.Add(Prefix+blueprint,r);
    if(product!="") blueprints.Add(product,Prefix+blueprint);
}
void LoadRecipes() {
    // В том числе заказы на выживательных комплектах из Blueprints_Food.sbc.
    // Эти операции не расходуют слитки и не производят компоненты.
    Add("Position0010_CookMammalMeat", "", 1);
    Add("Position0020_CookSpiderMeat", "", 1);
    Add("Position0030_MealPack_KelpCrisp", "", 1);
    Add("Position0040_MealPack_FruitBar", "", 1);
    Add("Position0050_MealPack_GardenSlaw", "", 1);
    Add("Position0060_MealPack_RedPellets", "", 1);
    Add("Position0070_MealPack_Chili", "", 1);
    Add("Position0080_MealPack_Flatbread", "", 1);
    Add("Position0090_MealPack_Ramen", "", 1);
    Add("Position0100_MealPack_FruitPastry", "", 1);
    Add("Position0110_MealPack_VeggieBurger", "", 1);
    Add("Position0120_MealPack_Curry", "", 1);
    Add("Position0130_MealPack_GreenPellets", "", 1);
    Add("Position0140_MealPack_Dumplings", "", 1);
    Add("Position0150_MealPack_Spaghetti", "", 1);
    Add("Position0160_MealPack_Lasagna", "", 1);
    Add("Position0170_MealPack_Burrito", "", 1);
    Add("Position0180_MealPack_FrontierStew", "", 1);
    Add("Position0190_MealPack_SearedSabiroid", "", 1);
    Add("Position0200_MealPack_SteakDinner", "", 1);
    Add("Position0010_Seeds_Fruit", "", 1);
    Add("Position0020_Seeds_Grain", "", 1);
    Add("Position0030_Seeds_Vegetables", "", 1);
    Add("Position0040_Spores_Mushrooms", "", 1);
    Add("StoneOreToIngot", "", 1);
    Add("Position0010_StoneOreToIngotBasic", "", 1);
    Add("StoneOreToIngot_Deconstruction", "", 1);
    Add("IronOreToIngot", "", 1);
    Add("NickelOreToIngot", "", 1);
    Add("CobaltOreToIngot", "", 1);
    Add("MagnesiumOreToIngot", "", 1);
    Add("SiliconOreToIngot", "", 1);
    Add("SilverOreToIngot", "", 1);
    Add("GoldOreToIngot", "", 1);
    Add("PlatinumOreToIngot", "", 1);
    Add("UraniumOreToIngot", "", 1);
    Add("ScrapIngotToIronIngot", "", 1, "Scrap", 1d);
    Add("ScrapToIronIngot", "", 1);
    Add("IceToOxygen", "", 1);
    Add("OxygenBottlesRefill", "", 1);
    Add("HydrogenBottlesRefill", "", 1);
    Add("ConstructionComponent", "Construction", 1, "Iron", 8d);
    Add("GirderComponent", "Girder", 1, "Iron", 6d);
    Add("MetalGrid", "MetalGrid", 1, "Iron", 12d, "Nickel", 5d, "Cobalt", 3d);
    Add("InteriorPlate", "InteriorPlate", 1, "Iron", 3d);
    Add("SteelPlate", "SteelPlate", 1, "Iron", 21d);
    Add("SmallTube", "SmallTube", 1, "Iron", 5d);
    Add("LargeTube", "LargeTube", 1, "Iron", 30d);
    Add("MotorComponent", "Motor", 1, "Iron", 20d, "Nickel", 5d);
    Add("Display", "Display", 1, "Iron", 1d, "Silicon", 5d);
    Add("BulletproofGlass", "BulletproofGlass", 1, "Silicon", 15d);
    Add("ComputerComponent", "Computer", 1, "Iron", 0.5d, "Silicon", 0.2d);
    Add("ReactorComponent", "Reactor", 1, "Stone", 20d, "Iron", 15d, "Silver", 5d);
    Add("ThrustComponent", "Thrust", 1, "Iron", 30d, "Cobalt", 10d, "Gold", 1d, "Platinum", 0.4d);
    Add("GravityGeneratorComponent", "GravityGenerator", 1, "Iron", 600d, "Cobalt", 220d, "Silver", 5d, "Gold", 10d);
    Add("MedicalComponent", "Medical", 1, "Iron", 60d, "Nickel", 70d, "Silver", 20d);
    Add("RadioCommunicationComponent", "RadioCommunication", 1, "Iron", 8d, "Silicon", 1d);
    Add("DetectorComponent", "Detector", 1, "Iron", 5d, "Nickel", 15d);
    Add("ExplosivesComponent", "Explosives", 1, "Silicon", 0.5d, "Magnesium", 2.0d);
    Add("SolarCell", "SolarCell", 1, "Nickel", 3d, "Silicon", 6d);
    Add("PowerCell", "PowerCell", 1, "Iron", 10d, "Silicon", 1d, "Nickel", 2d);
    Add("Superconductor", "Superconductor", 1, "Iron", 10d, "Gold", 2d);
    Add("Position0010_OxygenBottle", "", 1, "Iron", 80d, "Silicon", 10d, "Nickel", 30d);
    Add("Position0020_HydrogenBottle", "", 1, "Iron", 80d, "Silicon", 10d, "Nickel", 30d);
    Add("Position0021_Medkit", "", 1, "Iron", 4.5d, "Silicon", 2.75d, "Nickel", 1.75d);
    Add("Position0022_Powerkit", "", 1, "Iron", 6d, "Silicon", 1.25d, "Nickel", 1.75d);
    Add("Position0030_Datapad", "", 1, "Iron", 1d, "Silicon", 5d, "Nickel", 1d);
    Add("Position0040_Canvas", "Canvas", 1, "Iron", 2d, "Silicon", 35d);
    Add("Position0000_FlareGun", "", 1, "Iron", 1d, "Silicon", 0.4d, "Nickel", 0.2d);
    Add("Position0000_FlareGunMagazine", "", 1, "Iron", 0.20d, "Nickel", 0.05d, "Magnesium", 0.17d);
    Add("Position0071_FlareBox", "", 1, "Iron", 0.60d, "Nickel", 0.15d, "Magnesium", 0.5d);
    Add("Position0060_FireworksBoxBlue", "", 1, "Iron", 0.60d, "Nickel", 0.15d, "Magnesium", 0.5d);
    Add("Position0061_FireworksBoxGreen", "", 1, "Iron", 0.60d, "Nickel", 0.15d, "Magnesium", 0.5d);
    Add("Position0062_FireworksBoxRed", "", 1, "Iron", 0.60d, "Nickel", 0.15d, "Magnesium", 0.5d);
    Add("Position0063_FireworksBoxYellow", "", 1, "Iron", 0.60d, "Nickel", 0.15d, "Magnesium", 0.5d);
    Add("Position0064_FireworksBoxPink", "", 1, "Iron", 0.60d, "Nickel", 0.15d, "Magnesium", 0.5d);
    Add("Position0065_FireworksBoxRainbow", "", 1, "Iron", 0.60d, "Nickel", 0.15d, "Magnesium", 0.5d);
    Add("Position0010_SemiAutoPistol", "", 1, "Iron", 1d, "Nickel", 0.3d);
    Add("Position0020_FullAutoPistol", "", 1, "Cobalt", 0.5d);
    Add("Position0030_EliteAutoPistol", "", 1, "Silver", 1d, "Platinum", 0.25d);
    Add("Position0040_AutomaticRifle", "", 1, "Iron", 3d, "Silicon", 1d, "Nickel", 1d, "Cobalt", 1d);
    Add("Position0050_RapidFireAutomaticRifle", "", 1, "Nickel", 2d, "Cobalt", 1d);
    Add("Position0060_PreciseAutomaticRifle", "", 1, "Cobalt", 1d, "Silver", 1d);
    Add("Position0070_UltimateAutomaticRifle", "", 1, "Cobalt", 1d, "Nickel", 2d, "Silver", 1d, "Platinum", 0.5d);
    Add("Position0080_BasicHandHeldLauncher", "", 1, "Iron", 20d, "Silicon", 8d, "Nickel", 10d, "Cobalt", 5d);
    Add("Position0090_AdvancedHandHeldLauncher", "", 1, "Platinum", 0.75d);
    Add("Position0010_AngleGrinder", "", 1, "Iron", 6d, "Silicon", 2d, "Nickel", 2d);
    Add("Position0020_AngleGrinder2", "", 1, "Cobalt", 1d);
    Add("Position0030_AngleGrinder3", "", 1, "Silver", 1d);
    Add("Position0040_AngleGrinder4", "", 1, "Platinum", 1d);
    Add("Position0050_HandDrill", "", 1, "Iron", 8d, "Silicon", 3d, "Nickel", 3d);
    Add("Position0060_HandDrill2", "", 1, "Cobalt", 1.5d);
    Add("Position0070_HandDrill3", "", 1, "Silver", 1d);
    Add("Position0080_HandDrill4", "", 1, "Platinum", 1d);
    Add("Position0090_Welder", "", 1, "Iron", 5d, "Silicon", 3d, "Nickel", 1d);
    Add("Position0100_Welder2", "", 1, "Cobalt", 1.5d);
    Add("Position0110_Welder3", "", 1, "Silver", 1d);
    Add("Position0120_Welder4", "", 1, "Platinum", 1d);
    Add("Position0010_SemiAutoPistolMagazine", "", 1, "Iron", 0.25d, "Nickel", 0.05d, "Magnesium", 0.05d);
    Add("Position0020_FullAutoPistolMagazine", "", 1, "Iron", 0.5d, "Nickel", 0.1d, "Magnesium", 0.1d);
    Add("Position0030_ElitePistolMagazine", "", 1, "Iron", 0.3d, "Nickel", 0.1d, "Magnesium", 0.1d);
    Add("Position0040_AutomaticRifleGun_Mag_20rd", "", 1, "Iron", 0.8d, "Nickel", 0.2d, "Magnesium", 0.15d);
    Add("Position0050_RapidFireAutomaticRifleGun_Mag_50rd", "", 1, "Iron", 2d, "Nickel", 0.5d, "Magnesium", 0.4d);
    Add("Position0060_PreciseAutomaticRifleGun_Mag_5rd", "", 1, "Iron", 1d, "Nickel", 0.3d, "Magnesium", 0.25d);
    Add("Position0070_UltimateAutomaticRifleGun_Mag_30rd", "", 1, "Iron", 1.2d, "Nickel", 0.4d, "Magnesium", 0.25d);
    Add("Position0075_AntiPersonnelTurretMagazine", "", 1, "Iron", 20d, "Nickel", 2d, "Magnesium", 1d);
    Add("Position0080_NATO_25x184mmMagazine", "", 1, "Iron", 40d, "Nickel", 5d, "Magnesium", 3.0d);
    Add("Position0090_AutocannonClip", "", 1, "Iron", 25d, "Nickel", 3d, "Magnesium", 2d);
    Add("Position0100_Missile200mm", "", 1, "Iron", 55d, "Nickel", 7d, "Silicon", 0.2d, "Magnesium", 1.2d);
    Add("Position0101_Missile200mmHoming", "", 1, "Iron", 55d, "Nickel", 7d, "Silicon", 0.3d, "Uranium", 0.1d, "Platinum", 0.04d, "Magnesium", 0.8d);
    Add("Position0110_MediumCalibreAmmo", "", 1, "Iron", 15d, "Nickel", 2d, "Magnesium", 1.2d);
    Add("Position0120_LargeCalibreAmmo", "", 1, "Iron", 60d, "Nickel", 8d, "Magnesium", 5d, "Uranium", 0.1d);
    Add("Position0130_SmallRailgunAmmo", "", 1, "Iron", 4d, "Nickel", 0.5d, "Silicon", 5d, "Uranium", 0.2d);
    Add("Position0140_LargeRailgunAmmo", "", 1, "Iron", 20d, "Nickel", 3d, "Silicon", 30d, "Uranium", 1d);
    Add("Position0200_Torpedo", "", 1, "Iron", 400d, "Nickel", 30d, "Silicon", 1d, "Uranium", 1d, "Platinum", 1d, "Magnesium", 10d);
    Add("Position0210_Torpedo_Seeking", "", 1, "Iron", 400d, "Nickel", 30d, "Silicon", 1d, "Uranium", 1d, "Platinum", 2d, "Magnesium", 5d);
    Add("Position0220_Torpedo_Heavy", "", 1, "Iron", 400d, "Nickel", 30d, "Silicon", 1d, "Uranium", 2d, "Platinum", 1d, "Magnesium", 20d);
    Add("Position0230_Torpedo_Piercing", "", 1, "Iron", 400d, "Nickel", 30d, "Silicon", 1d, "Uranium", 3d, "Platinum", 1d, "Magnesium", 5d);
    Add("PrototechScrap", "", 1, "PrototechScrap", 1d);
    Add("PrototechPanel", "PrototechPanel", 1, "Iron", 35d, "Nickel", 7d, "Cobalt", 3d, "Magnesium", 4d);
    Add("PrototechCapacitor", "PrototechCapacitor", 1, "Iron", 12d, "Silicon", 4d, "Silver", 3d, "Gold", 6d, "PrototechScrap", 1.5d);
    Add("PrototechPropulsionUnit", "PrototechPropulsionUnit", 1, "Iron", 60d, "Cobalt", 24d, "Gold", 6d, "Platinum", 3d, "PrototechScrap", 1.25d);
    Add("PrototechMachinery", "PrototechMachinery", 1, "Iron", 45d, "Nickel", 12d, "Silicon", 7d, "Gold", 3d, "PrototechScrap", 1.15d);
    Add("PrototechCircuitry", "PrototechCircuitry", 1, "Iron", 5d, "Silicon", 8d, "Gold", 2d, "Platinum", 1.5d, "PrototechScrap", 1.75d);
    Add("PrototechCoolingUnit", "PrototechCoolingUnit", 1, "Iron", 80d, "Gold", 12d, "Platinum", 3.25d, "PrototechScrap", 2.5d);
}
