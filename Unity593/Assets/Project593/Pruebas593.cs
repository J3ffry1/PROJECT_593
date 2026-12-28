#if UNITY_EDITOR
using UnityEngine;
using System;
using System.Net;
using System.Net.Sockets;
using System.Linq;
using System.Collections.Generic;

public partial class Partida593 {
 // Solo en el editor. No crea personajes autónomos ni se incluye en Android.
 public static void VerificarLAN(){
  var nodos=new List<Partida593>();
  void Exigir(bool ok,string motivo){if(!ok)throw new InvalidOperationException("PRUEBA 593: "+motivo);}
  Partida593 Nodo(){
   var n=new GameObject("Prueba593").AddComponent<Partida593>();nodos.Add(n);
   n.udp=new UdpClient(new IPEndPoint(IPAddress.Loopback,0));n.now=1;
   n.cc=n.gameObject.AddComponent<CharacterController>();n.cc.enabled=false;
   return n;
  }
  void Leer(Partida593 n){
   Exigir(n.udp.Client.Poll(800000,SelectMode.SelectRead),"sin datagrama");
   n.Read();
  }
  try{
   var h=Nodo();h.nick="Local";h.peers.Add("yo",h.me=new Peer{id=1,nick=h.nick});h.serial=1;
   h.Girar(new Vector2(100,100),.17f);
   Exigir(Mathf.Approximately(h.yaw,34)&&Mathf.Approximately(h.pitch,-27.2f),"giro rápido por defecto");
   h.sensibilidadX=Limite(999);h.sensibilidadY=Limite(1);h.yaw=h.pitch=0;
   h.Girar(new Vector2(100,100),.17f);
   Exigir(Mathf.Approximately(h.yaw,68)&&Mathf.Approximately(h.pitch,-8.5f),"límites independientes de giro");
   h.yaw=h.pitch=0;
   h.Begin();Exigir(h.phase==0,"inicio sin dos jugadores");
   for(int j=1;j<=8;j++){
    var c=Nodo();c.host=(IPEndPoint)h.udp.Client.LocalEndPoint;
    c.Send(new Msg{seq=1,look=j%6,outfit=j%6*9331,nick="Prueba "+j,weapon=j%Arsenal593.Nombres.Length,finish=j%5},c.host);
    Leer(h);
    Exigir(h.peers.Count==Math.Min(j+1,8),"límite de sala");
   }
   h.Tick();
   for(int j=1;j<=7;j++){
    var c=nodos[j];Leer(c);
    Exigir(c.list.Length==8&&c.me.id==j+1&&c.me.weapon==j%Arsenal593.Nombres.Length&&c.me.finish==j%5&&c.me.outfit==j%6*9331,"estado de sala");
   }
   h.teams=true;h.Begin();h.Tick();Leer(nodos[1]);
   Exigir(nodos[1].teams&&nodos[1].phase==1&&h.list.Count(q=>q.team==1)==4,"inicio 4 contra 4");
   Physics.SyncTransforms();
   foreach(var punto in h.spawn){
    Exigir(Physics.Raycast(punto+Vector3.up*.5f,Vector3.down,out var suelo,1,1)&&Math.Abs(suelo.point.y-punto.y)<.35f,"suelo "+punto);
   }
   Debug.Log("PRUEBA 593 OK: ocho suelos y ocho conexiones UDP, límite, aspectos, armas y equipos");
   var rival=h.peers.Values.Single(q=>q.id==2);
   var aliado=h.peers.Values.Single(q=>q.id==3);
   foreach(var p in h.peers.Values)p.pos=new Vector3(8,12,0);
   h.me.pos=Vector3.up*12;aliado.pos=h.me.pos+Vector3.forward*2;rival.pos=h.me.pos+Vector3.forward*4;
   h.now=3;
   void Tiro(){
    h.Accept(h.me,new Msg{seq=++h.seq,epoch=h.me.epoch,pos=h.me.pos,fire=true});
   }
   Tiro();Tiro();Exigir(aliado.hp==100&&rival.hp==75,"fuego amigo o cadencia");
   for(int k=0;k<3;k++){h.now+=.2f;Tiro();}
   Exigir(rival.hp==0&&h.blue==1&&h.me.kills==1,"baja y punto");
   h.now+=2.9f;h.Tick();Exigir(rival.hp==0,"reaparición temprana");
   h.now+=.2f;h.Tick();Exigir(rival.hp==100&&rival.epoch==2,"reaparición");
   h.teams=false;h.Begin();
   Exigir(h.blue==0&&h.me.kills==0&&h.me.team==0,"reinicio todos contra todos");
   h.now+=2;h.me.pos=Vector3.up*12;aliado.pos=h.me.pos+Vector3.forward*2;
   h.me.weapon=2;h.me.kills=29;Tiro();h.now+=.5f;Tiro();
   Exigir(h.phase==2&&h.me.kills==30,"fin de partida");
   h.Begin();Exigir(h.phase==1&&h.me.kills==0,"revancha");
   Exigir(!Arsenal593.Valido(8,0)&&!Arsenal593.Valido(-1,0),"rechazo de arma inválida");
   for(int w=0;w<8;w++){
    foreach(var p in h.peers.Values){p.pos=new Vector3(8,12,0);p.shield=0;p.hp=100;}
    h.me.pos=Vector3.up*12;h.me.weapon=w;h.me.cool=0;
    rival.pos=h.me.pos+Vector3.forward*2;
    Tiro();
    int esperado=Mathf.Max(0,100-Arsenal593.Dano[w]*Arsenal593.Perdigones(w));
    Exigir(rival.hp==esperado&&h.me.cool>h.now,"daño de "+Arsenal593.Nombres[w]);
    h.now+=2;
   }
   h.me.weapon=3;rival.hp=100;rival.pos=h.me.pos+Vector3.forward*18;Tiro();
   Exigir(rival.hp==100,"alcance de escopeta");
   Debug.Log("PRUEBA 593 OK: sensibilidad 50–400, ocho armas, daño y alcance de Trueno");
   Debug.Log("PRUEBA 593 OK: daño, cadencia, fuego amigo, puntuación, reaparición, fin y revancha");
   for(int i=0;i<6;i++){
    var a=Avatar593.Crear(i,Vector3.up*40);
    try{
     foreach(var r in a.GetComponentsInChildren<SkinnedMeshRenderer>()){
      foreach(var mat in r.sharedMaterials)Exigir(mat&&mat.name.StartsWith("593_"),"material "+r.name+" / "+(mat?mat.name:"vacío"));
     }
     for(int j=0;j<6;j++)for(int slot=0;slot<5;slot++)Exigir(a.Cambiar(slot,j),"prenda "+i+"/"+j+"/"+slot);
     Exigir(a.Codigo()==i*7776+7775,"código de ropa");
    }finally{DestroyImmediate(a.gameObject);}
   }
   Debug.Log("PRUEBA 593 OK: materiales y 180 selecciones de vestuario");
  }finally{
   foreach(var n in nodos){n.udp?.Close();DestroyImmediate(n.gameObject);}
  }
 }
}
#endif
