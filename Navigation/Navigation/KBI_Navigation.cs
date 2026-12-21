/*
 * [KBI] KOTBUZ INDUSTRIES | Navigation v1.1.0
 * 1.1.0 — сенсорная страница 7 в Mining Dashboard 1.2.0 по KBI.NAV.UI.1.
 * В его [KBI.Mining] задай Screens=2,3|7|1,4,5 и NavScreen=1.
 * Отдельный [KBI] Nav LCD необязателен. Touch=true действует на оба экрана.
 * 1.0.0 — каталог, обмен с базой, поиск руды и планетарный перелёт.
 * Установка и испытания — KBI_Navigation.md. ПБ [KBI] Navigation,
 * [KBI] AutoDock 2.1, [KBI] Pilot, [KBI] Nav LCD. Группы камер на своей сетке:
 * [KBI] Cameras Down и [KBI] Cameras Front. После настройки запусти REFRESH.
 * Моды необязательны. Revisited нужен для SCAN, TouchScreenAPI для нажатий,
 * Programmable Block DebugAPI только для рисунков в одиночной игре.
 * Команды ADD имя, IMPORT, SCAN Iron, PREV, NEXT, SHARE, RENAME имя, DELETE,
 * GO, HOME, ABORT, SYNC. Координата задаёт место на планете, а не высоту.
 * Лучи проверяют отдельные точки. Для открытой местности, без пещер и навесов.
 */
const string Defaults=@"[KBI.Navigation]
NetworkName=KBI
Home=HOME
CruiseAltitude=150
ArrivalClearance=20
MaxSpeed=60
ScanRadius=150
Touch=true
; Для IMPORT вставь сюда строку GPS целиком
GPS=

[KBI.Debug]
DebugDraw=false
ShowRoute=true
ShowCameraRays=true
ShowTerrain=true
ShowObstacles=true
ShowBraking=true
ShowArrivalZone=true
";

// Пакет не зависит от регионального разделителя дробей. Позиция в миллиметрах.
const string Bus="KBI.NAV.1",VersionNo="1.1.0";
string network,notice="Готово";
double clock;
class Pin {
    public string id,name,kind;
    public long owner,rev;
    public Vector3D pos;
    public bool removed,pending;
    public string Wire(){
        return id+"|"+owner+"|"+rev+"|"+(removed?"1":"0")+"|"+kind+"|"+name+"|"+
            (long)Math.Round(pos.X*1000)+","+ (long)Math.Round(pos.Y*1000)+","+ (long)Math.Round(pos.Z*1000);
    }
}
Dictionary<string,Pin> pins=new Dictionary<string,Pin>();
void Require(bool ok,string msg){if(!ok)throw new Exception(msg);}
bool Valid(string s){return !string.IsNullOrWhiteSpace(s)&&s.Length<=48&&s.IndexOfAny(new char[]{'|','\n','\r'})<0;}
Vector3D Unpack(string s){
    var a=s.Split(',');
    Require(a.Length==3,"Формат координат");
    var p=new Vector3D(long.Parse(a[0]),long.Parse(a[1]),long.Parse(a[2]))/1000;
    Require(p.Length()<1e10,"Координаты вне диапазона");
    return p;
}
Pin Parse(string[] a,int i){
    Require(a.Length==i+7 && Valid(a[i]) && Valid(a[i+4]) && Valid(a[i+5]),"Формат метки");
    var p=new Pin{id=a[i],owner=long.Parse(a[i+1]),rev=long.Parse(a[i+2]),removed=a[i+3]=="1",
        kind=a[i+4],name=a[i+5],pos=Unpack(a[i+6])};
    Require(p.rev>=0 && p.id.StartsWith(p.owner+"."),"Неверный автор");
    return p;
}
string Network(MyIni ini){
    var n=ini.Get("KBI.Navigation","NetworkName").ToString("KBI").Trim();
    Require(Valid(n),"Проверь NetworkName");return n;
}

const string Bridge="KBI.NAV.LOCAL.1";
string selected="",home,gps,session="",filter="Все";
long cursor,server;
double syncAt,sendAt,lastSeen=-100,cruise,clearance,maxSpeed,radius;
bool touch,debug,showRoute,showRays,showTerrain,showObstacles,showBraking,showZone;
IMyProgrammableBlock dock;
IMyShipController seat;
IMyTextPanel lcd;
List<Pin> menu=new List<Pin>();
Pin Selected(){
    Pin p;return pins.TryGetValue(selected,out p)&&!p.removed?p:null;
}
void Rebuild(){
    menu.Clear();
    foreach(var p in pins.Values)
        if(!p.removed && (filter=="Все" || (filter=="Руда"?p.kind!="GPS" && p.kind!="Метка":p.rev>0)))menu.Add(p);
    menu.Sort((x,y)=>string.CompareOrdinal(x.id,y.id));
    if(!menu.Contains(Selected()))selected=menu.Count>0?menu[0].id:"";
}
public void Save(){
    var b=new StringBuilder();
    b.Append(network).Append("|").Append(cursor).Append("|").Append(selected).Append("|").Append(stage==0?"0":"1").Append('\n');
    foreach(var p in pins.Values)b.Append(p.pending?"1|":"0|").Append(p.Wire()).Append('\n');
    Storage=b.ToString();
}
bool Restore(){
    if(Storage=="")return false;
    var lines=Storage.Split('\n');var head=lines[0].Split('|');
    Require(head[0]==network || lines.Length<=2,"Другая сеть в Storage. Верни NetworkName");
    cursor=head[0]==network?long.Parse(head[1]):0;selected=head[2];
    for(int i=1;i<lines.Length;i++)if(lines[i]!=""){
        var a=lines[i].Split('|');var p=Parse(a,1);p.pending=a[0]=="1";pins[p.id]=p;
    }
    Rebuild();return head[3]=="1";
}
public Program(){
    Runtime.UpdateFrequency=UpdateFrequency.Update10;
    if(string.IsNullOrWhiteSpace(Me.CustomData))Me.CustomData=Defaults;
    Settings();bool interrupted=Restore();
    Discover();
    if(interrupted){Release();notice="Полёт прерван при загрузке";Save();}
}
double Num(MyIni ini,string key,double def,double min,double max){
    double x=ini.Get("KBI.Navigation",key).ToDouble(def);
    Require(x>=min&&x<=max,"Проверь "+key);return x;
}
void Settings(){
    var ini=new MyIni();Require(ini.TryParse(Me.CustomData),"Проверь Custom Data");
    string n=Network(ini);Require(network==null||network==n,"Верни NetworkName");network=n;
    string s="KBI.Navigation";
    home=ini.Get(s,"Home").ToString("HOME").Trim().ToUpperInvariant();
    Require(home!=""&&home!="-"&&!home.Contains(" "),"Проверь Home");
    gps=ini.Get(s,"GPS").ToString().Trim();touch=ini.Get(s,"Touch").ToBoolean(true);
    cruise=Num(ini,"CruiseAltitude",150,35,500);
    clearance=Num(ini,"ArrivalClearance",20,8,cruise-10);
    maxSpeed=Num(ini,"MaxSpeed",60,5,120);radius=Num(ini,"ScanRadius",150,10,500);
    s="KBI.Debug";debug=ini.Get(s,"DebugDraw").ToBoolean(false);
    showRoute=ini.Get(s,"ShowRoute").ToBoolean(true);showRays=ini.Get(s,"ShowCameraRays").ToBoolean(true);
    showTerrain=ini.Get(s,"ShowTerrain").ToBoolean(true);showObstacles=ini.Get(s,"ShowObstacles").ToBoolean(true);
    showBraking=ini.Get(s,"ShowBraking").ToBoolean(true);showZone=ini.Get(s,"ShowArrivalZone").ToBoolean(true);
}
void AddPin(string name,string kind,Vector3D pos){
    Require(Valid(name)&&Valid(kind)&&pos.Length()<1e10,"Проверь имя и координаты");
    string id=Me.EntityId+"."+DateTime.UtcNow.Ticks;
    var p=new Pin{id=id,owner=Me.EntityId,name=name,kind=kind,pos=pos};
    pins.Add(id,p);selected=id;filter="Все";Rebuild();notice="Личная метка сохранена";
}
// Только явная публикация переводит личную метку в общую.
// Курсор списка двигает только ROW, иначе ACK мог бы пропустить чужую правку.
void Receive(MyIGCMessage msg){
    if(!(msg.Data is string))return;
    var a=((string)msg.Data).Split('|');
    if(msg.Tag==Bridge){if(stage!=0 && dock!=null && msg.Source==dock.EntityId)BridgeReply(a);return;}
    if(msg.Tag!=Bus||a.Length<3||a[0]!=network)return;
    if(server!=0&&server!=msg.Source&&clock-lastSeen<12)return;
    server=msg.Source;lastSeen=clock;
    if(a[1]=="END"){syncAt=clock+5;return;}
    if(a[1]=="MISS"){notice="Версия отсутствует на базе";return;}
    if(a[1]!="ROW"&&a[1]!="ACK")return;
    Pin p=Parse(a,2),old;
    if(a[1]=="ROW"){cursor=Math.Max(cursor,p.rev);syncAt=0;}
    if(pins.TryGetValue(p.id,out old)){
        if(old.rev>=p.rev)return;
        if(old.pending){
            notice=old.name==p.name&&old.removed==p.removed?"Синхронизировано":"Конфликт. Принята версия базы";
            sendAt=0;
        }
    }
    pins[p.id]=p;Rebuild();
}
void Sync(){
    if(clock-lastSeen>12)server=0;
    if(clock>=syncAt){
        string data=network+"|GET|"+cursor;
        if(server==0)IGC.SendBroadcastMessage(Bus,data,TransmissionDistance.AntennaRelay);
        else IGC.SendUnicastMessage(server,Bus,data);
        syncAt=clock+3;
    }
    if(server==0 || clock<sendAt)return;
    sendAt=clock+1;
    foreach(var p in pins.Values)if(p.pending){
        IGC.SendUnicastMessage(server,Bus,network+"|PUT|"+p.Wire());sendAt=clock+3;break;
    }
}
string request="",ore="";
double scanUntil;
void ScanOre(string kind){
    Require(request=="" && Valid(kind),"Проверь тип руды и дождись ответа");
    var prop=Me.GetProperty("RevisitedDetect");
    var res=Me.GetProperty("RevisitedResults");var err=Me.GetProperty("RevisitedLastError");
    var points=Me.GetProperty("ReforgedResults");
    Require(prop!=null && prop.As<string>()!=null && res!=null && res.As<string>()!=null &&
        err!=null && err.As<string>()!=null && points!=null &&
        points.As<Dictionary<string,List<Vector3D>>>()!=null,"Нет API Revisited");
    var v=Me.GetPosition();string id=DateTime.UtcNow.Ticks.ToString();
    var inv=System.Globalization.CultureInfo.InvariantCulture;
    string sphere=v.X.ToString("0.###",inv)+","+v.Y.ToString("0.###",inv)+","+v.Z.ToString("0.###",inv)+","+radius.ToString("0.###",inv);
    Me.SetValue<string>("RevisitedDetect","v1|"+id+"|"+sphere+"|"+kind+"|24");
    request=id;ore=kind;scanUntil=clock+30;notice="Ищу "+ore;
}
void PollOre(){
    if(request=="")return;
    if(clock>scanUntil){request="";notice="Нет ответа Revisited";return;}
    var err=Me.GetValue<string>("RevisitedLastError");
    if(!string.IsNullOrEmpty(err)){request="";notice=err;return;}
    var a=Me.GetValue<string>("RevisitedResults").Split('|');int n;
    if(a.Length!=5||a[0]!="v1"||a[1]!=request||a[2]!=ore||!int.TryParse(a[3],out n)||n<0)return;
    request="";
    if(n==0){notice="Руда не найдена";return;}
    var data=Me.GetValue<Dictionary<string,List<Vector3D>>>("ReforgedResults");
    List<Vector3D> points;Require(data!=null&&data.TryGetValue(ore,out points),"Нет точек Revisited");
    points=data[ore];Require(points.Count==n,"Результат устарел");
    var best=points[0];var pos=Me.GetPosition();
    foreach(var pt in points)if((pt-pos).LengthSquared()<(best-pos).LengthSquared())best=pt;
    AddPin(ore+" "+(pins.Count+1),ore,best);
}
void Command(string raw){
    raw=raw.Trim();if(raw=="")return;
    int k=raw.IndexOf(' ');string cmd=(k<0?raw:raw.Substring(0,k)).ToUpperInvariant();
    string arg=k<0?"":raw.Substring(k+1).Trim();
    if(cmd=="ABORT"){if(stage!=0)Stop("Ручное управление");else if(dock!=null)dock.TryRun("ABORT");return;}
    if(stage!=0){notice="Сначала ABORT";return;}
    var p=Selected();
    if(cmd=="REFRESH"){Settings();Discover();notice="Обновлено";return;}
    if(cmd=="SYNC"){syncAt=sendAt=0;return;}
    if(cmd=="ADD"){AddPin(arg==""?"Точка "+(pins.Count+1):arg,"Метка",Me.GetPosition());return;}
    if(cmd=="SCAN"){ScanOre(arg==""?"Iron":arg);return;}
    if(cmd=="IMPORT"){
        Settings();MyWaypointInfo w;
        Require(MyWaypointInfo.TryParse(arg==""?gps:arg,out w),"Проверь GPS");
        AddPin(w.Name,"GPS",w.Coords);return;
    }
    if(cmd=="FILTER"){filter=filter=="Все"?"Руда":filter=="Руда"?"Общие":"Все";Rebuild();return;}
    if(cmd=="HOME"){Require(request=="","Дождись результата поиска");Begin(true);return;}
    Require(p!=null,"Нет выбранной метки");
    if(cmd=="NEXT"||cmd=="PREV"){selected=menu[(menu.IndexOf(p)+(cmd=="NEXT"?1:-1)+menu.Count)%menu.Count].id;return;}
    if(cmd=="GO"){Require(request=="","Дождись результата поиска");Begin(false);return;}
    Require(p.owner==Me.EntityId,"Меняет автор или база");
    Require(!p.pending,"Дождись синхронизации");
    if(cmd=="SHARE"){Require(p.rev==0,"Уже общая");p.pending=true;}
    else if(cmd=="RENAME"){Require(Valid(arg),"Укажи новое имя");p.name=arg;p.pending=p.rev>0;}
    else if(cmd=="DELETE"){if(p.rev==0)pins.Remove(p.id);else p.removed=p.pending=true;Rebuild();}
    else throw new Exception("Неизвестная команда");
    notice=p.pending?"В очереди на базу":"Готово";sendAt=0;
}


// Этапы 0 — ручной, 1 — запрос/взлёт, 2 — перелёт, 3 — передача на посадку.
int stage;
bool returning,baseKnown,owned;
string destination="",state="Ожидание";
double pingAt,lastAck,manual,homeRange,routeDistance,height,speed,remaining,dt;
Vector3D target,up,course,origin;
List<IMyCameraBlock> down=new List<IMyCameraBlock>(),front=new List<IMyCameraBlock>();
List<IMyThrust> jets=new List<IMyThrust>();
List<IMyGyro> gyros=new List<IMyGyro>();
List<IMyShipConnector> plugs=new List<IMyShipConnector>();
List<IMyLandingGear> feet=new List<IMyLandingGear>();
List<IMyRemoteControl> remotes=new List<IMyRemoteControl>();
bool Local(IMyTerminalBlock b){return b.CubeGrid==Me.CubeGrid;}
T Named<T>(string name) where T:class,IMyTerminalBlock{
    var list=new List<T>();GridTerminalSystem.GetBlocksOfType<T>(list,b=>Local(b)&&b.CustomName=="[KBI] "+name);
    return list.Count==1?list[0]:null;
}
void Cameras(string name,List<IMyCameraBlock> list){
    list.Clear();var group=GridTerminalSystem.GetBlockGroupWithName("[KBI] Cameras "+name);
    if(group!=null)group.GetBlocksOfType<IMyCameraBlock>(list,b=>Local(b));
    foreach(var c in list)c.EnableRaycast=true;
}
void Discover(){
    seat=Named<IMyShipController>("Pilot");dock=Named<IMyProgrammableBlock>("AutoDock");
    GridTerminalSystem.GetBlocksOfType<IMyThrust>(jets,b=>Local(b));
    GridTerminalSystem.GetBlocksOfType<IMyGyro>(gyros,b=>Local(b));
    GridTerminalSystem.GetBlocksOfType<IMyShipConnector>(plugs,b=>Local(b));
    GridTerminalSystem.GetBlocksOfType<IMyLandingGear>(feet,b=>Local(b));
    GridTerminalSystem.GetBlocksOfType<IMyRemoteControl>(remotes,b=>Local(b));
    Cameras("Down",down);Cameras("Front",front);
    Attach(Named<IMyTextPanel>("Nav LCD"));
}
void Release(){
    foreach(var t in jets)if(Local(t))t.ThrustOverridePercentage=0;
    foreach(var g in gyros)if(Local(g)){g.Pitch=g.Yaw=g.Roll=0;g.GyroOverride=false;}
    if(seat!=null)seat.DampenersOverride=true;
    owned=false;
}
bool Ask(string action){
    return dock!=null&&Local(dock)&&dock.IsWorking&&dock.TryRun("NAV "+action+" "+session+
        (action=="START"?" "+(returning?home:"-"):""));
}
void Stop(string reason){
    if(owned)Release();
    if(stage!=0)try{Ask("STOP");}catch{reason+=" / проверь AutoDock";}
    stage=0;state="Ожидание";notice=reason;session="";manual=0;
    Runtime.UpdateFrequency=UpdateFrequency.Update10;
}
void Begin(bool back){
    Settings();Discover();
    Require(seat!=null&&seat.IsWorking&&seat.ControlThrusters,"Проверь [KBI] Pilot");
    Require(dock!=null&&dock.IsWorking,"Нужен AutoDock 2.1");
    Require(seat.GetNaturalGravity().Length()>.1,"Только планета");
    Require(seat.GetShipSpeed()<1,"Сначала остановись");
    Require(down.Any(c=>c.IsWorking&&Vector3D.Dot(c.WorldMatrix.Forward,seat.WorldMatrix.Down)>.99)
        &&front.Any(c=>c.IsWorking&&Vector3D.Dot(c.WorldMatrix.Forward,seat.WorldMatrix.Forward)>.99),"Проверь камеры Down и Front");
    returning=back;baseKnown=!back;
    if(!back){var p=Selected();target=p.pos;destination=p.name;}else destination=home;
    speed=height=routeDistance=0;
    session=DateTime.UtcNow.Ticks.ToString();lastAck=clock;pingAt=clock+.5;
    state="Запрос AutoDock";notice=destination;
    Require(Ask("START"),"AutoDock не принял запрос");
    stage=1;Runtime.UpdateFrequency=UpdateFrequency.Update1;
}
void BridgeReply(string[] a){
    if(a.Length<2||a[0]!=session)return;
    lastAck=clock;
    if(a[1]=="STOP"){
        // AutoDock уже отозвал управление. Не отправляем ему встречный STOP.
        stage=0;Stop(a.Length>2?a[2]:"Остановка AutoDock");return;
    }
    if(a[1]=="WAIT"){state="Автовзлёт";return;}
    if(a[1]=="BASE"){target=Unpack(a[2]);homeRange=double.Parse(a[3]);baseKnown=true;}
    if(a[1]=="LAND"&&stage==3){stage=0;notice="Посадка под управлением AutoDock";state="Управляет AutoDock";Runtime.UpdateFrequency=UpdateFrequency.Update10;}
    if(a[1]=="FLY"&&stage==1){
        Require(baseKnown,"Нет координат базы");
        owned=true;stage=2;state="Проверка маршрута";manual=0;
        Dimensions();ResetScans();course=seat.WorldMatrix.Forward;
    }
}
// Границы всей основной сетки с учётом смещения кабины и половины крайнего блока.
double bottom,halfWidth,halfLength,top;
void Dimensions(){
    var grid=Me.CubeGrid;var m=seat.WorldMatrix;var lo=grid.Min;var hi=grid.Max;
    bottom=halfWidth=halfLength=top=0;double pad=grid.GridSize*.5+1;
    for(int i=0;i<8;i++){
        var c=new Vector3I((i&1)==0?lo.X:hi.X,(i&2)==0?lo.Y:hi.Y,(i&4)==0?lo.Z:hi.Z);
        var d=grid.GridIntegerToWorld(c)-seat.GetPosition();
        bottom=Math.Max(bottom,Vector3D.Dot(d,m.Down)+pad);
        top=Math.Max(top,Vector3D.Dot(d,m.Up)+pad);
        halfWidth=Math.Max(halfWidth,Math.Abs(Vector3D.Dot(d,m.Right))+pad);
        halfLength=Math.Max(halfLength,Math.Abs(Vector3D.Dot(d,m.Forward))+pad);
    }
}
Vector3D[] axes=new Vector3D[6];
double[] thrust=new double[6];
double mass;
Vector3D gravity;
void DriveCheck(){
    var m=seat.WorldMatrix;axes[0]=m.Forward;axes[1]=m.Backward;axes[2]=m.Right;
    axes[3]=m.Left;axes[4]=m.Up;axes[5]=m.Down;
    for(int i=0;i<6;i++)thrust[i]=0;
    mass=seat.CalculateShipMass().PhysicalMass;Require(mass>0,"Нет массы");
    foreach(var t in jets)if(t.IsWorking&&Local(t))
        for(int i=0;i<6;i++)if(Vector3D.Dot(t.WorldMatrix.Backward,axes[i])>.999){thrust[i]+=t.MaxEffectiveThrust;break;}
    for(int i=0;i<6;i++)Require(thrust[i]/mass>Math.Max(0,-Vector3D.Dot(gravity,axes[i]))*1.15+.2,"Мало тяги для полёта");
}
double Accel(Vector3D unit){
    double a=1e6;
    for(int i=0;i<6;i++){
        double projection=Vector3D.Dot(unit,axes[i]);
        if(projection>1e-6)a=Math.Min(a,(thrust[i]/mass+Vector3D.Dot(gravity,axes[i]))/projection);
    }
    return a*.7;
}
double Safe(double distance,double a){
    // Две секунды на повторный обзор, реакцию регулятора и включение торможения.
    return Math.Sqrt(4*a*a+2*a*Math.Max(0,distance))-2*a;
}
Vector3D Flat(Vector3D v){return v-up*Vector3D.Dot(v,up);}
double Turn(){
    var m=seat.WorldMatrix;var f=Vector3D.Normalize(Flat(m.Forward));
    double yaw=Math.Atan2(Vector3D.Dot(Vector3D.Cross(f,course),up),Vector3D.Dot(f,course));
    var turn=Vector3D.Cross(m.Up,up)*1.6+up*Math.Max(-.45,Math.Min(.45,yaw*1.2));
    int count=0;
    foreach(var g in gyros)if(g.IsWorking&&Local(g)&&g.GyroPower>0){
        var v=Vector3D.TransformNormal(-turn,MatrixD.Transpose(g.WorldMatrix));
        g.GyroOverride=true;g.Pitch=(float)v.X;g.Yaw=(float)v.Y;g.Roll=(float)v.Z;count++;
    }
    Require(count>0,"Нет гироскопов");return Math.Abs(yaw);
}
void Drive(Vector3D requested){
    var a=(requested-seat.GetShipVelocities().LinearVelocity)*2.5;
    double len=a.Length();
    if(len>.001)a*=Math.Min(1,Accel(a/len)/len);
    var force=(a-gravity)*mass;
    seat.DampenersOverride=false;
    foreach(var t in jets)if(Local(t)){
        double ratio=0;
        if(t.IsWorking)for(int i=0;i<6;i++)if(Vector3D.Dot(t.WorldMatrix.Backward,axes[i])>.999){
            ratio=Vector3D.Dot(force,axes[i])/thrust[i];break;
        }
        t.ThrustOverridePercentage=(float)Math.Max(0,Math.Min(1,ratio));
    }
}


// Обзор распределён по тикам. Старый результат не разрешает движение.
class Sample {
    public double at=-100;
    public Vector3D from,to;
    public bool hit,ground;
}
Sample[] floor=new Sample[9],ahead=new Sample[5];
int fi,di,camIndex;
double noGround,noFront,climbUntil,debugAt,crestUntil;
bool survey;

void ResetScans(){
    for(int i=0;i<floor.Length;i++)floor[i]=new Sample();
    for(int i=0;i<ahead.Length;i++)ahead[i]=new Sample();
    fi=di=0;survey=false;noFront=noGround=clock;climbUntil=crestUntil=0;
}
bool Cast(List<IMyCameraBlock> cameras,Vector3D point,Sample s){
    for(int k=0;k<cameras.Count;k++){
        var c=cameras[(camIndex+k)%cameras.Count];
        if(!Local(c)||!c.IsWorking||!c.EnableRaycast||!c.CanScan(point))continue;
        var hit=c.Raycast(point);camIndex=(camIndex+k+1)%cameras.Count;
        s.from=c.GetPosition();s.at=clock;s.hit=!hit.IsEmpty();
        s.ground=s.hit&&hit.Type==MyDetectedEntityType.Planet;
        s.to=hit.HitPosition.HasValue?hit.HitPosition.Value:point;
        Require(!s.hit||hit.HitPosition.HasValue,"Неизвестная точка луча");
        if(s.hit&&hit.EntityId==Me.CubeGrid.EntityId)throw new Exception("Камеру закрывает корпус");
        DrawBeam(s,cameras==front);return true;
    }
    return false;
}
bool Ground(Vector3D right,bool detailed){
    if(detailed!=survey){survey=detailed;di=0;noGround=clock;foreach(var s in floor)s.at=-100;}
    int count=detailed?9:1;
    // Центральный луч на маршруте, сетка 3×3 над целью.
    int idx=detailed?di:4;
    Vector3D off=right*((idx%3-1)*halfWidth)+course*((idx/3-1)*halfLength);
    double altitude;
    Require(seat.TryGetPlanetElevation(MyPlanetElevation.Surface,out altitude),"Нет высоты поверхности");
    var end=origin+off-up*Math.Max(Math.Max(altitude+50,bottom+clearance+25),Math.Max(halfLength,halfWidth)*2);
    if(Cast(down,end,floor[idx])){
        // Над стартовой площадкой луч сначала упирается в настил базы.
        // Для набора высоты считаем его поверхностью. Для снижения к руде нужен грунт.
        Require(floor[idx].hit && (floor[idx].ground || !detailed),"Снизу нет подтверждённого грунта");
        di=(di+1)%count;
    }
    double h=double.MaxValue;
    foreach(var s in floor){
        if(!detailed&&s!=floor[4])continue;
        if(clock-s.at>(detailed?2.5:.85))return false;
        h=Math.Min(h,Vector3D.Dot(origin-s.to,up)-bottom);
    }
    height=h;noGround=clock;return true;
}
bool Forward(Vector3D right,double reach,out double room,out bool obstacle){
    // Центр и четыре угла передней грани. Пустой луч свободен только до конца запроса.
    var offset=fi==0?Vector3D.Zero:right*((fi%2==1?-1:1)*halfWidth)+up*(fi<=2?-bottom:top);
    if(Cast(front,origin+course*reach+offset,ahead[fi]))fi=(fi+1)%ahead.Length;
    room=double.MaxValue;obstacle=false;
    bool complete=true;
    foreach(var s in ahead){
        if(clock-s.at>1.3 || Vector3D.Dot(Vector3D.Normalize(s.to-s.from),course)<.7){complete=false;continue;}
        double d=Vector3D.Dot(s.to-origin,course)-halfLength-10;
        if(s.hit){obstacle=true;if(!s.ground)throw new Exception("Объект впереди. Ручной обход");}
        room=Math.Min(room,d);
    }
    if(complete)noFront=clock;
    return complete;
}
void Travel(){
    Require(seat!=null&&seat.IsWorking&&Local(seat)&&seat.ControlThrusters,"Проверь Pilot");
    foreach(var p in plugs)Require(p.Status!=MyShipConnectorStatus.Connected,"Подключён коннектор");
    foreach(var f in feet)Require(!f.IsLocked,"Опоры заблокированы");
    foreach(var r in remotes)Require(!r.IsAutoPilotEnabled,"Отключи автопилот ДУ");
    gravity=seat.GetNaturalGravity();Require(gravity.Length()>.1,"Потеря гравитации");
    up=-Vector3D.Normalize(gravity);origin=seat.GetPosition();
    Require(Vector3D.Dot(up,seat.WorldMatrix.Up)>.965,"Выровняй корабль");
    Vector3D center;Require(seat.TryGetPlanetPosition(out center),"Планета не найдена");
    var r0=origin-center;var r1=target-center;
    Require(r1.Length()>1 && Math.Abs(r1.Length()-r0.Length())<r0.Length()*.25,"Цель вне этой планеты");
    // Угол между радиусами даёт длину дуги. Курс — касательная к большой окружности.
    double cos=Vector3D.Dot(Vector3D.Normalize(r0),Vector3D.Normalize(r1));
    routeDistance=r0.Length()*Math.Acos(Math.Min(1,Math.Max(-1,cos)));
    var dir=Flat(r1);if(routeDistance>2&&dir.Length()>.01)course=Vector3D.Normalize(dir);
    else course=Vector3D.Normalize(Flat(course));
    var right=Vector3D.Cross(course,up);
    speed=seat.GetShipSpeed();
    DriveCheck();double yaw=Turn();
    bool surveyNow=!returning&&routeDistance<2.5;
    bool near=surveyNow && speed<.8;
    bool ready=Ground(right,surveyNow);
    Require(clock-noGround<5,"Нет свежего обзора снизу");
    if(!ready){state="Сканирование грунта";Drive(Vector3D.Zero);noFront=clock;return;}
    Require(height>0,"Нет зазора под корпусом");
    double brake=Accel(-course);
    double stop=speed*2+speed*speed/(2*brake);
    DebugFlight(stop,right);
    if(returning && (target-origin).Length()<Math.Min(homeRange*.9,Math.Max(250,cruise+bottom+80)) &&
        routeDistance<60 && speed<.55 && height>=clearance-1){
        Release();stage=3;state="Передача AutoDock";
        Require(Ask("LAND"),"Не удалось передать посадку");return;
    }
    if(surveyNow && near && Math.Abs(height-clearance)<.6 && speed<.35){
        Stop("Прибытие. Ручное управление");return;
    }
    double wanted=surveyNow?clearance:cruise;
    if(surveyNow && (Flat(seat.GetShipVelocities().LinearVelocity).Length()>.5 || yaw>.1)){
        state="Торможение над целью";Drive(Vector3D.Zero);return;
    }
    double forward=0;
    state=surveyNow?"Зависание над целью":"Набор высоты";
    if(!surveyNow && yaw<.09 && height>=cruise-5){
        double room;bool obstacle;
        // Ограничиваем длину обзора зарядом камер, затем скорость — реально осмотренным путём.
        double reach=Math.Max(halfLength+Math.Max(60,halfWidth*3),
            Math.Min(halfLength+maxSpeed*2+maxSpeed*maxSpeed/(2*brake)+45,300*front.Count));
        bool seen=Forward(right,reach,out room,out obstacle);
        Require(clock-noFront<6,"Нет свежего обзора впереди");
        if(obstacle){climbUntil=clock+1;state="Торможение перед склоном";}
        if(!seen)state="Обзор маршрута";
        else if(clock<climbUntil){
            Require(height<cruise+150,"Слишком высокий склон");
            // Не снижаться сразу после того, как вершина вышла из поля зрения.
            crestUntil=clock+8;
            wanted=height+15;state="Подъём перед склоном";
        }else{
            remaining=Math.Max(0,routeDistance-(returning?35:0));
            forward=Math.Min(maxSpeed,Math.Min(remaining*.7,Safe(Math.Min(remaining,room),brake)));
            state="Перелёт";
        }
    }else{
        noFront=clock;
        if(yaw>=.09){state="Разворот";foreach(var s in ahead)s.at=-100;}
    }
    if(returning&&routeDistance<36&&(target-origin).Length()>=homeRange*.9){
        wanted=Math.Min(cruise,Math.Max(clearance,homeRange*.5-bottom));
        Require(height>wanted+1,"Нет входа в зону AutoDock");
    }
    double dh=wanted-height;
    double vertical=Math.Sign(dh)*Math.Min(Math.Min(Math.Abs(dh)*.7,Safe(Math.Abs(dh),Accel(dh>0?-up:up))),surveyNow?5:12);
    if(vertical<0&&(yaw>.1 || (!surveyNow&&(!floor[4].ground||clock<crestUntil))))vertical=0;
    Drive(course*forward+up*vertical);
}
void Control(){
    if(stage==0)return;
    Require(clock-lastAck<2.2,"Нет ответа AutoDock");
    if(clock>=pingAt){Require(Ask("PING"),"Связь с AutoDock");pingAt=clock+.5;}
    if(stage!=2)return;
    Require(dt<1,"Задержка управления");
    manual=seat.IsUnderControl&&seat.MoveIndicator.LengthSquared()>.04?manual+Math.Min(.1,dt):0;
    if(manual>=.4){Stop("Ручное управление");return;}
    Travel();
}


// Мод нажатий и отладка не участвуют в расчёте тяги.
IReadOnlyDictionary<string,Delegate> debugApi;
IReadOnlyDictionary<string,Delegate> Api(string key){
    var p=Me.GetProperty(key);
    if(p==null)return null;
    var typed=p.As<IReadOnlyDictionary<string,Delegate>>();return typed==null?null:typed.GetValue(Me);
}
void Line(Vector3D a,Vector3D b,Color c){
    if((a-b).LengthSquared()<.0001)return;
    var draw=debugApi["Line"] as Func<IMyProgrammableBlock,Vector3D,Vector3D,Color,float,float,bool,int>;
    draw(Me,a,b,c,.08f,.35f,true);
}
void DrawBeam(Sample s,bool forward){
    if(!debug||debugApi==null)return;
    try{

        if(showRays)Line(s.from,s.to,Color.Cyan);
        if(s.hit&&(forward?showObstacles:showTerrain)){
            var mark=debugApi["Point"] as Func<IMyProgrammableBlock,Vector3D,Color,float,float,bool,int>;
            mark(Me,s.to,forward?Color.Orange:Color.Yellow,.5f,.5f,true);
        }
    }catch{debugApi=null;}
}
void DebugFlight(double stop,Vector3D right){
    if(!debug||clock<debugAt)return;debugAt=clock+.2;
    try{
        if(debugApi==null)debugApi=Api("DebugAPI");if(debugApi==null)return;
        if(showRoute)Line(origin,origin+course*Math.Min(800,routeDistance),Color.Lime);
        if(showBraking&&speed>.1)Line(origin,origin+Vector3D.Normalize(seat.GetShipVelocities().LinearVelocity)*stop,Color.Red);
        if(showZone&&routeDistance<100){
            var p=origin+course*routeDistance+up*(clearance-height);
            var x=right*halfWidth;var y=course*halfLength;
            Line(p+x+y,p+x-y,Color.Violet);Line(p+x-y,p-x-y,Color.Violet);
            Line(p-x-y,p-x+y,Color.Violet);Line(p-x+y,p+x+y,Color.Violet);
        }
    }catch{debugApi=null;}
}
object handle;
Action<IMyCubeBlock,IMyTextSurface> remove;
Func<object,object> mouse;
Func<object,bool> pressed,inside;
Func<object,Vector2> cursorXY;
bool held;
void Attach(IMyTextPanel panel){
    try{
        if(handle!=null&&remove!=null)remove(lcd,lcd);
        handle=null;lcd=panel;held=false;scale=0;
        if(lcd==null||!touch)return;
        var api=Api("2668820525");if(api==null)return;
        mouse=(Func<object,object>)api["TouchScreen_GetMouse1"];
        pressed=(Func<object,bool>)api["ButtonState_IsPressed"];
        inside=(Func<object,bool>)api["TouchScreen_IsOnScreen"];
        cursorXY=(Func<object,Vector2>)api["TouchScreen_GetCursorPosition"];
        remove=(Action<IMyCubeBlock,IMyTextSurface>)api["RemoveTouchScreen"];
        var create=(Func<IMyCubeBlock,IMyTextSurface,object>)api["CreateTouchScreen"];
        handle=create(lcd,lcd);
        held=handle!=null&&pressed(mouse(handle));
    }catch{lcd=panel;handle=null;}
}
Color amber=new Color(255,195,39),dark=new Color(20,23,26),card=new Color(47,51,54);
float scale;
Vector2 offset;
MySpriteDrawFrame frame;
void Box(float x,float y,float w,float h,Color c){
    frame.Add(new MySprite(SpriteType.TEXTURE,"SquareSimple",offset+new Vector2(x+w/2,y+h/2)*scale,new Vector2(w,h)*scale,c));
}
void Label(string s,float x,float y,float size,Color c,float width){
    var buf=new StringBuilder(s);float w=lcd.MeasureStringInPixels(buf,"Debug",size).X;
    if(w>width){int n=Math.Max(1,(int)(s.Length*width/w)-2);s=s.Substring(0,n)+"..";}
    var t=MySprite.CreateText(s,"Debug",c,size*scale,TextAlignment.LEFT);
    t.Position=offset+new Vector2(x,y)*scale;frame.Add(t);
}
string[] actions={"PREV","FILTER","NEXT","ADD","SHARE","SCAN","GO","HOME","ABORT"};
string[] labels={"Назад","","Далее","Метка","Поделиться","Поиск","Старт","Домой","Стоп"};
string[] shown=new string[4];
string[] ores={"Iron","Nickel","Cobalt","Silicon","Magnesium","Silver","Gold","Platinum","Uranium","Ice"};
bool chooseOre;
string shownMode="",shownTarget="";
string Click(){
    if(handle==null||scale<=0)return "";
    bool hit=inside(handle)&&pressed(mouse(handle));bool edge=hit&&!held;held=hit;
    if(!edge)return "";
    var xy=(cursorXY(handle)-offset)/scale;
    if(xy.X<0||xy.X>=510||xy.Y<0||xy.Y>=512)return "";
    interactUntil=clock+10;nextView=paint=0;
    // На второй панели могли уже выбрать другую цель или сменить меню.
    // Видимую кнопку остановки обрабатываем даже при запоздалом кадре.
    if(shownMode!="O" && xy.X>=340 && xy.Y>=458)return "ABORT";
    if(shownMode!=ViewMode() || shownTarget!=selected){
        notice="Экран обновлён. Повтори";return "";
    }
    if(chooseOre){
        chooseOre=false;
        int n=(int)((xy.Y-70)/70)*2+(int)(xy.X/255);
        return xy.Y>=70&&n>=0&&n<ores.Length?"SCAN "+ores[n]:"";
    }
    if(xy.Y>=78&&xy.Y<258&&stage==0){
        string id=shown[(int)((xy.Y-78)/45)];
        if(id!=null&&pins.ContainsKey(id)&&!pins[id].removed)selected=id;
    }
    if(xy.Y<350)return "";
    int i=(int)((xy.Y-350)/54)*3+(int)(xy.X/170);
    if(stage!=0&&i!=8)return "";
    if(i==5){chooseOre=true;return "";}
    return actions[i];
}
string Dist(double m){return m>=1000?(m/1000).ToString("0.00")+" км":m.ToString("0")+" м";}
void Display(){
    string link=server==0?"Автономно":"База на связи";
    Echo("[KBI] KOTBUZ INDUSTRIES v"+VersionNo+"\n"+state+" / "+link+"\n"+notice+
        "\n"+(Selected()==null?"Нет цели":Selected().name)+" / "+menu.Count+
        "\n"+(handle==null?"Внешний сенсор не подключён":"Внешний сенсор активен")+
        (viewerUntil>clock?" / Mining Dashboard":""));
    if(lcd==null)return;
    shownMode=ViewMode();shownTarget=selected;
    lcd.ContentType=ContentType.SCRIPT;lcd.Script="";lcd.ScriptBackgroundColor=dark;
    scale=Math.Min(lcd.SurfaceSize.X,lcd.SurfaceSize.Y)/512;
    offset=(lcd.TextureSize-new Vector2(512)*scale)/2;
    frame=lcd.DrawFrame();
    try{
        Box(0,0,512,512,dark);Box(0,0,512,40,amber);
        Label("[KBI] KOTBUZ INDUSTRIES",9,4,.86f,dark,390);Label("v"+VersionNo,419,6,.72f,dark,90);
        if(chooseOre){
            Label("Поиск руды    /    выход внизу",12,41,.74f,amber,485);
            for(int i=0;i<10;i++){
                int x=i%2*255,y=70+i/2*70;Box(x+4,y,248,65,card);Label(ores[i],x+22,y+13,1,Color.White,222);
            }
            Label("Отмена",200,450,.9f,amber,200);return;
        }
        Label(link,10,43,.75f,amber,245);Label("Навигация  /  "+menu.Count,270,43,.73f,Color.White,235);
        if(stage==0){
            int start=Math.Max(0,menu.IndexOf(Selected()))/4*4;
            for(int i=0;i<4;i++){
                shown[i]=null;if(i+start>=menu.Count)continue;
                var p=menu[start+i];shown[i]=p.id;bool sel=p.id==selected;int y=78+45*i;
                Box(5,y,502,41,sel?amber:card);Color c=sel?dark:Color.White;
                Label((p.pending?"... ":p.rev>0?"+ ":"")+p.name,12,y+5,.8f,c,326);
                Label(Dist(Vector3D.Distance(Me.GetPosition(),p.pos)),348,y+5,.77f,c,154);
            }
            var item=Selected();
            Label(item==null?"Добавь метку или импортируй GPS":item.kind+" / "+(item.pending?"В очереди":item.rev==0?"Личная":"Общая"),10,265,.76f,amber,490);
        }else{
            Label(state,12,89,1.08f,amber,485);Label(destination,12,143,.95f,Color.White,480);
            Label("По дуге   "+Dist(routeDistance)+"    "+speed.ToString("0.0")+" м/с",12,199,.86f,Color.White,484);
            Label("Под корпусом   "+Dist(height),12,251,.85f,amber,480);
        }
        Label(notice,10,307,.76f,Color.White,494);labels[1]=filter;
        for(int i=0;i<9;i++){
            int x=i%3*170,y=350+i/3*54;
            Box(x+3,y,165,49,i==8?new Color(154,49,32):i>=6&&stage==0?amber:card);
            Label(labels[i],x+12,y+9,.77f,i>=6&&i!=8&&stage==0?dark:Color.White,148);
        }
    }finally{frame.Dispose();}
}
// Dashboard сам рисует страницу 7. Передаём ему четыре видимые строки,
// а команды принимаем только от одноимённого ПБ на этой же сетке.
const string UiBus="KBI.NAV.UI.1";
long viewer;
double viewerUntil,nextView,interactUntil;
string ViewMode(){return stage!=0?"F":chooseOre?"O":"M";}
string Field(string value){return value.Replace('|',' ').Replace('\r',' ').Replace('\n',' ');}
string Snapshot(){
    var p=Selected();
    string detail=p==null?"Добавь метку или импортируй GPS":p.kind+" / "+(p.pending?"В очереди":p.rev==0?"Личная":"Общая");
    // Поля 0..10 — режим, сенсор, пауза, связь, фильтр, цель и телеметрия.
    var b=new StringBuilder(ViewMode());
    b.Append(touch?"|1":"|0").Append(clock<interactUntil||request!=""?"|1":"|0")
        .Append(server==0?"|Автономно":"|База на связи").Append("|").Append(filter)
        .Append("|").Append(selected).Append("|").Append(Field(notice))
        .Append("|").Append(stage==0?detail:Field(state))
        .Append("|").Append(Field(destination)).Append("|").Append(Dist(routeDistance)+"   "+speed.ToString("0.0")+" м/с")
        .Append("|").Append(stage==0?menu.Count.ToString():"Под корпусом "+Dist(height));
    int start=Math.Max(0,menu.IndexOf(p))/4*4;
    for(int i=start;i<start+4;i++){
        if(i>=menu.Count){b.Append("|||");continue;}
        var row=menu[i];
        b.Append("|").Append(row.id).Append("|").Append(row.pending?"... ":row.rev>0?"+ ":"")
            .Append(row.name).Append("|").Append(Dist(Vector3D.Distance(Me.GetPosition(),row.pos)));
    }
    foreach(string oreName in ores)b.Append("|").Append(oreName);
    return b.ToString();
}
void UiMessage(MyIGCMessage msg){
    var sender=GridTerminalSystem.GetBlockWithId(msg.Source) as IMyProgrammableBlock;
    if(sender==null||!Local(sender)||sender.CustomName!="[KBI] Mining Dashboard"||!(msg.Data is string))return;
    string data=(string)msg.Data;
    if(data=="WATCH"){
        viewer=msg.Source;viewerUntil=clock+3;nextView=0;return;
    }
    if(!touch||msg.Source!=viewer||clock>=viewerUntil)return;
    var a=data.Split('|');if(a.Length!=4||a[0]!="TAP")return;
    string action=a[3];nextView=0;
    // Кнопка остановки остаётся доступной даже при смене состояния.
    if(action=="ABORT"){Command("ABORT");return;}
    if(stage!=0||a[1]!=ViewMode())return;
    interactUntil=clock+10;paint=0;
    if(chooseOre){
        chooseOre=false;
        if(action.StartsWith("ORE ")&&Array.IndexOf(ores,action.Substring(4))>=0)Command("SCAN "+action.Substring(4));
        return;
    }
    if(action.StartsWith("PIN ")){
        Pin p;
        if(pins.TryGetValue(action.Substring(4),out p)&&menu.Contains(p))selected=p.id;
        return;
    }
    // Не стартуем к другой цели, если список успел обновиться после отрисовки.
    if(a[2]!=selected){notice="Выбор изменился. Повтори";return;}
    if(action=="SCAN"){chooseOre=true;return;}
    if(Array.IndexOf(actions,action)>=0)Command(action);
}
void SendView(){
    if(viewer==0||clock>=viewerUntil||clock<nextView)return;
    nextView=clock+.16;
    IGC.SendUnicastMessage(viewer,UiBus,Snapshot());
}
double paint;
public void Main(string argument,UpdateType source){
    dt=Runtime.TimeSinceLastRun.TotalSeconds;clock+=dt;
    try{
        int budget=8;
        while(IGC.UnicastListener.HasPendingMessage&&budget-->0){
            var msg=IGC.UnicastListener.AcceptMessage();
            if(msg.Tag==Bridge)Receive(msg);
            else if(msg.Tag==UiBus){
                try{UiMessage(msg);}catch(Exception e){notice=e.Message;}
            }
            else try{Receive(msg);}catch{notice="Ошибка пакета каталога";}
        }
        if(!string.IsNullOrWhiteSpace(argument)){
            chooseOre=false;interactUntil=clock+10;nextView=0;Command(argument);
        }else{
            string button="";
            try{button=Click();}catch{handle=null;notice="Проверь TouchScreenAPI";}
            if(button!="")Command(button);
        }
        Control();
    }catch(Exception e){Stop(e.Message);}
    try{Sync();PollOre();}catch(Exception e){request="";notice=e.Message;}
    try{SendView();}catch(Exception e){Echo("Страница 7: "+e.Message);}
    if(stage==0)Runtime.UpdateFrequency=handle!=null?UpdateFrequency.Update1:UpdateFrequency.Update10;
    if(clock>=paint||argument!=""){
        paint=clock+.16;
        try{Display();}catch(Exception e){Echo("Экран: "+e.Message);}
    }
}
