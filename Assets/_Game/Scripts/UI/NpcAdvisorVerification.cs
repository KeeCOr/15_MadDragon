using System;
using System.IO;
using System.Linq;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MedievalRTS.UI {
 public static class NpcAdvisorVerification {
  [Serializable] sealed class Evidence {public bool passed;public string version,executable,dataPath,profile,phase,error;public int stage;public string[] checks;public string actualResultBody;}
  static string phase;static string actualResultBody;static readonly System.Collections.Generic.List<string> checks=new System.Collections.Generic.List<string>();
  static void Check(bool ok,string label){if(!ok)throw new Exception(label);checks.Add(label);}
  static Button Button(string name){return UnityEngine.Object.FindObjectsOfType<Button>().FirstOrDefault(b=>b.gameObject.name==name&&b.isActiveAndEnabled);}
  static IEnumerator Wait(Func<bool> ready,float seconds,string message){float end=Time.realtimeSinceStartup+seconds;while(!ready()){if(Time.realtimeSinceStartup>end)throw new TimeoutException(message);yield return null;}}
  public static IEnumerator Run(NpcAdvisor advisor){
   phase=advisor.Progress.Stage==2?"restart":"actions";checks.Clear();
   Check(Application.isBatchMode,"headless batch mode");Check(!string.IsNullOrEmpty(NpcAdvisor.PrivateRoot),"private profile active");
   yield return null;
   if(phase=="restart"){Check(advisor.Progress.Stage==2,"completion persisted across process restart");Finish(true,"");yield break;}
   Check(advisor.Progress.Stage==0,"fresh guide awaits actual action");
   yield return Wait(()=>Button("Play")!=null,30,"campaign hub");Button("Play").onClick.Invoke();
   yield return Wait(()=>Button("Attack")!=null,15,"battle command HUD");Check(advisor.Progress.Stage==1,"actual launch advances exactly one step");
   yield return Wait(()=>UnityEngine.Object.FindObjectsOfType<MedievalRTS.Testing.TestSimpleUnitAI>().Any(u=>u.GetComponent<MedievalRTS.Units.Unit>().IsPlayerUnit&&u.AwaitingOrders),15,"awaiting player units");
   var moving=UnityEngine.Object.FindObjectsOfType<MedievalRTS.Testing.TestSimpleUnitAI>().First(u=>u.GetComponent<MedievalRTS.Units.Unit>().IsPlayerUnit&&u.AwaitingOrders);
   Vector3 start=moving.transform.position;Vector3 destination=start+Vector3.forward*3f;
   OrderFeedbackVerification.Begin(moving,start,destination);
   moving.CommandMove(destination);
   Check(moving.CommandLocked,"actual move command accepted by awaiting player unit");
   yield return Wait(()=>moving!=null&&Vector3.Distance(start,moving.transform.position)>.5f,8,"actual move displacement");
   Check(Vector3.Distance(start,moving.transform.position)>.5f,"actual move changed position by >0.5 world units");
   Check(UnityEngine.Object.FindObjectsOfType<MedievalRTS.Testing.TestSimpleUnitAI>().Any(u=>u.GetComponent<MedievalRTS.Units.Unit>().IsPlayerUnit&&u.CommandLocked),"actual move command remains locked while moving");
   yield return OrderFeedbackVerification.Run();
   Check(advisor.Progress.Stage==2,"actual ordered actions completed guide");
   var rect=NpcAdvisor.GuideRect(Screen.width,Screen.height);Check(rect.x>=0&&rect.y>=0&&rect.xMax<=Screen.width&&rect.yMax<=Screen.height,"guide rectangle within viewport");
   var args=Environment.GetCommandLineArgs();
   if(args.Contains("-persona-result-victory")||args.Contains("-persona-result-defeat"))
    RunResultFixture(args.Contains("-persona-result-victory"));
   Finish(true,"");
  }
  // Explicit QA-only fixtures: preserve the natural movement checks above, then
  // use controlled valor and lethal damage to exercise real result conditions.
  // These checks do not certify a naturally won/lost battle or player outcomes.
  static void RunResultFixture(bool victory){
   var boot=UnityEngine.Object.FindObjectOfType<MedievalRTS.Testing.TestBootstrap>();
   var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
   object Get(string name)=>boot.GetType().GetField(name,flags).GetValue(boot);
   void Set(string name,object value)=>boot.GetType().GetField(name,flags).SetValue(boot,value);
   void Call(string name,params object[] values)=>boot.GetType().GetMethod(name,flags).Invoke(boot,values);
   Check(boot!=null,"controlled result fixture found live bootstrap");
   Set("_valor",5);Call("RefreshUpgradeBtns");
   var disabled=((GameObject)Get("_upgradePanel")).transform.Find("Upg3").GetComponent<Button>();
   Check(!disabled.interactable&&disabled.GetComponentInChildren<Text>().text.Contains("구매 불가"),"controlled valor=5 fixture: unimplemented defense purchase unavailable");
   disabled.onClick.Invoke();Check((int)Get("_valor")==5,"direct disabled callback does not spend valor");
   float damage=(float)Get("_dmgMult");Call("TryUpgrade",2);
   Check((int)Get("_valor")==4&&Mathf.Approximately((float)Get("_dmgMult"),damage+.3f),"existing training spends one valor and applies attack multiplier");
   Set("_valor",0);damage=(float)Get("_dmgMult");Call("TryUpgrade",2);
   Check((int)Get("_valor")==0&&Mathf.Approximately((float)Get("_dmgMult"),damage),"insufficient valor blocks existing training");
   var owned=(MedievalRTS.Economy.ResourceWallet)Get("_ownedResources");
   var storage=(MedievalRTS.Economy.ResourceStorageSystem)Get("_resourceStorage");
   int goldBefore=owned.Get(MedievalRTS.Economy.ResourceType.Gold),storedBefore=storage.Stored.Get(MedievalRTS.Economy.ResourceType.Gold);
   int earnedBefore=(int)Get("_earnedGold");
   if(victory){
    var castle=(MedievalRTS.Buildings.Building)Get("_enemyCastle");
    Check(castle!=null&&castle.IsAlive,"victory fixture uses living enemy castle");
    castle.TakeDamage(castle.CurrentHp);
   }else{
    var units=(System.Collections.Generic.List<MedievalRTS.Testing.TestSimpleUnitAI>)Get("_playerUnits");
    foreach(var ai in units.ToArray())if(ai!=null){var unit=ai.GetComponent<MedievalRTS.Units.Unit>();unit.TakeDamage(unit.CurrentHp);}
    Call("Update");
   }
   boot.enabled=false; // Freeze production after the real terminal condition for this assertion only.
   var title=((Text)Get("_resultText")).text;var body=(Text)Get("_resultStatsText");
   Check(title.StartsWith(victory?"Victory":"Defeat"),victory?"controlled lethal castle damage reached actual victory event":"controlled lethal army damage reached actual army-lost condition");
   Check(body.text.Contains("Battle losses: not recorded")&&body.text.Contains("Next raid forecast")&&body.text.Contains("Assumption: clear defeat")&&body.text.Contains("Estimated")&&!body.text.Contains("resources lost:"),"actual result and assumed next-raid losses are separated");
   Check(body.text.Contains("Earned gold: +"+(int)Get("_earnedGold")+"G")&&body.text.Contains("Earned valor: +"+(int)Get("_earnedValor")),"result uses actual earned counters");
   Check(owned.Get(MedievalRTS.Economy.ResourceType.Gold)-goldBefore==(int)Get("_earnedGold")-earnedBefore&&storage.Stored.Get(MedievalRTS.Economy.ResourceType.Gold)>=storedBefore,"forecast does not deduct wallet or storage at terminal condition");
   actualResultBody=body.text;
   Check(body.text.Contains("Actual battle resource change")&&!body.text.Contains("Actual battle resource record: unavailable."),"current live result displays available battle resource ledger");
   var beforeWallet=(MedievalRTS.Economy.ResourceWallet)Get("_battleStartOwnedResources");
   var beforeStored=(MedievalRTS.Economy.ResourceWallet)Get("_battleStartStoredResources");
   foreach(MedievalRTS.Economy.ResourceType type in Enum.GetValues(typeof(MedievalRTS.Economy.ResourceType))){
    foreach(var row in new[]{Tuple.Create("Wallet",beforeWallet.Get(type),owned.Get(type)),Tuple.Create("Stored",beforeStored.Get(type),storage.Stored.Get(type))}){
     if(row.Item2==0&&row.Item3==0)continue;int delta=row.Item3-row.Item2;string signed=delta>=0?"+"+delta:delta.ToString();
     Check(body.text.Contains(row.Item1+" "+type+": "+row.Item2+" "+signed+" = "+row.Item3),"live "+row.Item1+" "+type+" ledger matches observed before/after balances");
    }
   }
   Canvas.ForceUpdateCanvases();Check(body.preferredHeight<=body.rectTransform.rect.height+1,"result body fits its live text container");
   Check(AudioListener.volume==0,"QA listener remains muted across actual result");
  }
  public static void Finish(bool passed,string error){if(string.IsNullOrEmpty(phase))phase="actions";Directory.CreateDirectory(NpcAdvisor.PrivateRoot);var result=new Evidence{passed=passed,version=Application.version,executable=System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName,dataPath=Application.dataPath,profile=NpcAdvisor.PrivateRoot,phase=phase,error=error,stage=NpcAdvisor.Instance.Progress.Stage,checks=checks.ToArray(),actualResultBody=actualResultBody};File.WriteAllText(Path.Combine(NpcAdvisor.PrivateRoot,"npc-verify-"+phase+".json"),JsonUtility.ToJson(result,true));Debug.Log("NPC_FINAL_QA "+JsonUtility.ToJson(result));Application.Quit(passed?0:1);}
 }
}

