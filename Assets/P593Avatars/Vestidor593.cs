using UnityEngine;
using System;

public class Vestidor593:MonoBehaviour {
 readonly string[] titulos={"Cabello","Camiseta","Pantalón","Zapatos","Accesorios"};
 Avatar593 avatar;
 float giro;
 string mensaje="";
 int zoom=0, preset=0;
 Camera cam;
 Vector3 pos;
 Quaternion rot;
 float fov;
 public Action<int> Listo;
 public void Abrir(int id){
  cam=Camera.main;pos=cam.transform.position;rot=cam.transform.rotation;fov=cam.fieldOfView;
  Elegir(id);Ajustar();
 }
 void Elegir(int id){
  if(avatar)Destroy(avatar.gameObject);
  avatar=Avatar593.Crear(id,new Vector3(0,40,0));Cargar();
 }
 string Clave()=> "look593_"+avatar.Indice+"_"+preset;
 void Cargar(){
  int id=avatar.Indice;
  int v=PlayerPrefs.GetInt(Clave(),preset==0?PlayerPrefs.GetInt("outfit593_"+id,id*9331):id*9331);
  avatar.Aplicar(v);mensaje="";
 }
 void Ajustar(){
  float h=zoom==0?.96f:zoom==1?1.61f:zoom==2?1.2f:.47f;
  float d=zoom==0?3.55f:zoom==1?.94f:zoom==2?1.84f:2.32f;
  float x=-d*.14f;
  cam.fieldOfView=35;
  cam.transform.SetPositionAndRotation(new Vector3(x,40+h,d),Quaternion.Euler(0,180,0));
  avatar.transform.rotation=Quaternion.Euler(0,giro,0);
 }
 void Salir(bool guardar){
  int id=avatar.Indice;
  if(guardar){
   PlayerPrefs.SetInt("avatar593",id);PlayerPrefs.SetInt(Clave(),avatar.Codigo());
   PlayerPrefs.SetInt("outfit593_"+id,avatar.Codigo());PlayerPrefs.Save();
  }
  cam.transform.SetPositionAndRotation(pos,rot);cam.fieldOfView=fov;
  Destroy(avatar.gameObject);avatar=null;Listo?.Invoke(guardar?id:-1);Destroy(this);
 }
 void OnGUI(){
  if(!avatar)return;
  float s=Mathf.Min(Screen.width/940f,Screen.height/540f);
  GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-940*s)/2,(Screen.height-540*s)/2,0),Quaternion.identity,Vector3.one*s);
  var style=new GUIStyle(GUI.skin.button){fontSize=17};
  var label=new GUIStyle(GUI.skin.label){fontSize=21,fontStyle=FontStyle.Bold};
  GUI.color=new Color(.04f,.065f,.11f,.97f);GUI.DrawTexture(new Rect(510,0,440,540),Texture2D.whiteTexture);
  GUI.color=new Color(1,.78f,.16f);GUI.Label(new Rect(532,15,400,35),"593 STYLE    /    VESTIDOR",label);
  GUI.color=Color.white;
  if(GUI.Button(new Rect(531,55,380,44),"Personaje   ·   "+Avatar593.Nombres[avatar.Indice]+"   ›",style))Elegir((avatar.Indice+1)%6);
  for(int i=0;i<5;i++){
   int v=avatar.Piezas[i];string nombre=i==4&&(v==2||v==4)?"Sin accesorios":Avatar593.Nombres[v];
   if(GUI.Button(new Rect(531,106+i*46,380,41),titulos[i]+"   /   "+nombre+"   ›",style)){
    mensaje=avatar.Cambiar(i,(v+1)%6)?"":"Revisá el FBX";
    zoom=i==0?1:i==1?2:i==4?0:3;
   }
  }
  if(GUI.Button(new Rect(531,339,183,41),"Conjunto "+(preset+1)+" / 10   ›",style)){preset=(preset+1)%10;Cargar();}
  if(GUI.Button(new Rect(724,339,187,41),"Restaurar",style))avatar.Aplicar(avatar.Indice*9331);
  if(GUI.Button(new Rect(531,388,183,43),"Aleatorio",style))avatar.Aplicar(avatar.Indice*7776+UnityEngine.Random.Range(0,7776));
  if(GUI.Button(new Rect(724,388,187,43),zoom==0?"Ver rostro":"Cuerpo entero",style))zoom=zoom==0?1:0;
  if(GUI.Button(new Rect(531,443,145,51),"Cancelar",style)){Salir(false);return;}
  GUI.backgroundColor=new Color(1,.8f,.15f);
  if(GUI.Button(new Rect(686,443,225,51),"Guardar y volver",style)){Salir(true);return;}
  GUI.Label(new Rect(531,497,408,40),mensaje,label);
  giro=GUI.HorizontalSlider(new Rect(72,498,360,32),giro,-180,180);Ajustar();
 }
}
