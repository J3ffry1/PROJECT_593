using UnityEngine;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;

public partial class Partida593 {
 bool teams,preferTeams;
 int blue,gold;
 UdpClient search;
 float deadline;
 const int Magic=0x33503935;
 static string Limpiar(string s)=>new string(s.Where(c=>!char.IsControl(c)&&c!='<'&&c!='>').Take(12).ToArray()).Trim();

 // Datagrama completo de menos de 700 bytes incluso con ocho apodos UTF-8.
 void EnviarEstado(int id,IPEndPoint dst){
  using(var buffer=new MemoryStream(768))
  using(var b=new BinaryWriter(buffer)){
   b.Write(Magic);b.Write(seq);b.Write(id);b.Write((ushort)seconds);
   b.Write((byte)phase);b.Write(teams);b.Write((byte)blue);b.Write((byte)gold);b.Write((byte)list.Length);
   foreach(var p in list){
    b.Write(p.id);b.Write(p.epoch);b.Write(p.nick);b.Write((ushort)p.outfit);
    b.Write((byte)p.hp);b.Write((byte)p.kills);b.Write((byte)p.team);
    b.Write((byte)p.weapon);b.Write((byte)p.finish);b.Write(p.shots);
    b.Write(p.pos.x);b.Write(p.pos.y);b.Write(p.pos.z);b.Write(p.yaw);
   }
   udp.Send(buffer.GetBuffer(),(int)buffer.Length,dst);
  }
 }
 void RecibirEstado(byte[] bytes){
  using(var b=new BinaryReader(new MemoryStream(bytes))){
   if(b.ReadInt32()!=Magic)return;
   int n=b.ReadInt32(),id=b.ReadInt32(),time=b.ReadUInt16(),mode=b.ReadByte();
   bool team=b.ReadBoolean();
   int a=b.ReadByte(),d=b.ReadByte(),count=b.ReadByte();
   if(n<=received||mode>2||count<1||count>8||time>600)return;
   var players=new Peer[count];Peer mine=null;
   for(int i=0;i<count;i++){
    var p=new Peer{id=b.ReadInt32(),epoch=b.ReadInt32(),nick=b.ReadString(),outfit=b.ReadUInt16(),
     hp=b.ReadByte(),kills=b.ReadByte(),team=b.ReadByte(),weapon=b.ReadByte(),finish=b.ReadByte(),shots=b.ReadInt32(),
     pos=new Vector3(b.ReadSingle(),b.ReadSingle(),b.ReadSingle()),yaw=b.ReadSingle()};
    p.look=p.outfit/7776;
    if(p.look>5||p.nick.Length>12||p.hp>100||p.team>2||!Arsenal593.Valido(p.weapon,p.finish)
      ||!(p.pos.sqrMagnitude<900)||!(Mathf.Abs(p.yaw)<100000)||players.Take(i).Any(q=>q.id==p.id))return;
    players[i]=p;if(p.id==id)mine=p;
   }
   if(mine==null)return;
   received=n;lastFrame=now;list=players;me=mine;phase=mode;seconds=time;teams=team;blue=a;gold=d;
  }
 }
 void CerrarBusqueda(){search?.Close();search=null;}
 void Buscar(){
  CerrarBusqueda();
  try{
   search=new UdpClient(0){EnableBroadcast=true};
   var ping=Encoding.ASCII.GetBytes("593?3");
   search.Send(ping,ping.Length,new IPEndPoint(IPAddress.Broadcast,Port));
   deadline=now+3;info="Buscando en la red local…";
  }catch(SocketException){CerrarBusqueda();info="Usa la IP del anfitrión.";}
 }
 void BuscarRespuesta(){
  if(search==null)return;
  try{
   if(search.Available>0){
    IPEndPoint from=null;
    if(Encoding.ASCII.GetString(search.Receive(ref from))=="593!3"&&from.Port==Port){
     ip=from.Address.ToString();info="Sala detectada. Pulsa Unirme.";CerrarBusqueda();return;
    }
   }
   if(now<deadline)return;
  }catch(SocketException){}
  CerrarBusqueda();info="Sin respuesta. Prueba por IP.";
 }
}
