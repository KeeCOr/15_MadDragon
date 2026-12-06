using System;
using System.IO;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
namespace MedievalRTS.UI {
 // Independent help preferences. Gameplay saves and progression remain owned by the game.
 public sealed class NpcAdvisor : MonoBehaviour {
  [Serializable] public sealed class Preferences {public bool done; public bool collapsed;}
  public static NpcAdvisor Instance {get;private set;}
  public static string PrivateRoot {get;private set;}
  public static bool Verify {get;private set;}
  public NpcAdvisorProgress Progress {get;private set;}
  Preferences prefs; string file; bool review; GUIStyle body,title; Font font;
  public static string ProfilePath(string original) {return string.IsNullOrEmpty(PrivateRoot)?original:Path.Combine(PrivateRoot,Path.GetFileName(original));}
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Boot() {
   Instance=null;PrivateRoot=null;Verify=false;var args=Environment.GetCommandLineArgs();
   for(int i=0;i<args.Length;i++){if(args[i]=="-npc-profile"){if(i+1>=args.Length||(!Path.IsPathRooted(args[i+1])||Path.GetPathRoot(args[i+1]).Length<3))throw new ArgumentException("-npc-profile requires an absolute path");PrivateRoot=Path.GetFullPath(args[++i]);if(string.Equals(PrivateRoot.TrimEnd(Path.DirectorySeparatorChar),Application.persistentDataPath.TrimEnd(Path.DirectorySeparatorChar),StringComparison.OrdinalIgnoreCase))throw new ArgumentException("NPC profile must differ from the normal save directory");}else if(args[i]=="-npc-verify")Verify=true;}
   if(Verify)AudioListener.volume=0;
   if(Verify&&(string.IsNullOrEmpty(PrivateRoot)||!Application.isBatchMode))throw new ArgumentException("NPC verification requires a private profile and batch mode");
   var go=new GameObject("NpcAdvisor");DontDestroyOnLoad(go);Instance=go.AddComponent<NpcAdvisor>();
  }
  void Awake(){Instance=this;file=ProfilePath(Path.Combine(Application.persistentDataPath,"npc-advisor-v1.json"));prefs=File.Exists(file)?JsonUtility.FromJson<Preferences>(File.ReadAllText(file)):new Preferences();if(prefs==null)prefs=new Preferences();Progress=new NpcAdvisorProgress(prefs.done?2:0);}
  void Start(){if(Verify)StartCoroutine(Guard(NpcAdvisorVerification.Run(this)));}
  IEnumerator Guard(IEnumerator flow){var stack=new System.Collections.Generic.Stack<IEnumerator>();stack.Push(flow);while(stack.Count>0){bool more=false;object next=null;try{more=stack.Peek().MoveNext();if(more)next=stack.Peek().Current;}catch(Exception ex){Debug.LogException(ex);NpcAdvisorVerification.Finish(false,ex.ToString());yield break;}if(!more){stack.Pop();continue;}if(next is IEnumerator nested){stack.Push(nested);continue;}yield return next;}}
  public static void Record(string action){if(Instance==null)return;if(Instance.Progress.Record(action)&&Instance.Progress.Stage==2){Instance.prefs.done=true;Instance.review=false;Instance.Save();}}
  void Save(){Directory.CreateDirectory(Path.GetDirectoryName(file));var temp=file+".tmp";File.WriteAllText(temp,JsonUtility.ToJson(prefs,true));if(File.Exists(file))File.Replace(temp,file,null);else File.Move(temp,file);}
  public void Collapse(){prefs.collapsed=!prefs.collapsed;Save();}
  public void Skip(){prefs.done=true;Progress=new NpcAdvisorProgress(2);review=false;Save();}
  public void Replay(){review=true;prefs.collapsed=false;Progress=new NpcAdvisorProgress();Save();}
  void Update(){if(Input.GetKeyDown(KeyCode.F2))Collapse();if(Input.GetKeyDown(KeyCode.F3))Skip();if(Input.GetKeyDown(KeyCode.F4))Replay();}
  public static string PrepSpeech => Instance==null||Instance.prefs.collapsed||Instance.prefs.done&&!Instance.review ? "" : "";
  public static Rect GuideRect(float width,float height){float scale=Mathf.Min(width/1280f,height/720f);return new Rect((width-1280f*scale)/2+435f*scale,(height-720f*scale)/2+112f*scale,405f*scale,115f*scale);}
  public static bool PointerOverGuide {get{if(Instance==null||!(GameObject.Find("MobileBattleHud")!=null||GameObject.Find("CampaignHubScreen")!=null))return false;var rect=GuideRect(Screen.width,Screen.height);if(Instance.prefs.collapsed||Instance.prefs.done&&!Instance.review)rect.height=38*Mathf.Min(Screen.width/1280f,Screen.height/720f);return rect.Contains(new Vector2(Input.mousePosition.x,Screen.height-Input.mousePosition.y));}}
  void OnGUI(){if(!(GameObject.Find("MobileBattleHud")!=null||GameObject.Find("CampaignHubScreen")!=null))return;var rect=GuideRect(Screen.width,Screen.height);float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);GUI.matrix=Matrix4x4.TRS(new Vector3(rect.x,rect.y,0),Quaternion.identity,new Vector3(scale,scale,1));if(font==null)font=Font.CreateDynamicFontFromOSFont(new[]{"Malgun Gothic","Arial"},20);if(body==null){body=new GUIStyle(GUI.skin.label){font=font,fontSize=18,wordWrap=true};body.normal.textColor=new Color(.92f,.94f,.96f);title=new GUIStyle(body){fontSize=18,fontStyle=FontStyle.Bold};title.normal.textColor=new Color(.93f,.78f,.48f);}
   bool compact=prefs.collapsed||prefs.done&&!review;GUI.color=new Color(.045f,.085f,.13f,.98f);GUI.DrawTexture(new Rect(0,0,405f,compact?38:115f),Texture2D.whiteTexture);GUI.color=Color.white;GUI.Label(new Rect(10,4,compact?200:385,30),compact?"보좌관 · 안내 "+(prefs.done?"완료":"접힘"):"보좌관  /  "+(Progress.Stage==0?"1/2 · 전투 시작":"2/2 · 병력에 명령"),title);
   if(compact){if(GUI.Button(new Rect(405f-190,5,180,28),prefs.done?"안내 다시 보기 [F4]":"펼치기 [F2]")){if(prefs.done)Replay();else Collapse();}}
   else{GUI.Label(new Rect(10,32,405f-20,115f-62),Progress.Stage==0?"첫 출전 병력은 준비되어 있습니다. 준비를 살핀 뒤 ‘전투 시작’을 눌러주세요.":"명령 대기 병력에 아래 ‘목표 공격’을 눌러 명령하세요. 한 번 내린 명령은 잠깁니다.",body);if(GUI.Button(new Rect(405f-185,115f-29,80,25),"접기 F2"))Collapse();if(GUI.Button(new Rect(405f-100,115f-29,90,25),"건너뛰기 F3"))Skip();}GUI.matrix=Matrix4x4.identity;
  }
 }
}
