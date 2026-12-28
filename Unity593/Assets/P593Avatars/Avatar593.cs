using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// La raíz queda a la altura de los pies. Girar la raíz para orientar al jugador.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public class Avatar593 : MonoBehaviour {
 public static readonly string[] Nombres={"Jeffry","Chepo","Enano","Dereck","Jaden","Geraldine"};
 public static readonly string[] Slots={"Hair","Top","Pants","Shoes","Extra"};
 static readonly Dictionary<string,Material> paleta=new Dictionary<string,Material>();
 readonly Dictionary<string,Transform> huesos=new Dictionary<string,Transform>();
 readonly Dictionary<string,SkinnedMeshRenderer> ropa=new Dictionary<string,SkinnedMeshRenderer>();
 readonly List<Transform> articulaciones=new List<Transform>();
 readonly List<Quaternion> reposo=new List<Quaternion>();
 public Transform Arma;
 GameObject modelo;
 public int Indice {get;private set;}
 public int[] Piezas {get;private set;}
 Vector3 anterior;
 float fase,amplitud;
 static GameObject Recurso(int n)=>Resources.Load<GameObject>("Elenco/"+Nombres[n]);
 public static Avatar593 Crear(int n,Vector3 pos){
  n=Mathf.Clamp(n,0,5);
  var obj=new GameObject("P593_"+Nombres[n]);
  obj.transform.position=pos;
  var a=obj.AddComponent<Avatar593>();
  a.Montar(n);
  return a;
 }
 static Material Colorizar(Material m){
  if(!m || m.name.Length<7 || "MTR".IndexOf(m.name[0])<0)return m;
  string k=m.name.Substring(1,6);
  if(!ColorUtility.TryParseHtmlString("#"+k,out var c))return m;
  string key=m.name.Substring(0,7);
  if(!paleta.TryGetValue(key,out Material resultado)||!resultado){
   var shader=Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard");
   if(!shader)return m;
   resultado=new Material(shader){color=c,name="593_"+key};
   if(key[0]=='R'||key[0]=='T'){
    bool cara=key[0]=='R';
    var tex=Resources.Load<Texture2D>(cara?"Elenco/Retratos":"Elenco/Algodon");
    if(tex)resultado.mainTexture=tex;
    if(resultado.HasProperty("_Smoothness"))resultado.SetFloat("_Smoothness",cara ? .29f : .17f);
   }else if(k=="111c2b"||k=="ffc334"||k=="b4c5d8"){
    if(resultado.HasProperty("_Metallic"))resultado.SetFloat("_Metallic",.58f);
    if(resultado.HasProperty("_Smoothness"))resultado.SetFloat("_Smoothness",.73f);
   }
   paleta[key]=resultado;
  }
  return resultado;
 }
 static SkinnedMeshRenderer Pieza(GameObject obj,string slot){
  return obj.GetComponentsInChildren<SkinnedMeshRenderer>(true).FirstOrDefault(r=>r.name.StartsWith(slot,StringComparison.Ordinal));
 }
 void Montar(int n){
  Indice=n;Piezas=Enumerable.Repeat(n,Slots.Length).ToArray();
  anterior=transform.position;
  var original=Recurso(n);
  if(!original){Debug.LogError("Falta Elenco/"+Nombres[n]);return;}
  modelo=Instantiate(original,transform,false);
  foreach(var anim in modelo.GetComponentsInChildren<Animator>())anim.enabled=false;
  foreach(var t in modelo.GetComponentsInChildren<Transform>(true))huesos[t.name]=t;
  foreach(string key in antebrazos)if(huesos.TryGetValue(key,out var t))baseArm[key]=t.localRotation;
  // Comprobar el eje frontal importado a partir del desplazamiento de la rodilla.
  if(huesos.TryGetValue("LowerLegL",out var rodilla)&&huesos.TryGetValue("FootL",out var pie)&&
     Vector3.Dot(rodilla.position-pie.position,transform.forward)<0)modelo.transform.Rotate(0,180,0,Space.World);
  foreach(var r in modelo.GetComponentsInChildren<SkinnedMeshRenderer>()){
   r.sharedMaterials=r.sharedMaterials.Select(Colorizar).ToArray();
   r.updateWhenOffscreen=true;
   foreach(string clave in Slots)if(r.name.StartsWith(clave,StringComparison.Ordinal))ropa[clave]=r;
  }
  foreach(string clave in new[]{"UpperLegL","UpperLegR","UpperArmL","UpperArmR","LowerLegL","LowerLegR"}){
   if(!huesos.TryGetValue(clave,out var t))continue;
   articulaciones.Add(t);reposo.Add(t.localRotation);
  }
 }
 public bool Cambiar(int slot,int n){
  if(!modelo||slot<0||slot>=Slots.Length||n<0||n>=6)return false;
  string clave=Slots[slot];
  var origen=Recurso(n);if(!origen)return false;
  var src=Pieza(origen,clave);
  ropa.TryGetValue(clave,out var dst);
  if(!src){
   if(clave!="Extra")return false;
   if(dst)dst.enabled=false;
   Piezas[slot]=n;return true;
  }
  if(src.bones.Any(t=>!t||!huesos.ContainsKey(t.name)))return false;
  if(!dst){
   var pieza=new GameObject(clave);
   pieza.transform.SetParent(modelo.transform,false);
   dst=pieza.AddComponent<SkinnedMeshRenderer>();ropa[clave]=dst;
  }
  dst.transform.localPosition=src.transform.localPosition;
  dst.transform.localRotation=src.transform.localRotation;
  dst.transform.localScale=src.transform.localScale;
  dst.sharedMesh=src.sharedMesh;
  dst.bones=src.bones.Select(t=>huesos[t.name]).ToArray();
  dst.rootBone=src.rootBone&&huesos.TryGetValue(src.rootBone.name,out var raiz)?raiz:huesos["Hips"];
  dst.sharedMaterials=src.sharedMaterials.Select(Colorizar).ToArray();
  dst.localBounds=src.localBounds;dst.updateWhenOffscreen=true;dst.enabled=true;
  Piezas[slot]=n;return true;
 }
 public int Codigo(){
  int valor=Indice;
  foreach(int p in Piezas)valor=valor*6+p;
  return valor;
 }
 public void Aplicar(int codigo){
  if(codigo<0||codigo>=46656||codigo/7776!=Indice)return;
  for(int i=4;i>=0;i--){int valor=codigo%6;codigo/=6;if(valor!=Piezas[i])Cambiar(i,valor);}
 }
 void OnEnable(){anterior=transform.position;}
 // Dos segmentos articulados. Recalcula desde la pose de reposo para evitar deriva.
 void Apuntar(string lado,Vector3 agarre){
  if(!huesos.TryGetValue("UpperArm"+lado,out var hombro)||
     !huesos.TryGetValue("LowerArm"+lado,out var codo)||
     !huesos.TryGetValue("Hand"+lado,out var mano))return;
  var destino=Arma.TransformPoint(agarre);
  var hacia=destino-hombro.position;
  var eje=hacia.normalized;
  float a=Vector3.Distance(hombro.position,codo.position),b=Vector3.Distance(codo.position,mano.position);
  float d=Mathf.Clamp(hacia.magnitude,.02f,a+b);
  float x=(a*a-b*b+d*d)/(2*d);
  var abajo=Vector3.ProjectOnPlane(-transform.up,eje).normalized;
  var brazo=eje*x+abajo*Mathf.Sqrt(Mathf.Max(0,a*a-x*x));
  hombro.rotation=Quaternion.FromToRotation(codo.position-hombro.position,brazo)*hombro.rotation;
  codo.rotation=Quaternion.FromToRotation(mano.position-codo.position,destino-codo.position)*codo.rotation;
 }
 void LateUpdate(){
  var delta=transform.position-anterior;anterior=transform.position;delta.y=0;
  amplitud=Mathf.MoveTowards(amplitud,delta.sqrMagnitude>.00001f?1:0,Time.deltaTime*5);
  fase+=delta.magnitude*4.3f;
  float onda=Mathf.Sin(fase);
  for(int j=0;j<articulaciones.Count;j++){
   float f=j%2==0?onda:-onda;
   float grados=j<2?25*f:j<4?-17*f:Mathf.Max(0,-f)*32;
   var t=articulaciones[j];
   var eje=t.parent.InverseTransformDirection(transform.right);
   t.localRotation=Quaternion.AngleAxis(grados*amplitud,eje)*reposo[j];
  }
  float ritmo=Mathf.Sin(Time.time*2.6f)*.005f;
  modelo.transform.localPosition=new Vector3(0,ritmo+Mathf.Abs(onda)*amplitud*.024f,0);
  if(Arma){
   Arma.localPosition=new Vector3(.085f,1.28f+ritmo+Mathf.Abs(onda)*amplitud*.019f,.385f);
   foreach(string key in antebrazos)if(huesos.TryGetValue(key,out var t)&&baseArm.TryGetValue(key,out var q))t.localRotation=q;
   bool derecha=huesos.TryGetValue("UpperArmR",out var brazo)&&transform.InverseTransformPoint(brazo.position).x>0;
   Apuntar(derecha?"R":"L",new Vector3(.01f,-.088f,-.139f));
   Apuntar(derecha?"L":"R",new Vector3(-.036f,-.048f,.017f));
  }
 }
 readonly string[] antebrazos={"LowerArmL","LowerArmR"};
 readonly Dictionary<string,Quaternion> baseArm=new Dictionary<string,Quaternion>();
}

