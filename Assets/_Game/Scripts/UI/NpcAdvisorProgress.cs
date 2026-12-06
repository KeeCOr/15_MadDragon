namespace MedievalRTS.UI {
 public sealed class NpcAdvisorProgress {
  public int Stage {get;private set;}
  public NpcAdvisorProgress(int initial=0) {Stage=System.Math.Max(0,System.Math.Min(2,initial));}
  public bool Record(string action,bool accepted=true) {if(!accepted||Stage>=2||action!=(Stage==0?"launch":"order"))return false;Stage++;return true;}
 }
}
