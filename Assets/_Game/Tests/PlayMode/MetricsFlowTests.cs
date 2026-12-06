using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using MedievalRTS.Testing;
using MedievalRTS.Economy;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class MetricsFlowTests
{
    [System.Serializable] private class CollectedEvent { public CollectedParams @params; }
    [System.Serializable] private class CollectedParams { public int before,after,amount; }
    const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static string Read(string path) {using(var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite))using(var r=new StreamReader(f))return r.ReadToEnd();}
    static void Click(string path) {GameObject.Find("Canvas").transform.Find(path).GetComponent<Button>().onClick.Invoke();}
    [UnityTest] public IEnumerator ActualCollectionBattleUpgradeAndTerminalMatchLog()
    {
        AudioListener.volume=0;Time.timeScale=1;
        yield return SceneManager.LoadSceneAsync("05_TestBattle");yield return null;
        var boot=Object.FindObjectOfType<TestBootstrap>();Assert.NotNull(boot);
        var storage=(ResourceStorageSystem)typeof(TestBootstrap).GetField("_resourceStorage",Private).GetValue(boot);
        storage.Stored.Clear();storage.Stored.Add(ResourceType.Gold,25);
        var owned=(ResourceWallet)typeof(TestBootstrap).GetField("_ownedResources",Private).GetValue(boot);int goldBefore=owned.Get(ResourceType.Gold);
        Click("CampaignHubScreen/Base");Click("BaseManagementScreen/CollectAll");
        Assert.AreEqual(0,storage.Stored.Get(ResourceType.Gold));
        Click("BaseManagementScreen/Back");Click("CampaignHubScreen/Prep");Click("AttackPrepScreen/Army");
        Click("PrepPanel/Buy0");Click("PrepPanel/StartBtn");yield return null;
        typeof(TestBootstrap).GetField("_valor",Private).SetValue(boot,1);
        typeof(TestBootstrap).GetMethod("TryUpgrade",Private).Invoke(boot,new object[]{0});
        typeof(TestBootstrap).GetMethod("TryUpgrade",Private).Invoke(boot,new object[]{0});
        typeof(TestBootstrap).GetMethod("EndGame",Private).Invoke(boot,new object[]{true,"metrics fixture"});
        typeof(TestBootstrap).GetMethod("EndGame",Private).Invoke(boot,new object[]{false,"duplicate fixture"});
        var text=Read(boot.MetricsFilePath);var lines=text.Split('\n');
        Assert.AreEqual(1,lines.Count(x=>x.Contains("\"event_name\":\"run_started\"")));
        Assert.AreEqual(1,lines.Count(x=>x.Contains("\"event_name\":\"run_ended\"")));
        Assert.AreEqual(1,lines.Count(x=>x.Contains("\"event_name\":\"upgrade_committed\"")));
        StringAssert.Contains("\"amount\":25",text);StringAssert.Contains("\"actor_type\":\"automation\"",text);
        var collection=JsonUtility.FromJson<CollectedEvent>(lines.Single(x=>x.Contains("\"event_name\":\"resource_collected\""))).@params;
        Assert.AreEqual(goldBefore,collection.before);Assert.AreEqual(25,collection.amount);Assert.AreEqual(collection.before+collection.amount,collection.after);
        StringAssert.DoesNotContain("metrics fixture",text);StringAssert.DoesNotContain("ClearFailure",text);
        TestContext.Progress.WriteLine("METRICS_JSONL="+boot.MetricsFilePath);
        Time.timeScale=1;yield return null;
    }
}
