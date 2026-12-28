using UnityEngine;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Linq;

// Prototipo para una red doméstica de confianza. Puerto UDP 29593.
public class Partida593:MonoBehaviour {
 [Serializable] public class Peer {
  public int outfit; public int id,look,kills,hp=100,epoch;
  public string nick;
  public Vector3 pos;
  public float yaw;
  [NonSerialized] public float last,cool,shield,revive;
  [NonSerialized] public int seq;
 }
 [Serializable] public class Msg {
  public string tag="593c",nick;
  public int seq,epoch,look,outfit;
  public Vector3 pos;
  public float yaw,pitch;
  public bool fire;
 }
 [Serializable] public class Frame {
  public string tag="593d";
  public int seq,me,time,phase;
  public Peer[] players;
 }
 const int Port=29593;
 readonly Dictionary<string,Peer> peers=new Dictionary<string,Peer>();
 readonly Dictionary<int,GameObject> bodies=new Dictionary<int,GameObject>();
 readonly string[] names={"Jeffry","Chepo","Enano","Dereck","Jaden","Geraldine"};
 readonly Vector3[] spawn={new Vector3(-14,0,-12),new Vector3(12,0,12),new Vector3(12,0,-12),new Vector3(-11,0,12),new Vector3(0,0,4),new Vector3(-8.6f,3,1),new Vector3(8.6f,3,1),new Vector3(1,0,-10)};
 UdpClient udp; IPEndPoint host;
 Peer me; Peer[] list=Array.Empty<Peer>();
 int look,phase,seconds,serial,seq,received,epoch=-1;
 string nick,ip,info="",local="";
 float now,next,end,lastFrame,yaw,pitch,vy;
 bool fire,third,pendingShot;
 Avatar593 self;
 Vestidor593 closet;
 void AbrirEstilo(){
  closet=gameObject.AddComponent<Vestidor593>();
  closet.Listo=id=>{if(id>=0)look=id;closet=null;};
  closet.Abrir(look);
 }
 void FinVista(){
  if(self)Destroy(self.gameObject);
  self=null;pendingShot=fire=false;walk=Vector2.zero;stick=-1;
  cc.enabled=false;cam.transform.position=new Vector3(4,22,-29);cam.transform.LookAt(Vector3.zero);
  Cursor.lockState=CursorLockMode.None;
 }
 void CambiarVista(){
  third=!third;PlayerPrefs.SetInt("tercera",third?1:0);
 }

 Camera cam;CharacterController cc;
 Vector2 walk,origin;int stick=-1;
 void Start(){
  Application.targetFrameRate=60;Screen.orientation=ScreenOrientation.LandscapeLeft;
  nick=PlayerPrefs.GetString("apodo","Jeffry");ip=PlayerPrefs.GetString("ip","192.168.1.");look=Mathf.Clamp(PlayerPrefs.GetInt("avatar593",PlayerPrefs.GetInt("skin",0)),0,5);
  cam=Camera.main;third=PlayerPrefs.GetInt("tercera",0)==1;
  cc=new GameObject("Local").AddComponent<CharacterController>();
  cc.gameObject.layer=2;cc.height=1.78f;cc.center=Vector3.up*.89f;cc.radius=.31f;cc.stepOffset=.29f;cc.enabled=false;
  try{local=string.Join(" / ",System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces().Where(n=>n.OperationalStatus==System.Net.NetworkInformation.OperationalStatus.Up).SelectMany(n=>n.GetIPProperties().UnicastAddresses).Select(u=>u.Address).Where(a=>a.AddressFamily==AddressFamily.InterNetwork && !IPAddress.IsLoopback(a)));}
  catch{local="Consulta tu IP en Ajustes WiFi";}
 }
 int RopaLocal(){return PlayerPrefs.GetInt("outfit593_"+look,look*9331);}
 void Open(bool create){
  if(nick.Trim().Length==0)nick=names[look];
  if(!create && (!IPAddress.TryParse(ip,out var a)||a.AddressFamily!=AddressFamily.InterNetwork)){info="Revisa la IPv4";return;}
  PlayerPrefs.SetString("apodo",nick);PlayerPrefs.SetString("ip",ip);PlayerPrefs.SetInt("skin",look);PlayerPrefs.Save();
  try{
   host=create?null:new IPEndPoint(IPAddress.Parse(ip),Port);
   udp=new UdpClient(create?Port:0);udp.Client.Blocking=false;
   lastFrame=Time.unscaledTime;next=0;info="";
   if(create){me=new Peer{id=1,nick=nick,look=look,outfit=RopaLocal()};peers.Add("yo",me);serial=1;}
  }catch(Exception e){Close(e.Message);}
 }
 void Close(string s){
  FinVista();
  udp?.Close();udp=null;me=null;peers.Clear();ends.Clear();list=Array.Empty<Peer>();phase=received=seq=0;epoch=-1;info=s;
  foreach(var b in bodies.Values)Destroy(b);bodies.Clear();
  cc.enabled=false;cam.transform.position=new Vector3(4,22,-29);cam.transform.LookAt(Vector3.zero);
  Cursor.lockState=CursorLockMode.None;walk=Vector2.zero;stick=-1;
 }
 void OnDestroy(){udp?.Close();Cursor.lockState=CursorLockMode.None;}
 void Respawn(Peer p){
  p.epoch++;p.pos=spawn[(p.id-1+3*(p.epoch-1))%8]+Vector3.up*.1f;
  p.yaw=p.pos.z>0?180:0;p.hp=100;p.revive=0;p.shield=now+1.5f;
 }
 void Begin(){
  int i=0;foreach(var p in peers.Values){p.kills=0;Respawn(p);p.pos=spawn[i++]+Vector3.up*.1f;p.yaw=p.pos.z>0?180:0;}
  end=now+600;phase=1;
 }
 void Accept(Peer p,Msg m){
  if(m.seq<=p.seq)return;p.seq=m.seq;p.last=now;
  if(phase!=1||p.hp<=0||p.epoch!=m.epoch||!(m.pos.sqrMagnitude<900)||!(Mathf.Abs(m.pitch)<=85)||!(Mathf.Abs(m.yaw)<100000))return;
  if(m.pos.y< -2){Respawn(p);return;}
  if(Vector3.Distance(p.pos,m.pos)>4)return;
  p.pos=m.pos;p.yaw=m.yaw;
  if(!m.fire||now<p.cool)return;
  p.cool=now+.18f;
  Vector3 eye=p.pos+Vector3.up*1.55f,dir=Quaternion.Euler(m.pitch,m.yaw,0)*Vector3.forward;
  float best=Physics.Raycast(eye,dir,out var hit,70,1)?hit.distance:70;
  Peer target=null;
  foreach(var other in peers.Values){
   if(p==other||other.hp<=0||other.shield>now)continue;
   for(int i=0;i<4;i++){
    Vector3 delta=other.pos+Vector3.up*(.32f+.4f*i)-eye;
    float t=Vector3.Dot(dir,delta);
    if(t>0&&t<best&&(delta-dir*t).sqrMagnitude<.14f){best=t;target=other;}
   }
  }
  if(target!=null && (target.hp-=25)<=0){p.kills++;target.revive=now+3;if(p.kills>=30)phase=2;}
 }
 void Send(object obj,IPEndPoint dst){
  var data=Encoding.UTF8.GetBytes(JsonUtility.ToJson(obj));udp.Send(data,data.Length,dst);
 }
 readonly Dictionary<string,IPEndPoint> ends=new Dictionary<string,IPEndPoint>();
 void Read(){
  for(int i=0;i<40&&udp.Available>0;i++){
   IPEndPoint src=null;byte[] bytes=udp.Receive(ref src);
   if(bytes.Length>6000)continue;
   var json=Encoding.UTF8.GetString(bytes);
   try{
    if(host!=null){
     if(!src.Equals(host))continue;
     var f=JsonUtility.FromJson<Frame>(json);
     if(f==null||f.tag!="593d"||f.seq<=received||f.players==null)continue;
     if(f.players.Length>8||f.players.Any(p=>p==null||p.look<0||p.look>=6||p.outfit/7776!=p.look))continue;
     var myself=f.players.FirstOrDefault(p=>p.id==f.me);if(myself==null)continue;
     received=f.seq;lastFrame=now;list=f.players;me=myself;phase=f.phase;seconds=f.time;
    }else{
     var m=JsonUtility.FromJson<Msg>(json);
     if(m==null||m.outfit<0||m.outfit>=46656||m.outfit/7776!=m.look||m.tag!="593c"||string.IsNullOrEmpty(m.nick)||m.nick.Length>12||m.look<0||m.look>=6)continue;
     var key=src.ToString();
     if(!peers.TryGetValue(key,out var p)){
      if(phase!=0||peers.Count>=8)continue;
      peers[key]=p=new Peer{id=++serial,nick=m.nick,look=m.look,outfit=m.outfit};ends[key]=src;
     }
     Accept(p,m);
    }
   }catch(ArgumentException){}
  }
 }
 void Tick(){
  var m=new Msg{outfit=RopaLocal(),nick=nick,seq=++seq,look=look,epoch=epoch,pos=cc.transform.position,yaw=yaw,pitch=pitch,fire=pendingShot};pendingShot=false;
  if(host!=null){Send(m,host);return;}
  if(phase==1)foreach(var player in peers.Values)if(player.hp<=0&&now>=player.revive)Respawn(player);
  Accept(me,m);
  foreach(var key in peers.Keys.Where(k=>k!="yo"&&now-peers[k].last>6).ToArray()){peers.Remove(key);ends.Remove(key);}
  if(phase==1&&(now>end||peers.Count<2))phase=2;
  seconds=Mathf.Max(0,Mathf.CeilToInt(end-now));
  list=peers.Values.OrderByDescending(p=>p.kills).ToArray();
  foreach(var kv in peers)if(kv.Key!="yo")Send(new Frame{players=list,seq=seq,me=kv.Value.id,phase=phase,time=seconds},ends[kv.Key]);
 }
 void View(){
  if(phase!=1||bodies.Count!=list.Length-1){
   foreach(var id in bodies.Keys.Where(id=>phase!=1||!list.Any(p=>p.id==id)).ToArray()){Destroy(bodies[id]);bodies.Remove(id);}
  }
  if(phase!=1){if(cc.enabled)FinVista();return;}
  if(!self){self=Avatar593.Crear(me.look,me.pos);self.Aplicar(me.outfit);self.gameObject.SetActive(false);}
  if(epoch!=me.epoch){
   epoch=me.epoch;cc.enabled=false;cc.transform.position=me.pos;cc.enabled=true;yaw=me.yaw;pitch=vy=0;
  }
  foreach(var p in list)if(p.id!=me.id){
   if(!bodies.TryGetValue(p.id,out var body)){
    var modelo=Avatar593.Crear(p.look,p.pos);
    modelo.Aplicar(p.outfit);
    bodies[p.id]=body=modelo.gameObject;
   }
   if(body.activeSelf!=(p.hp>0))body.SetActive(p.hp>0);
   float f=1-Mathf.Exp(-24*Time.deltaTime);
   Vector3 v=(body.transform.position-p.pos).sqrMagnitude>4?p.pos:Vector3.Lerp(body.transform.position,p.pos,f);
   body.transform.SetPositionAndRotation(v,Quaternion.Slerp(body.transform.rotation,Quaternion.Euler(0,p.yaw,0),f));
  }
 }
 void Move(){
  fire=false;
  if(me.hp<=0){self.gameObject.SetActive(false);pendingShot=false;return;}
  if(!Application.isMobilePlatform){
   Cursor.lockState=CursorLockMode.Locked;
   walk=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
   yaw+=Input.GetAxis("Mouse X")*2;pitch-=Input.GetAxis("Mouse Y")*2;fire=Input.GetMouseButton(0);
   if(cc.isGrounded&&Input.GetKeyDown(KeyCode.Space))vy=5;
   if(Input.GetKeyDown(KeyCode.V))CambiarVista();
  }else{
   if(Input.touchCount==0){stick=-1;walk=Vector2.zero;}
   for(int index=0;index<Input.touchCount;index++){var t=Input.GetTouch(index);
    var v=t.position;
    if(v.x>Screen.width*.82f&&v.y>=Screen.height*.38f&&v.y<Screen.height*.55f){
     if(t.phase==TouchPhase.Began&&cc.isGrounded)vy=5;continue;
    }
    if(t.phase==TouchPhase.Began&&v.x<Screen.width*.42f){stick=t.fingerId;origin=v;}
    if(t.fingerId==stick){
     walk=(v-origin)/(Screen.height*.14f);
     if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled){stick=-1;walk=Vector2.zero;}
    }else if(v.x>Screen.width*.81f&&v.y<Screen.height*.36f)fire=true;
    else{yaw+=t.deltaPosition.x*170/Screen.width;pitch-=t.deltaPosition.y*170/Screen.width;}
   }
  }
  pitch=Mathf.Clamp(pitch,-80,80);
  var w=Vector2.ClampMagnitude(walk,1);
  vy=cc.isGrounded&&vy<=0?-2:vy-19*Time.deltaTime;
  cc.Move((Quaternion.Euler(0,yaw,0)*new Vector3(w.x*5,vy,w.y*5))*Time.deltaTime);
  pendingShot|=fire;
  var aim=Quaternion.Euler(pitch,yaw,0);
  var eye=cc.transform.position+Vector3.up*1.55f;
  var offset=aim*new Vector3(.47f,.32f,-2.45f);
  var intended=eye+aim*Vector3.forward*70;
  if(third&&Physics.Raycast(eye,aim*Vector3.forward,out var point,70,1))intended=point.point;
  if(third&&Physics.SphereCast(eye,.16f,offset.normalized,out var wall,offset.magnitude,1))
   offset=offset.normalized*Mathf.Max(0,wall.distance-.05f);
  bool visible=third&&offset.sqrMagnitude>.52f;
  if(self.gameObject.activeSelf!=visible)self.gameObject.SetActive(visible);
  self.transform.SetPositionAndRotation(cc.transform.position,Quaternion.Euler(0,yaw,0));
  if(visible)cam.transform.SetPositionAndRotation(eye+offset,Quaternion.LookRotation(intended-eye-offset));
  else cam.transform.SetPositionAndRotation(eye,aim);
 }
 void Update(){
  now=Time.unscaledTime;if(udp==null)return;
  if(Input.GetKeyDown(KeyCode.Escape)){Close("");return;}
  try{
   Read();if(host!=null&&now-lastFrame>7){Close("Sin respuesta. Revisa IP, WiFi y sala.");return;}
   if(now>=next){Tick();next=now+.05f;}
   if(me!=null){View();if(phase==1)Move();}
  }catch(SocketException e){Close(e.Message);}
 }
 void OnGUI(){
  if(closet)return;
  float s=Screen.height/540f,w=Screen.width/s;
  GUI.matrix=Matrix4x4.Scale(new Vector3(s,s,1));
  GUI.skin.label.fontSize=19;GUI.skin.label.richText=false;GUI.skin.button.fontSize=18;GUI.skin.textField.fontSize=20;
  if(phase==1&&me!=null){
   GUI.Box(new Rect(16,12,390,47),"");
   GUI.Label(new Rect(28,22,380,38),$"VIDA {me.hp}    BAJAS {me.kills}/30    {seconds/60}:{seconds%60:00}");
   if(me.hp>0)GUI.Label(new Rect(w/2-6,256,24,30),"+");else GUI.Label(new Rect(w/2-92,256,230,40),"REAPARECIENDO…");
   if(Application.isMobilePlatform){
    if(GUI.Button(new Rect(w-245,12,122,42),third?"A FPS":"A TPS"))CambiarVista();
    GUI.Box(new Rect(w*.82f,243,w*.18f,92),"");GUI.Label(new Rect(w*.85f,269,135,40),"SALTAR");
    GUI.Box(new Rect(w*.81f,346,w*.19f,194),"");GUI.Label(new Rect(w*.84f,430,140,40),"DISPARAR");
    GUI.Label(new Rect(48,432,200,40),"↔ MOVER");
    if(GUI.Button(new Rect(w-110,12,96,42),"SALIR"))Close("");
   }
   return;
  }
  GUI.color=new Color(.06f,.09f,.14f,.96f);GUI.DrawTexture(new Rect(20,16,456,508),Texture2D.whiteTexture);
  GUI.color=new Color(1,.8f,.12f);GUI.Label(new Rect(42,35,420,40),"PROJECT 593     /     LA CUADRA    •    LAN");
  GUI.color=Color.white;
  if(udp==null){
   GUI.Label(new Rect(44,88,300,38),"Tu apodo");
   nick=GUI.TextField(new Rect(44,122,402,38),nick,12);
   if(GUI.Button(new Rect(44,174,402,46),"VESTIDOR   /   "+names[look]+"   >")){AbrirEstilo();return;}
   if(GUI.Button(new Rect(44,236,402,52),"CREAR SALA"))Open(true);
   GUI.Label(new Rect(44,310,400,30),"IPv4 del anfitrión");
   ip=GUI.TextField(new Rect(44,344,402,38),ip,15);
   if(GUI.Button(new Rect(44,393,402,46),"UNIRME POR IP"))Open(false);
   GUI.Label(new Rect(44,450,412,68),info);
  }else{
   GUI.Label(new Rect(42,74,420,62),phase==2?"RESULTADOS":(host==null?"IP local   "+local:"Conectando a "+ip));
   for(int i=0;i<list.Length;i++)GUI.Label(new Rect(46,135+32*i,410,31),$"{i+1}.   {list[i].nick}   /   {list[i].kills} bajas");
   if(phase==2&&host==null&&GUI.Button(new Rect(264,67,180,40),"ABRIR SALA"))phase=0;
   if(host==null&&list.Length>=2){
    if(GUI.Button(new Rect(44,403,400,46),phase==2?"REVANCHA":"INICIAR"))Begin();
   }else GUI.Label(new Rect(44,403,405,42),"Esperando jugadores o al anfitrión…");
   if(GUI.Button(new Rect(44,460,400,46),"SALIR"))Close("");
  }
 }
}
