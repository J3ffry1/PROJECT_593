using UnityEngine;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Linq;

// Prototipo para una red doméstica de confianza. Puerto UDP 29593.
public partial class Partida593:MonoBehaviour {
 [Serializable] public class Peer {
  public int team,weapon,finish,shots,outfit; public int id,look,kills,hp=100,epoch;
  public string nick;
  public Vector3 pos;
  public float yaw;
  [NonSerialized] public float last,cool,shield,revive;
  [NonSerialized] public int seq;
 }
 [Serializable] public class Msg {
  public string tag="593v3",nick;
  public int weapon,finish;
  public int seq,epoch,look,outfit;
  public Vector3 pos;
  public float yaw,pitch;
  public bool fire;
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
  OcultarModelo();closet=gameObject.AddComponent<Vestidor593>();
  closet.Listo=id=>{if(id>=0)look=id;closet=null;};
  closet.Abrir(look);
 }
 void FinVista(){
  PanelMira(false);
  if(self)Destroy(self.gameObject);
  self=null;pendingShot=fire=false;walk=Vector2.zero;stick=-1;
  cc.enabled=false;cam.transform.position=new Vector3(4,22,-29);cam.transform.LookAt(Vector3.zero);
  Cursor.lockState=CursorLockMode.None;
 }
 void CambiarVista(){
  third=!third;PlayerPrefs.SetInt("tercera",third?1:0);PlayerPrefs.Save();
 }

 Camera cam;CharacterController cc;
 Vector2 walk,origin;int stick=-1;
 void Start(){
  Application.targetFrameRate=60;CargarMira();CargarArsenal();Screen.orientation=ScreenOrientation.LandscapeLeft;
  nick=PlayerPrefs.GetString("apodo","Jeffry");ip=PlayerPrefs.GetString("ip","192.168.1.");look=Mathf.Clamp(PlayerPrefs.GetInt("avatar593",PlayerPrefs.GetInt("skin",0)),0,5);
  cam=Camera.main;
  RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;
  RenderSettings.fogStartDistance=14;RenderSettings.fogEndDistance=49;
  RenderSettings.fogColor=cam.backgroundColor=new Color(.63f,.77f,.84f);
  RenderSettings.ambientLight=new Color(.64f,.70f,.81f);
  var solEscena=FindAnyObjectByType<Light>();
  if(solEscena){solEscena.color=new Color(1,.88f,.72f);solEscena.intensity=1.4f;solEscena.transform.rotation=Quaternion.Euler(34,-32,0);}
  third=PlayerPrefs.GetInt("tercera",0)==1;
  cc=new GameObject("Local").AddComponent<CharacterController>();
  cc.gameObject.layer=2;cc.height=1.78f;cc.center=Vector3.up*.89f;cc.radius=.31f;cc.stepOffset=.29f;cc.enabled=false;
  try{local=string.Join(" / ",System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces().Where(n=>n.OperationalStatus==System.Net.NetworkInformation.OperationalStatus.Up).SelectMany(n=>n.GetIPProperties().UnicastAddresses).Select(u=>u.Address).Where(a=>a.AddressFamily==AddressFamily.InterNetwork && !IPAddress.IsLoopback(a)));}
  catch{local="";}
  if(string.IsNullOrEmpty(local))local="Consulta tu IP en Ajustes WiFi";
 }
 int RopaLocal(){return PlayerPrefs.GetInt("outfit593_"+look,look*9331);}
 void Open(bool create){
  nick=Limpiar(nick);
  if(nick.Length==0)nick=names[look];
  if(!create && (!IPAddress.TryParse(ip,out var a)||a.AddressFamily!=AddressFamily.InterNetwork)){info="Revisa la IPv4";return;}
  GuardarPerfil();CerrarBusqueda();
  try{
   host=create?null:new IPEndPoint(IPAddress.Parse(ip),Port);
   udp=new UdpClient(create?Port:0);udp.Client.Blocking=false;
   lastFrame=Time.unscaledTime;next=0;info="";
   if(create){teams=preferTeams;me=new Peer{id=1,weapon=weapon,finish=finish,nick=nick,look=look,outfit=RopaLocal()};peers.Add("yo",me);serial=1;}
  }catch(Exception e){Close(e.Message);}
 }
 void Close(string s){
  if(udp!=null&&host!=null)try{var bye=Encoding.ASCII.GetBytes("593-3");udp.Send(bye,bye.Length,host);}catch(SocketException){}
  FinVista();blue=gold=0;fx.Clear();ResetFPS();
  udp?.Close();udp=null;me=null;peers.Clear();ends.Clear();list=Array.Empty<Peer>();phase=received=seq=0;epoch=-1;info=s;
  foreach(var b in bodies.Values)Destroy(b);bodies.Clear();
  cc.enabled=false;cam.transform.position=new Vector3(4,22,-29);cam.transform.LookAt(Vector3.zero);
  Cursor.lockState=CursorLockMode.None;walk=Vector2.zero;stick=-1;
 }
 void OnDestroy(){CerrarBusqueda();udp?.Close();Cursor.lockState=CursorLockMode.None;}
 void Respawn(Peer p){
  p.epoch++;p.pos=spawn[(p.id-1+3*(p.epoch-1))%8]+Vector3.up*.1f;
  p.yaw=p.pos.z>0?180:0;p.hp=100;p.revive=0;p.shield=now+1.5f;
 }
 void Begin(){
  if(host!=null||peers.Count<2||peers.Count>8)return;
  blue=gold=0;int i=0;
  foreach(var p in peers.Values.OrderBy(p=>p.id)){p.team=teams?1+i%2:0;p.kills=p.shots=0;p.cool=0;Respawn(p);p.pos=spawn[i++]+Vector3.up*.1f;p.yaw=p.pos.z>0?180:0;}
  end=now+600;phase=1;
 }
 void Accept(Peer p,Msg m){
  if(m.seq<=p.seq)return;p.seq=m.seq;p.last=now;
  if(phase!=1||p.hp<=0||p.epoch!=m.epoch||!(m.pos.sqrMagnitude<900)||!(Mathf.Abs(m.pitch)<=85)||!(Mathf.Abs(m.yaw)<100000))return;
  if(m.pos.y< -2){Respawn(p);return;}
  if(Vector3.Distance(p.pos,m.pos)>4)return;
  p.pos=m.pos;p.yaw=m.yaw;
  if(!m.fire||now<p.cool)return;
  p.cool=now+Arsenal593.Intervalo[p.weapon];p.shots++;
  Vector3 eye=p.pos+Vector3.up*1.55f,dir=Quaternion.Euler(m.pitch,m.yaw,0)*Vector3.forward;
  int cantidad=Arsenal593.Perdigones(p.weapon);
  for(int i=0;i<cantidad&&phase==1;i++){
   float angulo=(i-1)*Mathf.PI/3;
   var tiro=i==0?dir:Quaternion.Euler(m.pitch,m.yaw,0)*new Vector3(.068f*Mathf.Cos(angulo),.068f*Mathf.Sin(angulo),1).normalized;
   Impacto(p,eye,tiro);
  }
 }
 void Impacto(Peer p,Vector3 eye,Vector3 dir){
  int alcance=Arsenal593.Alcance[p.weapon];
  float best=Physics.Raycast(eye,dir,out var hit,alcance,1)?hit.distance:alcance;
  Peer target=null;
  foreach(var other in peers.Values){
   if(p==other||(teams&&p.team==other.team)||other.hp<=0||other.shield>now)continue;
   for(int i=0;i<4;i++){
    Vector3 delta=other.pos+Vector3.up*(.32f+.4f*i)-eye;
    float t=Vector3.Dot(dir,delta);
    if(t>0&&t<best&&(delta-dir*t).sqrMagnitude<.14f){best=t;target=other;}
   }
  }
  if(target==null)return;
  target.hp=Mathf.Max(0,target.hp-Arsenal593.Dano[p.weapon]);
  if(target.hp>0)return;
  p.kills++;target.revive=now+3;
  if(teams){if(p.team==1)blue++;else gold++;}
  if((teams?Math.Max(blue,gold):p.kills)>=30)phase=2;
 }
 void Send(object obj,IPEndPoint dst){
  var data=Encoding.UTF8.GetBytes(JsonUtility.ToJson(obj));udp.Send(data,data.Length,dst);
 }
 readonly Dictionary<string,IPEndPoint> ends=new Dictionary<string,IPEndPoint>();
 void Read(){
  for(int i=0;i<40&&udp.Available>0;i++){
   IPEndPoint src=null;byte[] bytes=udp.Receive(ref src);
   if(bytes.Length>1200||bytes.Length<3)continue;
   try{
    if(host!=null){
     if(src.Equals(host))RecibirEstado(bytes);
    }else{
     var json=Encoding.UTF8.GetString(bytes);
     if(json=="593?3"){
      if(phase==0&&peers.Count<8){
       var reply=Encoding.UTF8.GetBytes("593!3");udp.Send(reply,reply.Length,src);
      }
      continue;
     }
     if(json=="593-3"){peers.Remove(src.ToString());ends.Remove(src.ToString());continue;}
     if(json[0]!='{'||json[json.Length-1]!='}')continue;
     var m=JsonUtility.FromJson<Msg>(json);
     if(m==null||m.outfit<0||m.outfit>=46656||m.outfit/7776!=m.look||m.tag!="593v3"||!Arsenal593.Valido(m.weapon,m.finish)||string.IsNullOrEmpty(m.nick)||m.nick.Length>12||m.look<0||m.look>=6)continue;
     var key=src.ToString();
     if(!peers.TryGetValue(key,out var p)){
      if(phase!=0||peers.Count>=8)continue;
      peers[key]=p=new Peer{id=++serial,weapon=m.weapon,finish=m.finish,nick=Limpiar(m.nick),look=m.look,outfit=m.outfit};ends[key]=src;
     }
     Accept(p,m);
    }
   }catch(ArgumentException){}catch(System.IO.IOException){}
  }
 }
 void Tick(){
  var m=new Msg{weapon=weapon,finish=finish,outfit=RopaLocal(),nick=nick,seq=++seq,look=look,epoch=epoch,pos=cc.transform.position,yaw=yaw,pitch=pitch,fire=pendingShot};pendingShot=false;
  if(host!=null){Send(m,host);return;}
  if(phase==1)foreach(var player in peers.Values)if(player.hp<=0&&now>=player.revive)Respawn(player);
  Accept(me,m);
  foreach(var key in peers.Keys.Where(k=>k!="yo"&&now-peers[k].last>12).ToArray()){peers.Remove(key);ends.Remove(key);}
  if(phase==1&&(now>=end||peers.Count<2||(teams&&(!peers.Values.Any(p=>p.team==1)||!peers.Values.Any(p=>p.team==2)))))phase=2;
  seconds=Mathf.Max(0,Mathf.CeilToInt(end-now));
  list=peers.Values.OrderByDescending(p=>p.kills).ToArray();
  foreach(var kv in peers)if(kv.Key!="yo")EnviarEstado(kv.Value.id,ends[kv.Key]);
 }
 void View(){
  if(phase!=1&&bodies.Count==0&&!cc.enabled)return;
  if(phase!=1||bodies.Count!=list.Length-1){
   foreach(var id in bodies.Keys.Where(id=>phase!=1||!list.Any(p=>p.id==id)).ToArray()){Destroy(bodies[id]);bodies.Remove(id);}
  }
  if(phase!=1){if(cc.enabled){FinVista();fx.Clear();ResetFPS();}return;}
  if(!self){cam.fieldOfView=64;self=Avatar593.Crear(me.look,me.pos);self.Aplicar(me.outfit);Armar(self,me);self.gameObject.SetActive(false);}
  if(epoch!=me.epoch||(host!=null&&cc.enabled&&(cc.transform.position-me.pos).sqrMagnitude>16)){
   epoch=me.epoch;cc.enabled=false;cc.transform.position=me.pos;cc.enabled=true;yaw=me.yaw;pitch=vy=0;
  }
  foreach(var p in list)if(p.id!=me.id){
   if(!bodies.TryGetValue(p.id,out var body)){
    var modelo=Avatar593.Crear(p.look,p.pos);
    modelo.Aplicar(p.outfit);Armar(modelo,p);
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
  Efectos();
  if(me.hp<=0){self.gameObject.SetActive(false);pendingShot=false;return;}
  if(esperarSoltar&&Input.touchCount==0&&!Input.GetMouseButton(0))esperarSoltar=false;
  if(ajustes||esperarSoltar){walk=Vector2.zero;pendingShot=false;}
  else if(!Application.isMobilePlatform){
   Cursor.lockState=CursorLockMode.Locked;
   walk=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
   Girar(new Vector2(Input.GetAxis("Mouse X"),Input.GetAxis("Mouse Y")),2);fire=Input.GetMouseButton(0);
   if(cc.isGrounded&&Input.GetKeyDown(KeyCode.Space))vy=5;
   if(Input.GetKeyDown(KeyCode.V))CambiarVista();
  }else Tactil();
  yaw=Mathf.Repeat(yaw,360);
  pitch=Mathf.Clamp(pitch,-80,80);
  var w=Vector2.ClampMagnitude(walk,1);
  if(cc.transform.position.y< -2f){pendingShot=false;return;}
  vy=cc.isGrounded&&vy<=0?-2:vy-19*Time.deltaTime;
  cc.Move((Quaternion.Euler(0,yaw,0)*new Vector3(w.x*5,vy,w.y*5))*Time.deltaTime);
  pendingShot|=fire;
  var aim=Quaternion.Euler(pitch,yaw,0);
  var eye=cc.transform.position+Vector3.up*1.55f;
  var offset=aim*new Vector3(.47f,.32f,-2.45f);
  int alcance=Arsenal593.Alcance[me.weapon];
  var intended=eye+aim*Vector3.forward*alcance;
  if(third&&Physics.Raycast(eye,aim*Vector3.forward,out var point,alcance,1))intended=point.point;
  if(third&&Physics.SphereCast(eye,.16f,offset.normalized,out var wall,offset.magnitude,1))
   offset=offset.normalized*Mathf.Max(0,wall.distance-.05f);
  bool visible=third&&offset.sqrMagnitude>.52f;
  if(self.gameObject.activeSelf!=visible)self.gameObject.SetActive(visible);
  self.transform.SetPositionAndRotation(cc.transform.position,Quaternion.Euler(0,yaw,0));
  if(visible)cam.transform.SetPositionAndRotation(eye+offset,Quaternion.LookRotation(intended-eye-offset));
  else cam.transform.SetPositionAndRotation(eye,aim);
  VistaArma(!visible,w.magnitude);
 }
 void Update(){
  now=Time.unscaledTime;
  if(ajustes&&Input.GetKeyDown(KeyCode.Escape)){PanelMira(false);return;}
  if(phase==1&&Input.GetKeyDown(KeyCode.F2))PanelMira(!ajustes);
  if(udp==null){BuscarRespuesta();if(!closet)Portada();return;}
  if(Input.GetKeyDown(KeyCode.Escape)){Close("");return;}
  try{
   Read();if(host!=null&&now-lastFrame>(me==null?6:12)){Close("Revisa la IP, la WiFi y la versión del juego.");return;}
   if(now>=next){Tick();next=Mathf.Max(next+.05f,now+.001f);}
   if(phase!=1)Portada();else if(modelo||expositor)OcultarModelo();
   if(me!=null){View();if(phase==1)Move();}
  }catch(SocketException e){Close(e.Message);}
 }
}
