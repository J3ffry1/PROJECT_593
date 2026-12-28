using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
public static class Crear593 {
 [MenuItem("Project 593/2 - Crear La Cuadra")]
 public static void Crear(){
  if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
  var model=Resources.Load<GameObject>("Cuadra");
  if(!model) {Debug.LogError("Falta Resources/Cuadra.fbx");return;}
  var scene=EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
  var map=Object.Instantiate(model);map.name="La Cuadra";
  var mat=new System.Collections.Generic.Dictionary<string,Material>();
  var shader=Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
  var bounds=new Bounds();
  foreach(var r in map.GetComponentsInChildren<MeshRenderer>()){
   string code=r.name.Substring(r.name.Length-6);
   if(!mat.ContainsKey(code)){
    ColorUtility.TryParseHtmlString("#"+code,out var c);
    string file="Assets/Project593/M_"+code+".mat";
    var m=AssetDatabase.LoadAssetAtPath<Material>(file);
    if(!m){m=new Material(shader);m.color=c;AssetDatabase.CreateAsset(m,file);}
    mat.Add(code,m);
   }
   r.sharedMaterial=mat[code];
   if(r.name.StartsWith("COL_")) r.gameObject.AddComponent<MeshCollider>();
   bounds.Encapsulate(r.bounds);
  }
  map.transform.localScale*=38.28f/bounds.size.x;
  foreach(var r in map.GetComponentsInChildren<MeshRenderer>())
   if(r.name.StartsWith("COL_Taxi") && r.bounds.center.z>0){map.transform.Rotate(0,180,0,Space.World);break;}
  var cam=Camera.main;
  cam.transform.position=new Vector3(4,22,-29);cam.transform.LookAt(Vector3.zero);
  cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.45f,.55f,.64f);
  cam.nearClipPlane=.05f;cam.farClipPlane=100;
  RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
  RenderSettings.ambientLight=new Color(.68f,.72f,.8f);
  new GameObject("PROJECT 593").AddComponent<Partida593>();
  string path=AssetDatabase.GenerateUniqueAssetPath("Assets/Project593/LaCuadra.unity");
  EditorSceneManager.SaveScene(scene,path);
  AssetDatabase.SaveAssets();
  Debug.Log("Escena creada. Pulsa Play. Para Android agrega solo esta escena al perfil de compilación.");
 }
}
