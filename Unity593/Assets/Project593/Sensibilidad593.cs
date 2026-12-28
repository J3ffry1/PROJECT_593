using UnityEngine;

public partial class Partida593 {
 const int NormalX=200,NormalY=160;
 int sensibilidadX=NormalX,sensibilidadY=NormalY;
 int dedoVista=-1,dedoGatillo=-1;
 bool ajustes,esperarSoltar;
 static int Limite(int n)=>Mathf.Clamp(n,50,400);
 void CargarMira(){
  sensibilidadX=Limite(PlayerPrefs.GetInt("giro593X",NormalX));
  sensibilidadY=Limite(PlayerPrefs.GetInt("giro593Y",NormalY));
 }
 void GuardarMira(){
  PlayerPrefs.SetInt("giro593X",sensibilidadX);
  PlayerPrefs.SetInt("giro593Y",sensibilidadY);
  PlayerPrefs.Save();
 }
 void PanelMira(bool abrir){
  if(ajustes&&!abrir)GuardarMira();
  ajustes=abrir;esperarSoltar=!abrir;
  stick=dedoVista=dedoGatillo=-1;
  walk=Vector2.zero;fire=pendingShot=false;
  if(abrir)Cursor.lockState=CursorLockMode.None;
 }
 void Girar(Vector2 delta,float escala){
  yaw+=delta.x*escala*sensibilidadX*.01f;
  pitch-=delta.y*escala*sensibilidadY*.01f;
 }
 void Tactil(){
  if(Input.touchCount==0){stick=dedoVista=dedoGatillo=-1;walk=Vector2.zero;}
  for(int index=0;index<Input.touchCount;index++){
   var t=Input.GetTouch(index);
   int id=t.fingerId;
   bool fin=t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled;
   var v=t.position;
   if(t.phase==TouchPhase.Began){
    // Conserva la función del dedo aunque el gesto cruce otra zona.
    if(v.y>Screen.height*.86f)continue;
    if(v.x>Screen.width*.82f&&v.y>=Screen.height*.38f&&v.y<Screen.height*.55f){
     if(cc.isGrounded)vy=5;
    }else if(v.x<Screen.width*.42f&&stick<0){stick=id;origin=v;}
    else if(v.x>Screen.width*.81f&&v.y<Screen.height*.36f)dedoGatillo=id;
    else if(dedoVista<0)dedoVista=id;
   }
   if(id==stick){
    walk=fin?Vector2.zero:(v-origin)/(Screen.height*.14f);
    if(fin)stick=-1;
   }else if(id==dedoVista||id==dedoGatillo){
    if(t.phase==TouchPhase.Moved)Girar(t.deltaPosition,170f/Screen.width);
    if(id==dedoGatillo){if(fin)dedoGatillo=-1;else fire=true;}
    else if(fin)dedoVista=-1;
   }
  }
 }
 void Controles(float w){
  Caja(new Rect(0,0,w,540),new Color(.01f,.025f,.045f,.67f));
  float x=(w-540)*.5f;
  Caja(new Rect(x,45,540,450),tinta);
  Caja(new Rect(x,45,6,450),sol);
  x+=30;
  Texto(new Rect(x,62,480,40),"SENSIBILIDAD",27,sol,true);
  Texto(new Rect(x,104,480,30),"100 % equivale al giro original. Se aplica a FPS y TPS.",16,suave);
  void Eje(string titulo,float y,ref int valor){
   Texto(new Rect(x,y,260,33),titulo,18,Color.white,true);
   Texto(new Rect(x+302,y,174,33),valor+" %",20,sol,true,TextAnchor.MiddleRight);
   if(Boton(x,y+38,52,46,"−"))valor=Limite(valor-5);
   if(Boton(x+428,y+38,52,46,"+"))valor=Limite(valor+5);
   var area=new Rect(x+59,y+35,362,52);
   var ev=Event.current;
   int id=GUIUtility.GetControlID(FocusType.Passive);
   if(ev.type==EventType.MouseDown&&area.Contains(ev.mousePosition))GUIUtility.hotControl=id;
   if(GUIUtility.hotControl==id){
    if(ev.type==EventType.MouseDown||ev.type==EventType.MouseDrag){
     valor=Limite(50+5*Mathf.RoundToInt((ev.mousePosition.x-x-70)*70/340));ev.Use();
    }else if(ev.type==EventType.MouseUp){GUIUtility.hotControl=0;ev.Use();}
   }
   float largo=340*(valor-50)/350f;
   Caja(new Rect(x+70,y+57,340,8),panel);
   Caja(new Rect(x+70,y+57,largo,8),sol);
   Caja(new Rect(x+61+largo,y+46,18,30),Color.white);
  }
  Eje("Giro horizontal",148,ref sensibilidadX);
  Eje("Giro vertical",244,ref sensibilidadY);
  if(Boton(x,347,152,43,"ORIGINAL"))sensibilidadX=sensibilidadY=100;
  if(Boton(x+164,347,152,43,"RÁPIDA")){sensibilidadX=NormalX;sensibilidadY=NormalY;}
  if(Boton(x+328,347,152,43,"MUY RÁPIDA")){sensibilidadX=300;sensibilidadY=240;}
  if(Boton(x,410,480,50,phase==1?"GUARDAR Y SEGUIR":"GUARDAR Y VOLVER",true))PanelMira(false);
 }
}
