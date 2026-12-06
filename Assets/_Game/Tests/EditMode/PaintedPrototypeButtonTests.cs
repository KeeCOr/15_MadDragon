using System;
using System.Reflection;
using MedievalRTS.Testing;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

public class PaintedPrototypeButtonTests
{
    [Test]
    public void ExistingPrototypeButtonsPreserveActionAndAffordabilityRim()
    {
        var host = new GameObject("ToneTest");
        try
        {
            var owner = host.AddComponent<TestBootstrap>();
            typeof(TestBootstrap).GetField("_font", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(owner, Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
            var clicks = 0;
            var method = typeof(TestBootstrap).GetMethod("Btn", BindingFlags.Instance | BindingFlags.NonPublic);
            var button = (Button)method.Invoke(owner, new object[] { host, "Upg0", Vector2.one / 2,
                Vector2.zero, new Vector2(168, 80), "기병 해금\nValor 1", Color.gray, (Action)(() => clicks++) });
            var rim = button.GetComponent<Image>();
            var face = button.targetGraphic as Image;
            Assert.AreNotSame(rim, face);
            Assert.NotNull(face.sprite);
            rim.color = Color.blue;
            Assert.AreEqual(Color.white, face.color, "A live affordability update must not tint the painted metal.");
            Assert.False(face.raycastTarget);
            button.onClick.Invoke();
            Assert.AreEqual(1, clicks);
            var label = button.GetComponentInChildren<Text>();
            Assert.AreEqual("기병 해금\nValor 1", label.text);
            Assert.LessOrEqual(label.preferredHeight, label.rectTransform.rect.height + 1);
        }
        finally { UnityEngine.Object.DestroyImmediate(host); }
    }
}
