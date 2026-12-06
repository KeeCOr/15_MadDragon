using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MedievalRTS.Core;
using MedievalRTS.Units;
using MedievalRTS.Testing;
using MedievalRTS.Feedback;
namespace MedievalRTS.UI {
 // Opt-in bounded observation of the real NPC verification actions. No world/clock/HP/save mutation.
 public static class OrderFeedbackVerification {
  [Serializable] class Sample {public string cue;public float real,distance;public int frame,hp;public Vector3 origin,position;}
  [Serializable] class Evidence {public bool passed,naturalMovement;public string version,executable,profile,error;public Sample[] samples;public float displacement;public int accepted,arrived;}
  static readonly List<Sample> rows=new List<Sample>();static Unit owner;static Vector3 start,destination;static TestSimpleUnitAI ai;
  static bool Requested=>Environment.GetCommandLineArgs().Contains("-order-verify");
  static void Check(bool p,string m){if(!p)throw new InvalidOperationException(m);}
  public static void Begin(TestSimpleUnitAI moving,Vector3 from,Vector3 to){
   if(!Requested)return;var args=Environment.GetCommandLineArgs();
   var p=new DirectoryInfo(NpcAdvisor.PrivateRoot);Guid id;
   Check(Application.isBatchMode&&NpcAdvisor.Verify&&args.Count(x=>x=="-order-verify")==1&&p.Name=="profile"&&Guid.TryParseExact(p.Parent.Name,"N",out id)&&p.Parent.Parent.FullName==@"D:\CodexBuilds\tasks\presentation-implementation-20261205\15\runs","Unbound order verification profile");
   rows.Clear();ai=moving;owner=moving.GetComponent<Unit>();start=from;destination=to;EventBus.Subscribe<OrderFeedbackEvent>(Observe);
  }
  static void Observe(OrderFeedbackEvent e){if(e.Owner!=owner)return;rows.Add(new Sample{cue=e.Cue.ToString(),real=Time.realtimeSinceStartup,frame=Time.frameCount,hp=e.Owner.CurrentHp,origin=e.Origin,position=e.Position,distance=Vector3.Distance(e.Owner.transform.position,destination)});}
  public static IEnumerator Run(){
   if(!Requested)yield break;
   Check(rows.Count(x=>x.cue=="Accepted")==1&&rows.Count(x=>x.cue=="Arrived")==0,"Exactly one accepted actual distant command and no early arrival");
   Check(rows[0].origin==start&&rows[0].position==destination&&ai.CommandLocked,"Accepted source and destination match actual locked order");
   ai.CommandMove(start+Vector3.left*20);Check(rows.Count(x=>x.cue=="Accepted")==1,"Locked second command must not emit or replace destination");
   float end=Time.realtimeSinceStartup+12;
   while(!rows.Any(x=>x.cue=="Arrived")){Check(owner!=null&&owner.IsAlive&&Time.realtimeSinceStartup<end,"Natural unit arrival timed out or owner lost");yield return null;}
   var arrived=rows.Single(x=>x.cue=="Arrived");Check(arrived.distance<=.8001f&&arrived.distance>0,"Actual existing arrival radius, no destination snap");
   Check(arrived.origin==destination&&arrived.frame>rows[0].frame&&arrived.hp>0,"Arrival event follows real displacement while alive");
   Check(Vector3.Distance(start,arrived.position)>2,"Real arrival displacement >2 world units");
   yield return new WaitForSeconds(.8f);Check(rows.Count(x=>x.cue=="Arrived")==1,"Arrival does not replay on later AI frames");
   EventBus.Unsubscribe<OrderFeedbackEvent>(Observe);
   var e=new Evidence{passed=true,naturalMovement=true,version=Application.version,executable=System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName,profile=NpcAdvisor.PrivateRoot,samples=rows.ToArray(),displacement=Vector3.Distance(start,arrived.position),accepted=1,arrived=1,error=""};
   File.WriteAllText(Path.Combine(NpcAdvisor.PrivateRoot,"order-verify.json"),JsonUtility.ToJson(e,true));
  }
 }
}
