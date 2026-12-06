using NUnit.Framework;
using MedievalRTS.UI;
public sealed class NpcAdvisorProgressTests {
 [Test] public void OnlyAcceptedOrderedGameActionsAdvance() {
  var p=new NpcAdvisorProgress();
  Assert.IsFalse(p.Record("order"));Assert.IsFalse(p.Record("launch",false));Assert.AreEqual(0,p.Stage);
  Assert.IsTrue(p.Record("launch"));Assert.AreEqual(1,p.Stage);Assert.IsFalse(p.Record("next"));
  Assert.IsTrue(p.Record("order"));Assert.AreEqual(2,p.Stage);Assert.IsFalse(p.Record("order"));
 }
 [TestCase(1280,720)] [TestCase(1920,1080)] [TestCase(960,540)]
 public void GuideStaysInsideViewport(int width,int height){var rect=NpcAdvisor.GuideRect(width,height);Assert.GreaterOrEqual(rect.x,0);Assert.GreaterOrEqual(rect.y,0);Assert.LessOrEqual(rect.xMax,width);Assert.LessOrEqual(rect.yMax,height);}
 [Test] public void RestoredCompletionDoesNotAcceptNewActions(){var p=new NpcAdvisorProgress(99);Assert.AreEqual(2,p.Stage);Assert.IsFalse(p.Record("next"));Assert.AreEqual(0,new NpcAdvisorProgress(-1).Stage);}
}
