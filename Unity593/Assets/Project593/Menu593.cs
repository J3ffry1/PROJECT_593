using UnityEngine;
using System.Linq;

public partial class Partida593 {
 Avatar593 modelo;
 Transform expositor;
 bool arsenal;
 int lastKills;
 float killUntil;
 readonly Color tinta=new Color(.025f,.046f,.078f,.965f), panel=new Color(.095f,.14f,.19f), sol=new Color(1,.72f,.13f), suave=new Color(.68f,.78f,.84f);
 GUIStyle texto;
 void OcultarModelo(){
  if(modelo)Destroy(modelo.gameObject);
  if(expositor)Destroy(expositor.gameObject);
  expositor=null;modelo=null;cam.fieldOfView=64;
 }
 void Portada(){
  if(saveAt>0&&now>saveAt)GuardarPerfil();
  if(arsenal){
   if(!expositor){
    if(modelo)Destroy(modelo.gameObject);
    modelo=null;
    expositor=new GameObject("Expositor").transform;
    expositor.SetParent(cam.transform,false);
    var muestra=Arsenal593.Crear(expositor,weapon,finish);
    muestra.localPosition=new Vector3(0,.04f,-Arsenal593.Centro[weapon]);
   }
   cam.fieldOfView=42;
   cam.transform.SetPositionAndRotation(new Vector3(0,1.7f,2),Quaternion.Euler(-5,30+Mathf.Sin(now*.18f)*8,0));
   float ancho=Screen.width*540f/Screen.height;
   float distancia=Mathf.Max(1.68f,1.45f*540/(ancho-425)/.7677f);
   expositor.localPosition=new Vector3(.7677f*distancia*203/ancho,.018f*Mathf.Sin(now*2),distancia);
   expositor.localRotation=Quaternion.Euler(-6,74+Mathf.Sin(now*.8f)*26,-9);
   return;
  }
  if(expositor){Destroy(expositor.gameObject);expositor=null;}
  if(!modelo){
   modelo=Avatar593.Crear(look,new Vector3(0,.025f,4));
   modelo.Aplicar(RopaLocal());
   modelo.Arma=Arsenal593.Crear(modelo.transform,weapon,finish);
   modelo.Arma.localPosition=new Vector3(.085f,1.28f,.385f);
  }
  var foco=modelo.transform.position+Vector3.up*(1.02f);
  float angle=Mathf.Sin(now*.25f)*13+(18);
  var q=Quaternion.Euler(-4,angle,0);
  float target=43;
  cam.fieldOfView=Mathf.Lerp(cam.fieldOfView,target,1-Mathf.Exp(-5*Time.deltaTime));
  float dist=3.14f;
  var x=Mathf.Min(.235f,202f*Screen.height/(540*Screen.width));
  cam.transform.SetPositionAndRotation(foco-q*new Vector3(2*x*dist*cam.aspect*Mathf.Tan(cam.fieldOfView*.00872665f),0,dist),q);
  modelo.transform.rotation=Quaternion.Euler(0,180+Mathf.Sin(now*.4f)*4,0);
 }
 void Caja(Rect r,Color c){
  GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;
 }
 void Texto(Rect rect,string str,int size,Color color,bool bold=false,TextAnchor al=TextAnchor.MiddleLeft){
  texto.fontSize=size;texto.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;texto.alignment=al;
  texto.normal.textColor=color;GUI.Label(rect,str,texto);
 }
 bool Boton(float x,float y,float w,float h,string t,bool primary=false){
  var r=new Rect(x,y,w,h);
  bool over=r.Contains(Event.current.mousePosition);
  Caja(r,primary?(over?new Color(1,.81f,.29f):sol):(over?new Color(.17f,.24f,.3f):panel));
  Texto(r,t,17,primary?tinta:Color.white,true,TextAnchor.MiddleCenter);
  return GUI.Button(r,GUIContent.none,GUIStyle.none);
 }
 string Campo(float x,float y,float width,string valor,int max){
  Caja(new Rect(x,y,width,41),new Color(.04f,.08f,.115f));
  string v=GUI.TextField(new Rect(x+4,y+3,width-8,35),valor,max);
  if(v!=valor)saveAt=now+.7f;
  return v;
 }
 string Modo(bool equipo)=>equipo?"DUELO POR EQUIPOS":"TODOS CONTRA TODOS";
 void Equipar(){
  GuardarPerfil();OcultarModelo();
 }
 void Inventario(){
  Texto(new Rect(30,83,350,28),"ARSENAL   /   "+Arsenal593.Nombres.Length+" ARMAS GRATIS",16,suave,true);
  for(int i=0;i<Arsenal593.Nombres.Length;i++){
   if(Boton(30+(i%2)*177,119+(i/2)*52,167,45,Arsenal593.Nombres[i].ToUpperInvariant(),i==weapon)){
    weapon=i;finish=Mathf.Clamp(PlayerPrefs.GetInt("color"+i),0,Arsenal593.Acabados.Length-1);Equipar();
   }
  }
  Texto(new Rect(30,328,350,26),Arsenal593.Tipo[weapon].ToUpperInvariant()+"    /    "+Arsenal593.Alcance[weapon]+" m",16,sol,true);
  int cantidad=Arsenal593.Perdigones(weapon);
  string dano=(cantidad>1?cantidad+" × ":"")+Arsenal593.Dano[weapon];
  Texto(new Rect(30,354,352,27),dano+" de daño    ·    "+Arsenal593.Intervalo[weapon].ToString("0.###")+" s por disparo",16,Color.white);
  if(Boton(30,391,344,45,"ACABADO    /    "+Arsenal593.Acabados[finish]+"    >")){
   finish=(finish+1)%Arsenal593.Acabados.Length;Equipar();
  }
  if(Boton(30,457,344,50,"VOLVER",true))arsenal=false;
 }
 void Menu(){
  Texto(new Rect(30,78,330,28),"APODO",14,suave,true);
  nick=Campo(30,106,344,nick,12);
  if(Boton(30,158,168,47,"VESTIDOR")){AbrirEstilo();return;}
  if(Boton(206,158,168,47,"ARSENAL"))arsenal=true;
  if(Boton(30,218,344,44,Modo(preferTeams)+"   >")){preferTeams=!preferTeams;GuardarPerfil();}
  if(Boton(30,271,344,54,"CREAR SALA",true)){Open(true);return;}
  Texto(new Rect(30,344,350,24),"IP DEL ANFITRIÓN",14,suave,true);
  ip=Campo(30,374,213,ip,15);
  if(Boton(251,374,123,41,"BUSCAR"))Buscar();
  if(Boton(30,425,344,47,"UNIRME"))Open(false);
  Texto(new Rect(30,477,348,50),string.IsNullOrEmpty(info)?"WiFi local    /    De 2 a 8 jugadores":info,15,suave);
 }
 string Marcador()=>teams?"AZUL  "+blue+"    /    ORO  "+gold:"TODOS CONTRA TODOS";
 void Sala(){
  Texto(new Rect(30,78,344,30),me==null?"BUSCANDO ANFITRIÓN":phase==2?"RESULTADOS   /   "+Marcador():Modo(teams)+"    "+list.Length+"/8",15,sol,true);
  string detalle=host==null?"IP   "+local:(me==null?"Conectando a ":"Sala   ")+ip;
  if(phase==2&&list.Length>0){
   if(teams)detalle=blue==gold?"Empate":blue>gold?"Victoria del equipo azul":"Victoria del equipo oro";
   else detalle=list.Length>1&&list[0].kills==list[1].kills?"Empate":"Ganador   /   "+list[0].nick;
  }
  Texto(new Rect(30,108,344,50),detalle,16,suave);
  for(int i=0;i<list.Length;i++){
   var p=list[i];int y=164+30*i;
   if(i%2==0)Caja(new Rect(30,y,344,30),panel);
   string id=phase==2&&teams?(p.team==1?"AZUL":"ORO"):(i+1).ToString("00");
   Texto(new Rect(39,y,315,30),id+"     "+p.nick+(p==me?"  (tú)":""),16,p==me?sol:Color.white,true);
   Texto(new Rect(287,y,78,30),p.kills+" bajas",14,suave,false,TextAnchor.MiddleRight);
  }
  if(host==null&&list.Length>=2){
   if(Boton(30,410,344,46,phase==2?"REVANCHA":"INICIAR",true))Begin();
  }else Texto(new Rect(30,410,344,46),host==null?"Falta otro jugador…":"Esperando al anfitrión…",16,suave);
  if(phase==2&&host==null&&Boton(30,465,198,47,"REABRIR SALA"))phase=0;
  if(Boton(phase==2&&host==null?237:30,465,phase==2&&host==null?137:344,47,"SALIR"))Close("");
 }
 void HUD(float w,float scale){
  if(hurtUntil>now)Caja(new Rect(0,0,w,540),new Color(.86f,.05f,0,(hurtUntil-now)*.75f));
  Caja(new Rect(14,12,330,60),tinta);
  Texto(new Rect(25,15,320,26),$"VIDA {me.hp}      BAJAS {me.kills}     {seconds/60}:{seconds%60:00}",18,Color.white,true);
  Texto(new Rect(25,41,318,26),teams?(me.team==1?"ERES AZUL     ":"ERES ORO     ")+Marcador():Arsenal593.Nombres[weapon]+"     /     META 30",15,sol,true);
  Caja(new Rect(14,69,3.3f*me.hp,4),sol);
  if(teams)foreach(var p in list){
   if(p.id==me.id||p.team!=me.team||p.hp<=0)continue;
   var head=p.pos+Vector3.up*2;
   var v=cam.WorldToScreenPoint(head);
   if(v.z>0&&!Physics.Linecast(cam.transform.position,head,1))
    Texto(new Rect(v.x/scale-85,508-v.y/scale,170,32),p.nick,16,me.team==1?Color.cyan:sol,true,TextAnchor.MiddleCenter);
  }
  if(me.hp>0){
   float gap=flashUntil>now?10:5;
   for(int i=-1;i<=1;i+=2){
    Caja(new Rect(w*.5f+i*(gap+4)-4,269,8,2),Color.white);
    Caja(new Rect(w*.5f-1,270+i*(gap+4)-4,2,8),Color.white);
   }
  }else Texto(new Rect(0,242,w,48),"REAPARECIENDO…",24,sol,true,TextAnchor.MiddleCenter);
  if(me.kills>lastKills)killUntil=now+1.3f;lastKills=me.kills;
  if(now<killUntil)Texto(new Rect(0,306,w,30),"+1   BAJA",18,sol,true,TextAnchor.MiddleCenter);
  if(Application.isMobilePlatform&&Boton(w-341,12,107,46,"AJUSTES")){PanelMira(true);return;}
  if(!Application.isMobilePlatform)return;
  if(Boton(w-225,12,100,46,third?"A FPS":"A TPS"))CambiarVista();
  if(Boton(w-116,12,102,46,"SALIR")){Close("");return;}
  void Control(Rect r,string title){
   Caja(r,new Color(.02f,.05f,.08f,.52f));Texto(r,title,17,Color.white,true,TextAnchor.MiddleCenter);
  }
  Control(new Rect(w*.82f,243,w*.18f-12,92),"SALTAR");
  Control(new Rect(w*.81f,346,w*.19f-12,182),"DISPARAR");
  Vector2 point=stick<0?new Vector2(105,423):new Vector2(origin.x/scale,540-origin.y/scale);
  Vector2 delta=Vector2.ClampMagnitude(walk,1)*43;
  Control(new Rect(point.x-65,point.y-65,130,130),stick<0?"MOVER":"");
  if(stick>=0)Caja(new Rect(point.x+delta.x-19,point.y-delta.y-19,38,38),sol);
 }
 void OnGUI(){
  if(closet)return;
  if(texto==null)texto=new GUIStyle(GUI.skin.label){richText=false,wordWrap=true};
  GUI.skin.textField.fontSize=20;
  float scale=Screen.height/540f,w=Screen.width/scale;
  GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
  if(ajustes){Controles(w);return;}
  if(phase==1&&me!=null){HUD(w,scale);return;}
  Caja(new Rect(0,0,406,540),tinta);
  Caja(new Rect(0,0,6,540),sol);
  Texto(new Rect(28,9,213,65),"PROJECT",38,Color.white,true);
  Texto(new Rect(242,9,135,65),"593",45,sol,true);
  Caja(new Rect(30,72,344,2),panel);
  Caja(new Rect(w-241,453,241,66),tinta);
  Texto(new Rect(w-223,458,220,28),"LA CUADRA   /   "+names[look],16,sol,true);
  Texto(new Rect(w-223,485,216,27),Arsenal593.Nombres[weapon]+"   ·   "+Arsenal593.Acabados[finish],15,Color.white);
  lastKills=0;killUntil=0;
  if(udp==null&&!arsenal&&Boton(w-198,20,178,48,"SENSIBILIDAD")){PanelMira(true);return;}
  if(udp!=null)Sala();else if(arsenal)Inventario();else Menu();
 }
}
