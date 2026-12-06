using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using MedievalRTS.Testing;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class BattleUiLayoutPlayModeTests
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    [UnityTest]
    public IEnumerator LiveSceneKeepsOneHudAndAllActionGroupsAtThreeSizes()
    {
        // The first scene owns its wallet/army entirely in memory. No SaveSystem or
        // PlayerPrefs setters are used by this fixture or by the exercised routes.
        yield return SceneManager.LoadSceneAsync("05_TestBattle");
        yield return null;
        var boot = Object.FindObjectOfType<TestBootstrap>();
        Assert.NotNull(boot);
        var canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
        var camera = Camera.main;
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = camera;
        canvas.planeDistance = 1;

        foreach (var size in new[] { new Vector2Int(960,540), new Vector2Int(1280,720), new Vector2Int(1600,900) })
        {
            var target = new RenderTexture(size.x,size.y,24);
            camera.targetTexture = target;
            Canvas.ForceUpdateCanvases(); yield return null;
            camera.Render();
            AssertButtons(canvas, camera, size, "hub");
            Click(canvas, "CampaignHubScreen/Prep");
            Canvas.ForceUpdateCanvases();
            AssertButtons(canvas, camera, size, "preparation");
            Click(canvas, "AttackPrepScreen/Army");
            Canvas.ForceUpdateCanvases();
            AssertButtons(canvas, camera, size, "army editor");
            Click(canvas, "PrepPanel/HubBtn");
            Click(canvas, "CampaignHubScreen/Base");
            Canvas.ForceUpdateCanvases();
            AssertButtons(canvas, camera, size, "base");
            Click(canvas, "BaseManagementScreen/CollectAll");
            Click(canvas, "BaseManagementScreen/Back");
            camera.targetTexture = null;
            Object.Destroy(target);
        }

        // Buy actual charges through the existing route, then exercise the live HUD.
        Click(canvas, "CampaignHubScreen/Prep"); Click(canvas, "AttackPrepScreen/Army");
        Click(canvas, "PrepPanel/Buy0");
        Click(canvas, "PrepPanel/SpellSection/SpellBuy0");
        Click(canvas, "PrepPanel/StartBtn"); yield return null;
        Assert.IsNull(canvas.transform.Find("BattleHud/TopBar"));
        Assert.IsNull(canvas.transform.Find("BattleHud/BotBar"));
        Assert.IsNull(canvas.transform.Find("BattleHud/StatPanel"));
        Click(canvas, "MobileBattleHud/QuickBar/Rally");
        var selected = (System.Collections.ICollection)typeof(TestBootstrap).GetField("_selectedUnits",Private).GetValue(boot);
        Assert.Greater(selected.Count,0,"Rally still selects awaiting units.");
        Click(canvas, "MobileBattleHud/QuickBar/Hold");
        Assert.AreEqual(0,selected.Count,"Hold keeps its prior selection semantics.");

        foreach (var size in new[] { new Vector2Int(960,540), new Vector2Int(1280,720), new Vector2Int(1600,900) })
        {
            var target = new RenderTexture(size.x,size.y,24); camera.targetTexture = target;
            Canvas.ForceUpdateCanvases(); yield return null;
            foreach (var command in new[] { "Army", "Spells", "Tactics", "Upgrades" })
            {
                typeof(TestBootstrap).GetMethod("ShowBattleTray",Private).Invoke(boot,new object[]{null});
                Click(canvas, "MobileBattleHud/QuickBar/"+command);
                Canvas.ForceUpdateCanvases(); camera.Render();
                Assert.AreEqual(1,VisibleTrays(canvas),"Exactly the requested action group should open.");
                AssertButtons(canvas,camera,size,"battle "+command);
                if(command=="Spells")Assert.AreEqual(0,(int)typeof(TestBootstrap).GetField("_pendingSpell",Private).GetValue(boot));
            }
            camera.targetTexture = null; Object.Destroy(target);
        }
        Assert.AreEqual(-1,(int)typeof(TestBootstrap).GetField("_pendingSpell",Private).GetValue(boot),"Changing action groups clears a hidden armed spell.");
        Assert.AreEqual(7,canvas.transform.Find("BattleHud/TacticsTray").GetComponentsInChildren<Button>(true).Length);
        Assert.AreEqual(5,canvas.transform.Find("BattleHud/SpellBar").GetComponentsInChildren<Button>(true).Length);
        typeof(TestBootstrap).GetField("_valor",Private).SetValue(boot,1);
        typeof(TestBootstrap).GetMethod("RefreshUpgradeBtns",Private).Invoke(boot,null);
        Assert.IsTrue(canvas.transform.Find("UpgradePanel/Upg0").GetComponent<Button>().interactable);
        Assert.IsFalse(canvas.transform.Find("UpgradePanel/Upg1").GetComponent<Button>().interactable);
        Click(canvas,"UpgradePanel/Upg0");
        Assert.AreEqual(0,(int)typeof(TestBootstrap).GetField("_valor",Private).GetValue(boot));
        typeof(TestBootstrap).GetMethod("EndGame",Private).Invoke(boot,new object[]{true,"UI verification"});
        Assert.IsFalse(canvas.transform.Find("MobileBattleHud").gameObject.activeSelf);
        Assert.IsFalse(canvas.transform.Find("BattleHud").gameObject.activeSelf);
        Assert.IsFalse(canvas.transform.Find("UpgradePanel").gameObject.activeSelf);
        Assert.IsTrue(canvas.transform.Find("ResultPanel").gameObject.activeSelf);
        foreach(var size in new[]{new Vector2Int(960,540),new Vector2Int(1280,720),new Vector2Int(1600,900)})
        {
            var target=new RenderTexture(size.x,size.y,24);camera.targetTexture=target;
            Canvas.ForceUpdateCanvases();yield return null;camera.Render();
            AssertButtons(canvas,camera,size,"result");
            foreach(var label in canvas.transform.Find("ResultPanel").GetComponentsInChildren<Text>())
                Assert.LessOrEqual(label.preferredHeight,label.rectTransform.rect.height+1,"Result text clipped: "+label.name);
            camera.targetTexture=null;Object.Destroy(target);
        }
        Click(canvas,"ResultPanel/Retry"); yield return null; yield return null;
        Assert.IsTrue(GameObject.Find("Canvas/CampaignHubScreen").activeInHierarchy);
    }

    [UnityTearDown]
    public IEnumerator Cleanup()
    {
        Time.timeScale = 1;
        var empty = SceneManager.CreateScene("UI verification cleanup");
        SceneManager.SetActiveScene(empty);
        var battle = SceneManager.GetSceneByName("05_TestBattle");
        if (battle.IsValid()) yield return SceneManager.UnloadSceneAsync(battle);
    }

    private static int VisibleTrays(Canvas canvas)
    {
        int count=0;
        foreach (var path in new[] {"BattleHud/UnitTypeBar","BattleHud/SpellBar","BattleHud/TacticsTray","UpgradePanel"})
            if(canvas.transform.Find(path).gameObject.activeInHierarchy)count++;
        return count;
    }

    private static void Click(Canvas canvas,string path)
    {
        var button=canvas.transform.Find(path).GetComponent<Button>();
        Assert.NotNull(button,path);
        Assert.IsTrue(button.gameObject.activeInHierarchy,path+" hidden");
        Assert.IsTrue(button.interactable,path+" disabled");
        button.onClick.Invoke();
    }

    private static void AssertButtons(Canvas canvas,Camera camera,Vector2Int size,string state)
    {
        var rectangles=new List<Rect>(); var names=new List<string>();
        foreach(var button in canvas.GetComponentsInChildren<Button>())
        {
            if(!button.gameObject.activeInHierarchy)continue;
            var corners=new Vector3[4]; button.GetComponent<RectTransform>().GetWorldCorners(corners);
            var min=camera.WorldToViewportPoint(corners[0]); var max=camera.WorldToViewportPoint(corners[2]);
            var rect=Rect.MinMaxRect(min.x*size.x,min.y*size.y,max.x*size.x,max.y*size.y);
            Assert.GreaterOrEqual(rect.xMin,-1,state+" "+button.name+" left");
            Assert.GreaterOrEqual(rect.yMin,-1,state+" "+button.name+" bottom");
            Assert.LessOrEqual(rect.xMax,size.x+1,state+" "+button.name+" right");
            Assert.LessOrEqual(rect.yMax,size.y+1,state+" "+button.name+" top");
            Assert.GreaterOrEqual(rect.height,43.5f,state+" "+button.name+" touch height");
            for(int i=0;i<rectangles.Count;i++)Assert.IsFalse(rect.Overlaps(rectangles[i]),state+" overlap: "+button.name+" / "+names[i]);
            rectangles.Add(rect); names.Add(button.name);
        }
        Debug.Log($"UI quality geometry PASS {state} {size.x}x{size.y}: {rectangles.Count} visible controls");
    }
}
