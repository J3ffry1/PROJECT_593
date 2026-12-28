using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine.SceneManagement;
using System.Linq;
using System.IO;

public static class Compilar593 {
 [MenuItem("Project 593/1 - Verificar recursos")]
 public static void Verificar(){
  var mapa=Resources.Load<GameObject>("Cuadra");
  if(!mapa||mapa.GetComponentsInChildren<MeshRenderer>(true).Count(r=>r.name.StartsWith("COL_"))!=28)
   throw new System.Exception("Cuadra.fbx: se esperaban 28 mallas para colisiones.");
  foreach(string nombre in Avatar593.Nombres){
   var modelo=Resources.Load<GameObject>("Elenco/"+nombre);
   if(!modelo)throw new System.Exception("Falta el modelo de "+nombre);
   var piezas=modelo.GetComponentsInChildren<SkinnedMeshRenderer>(true);
   foreach(string key in new[]{"Face","Hair","Top","Pants","Hands","Shoes"}){
    var r=piezas.FirstOrDefault(p=>p.name.StartsWith(key));
    if(!r||!r.sharedMesh||r.bones.Length==0||r.bones.Any(t=>!t))
     throw new System.Exception(nombre+" / "+key+": revisar Rig Generic sin Optimize Game Objects");
   }
  }
  Debug.Log("PROJECT 593: seis personajes, prendas requeridas y 28 mallas de colisión detectadas.");
 }
 [MenuItem("Project 593/3 - Compilar APK de prueba")]
 public static void Android(){
  Verificar();
  if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android)
   throw new System.Exception("Activá primero Android en Build Profiles.");
  var sc=SceneManager.GetActiveScene();
  if(sc.isDirty||string.IsNullOrEmpty(sc.path)||!sc.GetRootGameObjects().Any(obj=>obj.GetComponent<Partida593>()!=null))
   throw new System.Exception("Abrí y guardá la escena creada con Project 593.");
  Directory.CreateDirectory("Builds/Android");
  string path="Builds/Android/Project593-"+System.DateTime.Now.ToString("yyyyMMdd-HHmmss")+".apk";
  bool bundle=EditorUserBuildSettings.buildAppBundle;
  bool red=PlayerSettings.Android.forceInternetPermission;
  try{
   EditorUserBuildSettings.buildAppBundle=false;
   PlayerSettings.Android.forceInternetPermission=true;
   var result=BuildPipeline.BuildPlayer(new[]{sc.path},path,BuildTarget.Android,BuildOptions.Development);
   if(result.summary.result!=BuildResult.Succeeded||!File.Exists(path))throw new System.Exception("Revisá los errores del registro de compilación.");
   Debug.Log("APK generada: "+Path.GetFullPath(path));
  }finally{
   EditorUserBuildSettings.buildAppBundle=bundle;
   PlayerSettings.Android.forceInternetPermission=red;
  }
 }
}
