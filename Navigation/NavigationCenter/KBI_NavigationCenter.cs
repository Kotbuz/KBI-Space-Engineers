/*
 * [KBI] KOTBUZ INDUSTRIES | Navigation Center v1.1.0
 * 1.1.0 — адаптивные панели, закрепление площадки и карточка корабля.
 * 1.0.0 — обзор базы, каталог GPS, статусы жил и доступность площадок.
 * На отдельном ПБ [KBI] Navigation Center. Нужны Navigation Server 1.1
 * и Landing Control 1.3 для соответствующих вкладок, на той же конструкции.
 * Объедини LCD в [KBI] Navigation LCD. Custom Data каждой панели:
 * [KBI.NavigationCenter]
 * Pages=1,2,3,4
 * Touch=true
 * Мод TouchScreenAPI (2668820525) необязателен. В сети учитывай задержку.
 * На ПБ доступны SCREEN 1, PAGE 2, NEXT, PREV, FILTER, STATUS, IMPORT,
 * EXPORT, RENAME, DELETE, TOGGLE, RELEASE, CONFIRM, CANCEL, REFRESH.
 * Имена и GPS вводятся в Custom Data ПБ. Подробнее в KBI_NavigationCenter.md.
 */
const string VersionNo="1.1.0",Bus="KBI.CENTER.1",Section="KBI.NavigationCenter";
const string Group="[KBI] Navigation LCD",ServerName="[KBI] Navigation Server",TowerName="[KBI] Landing Control";
const string Defaults=@"[KBI.NavigationCenter]
; Строка GPS для импорта в общий каталог
GPS=
; GPS для обычной метки, Iron, Gold и т.д. для жилы
Kind=GPS
; Новое имя выбранной метки
NewName=
; Сюда записывается результат экспорта
ExportGPS=
";
const double Timeout=5,ConfirmSeconds=10;
class Mark {
    public string id,name,kind,owner;
    public long rev;
    public int status;
    public Vector3D pos;
    public bool Ore(){return kind!="GPS"&&kind!="Метка";}
}
class Pad {
    public string id,name,state,owner,session,ship,parked,booked;
    public bool closed,quiet;
}
class Panel {
    public IMyTextPanel lcd;
    public string config="",filter="",mark="",ore="",pad="",pending="",caption="",action="",note="";
    public List<int> pages=new List<int>();
    public int page;
    public bool touch,down;
    public double until,noteUntil;
    public object handle;
    public Vector2 offset;
    public float scale,split;
    public string pinned;
    public double returnAt,delay;
    public List<Button> buttons=new List<Button>();
}
class Button {
    public float x,y,w,h;
    public string action;
}
IMyProgrammableBlock server,tower;
Dictionary<string,Mark> marks=new Dictionary<string,Mark>();
List<Mark> catalog=new List<Mark>();
List<Pad> pads=new List<Pad>();
List<Panel> screens=new List<Panel>();
string network="",radio="",warning="";
long cursor,total;
double now,scanAt,drawAt,getAt,padAt,seenServer=-100,seenTower=-100;
int active;
string[] states={"Новая","В работе","Выработана"};
string[] titles={"Обзор","Метки","Жилы","Площадки"};
void Check(bool ok,string msg){if(!ok)throw new Exception(msg);}
void Note(Panel p,string msg){p.note=msg;p.noteUntil=now+5;drawAt=0;}
bool Fresh(bool landing){
    var pb=landing?tower:server;
    return pb!=null && pb.IsWorking && pb.IsSameConstructAs(Me) && pb.CustomName==(landing?TowerName:ServerName)
        && now-(landing?seenTower:seenServer)<Timeout;
}
public Program(){
    if(string.IsNullOrWhiteSpace(Me.CustomData))Me.CustomData=Defaults;
    Runtime.UpdateFrequency=UpdateFrequency.Update10;
}
// При изменении группы сохраняем состояние по самому дисплею.
void Scan(){
    scanAt=now+5;warning="";
    var blocks=new List<IMyProgrammableBlock>();
    GridTerminalSystem.GetBlocksOfType<IMyProgrammableBlock>(blocks,b=>b.IsSameConstructAs(Me));
    var a=blocks.Where(b=>b.CustomName==ServerName).ToList();
    var bList=blocks.Where(b=>b.CustomName==TowerName).ToList();
    var s=a.Count==1?a[0]:null;var t=bList.Count==1?bList[0]:null;
    if(s!=server){server=s;ResetCatalog();getAt=0;}
    if(t!=tower){tower=t;pads.Clear();seenTower=-100;padAt=0;}
    if(server==null)warning+="Нужен один "+ServerName+"\n";
    if(tower==null)warning+="Нужен один "+TowerName+"\n";
    var group=GridTerminalSystem.GetBlockGroupWithName(Group);
    var lcds=new List<IMyTextPanel>();
    if(group!=null)group.GetBlocksOfType<IMyTextPanel>(lcds,l=>l.IsSameConstructAs(Me)&&l.CustomName!="[KBI] Landing LCD");
    lcds.Sort((x,y)=>x.EntityId.CompareTo(y.EntityId));
    var next=new List<Panel>();
    foreach(var lcd in lcds){
        try{
            var p=screens.Find(x=>x.lcd==lcd);
            if(p==null||p.config!=lcd.CustomData){
                var ini=new MyIni();
                Check(string.IsNullOrWhiteSpace(lcd.CustomData)||(ini.TryParse(lcd.CustomData)&&ini.ContainsSection(Section)),"Проверь секцию");
                p=new Panel{lcd=lcd,config=lcd.CustomData,touch=ini.Get(Section,"Touch").ToBoolean(true)};
                p.pinned=ini.Get(Section,"Pad").ToString().Trim();
                p.delay=ini.Get(Section,"ReturnDelay").ToDouble(15);
                p.split=ini.Get(Section,"SplitRatio").ToSingle(50)/100f;
                Check(p.delay>=1&&p.delay<=3600&&p.split>=.25f&&p.split<=.75f,"Проверь ReturnDelay и SplitRatio");
                if(ini.ContainsKey(Section,"Rotation")){
                    int angle=ini.Get(Section,"Rotation").ToInt32(-1);
                    Check(angle>=0&&angle<=270&&angle%90==0,"Rotation 0/90/180/270");
                    var prop=lcd.GetProperty("Rotate");
                    Check(prop!=null&&prop.TypeName=="Single","LCD не поддерживает Rotate");
                    lcd.SetValue<float>("Rotate",angle);
                }
                foreach(var raw in ini.Get(Section,"Pages").ToString(p.pinned==""?"1,2,3,4":"4").Split(',')){
                    int id;Check(int.TryParse(raw.Trim(),out id)&&id>=1&&id<=4,"Pages от 1 до 4");
                    if(!p.pages.Contains(id))p.pages.Add(id);
                }
                p.page=p.pages[0];
            }
            next.Add(p);
        }catch(Exception e){warning+=lcd.CustomName+" — "+e.Message+"\n";}
    }
    foreach(var old in screens)if(!next.Contains(old))Detach(old);
    screens=next;active=Math.Min(active,Math.Max(0,screens.Count-1));
    foreach(var p in screens)if(p.touch&&p.handle==null)Attach(p);
    drawAt=0;
}
void ResetCatalog(){
    marks.Clear();catalog.Clear();cursor=total=0;seenServer=-100;network="";
}
Vector3D Unpack(string xyz){
    var v=xyz.Split(',');return new Vector3D(long.Parse(v[0]),long.Parse(v[1]),long.Parse(v[2]))/1000;
}
string Pack(Vector3D v){
    return (long)Math.Round(v.X*1000)+","+(long)Math.Round(v.Y*1000)+","+(long)Math.Round(v.Z*1000);
}
void Receive(MyIGCMessage msg){
    if(msg.Tag!=Bus||!(msg.Data is string))return;
    bool fromServer=server!=null&&msg.Source==server.EntityId;
    if(!fromServer&&(tower==null||msg.Source!=tower.EntityId))return;
    var lines=((string)msg.Data).Split('\n');var head=lines[0].Split('|');
    if(head[0]=="RESULT"){
        foreach(var p in screens)Note(p,head[1]);
        if(fromServer)getAt=0;else padAt=0;return;
    }
    if(fromServer&&head[0]=="ROWS"){
        long latest=long.Parse(head[2]);
        if((network!=""&&network!=head[1])||latest<cursor){ResetCatalog();getAt=0;return;}
        if(long.Parse(head[3])!=cursor)return;
        network=head[1];total=latest;
        for(int i=1;i<lines.Length;i++){
            string[] f=lines[i].Split('|');
            var m=new Mark{id=f[0],owner=f[1],rev=long.Parse(f[2]),kind=f[4],name=f[5],pos=Unpack(f[6]),status=int.Parse(f[7])};
            if(f[3]=="1")marks.Remove(m.id);else marks[m.id]=m;
            cursor=m.rev;
        }
        if(lines.Length>1){
            catalog=marks.Values.ToList();
            catalog.Sort((x,y)=>{int r=string.CompareOrdinal(x.name,y.name);return r==0?string.CompareOrdinal(x.id,y.id):r;});
        }
        seenServer=now;if(cursor<total)getAt=0;
    }
    if(!fromServer&&head[0]=="PADS"){
        var list=new List<Pad>();
        for(int i=1;i<lines.Length;i++){
            var f=lines[i].Split('|');
            list.Add(new Pad{id=f[0],name=f[1],state=f[2],closed=f[3]=="1",owner=f[4],session=f[5],quiet=f[6]=="1",ship=f.Length>7?f[7]:"—",parked=Duration(f,8),booked=Duration(f,9)});
        }
        pads=list;radio=head[1];seenTower=now;
    }
}
void Exchange(){
    int budget=12;
    while(budget-->0&&IGC.UnicastListener.HasPendingMessage)Receive(IGC.UnicastListener.AcceptMessage());
    if(server!=null&&server.IsWorking&&now>=getAt){
        IGC.SendUnicastMessage(server.EntityId,Bus,"GET|"+cursor);getAt=now+1;
    }
    if(tower!=null&&tower.IsWorking&&now>=padAt){
        IGC.SendUnicastMessage(tower.EntityId,Bus,"PADS");padAt=now+1;
    }
}
void Send(Panel p,bool landing,string data){
    Check(Fresh(landing),"Нет свежих данных");
    if(!landing)Check(cursor==total,"Загрузка каталога");
    Check(IGC.SendUnicastMessage((landing?tower:server).EntityId,Bus,data),"Нет связи");
    Note(p,"Жду подтверждения");
}
MyIni Config(){
    var ini=new MyIni();Check(ini.TryParse(Me.CustomData)&&ini.ContainsSection(Section),"Проверь Custom Data ПБ");return ini;
}
bool Valid(string s){return !string.IsNullOrWhiteSpace(s)&&s.Length<=48&&s.IndexOfAny(new char[]{'|','\n','\r'})<0;}
void Import(Panel p){
    var ini=Config();MyWaypointInfo w;
    Check(MyWaypointInfo.TryParse(ini.Get(Section,"GPS").ToString().Trim(),out w),"Вставь GPS в Custom Data ПБ");
    string kind=ini.Get(Section,"Kind").ToString("GPS").Trim();
    Check(Valid(w.Name)&&Valid(kind),"Проверь имя и тип");
    Send(p,false,"IMPORT|"+w.Name+"|"+kind+"|"+Pack(w.Coords));
}
void Export(Panel p,Mark m){
    var ini=Config();
    string gps=new MyWaypointInfo(m.name.Replace(':','-'),m.pos).ToString();
    ini.Set(Section,"ExportGPS",gps);Me.CustomData=ini.ToString();
    Note(p,"Скопируй ExportGPS из ПБ");
}


// Выбор независим для каждого экрана и не меняется при сортировке списка.
List<Mark> Rows(Panel p){
    if(p.page!=3)return catalog;
    return catalog.Where(m=>m.Ore()&&(p.filter==""||p.filter==m.kind)).ToList();
}
void SelectMark(Panel p,string id){if(p.page==3)p.ore=id;else p.mark=id;}
string Selected(Panel p){return p.page==3?p.ore:p.mark;}
string Duration(string[] fields,int index){
    long sec;
    if(index>=fields.Length||!long.TryParse(fields[index],out sec)||sec<0)return "—";
    return (sec/3600)+"ч "+(sec/60%60)+"м "+(sec%60)+"с";
}
void Confirm(Panel p,string data,string question){
    p.pending=data;p.caption=question;p.until=now+ConfirmSeconds;
}
void Act(Panel p,string raw){
    drawAt=0;string cmd=raw.Trim().ToUpperInvariant();
    if(cmd=="CANCEL"){p.pending="";return;}
    if(cmd=="CONFIRM"){
        Check(p.pending!=""&&now<p.until,"Подтверждение истекло");
        string data=p.pending;p.pending="";
        Send(p,data.StartsWith("RELEASE|")||data.StartsWith("OPEN|")||data.StartsWith("CLOSE|"),data);return;
    }
    if(p.pending!=""&&now<p.until)throw new Exception("Подтверди или отмени");
    p.pending="";p.noteUntil=0;
    if(cmd.StartsWith("PAGE ")){
        int page=int.Parse(cmd.Substring(5));Check(p.pages.Contains(page),"Вкладка отключена");p.page=page;return;
    }
    if(cmd=="IMPORT"){Import(p);return;}
    if(p.page==1){
        Check(cmd=="NEXT"||cmd=="PREV","Сначала PAGE 2, 3 или 4");
        p.page=p.pages[(p.pages.IndexOf(1)+p.pages.Count+(cmd=="NEXT"?1:-1))%p.pages.Count];return;
    }
    if(p.page==4){
        Check(Fresh(true)&&pads.Count>0,"Нет данных о площадках");
        if(cmd.StartsWith("PICK ")||cmd=="NEXT"||cmd=="PREV")p.returnAt=now+p.delay;
        if(cmd.StartsWith("PICK ")){p.pad=raw.Substring(5);return;}
        int n=pads.FindIndex(x=>x.id==p.pad);
        if(cmd=="NEXT"||cmd=="PREV"){p.pad=pads[(Math.Max(0,n)+pads.Count+(cmd=="NEXT"?1:-1))%pads.Count].id;return;}
        Check(n>=0,"Выбери площадку");var pad=pads[n];
        if(cmd=="TOGGLE"){
            Confirm(p,(pad.closed?"OPEN|":"CLOSE|")+pad.id,(pad.closed?"Открыть ":"Закрыть ")+pad.name+"?");return;
        }
        Check(cmd=="RELEASE"&&pad.quiet,"Снять можно только бронь без связи");
        Confirm(p,"RELEASE|"+pad.id+"|"+pad.owner+"|"+pad.session,"Снять бронь "+pad.name+"?");return;
    }
    if(cmd=="FILTER"&&p.page==3){
        var kinds=catalog.Where(x=>x.Ore()).Select(x=>x.kind).Distinct().ToList();
        kinds.Sort(StringComparer.Ordinal);kinds.Insert(0,"");
        p.filter=kinds[(kinds.IndexOf(p.filter)+1)%kinds.Count];p.ore="";return;
    }
    var list=Rows(p);Check(Fresh(false)&&list.Count>0,"Нет данных о метках");
    if(cmd.StartsWith("PICK ")){SelectMark(p,raw.Substring(5));return;}
    int index=list.FindIndex(x=>x.id==Selected(p));
    if(cmd=="NEXT"||cmd=="PREV"){
        SelectMark(p,list[(Math.Max(index,0)+list.Count+(cmd=="NEXT"?1:-1))%list.Count].id);return;
    }
    Check(index>=0,"Выбери метку");var m=list[index];
    string key=m.id+"|"+m.rev+"|";
    if(cmd=="DELETE")Confirm(p,"DELETE|"+key,"Удалить "+m.name+"?");
    else if(cmd=="STATUS"&&m.Ore())Send(p,false,"STATUS|"+key+((m.status+1)%3));
    else if(cmd=="EXPORT")Export(p,m);
    else if(cmd=="RENAME"){
        string name=Config().Get(Section,"NewName").ToString().Trim();
        Check(Valid(name),"Заполни NewName в ПБ");
        Send(p,false,"RENAME|"+key+name);
    }else throw new Exception("Команда недоступна на вкладке");
}
void Run(Panel p,string action){
    try{Act(p,action);}catch(Exception e){Note(p,e.Message);}
}
// Геометрия нажатия и кнопка строятся из одного прямоугольника.
// При отсутствии мода доступны команды ПБ.
Func<IMyCubeBlock,IMyTextSurface,object> createTouch;
Action<IMyCubeBlock,IMyTextSurface> removeTouch;
Func<object,object> mouse;
Func<object,bool> pressed,inside;
Func<object,Vector2> cursorXY;
void Attach(Panel p){
    try{
        if(createTouch==null){
            var prop=Me.GetProperty("2668820525");
            var typed=prop==null?null:prop.As<IReadOnlyDictionary<string,Delegate>>();
            var api=typed==null?null:typed.GetValue(Me);
            if(api==null)return;
            mouse=(Func<object,object>)api["TouchScreen_GetMouse1"];
            pressed=(Func<object,bool>)api["ButtonState_IsPressed"];
            inside=(Func<object,bool>)api["TouchScreen_IsOnScreen"];
            cursorXY=(Func<object,Vector2>)api["TouchScreen_GetCursorPosition"];
            removeTouch=(Action<IMyCubeBlock,IMyTextSurface>)api["RemoveTouchScreen"];
            createTouch=(Func<IMyCubeBlock,IMyTextSurface,object>)api["CreateTouchScreen"];
        }
        p.handle=createTouch(p.lcd,p.lcd);p.down=p.handle!=null&&pressed(mouse(p.handle));
    }catch{Detach(p);}
}
void Detach(Panel p){
    if(p.handle!=null)try{removeTouch(p.lcd,p.lcd);}catch{}
    p.handle=null;
}
// Не применяем действие к другой строке, если между кадрами пришло обновление.
string Key(Panel p){
    if(p.page==4){
        var pad=pads.Find(x=>x.id==p.pad);
        return pad==null?"":pad.id+"|"+pad.closed+"|"+pad.owner+"|"+pad.session;
    }
    Mark m;return marks.TryGetValue(Selected(p),out m)?m.id+"|"+m.rev:"";
}
void Input(Panel p){
    if(p.handle==null||p.scale<=0)return;
    try{
        bool down=pressed(mouse(p.handle));bool edge=down&&!p.down;p.down=down;
        if(!edge||!inside(p.handle)||!p.lcd.IsSameConstructAs(Me))return;
        var xy=(cursorXY(p.handle)-p.offset)/p.scale;
        foreach(var b in p.buttons)if(xy.X>=b.x&&xy.X<b.x+b.w&&xy.Y>=b.y&&xy.Y<b.y+b.h){
            if(p.action!=Key(p)&&b.action!="CANCEL"){Note(p,"Данные обновлены. Повтори");return;}
            Run(p,b.action);return;
        }
    }catch{Detach(p);Note(p,"Проверь TouchScreenAPI");}
}
Color bg=new Color(16,19,23),tile=new Color(38,44,50),rail=new Color(55,63,69),gold=new Color(255,195,32),
    white=new Color(248,245,230),muted=new Color(170,186,194),red=new Color(255,110,85),
    green=new Color(98,222,152),blue=new Color(110,200,248);
MySpriteDrawFrame frame;
Panel current;
float w;
// Координаты кнопок и спрайтов проходят через одно преобразование области.
float leftEdge,topEdge,yFactor=1,fullWidth,fullHeight;
void Region(float left,float top,float width,float height,float from,float span){
    leftEdge=left;w=width;yFactor=height/span;topEdge=top-from*yFactor;
}
Vector2 At(float x,float y){return current.offset+new Vector2(leftEdge+x,topEdge+y*yFactor)*current.scale;}
void Box(float x,float y,float a,float b,Color c){
    frame.Add(new MySprite(SpriteType.TEXTURE,"SquareSimple",At(x+a/2,y+b/2),new Vector2(a,b*yFactor)*current.scale,c));
}
void Text(string s,float x,float y,float room,float size,Color c,TextAlignment align=TextAlignment.LEFT){
    if(string.IsNullOrEmpty(s)||room<=0)return;
    float scale=size*current.scale*Math.Min(1,yFactor);
    var dims=current.lcd.MeasureStringInPixels(new StringBuilder(s),"Debug",scale);
    float fit=Math.Min(1,room*current.scale/Math.Max(1,dims.X));
    var t=MySprite.CreateText(s,"Debug",c,scale*fit,align);
    t.Position=At(x,y)-new Vector2(0,dims.Y*fit/2);frame.Add(t);
}
void Right(string s,float y,float space,Color c){Text(s,w-14,y,space,.75f,c,TextAlignment.RIGHT);}
void Area(float x,float y,float a,float b,string action){
    if(action!="")current.buttons.Add(new Button{x=leftEdge+x,y=topEdge+y*yFactor,w=a,h=b*yFactor,action=action});
}
void Btn(float x,float y,float a,float b,string label,string action,bool lit=false){
    Box(x,y,a,b,lit?gold:action==""?tile:rail);
    Text(label,x+a/2,y+b/2,a-14,.77f,lit?bg:action==""?muted:white,TextAlignment.CENTER);
    Area(x,y,a,b,action);
}
void Bar(int i,int n,float y,string title,string action,bool lit=false){
    float size=(w-16)/n;Btn(9+i*size,y,size-3,42,title,action,lit);
}
string Dist(double m){return m>=1000?(m/1000).ToString("0.00")+" км":m.ToString("0")+" м";}
// Отсчёт от передней стороны ПБ базы по часовой стрелке. Перепад высоты отдельно.
string Bearing(Vector3D pos){
    var d=pos-Me.GetPosition();var mat=Me.WorldMatrix;
    double x=Vector3D.Dot(d,mat.Right),y=Vector3D.Dot(d,mat.Forward);
    if(x*x+y*y<.01)return "по вертикали";
    return ((int)Math.Round(Math.Atan2(x,y)*180/Math.PI)+360)%360+"°";
}
string RangeText(Mark m){return Dist((m.pos-Me.GetPosition()).Length())+"   /   "+Bearing(m.pos);}
void Overview(){
    bool a=Fresh(false),b=Fresh(true);
    int ore=0,work=0,done=0,open=0,book=0,quiet=0,occupied=0,closed=0;
    foreach(var m in catalog)if(m.Ore()){ore++;if(m.status==1)work++;if(m.status==2)done++;}
    foreach(var p in pads){
        if(p.closed)closed++;
        if(p.state=="Свободна"&&!p.closed)open++;
        if(p.owner!="0")book++;
        if(p.quiet)quiet++;if(p.state=="Занята")occupied++;
    }
    Text("КАТАЛОГ  /  "+network,14,119,w*.65f,.82f,gold);
    Right(a?(cursor==total?"На связи":"Загрузка"):"Нет связи",119,w*.29f,a?green:red);
    Metric(0,146,"Метки",a?catalog.Count.ToString():"—",white);
    Metric(1,146,"Жилы",a?ore.ToString():"—",gold);
    Metric(2,146,"В работе",a?work.ToString():"—",blue);
    Metric(3,146,"Выработано",a?done.ToString():"—",muted);
    Text("ПЛОЩАДКИ",14,267,w*.6f,.82f,gold);
    Right(b?"На связи":"Нет связи",267,w*.32f,b?green:red);
    Metric(0,292,"Свободны",b?open.ToString():"—",green);
    Metric(1,292,"Заняты",b?occupied.ToString():"—",blue);
    Metric(2,292,"Бронь",b?book.ToString():"—",gold);
    Metric(3,292,"Закрыты",b?closed.ToString():"—",muted);
    if(b)Text("Всего площадок   "+pads.Count+"     Бронь без связи   "+quiet,14,420,w-28,.82f,quiet>0?red:white);
    if(b&&radio!="")Text(radio,14,454,w-28,.73f,red);
}
void Metric(int i,float y,string label,string value,Color c){
    float a=(w-16)/4,x=9+i*a;
    Box(x,y,a-3,92,tile);Box(x,y,a-3,3,c);
    Text(label,x+9,y+24,a-20,.69f,muted);Text(value,x+10,y+61,a-20,1.25f,c);
}

void ListPage(Panel p){
    bool landing=p.page==4,ore=p.page==3;
    if(!Fresh(landing)){
        Text("Нет связи",16,199,w-32,1.1f,red);
        Text("Проверь "+(landing?TowerName:ServerName),16,250,w-32,.84f,white);
        return;
    }
    bool side=fullWidth>fullHeight;
    float start=96*fullHeight/512,body=376*fullHeight/512,first=side?fullWidth*p.split:body*p.split;
    if(side)Region(0,start,first,body,96,230);
    else Region(0,start,fullWidth,first,96,230);
    if(landing&&p.pinned!=""&&now>=p.returnAt){
        var pinnedPad=pads.Find(x=>string.Equals(x.name,p.pinned,StringComparison.OrdinalIgnoreCase));
        p.pad=pinnedPad==null?"":pinnedPad.id;
    }
    var list=landing?null:Rows(p);
    int count=landing?pads.Count:list.Count;
    int index=landing?pads.FindIndex(x=>x.id==p.pad):list.FindIndex(x=>x.id==Selected(p));
    if(index<0&&count>0&&(!landing||p.pinned=="")){
        index=0;
        if(landing)p.pad=pads[0].id;else SelectMark(p,list[0].id);
    }
    Text(landing?"КОД   /   ДОСТУП":ore?"РУДА   /   "+(p.filter==""?"ВСЕ":p.filter):"МЕТКА   /   ДАЛЬНОСТЬ   /   КУРС",13,113,w*.77f,.67f,muted);
    Right((index+1)+" / "+count,113,w*.19f,gold);
    if(count==0)Text(landing?"Нет площадок":"Нет меток",16,194,w-32,.96f,muted);
    for(int k=0;k<4;k++){
        int i=Math.Max(index,0)/4*4+k;if(i>=count)break;
        float y=133+k*43;
        string left,right,id;Color c=white;
        if(landing){
            var pad=pads[i];id=pad.id;
            left=pad.name+(pad.closed&&pad.state!="Закрыта"?"  [Закрыта]":"");
            right=pad.state;
            c=pad.quiet||right=="Не работает"?red:right=="Занята"?blue:right=="Свободна"?green:gold;
        }else{
            var m=list[i];id=m.id;left=m.name;
            right=ore?states[m.status]:RangeText(m);
            if(ore)c=m.status==0?green:m.status==1?gold:muted;
        }
        Box(8,y,w-16,40,i==index?gold:tile);
        Text(left,16,y+20,w*.54f,.8f,i==index?bg:white);
        Right(right,y+20,w*.38f,i==index?bg:c);
        Area(8,y,w-16,40,"PICK "+id);
    }
    if(side)Region(first,start,fullWidth-first,body,300,172);
    else Region(0,start+first,fullWidth,body-first,300,172);
    Bar(0,3,378,"Назад",count>1?"PREV":"");
    Bar(2,3,378,"Далее",count>1?"NEXT":"");
    if(landing){
        if(index<0){Text("Площадка "+p.pinned+" не найдена",14,331,w-28,.8f,red);return;}
        var pad=pads[index];
        Text(pad.name+"   /   "+pad.state+(pad.closed?"   /   Закрыта":""),14,310,w-28,.82f,gold);
        Text("Корабль   "+pad.ship,14,330,w-28,.73f,pad.quiet?red:muted);
        Text("Стоянка "+pad.parked+"   /   Бронь "+pad.booked,14,354,w-28,.75f,white);
        Bar(1,3,378,pad.closed?"Открыть":"Закрыть","TOGGLE");
        Bar(0,1,426,"Снять бронь без связи",pad.quiet?"RELEASE":"");return;
    }
    Bar(1,3,378,ore?"Фильтр":"Импорт GPS",ore?"FILTER":"IMPORT");
    if(index<0)return;
    var pin=list[index];
    string desc=ore?pin.kind+"   /   "+RangeText(pin):pin.kind+"   /   Автор "+pin.owner;
    Text(desc,14,322,w-28,.73f,white);
    double z=Vector3D.Dot(pin.pos-Me.GetPosition(),Me.WorldMatrix.Up);
    Text("Перепад "+z.ToString("+0;-0;0")+" м"+(pin.Ore()?"    /    "+states[pin.status]:""),14,354,w-28,.73f,muted);
    Bar(0,3,426,ore?"Статус":"Имя",ore?"STATUS":"RENAME",ore);
    Bar(1,3,426,"Экспорт GPS","EXPORT");
    Bar(2,3,426,"Удалить","DELETE");
}
void Draw(Panel p){
    if(!p.lcd.IsWorking||!p.lcd.IsSameConstructAs(Me))return;
    current=p;var s=p.lcd;
    if(s.ContentType!=ContentType.SCRIPT)s.ContentType=ContentType.SCRIPT;
    if(s.Script!="")s.Script="";
    if(s.ScriptBackgroundColor!=bg)s.ScriptBackgroundColor=bg;
    p.scale=Math.Min(s.SurfaceSize.X,s.SurfaceSize.Y)/512;
    if(p.scale<=0)return;
    fullWidth=s.SurfaceSize.X/p.scale;fullHeight=s.SurfaceSize.Y/p.scale;
    Region(0,0,fullWidth,fullHeight,0,512);
    p.offset=(s.TextureSize-s.SurfaceSize)/2;
    p.buttons.Clear();
    frame=s.DrawFrame();
    try{
        Box(0,0,w,512,bg);Box(0,0,w,39,gold);
        Text("[KBI] KOTBUZ INDUSTRIES",12,20,w-155,.82f,bg);
        Right("v"+VersionNo,20,110,bg);
        if(p.pending!=""&&now<p.until){
            Text("ПОДТВЕРЖДЕНИЕ",15,112,w-30,1,gold);
            Text(p.caption,15,190,w-30,.97f,white);
            Text(p.pending.StartsWith("DELETE")?"Изменение увидят все корабли":p.pending.StartsWith("RELEASE")?"Убедись, что заход прекращён":"Изменится доступ для новых посадок",15,251,w-30,.83f,red);
            Bar(0,2,337,"Отмена","CANCEL",true);Bar(1,2,337,"Подтвердить","CONFIRM");
        }else{
            p.pending="";
            for(int i=0;i<p.pages.Count;i++){
                int id=p.pages[i];Bar(i,p.pages.Count,48,titles[id-1],"PAGE "+id,p.page==id);
            }
            if(p.page==1)Overview();else ListPage(p);
        }
        Region(0,0,fullWidth,fullHeight,0,512);
        p.action=Key(p);
        Box(0,476,w,36,tile);
        string info=now<p.noteUntil?p.note:"Навигационный центр   /   "+(p.handle==null?"Кнопки ПБ":"Сенсор");
        Text(info,12,494,w-24,.69f,now<p.noteUntil?gold:muted);
    }finally{frame.Dispose();}
}
public void Main(string argument,UpdateType source){
    now+=Runtime.TimeSinceLastRun.TotalSeconds;
    try{
        Check(Me.CustomName=="[KBI] Navigation Center","Назови ПБ [KBI] Navigation Center");
        string cmd=(argument??"").Trim().ToUpperInvariant();
        if(now>=scanAt||cmd=="REFRESH")Scan();
        Exchange();
        if(cmd.StartsWith("SCREEN ")){
            int id=int.Parse(cmd.Substring(7));
            Check(id>=1&&id<=screens.Count,"Проверь номер экрана");active=id-1;drawAt=0;
        }else if(cmd!=""&&cmd!="REFRESH"&&screens.Count>0)Run(screens[active],cmd);
        if(screens.Count==0)Echo("Проверь группу "+Group);
        bool draw=now>=drawAt;
        bool touch=false;
        for(int i=0;i<screens.Count;i++){
            Panel p=screens[i];Input(p);touch|=p.handle!=null;
            if(draw||now>=drawAt){
                try{Draw(p);}catch(Exception e){p.buttons.Clear();Echo(e.Message);}
            }
        }
        if(now>=drawAt){
            drawAt=now+.33;
            Echo("[KBI] KOTBUZ INDUSTRIES v"+VersionNo+"\n"+warning+
                "Каталог "+(Fresh(false)?cursor+"/"+total:"нет связи")+" / Площадки "+(Fresh(true)?pads.Count.ToString():"нет связи"));
            for(int i=0;i<screens.Count;i++)Echo((active==i?"> ":"  ")+(i+1)+" "+screens[i].lcd.CustomName);
        }
        var rate=touch?UpdateFrequency.Update1:UpdateFrequency.Update10;
        if(Runtime.UpdateFrequency!=rate)Runtime.UpdateFrequency=rate;
    }catch(Exception e){Echo(e.Message);}
}
