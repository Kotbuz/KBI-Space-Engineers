/*
 * [KBI] KOTBUZ INDUSTRIES | Landing Control v1.4.0
 * 1.4.0 — имя пристыкованной сетки и время наблюдения за стоянкой и бронью.
 * 1.3.0 — [KBI] Navigation Center управляет доступностью площадок.
 * Закрытие блокирует новые посадки через диспетчера. Взлёт, текущая бронь
 * и ручное соединение доступны. Состояние хранится по EntityId разъёма.
 * 1.2.0 — для заходов AutoDock 2.0 до 3 км включаем одну радиоантенну
 * на сетке ПБ и поднимаем радиус до 3500 м. Больший радиус сохраняется.
 * Моды не нужны. В сети необходимы доступ к блокам и работающая связь.
 * 1.1.0 — сохранение брони без таймера, подтверждение FREE и ручная отмена.
 * Используй с AutoDock v1.5.0. Обновляй оба блока вне полёта.
 * 1.0.1 — приём адресных продлений и освобождений, проверка LINK без брони.
 * 1.0.0 — диспетчерская для неподвижных площадок, бронирование по IGC.
 *
 * Установка на базе
 * 1. Один программируемый блок [KBI] Landing Control на базу. Вставь файл целиком.
 * 2. Назови коннекторы [KBI] Pad HOME, [KBI] Pad MINE и т. д. Код площадки
 *    уникален для всех твоих баз. Используй A-Z, цифры и подчёркивание, до 16 знаков.
 *    Разъём направлен наружу, на планете — вверх. Закрепи площадку неподвижно.
 * 3. Установи радиоантенны на базе и корабле. При размещении антенны на
 *    подвижной части базы настрой её вручную. Работай в доверенной сети.
 * 4. Необязательный графический экран [KBI] Landing LCD. Команды NEXT, PREV,
 *    REFRESH. Бронь выдаётся по номеру блока коннектора, не по одному имени.
 *    Одна площадка — один владелец, подтверждение обновляется раз в секунду.
 *    Зелёный статус означает только свободу разъёма. Препятствия, персонажи
 *    и пересечение траекторий соседних площадок система не обнаруживает.
 *    При потере связи бронь остаётся за кораблём даже после загрузки мира.
 * 5. Если корабль потерян, убедись, что заход прекращён и путь свободен.
 *    Выполни RELEASE HOME на блоке базы, заменив HOME кодом площадки.
 *    Команда снимает бронь, но не отсоединяет пристыкованный корабль.
 */
const double QuietSeconds=10; // только индикатор потери связи на панели
const string LCD="[KBI] Landing LCD";
// Обмен между двумя программируемыми блоками через штатные антенны.
// Координаты — целые миллиметры, направления — миллионные доли.
// Формат одинаков для клиентов с разными языками игры.
const float MinimumRadius=3500;
const string VersionNo="1.4.0", Wire="KBI.DOCK.1", PadPrefix="[KBI] Pad ";
string Pack(Vector3D v,double scale=1000) {
    return (long)Math.Round(v.X*scale)+","+(long)Math.Round(v.Y*scale)+","+(long)Math.Round(v.Z*scale);
}
string Short(string s,int n) { return s.Length<=n?s:s.Substring(0,n-2)+".."; }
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
void Text(string s,float x,float y,float size,Color c,TextAlignment a=TextAlignment.LEFT) {
    var t=MySprite.CreateText(s,"Debug",c,size*unit,a);
    t.Position=origin+V(x,y)*unit; frame.Add(t);
}
void Right(string s,float x,float y,float size,Color c) { Text(s,x,y,size,c,TextAlignment.RIGHT); }
void Begin(IMyTextPanel p,string title) {
    if(p.ContentType!=ContentType.SCRIPT) p.ContentType=ContentType.SCRIPT;
    if(!string.IsNullOrEmpty(p.Script)) p.Script="";
    if(p.ScriptBackgroundColor!=bg) p.ScriptBackgroundColor=bg;
    unit=Math.Min(p.SurfaceSize.X,p.SurfaceSize.Y)/512f;
    width=p.SurfaceSize.X/unit;
    origin=(p.TextureSize-V(width,512)*unit)*0.5f;
    frame=p.DrawFrame();
    Box(0,0,width,39,card); Box(0,0,5,39,ice);
    Text("[KBI] KOTBUZ INDUSTRIES",16,7,0.64f,ice);
    Right("v"+VersionNo,width-16,7,0.6f,soft);
    Text(title,16,51,0.79f,white);
}

class Port {
    public IMyShipConnector block;
    public long owner,ship;
    public string session="";
    public double last,booked,parked;
    public long connected;
}
List<Port> pads=new List<Port>();
IMyBroadcastListener inbox;
IMyTextPanel panel;
double time,scan=99,display;
int page;
string notice="";
// Номер разъёма постоянен при переименовании. Не удаляем бронь, если
// разъём временно пропал из терминала при очередном сканировании.
Dictionary<long,Port> reserved=new Dictionary<long,Port>();
// Запоминаем имя по разъёму при физическом контакте для следующих заходов.
Dictionary<long,string> shipNames=new Dictionary<long,string>();
HashSet<long> closed=new HashSet<long>();
public void Save() {
    string data="";
    foreach(var item in reserved) {
        var p=item.Value;
        data+=item.Key+"|"+p.owner+"|"+p.ship+"|"+p.session+"\n";
    }
    foreach(var item in shipNames)data+="N|"+item.Key+"|"+item.Value+"\n";
    foreach(long id in closed)data+="!"+id+"\n";
    Storage=data;
}
public Program() {
    foreach(string row in (Storage??"").Split('\n')) {
        if(row=="") continue;
        if(row.StartsWith("!")){closed.Add(long.Parse(row.Substring(1)));continue;}
        var f=row.Split('|');
        if(f[0]=="N"){shipNames[long.Parse(f[1])]=f[2];continue;}
        reserved[long.Parse(f[0])]=new Port{owner=long.Parse(f[1]),ship=long.Parse(f[2]),
            session=f[3],last=-QuietSeconds};
    }
    inbox=IGC.RegisterBroadcastListener(Wire);
    Runtime.UpdateFrequency=UpdateFrequency.Update10;
    Scan();
}
string radioWarning="";
void EnsureRadio() {
    var radios=new List<IMyRadioAntenna>();
    GridTerminalSystem.GetBlocksOfType<IMyRadioAntenna>(radios,a=>a.CubeGrid==Me.CubeGrid && a.IsFunctional);
    IMyRadioAntenna best=null;
    int rank=-1;
    foreach(var a in radios) {
        int score=a.IsWorking?(a.EnableBroadcasting && a.IsBroadcasting?3:2):a.Enabled?1:0;
        if(score>rank || (score==rank && a.Radius>best.Radius)) { best=a; rank=score; }
    }
    if(best==null) { radioWarning="Нет антенны на сетке ПБ"; return; }
    if(!best.Enabled) best.Enabled=true;
    if(best.Radius<MinimumRadius) best.Radius=MinimumRadius;
    if(!best.EnableBroadcasting) best.EnableBroadcasting=true;
    radioWarning=best.Radius<MinimumRadius || !best.IsWorking || !best.IsBroadcasting ?
        "Проверь вещание и радиус базы":"";
}
void Scan() {
    scan=0;
    try { EnsureRadio(); } catch(Exception) { radioWarning="Проверь доступ к антенне"; }
    var list=new List<IMyShipConnector>();
    GridTerminalSystem.GetBlocksOfType<IMyShipConnector>(list,b=>b.IsSameConstructAs(Me) && b.CustomName.StartsWith(PadPrefix));
    var fresh=new List<Port>();
    foreach(var b in list) {
        Port p;
        if(!reserved.TryGetValue(b.EntityId,out p)) p=pads.Find(old=>old.block.EntityId==b.EntityId)??new Port();
        p.block=b; fresh.Add(p);
    }
    fresh.Sort((a,b)=>string.CompareOrdinal(a.block.CustomName,b.block.CustomName));
    pads=fresh;
    panel=GridTerminalSystem.GetBlockWithName(LCD) as IMyTextPanel;
    if(panel!=null && !panel.IsSameConstructAs(Me)) panel=null;
}
bool Occupied(Port p) { return p.block.Status==MyShipConnectorStatus.Connected; }
void Clear(Port p) {
    reserved.Remove(p.block.EntityId);
    p.owner=0; p.ship=0; p.session=""; p.last=0; Save();
}
void Release(string name) {
    Port found=null;
    foreach(var p in pads) if(Name(p).Trim().ToUpperInvariant()==name) {
        if(found!=null) { notice="Повтор кода "+name; return; }
        found=p;
    }
    if(found==null || name=="") { notice="Нет такой площадки"; return; }
    if(found.owner==0) { notice=name+" без брони"; return; }
    Clear(found); notice="Снята бронь "+name;
}
void Reply(long client,string code,long id,string session,IMyShipConnector b) {
    IGC.SendUnicastMessage(client,Wire,code+"|"+id+"|"+session+"|"+Pack(b.GetPosition())+"|"+
        Pack(b.WorldMatrix.Forward,1000000)+"|"+Pack(b.WorldMatrix.Up,1000000)+"|"+(b.Status==MyShipConnectorStatus.Connectable?"1":"0"));
}
// Команды управления принимаем лишь от диспетчерской этой конструкции.
const string CenterBus="KBI.CENTER.1";
bool LocalCenter(MyIGCMessage msg){
    var pb=GridTerminalSystem.GetBlockWithId(msg.Source) as IMyProgrammableBlock;
    return pb!=null && pb.IsSameConstructAs(Me) && pb.CustomName=="[KBI] Navigation Center";
}
void Answer(long id,string data){IGC.SendUnicastMessage(id,CenterBus,data);}
// Снимок хранит точную сессию. Старое подтверждение не затронет
// новую бронь, даже если на ту же площадку вернулся тот же корабль.
void Center(MyIGCMessage msg){
    if(!(msg.Data is string)||!LocalCenter(msg))return;
    try{
        string[] f=((string)msg.Data).Split('|');
        if(f[0]=="PADS"){
            var data=new StringBuilder("PADS|"+radioWarning);
            foreach(var p in pads){
                long id=p.block.EntityId;
                data.Append('\n').Append(id).Append('|').Append(Name(p).Replace('|',' ').Replace('\n',' ').Replace('\r',' '))
                    .Append('|').Append(Status(p)).Append('|').Append(closed.Contains(id)?"1":"0")
                    .Append('|').Append(p.owner).Append('|').Append(p.session.Replace('\n',' ').Replace('\r',' '))
                    .Append('|').Append(p.owner!=0&&time-p.last>=QuietSeconds?"1":"0")
                    .Append('|').Append(ShipName(p)).Append('|').Append(p.connected==0?-1:(long)(time-p.parked))
                    .Append('|').Append(p.owner==0?-1:(long)(time-p.booked));
            }
            Answer(msg.Source,data.ToString());return;
        }
        long key=long.Parse(f[1]);var pad=pads.Find(x=>x.block.EntityId==key);
        if(pad==null||!pad.block.IsSameConstructAs(Me)||!pad.block.CustomName.StartsWith(PadPrefix))
            throw new Exception("Площадка изменилась");
        if(f[0]=="RELEASE"){
            if(f.Length!=4||pad.owner==0||pad.owner.ToString()!=f[2]||pad.session!=f[3]||time-pad.last<QuietSeconds)
                throw new Exception("Бронь изменилась или связь восстановлена");
            Clear(pad);notice="Снята бронь "+Name(pad);
        }else if(f[0]=="OPEN"||f[0]=="CLOSE"){
            if(f[0]=="OPEN")closed.Remove(key);else closed.Add(key);
            Save();notice=Name(pad)+(closed.Contains(key)?" закрыта":" открыта");
        }else return;
        Answer(msg.Source,"RESULT|"+notice);
    }catch(Exception e){Answer(msg.Source,"RESULT|"+e.Message);}
}
void Handle(MyIGCMessage msg) {
    if(msg.Tag==CenterBus){Center(msg);return;}
    if(msg.Tag!=Wire) return;
    string s=msg.Data as string;
    if(s==null || s.Length>160) return;
    string[] f=s.Split('|'); long id,ship;
    if(f.Length!=4 || !long.TryParse(f[1],out id) || !long.TryParse(f[2],out ship) || f[3].Length>48) return;
    foreach(var p in pads) if(p.block.EntityId==id) {
        var b=p.block;
        if(f[0]=="PING" || f[0]=="DIRECT") {
            Reply(msg.Source,f[0]=="PING"?"PONG":"LINKED",id,f[3],b);
            return;
        }
        bool same=p.owner==msg.Source && p.ship==ship && p.session==f[3];
        if(f[0]=="FREE") {
            // Повтор старого FREE подтверждаем, не затрагивая новую бронь.
            if(same) Clear(p);
            Reply(msg.Source,"FREED",id,f[3],b); return;
        }
        bool renewal=f[0]=="IN2" || f[0]=="OUT2";
        if(!renewal && f[0]!="IN" && f[0]!="OUT") return;
        bool ownDock=Occupied(p) && b.OtherConnector!=null && b.OtherConnector.EntityId==ship;
        bool depart=f[0]=="OUT" || f[0]=="OUT2";
        bool ok=b.IsWorking && b.IsSameConstructAs(Me) && b.CustomName.StartsWith(PadPrefix)
            && (depart || same || !closed.Contains(id))
            && (!renewal || same)
            && (p.owner==0 || same || (depart && ownDock))
            && (depart ? ownDock || (same && !Occupied(p)) :
                !Occupied(p) && (same || b.Status==MyShipConnectorStatus.Unconnected));
        if(ok) {
            p.last=time;
            if(!same) {
                p.booked=time; p.owner=msg.Source; p.ship=ship; p.session=f[3];
                reserved[id]=p; Save();
            }
        }
        Reply(msg.Source,ok?(renewal?"HELD":"OK"):"BUSY",id,f[3],b);
        return;
    }
}
string ShipName(Port p){
    var block=p.connected!=0?p.block.OtherConnector as IMyTerminalBlock:
        p.owner!=0?GridTerminalSystem.GetBlockWithId(p.ship):null;
    string known;
    if(block==null)return p.owner==0?"—":shipNames.TryGetValue(p.ship,out known)?known:"Разъём "+p.ship;
    return block.CubeGrid.CustomName.Replace('|',' ').Replace('\n',' ').Replace('\r',' ');
}
string Name(Port p) { return p.block.CustomName.Substring(Math.Min(PadPrefix.Length,p.block.CustomName.Length)); }
string Status(Port p) {
    if(!p.block.IsWorking) return "Не работает";
    if(Occupied(p)) return "Занята";
    if(p.owner!=0) return time-p.last>=QuietSeconds?"Бронь без связи":"Бронь активна";
    if(closed.Contains(p.block.EntityId)) return "Закрыта";
    if(p.block.Status==MyShipConnectorStatus.Connectable) return "У разъёма";
    return "Свободна";
}
void Report() {
    int pages=Math.Max(1,(pads.Count+5)/6); page=(page+pages)%pages;
    Echo("[KBI] Диспетчерская v"+VersionNo+"\nПлощадок "+pads.Count);
    if(radioWarning!="") Echo(radioWarning);
    if(notice!="") Echo(notice);
    foreach(var p in pads) Echo(Name(p)+"  "+Status(p));
    if(panel==null) return;
    Begin(panel,"ДИСПЕТЧЕРСКАЯ");
    try {
        Right((page+1)+" / "+pages,width-17,54,0.66f,ice);
        if(pads.Count==0) Text("Нет [KBI] Pad ...",18,125,0.8f,gold);
        for(int i=0;i<6 && page*6+i<pads.Count;i++) {
            Port p=pads[page*6+i]; float y=100+i*60;
            string state=Status(p);
            Color c=state=="Свободна"?green:Occupied(p)?ice:!p.block.IsWorking?red:gold;
            Box(15,y,width-30,52,card); Dot(34,y+26,12,c);
            Text(Short(Name(p),16),54,y+12,0.73f,white);
            Right(state,width-30,y+12,0.69f,c);
            if(width>740 && p.ship!=0) Text("ID "+p.ship,width/2-110,y+15,0.53f,soft);
        }
        Text("КОННЕКТОРЫ   /   "+pads.Count,16,472,0.61f,soft);
    } finally { frame.Dispose(); }
}
// Продления и FREE могут прийти по любому из двух каналов.
// У каждой очереди свой лимит, чтобы запросы не вытесняли продления.
void Receive() {
    int budget=12;
    while(IGC.UnicastListener.HasPendingMessage && budget-->0) Handle(IGC.UnicastListener.AcceptMessage());
    budget=12;
    while(inbox.HasPendingMessage && budget-->0) Handle(inbox.AcceptMessage());
}
public void Main(string argument,UpdateType source) {
    double dt=Runtime.TimeSinceLastRun.TotalSeconds;
    time+=dt; scan+=dt; display+=dt;
    string cmd=(argument??"").Trim().ToUpperInvariant();
    if(scan>=4 || cmd=="REFRESH") Scan();
    if(cmd=="NEXT") page++;
    if(cmd=="PREV") page--;
    // Смена корабля начинает новый отсчёт даже на той же площадке.
    foreach(var port in pads){
        var other=port.block.OtherConnector;
        long id=Occupied(port)&&other!=null?other.EntityId:0;
        if(id!=0)shipNames[id]=other.CubeGrid.CustomName.Replace('|',' ').Replace('\n',' ').Replace('\r',' ');
        if(port.connected!=id){port.connected=id;port.parked=time;}
    }
    Receive();
    if(cmd.StartsWith("RELEASE ")) Release(cmd.Substring(8).Trim());
    if(display>=0.5 || cmd!="") { display=0; Report(); }
}

