/*
 * [KBI] KOTBUZ INDUSTRIES | Navigation Server v1.1.1
 * 1.1.1 — запросы с номером операции и проверкой версии. Сначала обнови
 * сервер, затем корабли. GET/PUT старых клиентов остаются доступны.
 * 1.1.0 — обмен с [KBI] Navigation Center, импорт GPS и статусы жил.
 * На кораблях остаётся KBI.NAV.1. Обновляй существующий ПБ с сохранением Storage.
 * 1.0.0 — общий каталог, проверка автора, версии и удаление меток.
 * На базе поставь ПБ [KBI] Navigation Server и вещающую антенну.
 * Один сервер на NetworkName. Моды не нужны. Сеть только для доверенных игроков.
 * LIST, NEXT, PREV, RENAME <имя>, DELETE. Выбор показан в терминале ПБ.
 * Инструкция и ограничения — KBI_Navigation.md. После смены настроек перекомпилируй.
 */
const string Defaults=@"[KBI.Navigation]
NetworkName=KBI
";

// Пакет не зависит от регионального разделителя дробей. Позиция в миллиметрах.
const string Bus="KBI.NAV.1",VersionNo="1.1.1";
string network,notice="Готово";
class Pin {
    public string id,name,kind;
    public long owner,rev;
    public Vector3D pos;
    public bool removed;
    public int status;
    public bool Ore(){return kind!="GPS" && kind!="Метка";}
    public string Label(){
        if(!Ore()||removed)return name;
        string prefix=status==0?"[Новая] ":status==1?"[В работе] ":"[Выработана] ";
        int room=48-prefix.Length;
        return prefix+(name.Length<=room?name:name.Substring(0,room-2)+"..");
    }
    public string Wire(bool decorated=true){
        return id+"|"+owner+"|"+rev+"|"+(removed?"1":"0")+"|"+kind+"|"+(decorated?Label():name)+"|"+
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

IMyBroadcastListener inbox;
long revision;
string selected="";
public Program(){
    if(string.IsNullOrWhiteSpace(Me.CustomData))Me.CustomData=Defaults;
    var ini=new MyIni();Require(ini.TryParse(Me.CustomData),"Проверь Custom Data");
    network=Network(ini);
    var legacy=new HashSet<string>();
    foreach(var row in Storage.Split('\n'))if(row.Length>0){
        var fields=row.Split('|');
        var p=Parse(fields.Take(7).ToArray(),0);
        if(fields.Length>7)p.status=int.Parse(fields[7]);else legacy.Add(p.id);
        pins[p.id]=p;revision=Math.Max(revision,p.rev);
    }
    // Старые рудные метки должны повторно попасть в выдачу уже с подписью.
    foreach(var p in pins.Values)if(p.Ore()&&!p.removed&&legacy.Contains(p.id))p.rev=++revision;
    inbox=IGC.RegisterBroadcastListener(Bus);
    Runtime.UpdateFrequency=UpdateFrequency.Update10;
}
public void Save(){
    var b=new StringBuilder();foreach(var p in pins.Values)b.Append(p.Wire(false)).Append('|').Append(p.status).Append('\n');Storage=b.ToString();
}
void Reply(long client,string s){IGC.SendUnicastMessage(client,Bus,network+"|"+s);}
// Команды управления принимаем лишь от диспетчерской этой конструкции.
const string CenterBus="KBI.CENTER.1";
bool LocalCenter(MyIGCMessage msg){
    var pb=GridTerminalSystem.GetBlockWithId(msg.Source) as IMyProgrammableBlock;
    return pb!=null && pb.IsSameConstructAs(Me) && pb.CustomName=="[KBI] Navigation Center";
}
void Answer(long id,string data){IGC.SendUnicastMessage(id,CenterBus,data);}
void Center(MyIGCMessage msg){
    if(!(msg.Data is string)||!LocalCenter(msg))return;
    try{
        string[] f=((string)msg.Data).Split('|');
        if(f[0]=="GET"){
            long cursor=long.Parse(f[1]);
            var data=new StringBuilder("ROWS|"+network+"|"+revision+"|"+cursor);
            // Ограничиваем размер пакета. Следующий запрос продолжит с последней строки.
            if(cursor<revision){
                var rows=pins.Values.Where(x=>x.rev>cursor).OrderBy(x=>x.rev).Take(12);
                foreach(var row in rows)data.Append('\n').Append(row.Wire(false)).Append('|').Append(row.status);
            }
            Answer(msg.Source,data.ToString());return;
        }
        if(f[0]=="IMPORT" && f.Length==4){
            Require(Valid(f[1])&&Valid(f[2]),"Проверь имя и тип");
            var point=Unpack(f[3]);
            Require(!pins.Values.Any(x=>!x.removed&&x.name==f[1]&&(x.pos-point).Length()<.01),"Метка уже есть");
            string key=Me.EntityId+"."+DateTime.UtcNow.Ticks;
            Require(!pins.ContainsKey(key),"Повтори импорт");
            pins[key]=new Pin{id=key,owner=Me.EntityId,name=f[1],kind=f[2],pos=point,rev=++revision};
            notice="GPS добавлен";
        }else{
            Pin p;
            Require(f.Length==4,"Формат команды");
            Require(pins.TryGetValue(f[1],out p)&&!p.removed&&p.rev==long.Parse(f[2]),"Метка изменилась. Повтори");
            if(f[0]=="DELETE"){p.removed=true;notice="Метка удалена";}
            else if(f[0]=="RENAME"&&Valid(f[3])){p.name=f[3];notice="Имя изменено";}
            else if(f[0]=="STATUS"&&p.Ore()){
                int n=int.Parse(f[3]);Require(n>=0&&n<3,"Неверный статус");
                p.status=n;notice="Статус изменён";
            }else throw new Exception("Проверь команду и имя");
            p.rev=++revision;
        }
        Answer(msg.Source,"RESULT|"+notice);
    }catch(Exception e){Answer(msg.Source,"RESULT|"+e.Message);}
}
void Receive(MyIGCMessage msg){
    if(msg.Tag==CenterBus){Center(msg);return;}
    if(msg.Tag!=Bus || !(msg.Data is string))return;
    var a=((string)msg.Data).Split('|');if(a.Length<3||a[0]!=network)return;
    // Клиент 1.1.1 подтверждает общий номер версии перед каждой записью.
    // Исходное имя помогает распознать уже принятую правку после потери ответа.
    if(a[1]=="PULL" && a.Length==4){
        long after=long.Parse(a[3]);
        var batch=new StringBuilder("DATA|"+a[2]+"|"+revision);
        if(after<revision)foreach(var row in pins.Values.Where(x=>x.rev>after).OrderBy(x=>x.rev).Take(12))
            batch.Append('\n').Append(row.name).Append('|').Append(row.Wire());
        Reply(msg.Source,batch.ToString());return;
    }
    bool push=a[1]=="PUSH"&&a.Length==11;
    if(push && long.Parse(a[3])!=revision){Reply(msg.Source,"AGAIN|"+a[2]+"|"+revision);return;}
    if(a[1]=="GET"){
        // Выдаём по одной следующей версии. Пропущенные старые версии уже заменены новыми.
        long after=long.Parse(a[2]);Pin next=null;
        foreach(var p in pins.Values)if(p.rev>after && (next==null||p.rev<next.rev))next=p;
        Reply(msg.Source,next==null?"END|"+revision:"ROW|"+next.Wire());return;
    }
    if(!push&&a[1]!="PUT")return;
    Pin item=Parse(a,push?4:2),old;
    Require(item.owner==msg.Source,"Чужая метка");
    if(pins.TryGetValue(item.id,out old)){
        Require(old.owner==msg.Source,"Чужая метка");
        // Старая копия не может отменить решение базы, в том числе удаление.
        if(old.removed||item.rev!=old.rev){
            Reply(msg.Source,push?"CONFLICT|"+a[2]+"|"+old.Wire():"ACK|"+old.Wire());return;
        }
    }else if(item.rev!=0){
        Reply(msg.Source,push?"MISS|"+a[2]+"|"+item.id:"MISS|"+item.id);return;
    }
    string submitted=item.name;
    if(old!=null){
        item.status=old.status;
        if(submitted==old.Label())item.name=old.name;
    }
    item.rev=++revision;pins[item.id]=item;
    if(push){Reply(msg.Source,"SAVED|"+a[2]+"|"+item.Wire());return;}
    // Старый клиент сравнивает имя ACK с отправленным. Подтверждаем его
    // без изменений, затем отдельной версией рассылаем подпись со статусом.
    if(item.Label()!=submitted){
        string raw=item.name;item.name=submitted;
        string ack=item.Wire(false);item.name=raw;item.rev=++revision;
        Reply(msg.Source,"ACK|"+ack);
    }else Reply(msg.Source,"ACK|"+item.Wire());
}
public void Main(string argument,UpdateType source){
    int budget=8;
    while(budget-->0 && (inbox.HasPendingMessage||IGC.UnicastListener.HasPendingMessage)){
        try{Receive(inbox.HasPendingMessage?inbox.AcceptMessage():IGC.UnicastListener.AcceptMessage());}
        catch(Exception e){notice=e.Message;}
    }
    var list=new List<Pin>();foreach(var p in pins.Values)if(!p.removed)list.Add(p);
    int i=list.FindIndex(p=>p.id==selected);if(i<0)i=0;
    string cmd=argument.Trim().ToUpperInvariant();
    if(list.Count>0){
        if(cmd=="NEXT")i=(i+1)%list.Count;
        if(cmd=="PREV")i=(i+list.Count-1)%list.Count;
        Pin p=list[i];selected=p.id;
        if(cmd=="DELETE"){p.removed=true;p.rev=++revision;notice="Удалено";}
        if(cmd.StartsWith("RENAME ")){
            string n=argument.Trim().Substring(7).Trim();
            if(Valid(n)){p.name=n;p.rev=++revision;notice="Изменено";}else notice="Проверь имя";
        }
    }
    Echo("[KBI] KOTBUZ INDUSTRIES v"+VersionNo+"\nСеть "+network+" / меток "+list.Count+" / версия "+revision+"\n"+notice);
    for(int k=i/8*8;k<Math.Min(list.Count,i/8*8+8);k++)
        Echo((k==i?"> ":"  ")+list[k].name+" / "+list[k].kind+" / "+list[k].owner);
}
