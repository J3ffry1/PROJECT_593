using UnityEngine;
using System.Collections.Generic;

// Armas originales de piezas modulares, materiales compartidos por acabado.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class Arsenal593 {
 public static readonly string[] Nombres={"Cóndor","Colibrí","Volcán"};
 public static readonly int[] Dano={25,17,50};
 public static readonly float[] Intervalo={.18f,.105f,.48f};
 public static readonly string[] Acabados={"Sol","Pacífico","Coral","Jade","Niebla"};
 static readonly Color32[] colores={new Color32(255,181,44,255),new Color32(59,158,255,255),
  new Color32(243,71,67,255),new Color32(31,226,168,255),new Color32(221,229,234,255)};
 static readonly Material[] metales=new Material[8];
 public static bool Valido(int w,int f)=>w>=0&&w<Nombres.Length&&f>=0&&f<Acabados.Length;
 static Material Tono(int i){
  if(!metales[i]){
   var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));
   m.color=i==5?new Color(.11f,.15f,.21f):i==6?new Color(.28f,.32f,.37f):i==7?new Color(3,1.8f,.45f):(Color)colores[i];
   m.SetFloat("_Smoothness",.39f);m.SetFloat("_Metallic",.36f);metales[i]=m;
  }
  return metales[i];
 }
 public static Transform Crear(Transform parent,int w,int f){
  var root=new GameObject(Nombres[w]).transform;root.SetParent(parent,false);
  Transform Pieza(string nombre,float y,float z,float ancho,float alto,float largo,int tono,float giro=0){
   var obj=GameObject.CreatePrimitive(PrimitiveType.Cube);
   obj.name=nombre;obj.layer=2;
   var col=obj.GetComponent<BoxCollider>();col.enabled=false;Object.Destroy(col);
   var t=obj.transform;t.SetParent(root,false);t.localPosition=new Vector3(0,y,z);
   t.localScale=new Vector3(ancho,alto,largo);t.localRotation=Quaternion.Euler(giro,0,0);
   var r=obj.GetComponent<MeshRenderer>();r.sharedMaterial=Tono(tono);r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
   return t;
  }
  float largo=w==2?.58f:w==0?.41f:.28f;
  Pieza("Cuerpo",0,0,.077f,.094f,.34f,5);
  Pieza("Corredera",.035f,.037f,.082f,.04f,.295f,f);
  Pieza("Empuñadura",-.096f,-.066f,.056f,.15f,.068f,6,17);
  Pieza("Cargador",-.095f,.092f,.059f,.135f,.085f,5,-11);
  Pieza("Guardamanos",0,.205f,.069f,.078f,.15f,f);
  Pieza("Cañón",.006f,largo*.5f+.11f,.034f,.035f,largo-.21f,6);
  Pieza("Boca",.006f,largo,.049f,.05f,.068f,5);
  if(w!=1)Pieza("Culata",-.014f,-.24f,.066f,.087f,.17f,6);
  Pieza("Mira",.077f,-.02f,.043f,w==2?.066f:.041f,w==2?.17f:.055f,5);
  Pieza("Alza",w==2?.09f:.08f,w==2?-.109f:-.05f,.021f,.015f,.008f,f);
  Pieza("Destello",.006f,largo+.07f,.085f,.088f,.14f,7).gameObject.SetActive(false);
  return root;
 }
}

public partial class Partida593 {
 int weapon,finish,prevHP=100;
 float hurtUntil,flashUntil,saveAt;
 Transform fps;
 readonly Dictionary<int,Transform> fx=new Dictionary<int,Transform>();
 readonly Dictionary<int,int> disparos=new Dictionary<int,int>();
 readonly Dictionary<int,float> luces=new Dictionary<int,float>();
 void CargarArsenal(){
  weapon=Mathf.Clamp(PlayerPrefs.GetInt("arma"),0,2);
  finish=Mathf.Clamp(PlayerPrefs.GetInt("color"+weapon),0,4);
  preferTeams=PlayerPrefs.GetInt("equipos")==1;
 }
 void GuardarPerfil(){
  PlayerPrefs.SetString("apodo",nick);PlayerPrefs.SetString("ip",ip);
  PlayerPrefs.SetInt("avatar593",look);PlayerPrefs.SetInt("arma",weapon);
  PlayerPrefs.SetInt("equipos",preferTeams?1:0);PlayerPrefs.SetInt("color"+weapon,finish);
  PlayerPrefs.Save();saveAt=0;
 }
 void OnApplicationPause(bool pause){if(pause&&nick!=null){GuardarPerfil();if(ajustes)GuardarMira();}}
 void Armar(Avatar593 avatar,Peer p){
  var gun=Arsenal593.Crear(avatar.transform,p.weapon,p.finish);
  gun.localPosition=new Vector3(.085f,1.28f,.385f);
  avatar.Arma=gun;fx[p.id]=gun.Find("Destello");disparos[p.id]=p.shots;luces[p.id]=0;
 }
 void ResetFPS(){
  if(fps)Destroy(fps.gameObject);fps=null;prevHP=100;flashUntil=hurtUntil=0;
  disparos.Clear();luces.Clear();
 }
 void VistaArma(bool visible,float speed){
  if(!fps)fps=Arsenal593.Crear(cam.transform,me.weapon,me.finish);
  if(fps.gameObject.activeSelf!=visible)fps.gameObject.SetActive(visible);
  if(!visible)return;
  float kick=Mathf.Clamp01((flashUntil-now)*14);
  fps.localPosition=new Vector3(.19f+speed*.012f*Mathf.Sin(now*8),-.185f+speed*.009f*Mathf.Cos(now*16),.45f-kick*.048f);
  fps.localRotation=Quaternion.Euler(-kick*6,-5,0);
  fps.Find("Destello").gameObject.SetActive(kick>0);
 }
 AudioClip pulso;
 void Sonido(Vector3 pos){
  if(!pulso){
   var ruido=new System.Random(593);float[] data=new float[4410];
   for(int i=0;i<data.Length;i++){
    float t=i/22050f;
    data[i]=(.63f*((float)ruido.NextDouble()*2-1)+.35f*Mathf.Sin(t*(960-2100*t)))*Mathf.Exp(-28*t);
   }
   pulso=AudioClip.Create("Pulso",data.Length,1,22050,false);pulso.SetData(data,0);
  }
  AudioSource.PlayClipAtPoint(pulso,pos,.68f);
 }
 void Efectos(){
  if(me.hp<prevHP)hurtUntil=now+.28f;prevHP=me.hp;
  foreach(var p in list){
   if(!fx.TryGetValue(p.id,out var luz)||!luz)continue;
   if(p.shots!=disparos[p.id]){
    disparos[p.id]=p.shots;luces[p.id]=now+.071f;
    if(p.id==me.id)flashUntil=luces[p.id];
    Sonido(p.id==me.id?cam.transform.position:luz.position);
   }
   bool on=now<luces[p.id];if(luz.gameObject.activeSelf!=on)luz.gameObject.SetActive(on);
  }
 }
}
