using System.Text;
using PinchDrop.Choreography;
using PinchDrop.Core;
using PinchDrop.PlatformAdapters.Meta;
using PinchDrop.Rendering;
using NUnit.Framework;
using UnityEngine;

namespace PinchDrop.Tests
{
    /// <summary>Editor-side checks for pure ported logic. Run from Unity Test Runner.</summary>
    public class PureLogicTests
    {
        [Test]
        public void SceneEntry_UsesRequestedLanguageTitle()
        {
            var entry = new SceneEntry
            {
                title = "中文标题",
                titleEN = "English Title"
            };

            Assert.AreEqual("中文标题", entry.DisplayTitle(AppLanguage.Chinese));
            Assert.AreEqual("English Title", entry.DisplayTitle(AppLanguage.English));
        }

        [Test]
        public void Config_GestureAndRevealConstantsArePositive()
        {
            Assert.Greater(ChoreographyConfig.PinchOut, ChoreographyConfig.PinchIn);
            Assert.Greater(ChoreographyConfig.RevealSeconds, 0f);
            Assert.Greater(ChoreographyConfig.WorldPointBudget, 0);
            Assert.Greater(ChoreographyConfig.SeedParticles, 0);
        }

        [Test]
        public void PhonePose_PreservesCenterAndWidth()
        {
            var pose = new Pose(new Vector3(1f, 2f, 3f), Quaternion.identity);
            var phone = PhonePose.FromPose(pose, new Vector3(0f, 0f, 10f), 0.069f, "test");

            Assert.AreEqual(new Vector3(1f, 2f, 3f), phone.Center);
            Assert.AreEqual(0.069f, phone.Width, 1e-6f);
            Assert.AreEqual("test", phone.AnchorId);
        }

        [Test]
        public void MetaImageAdapter_KeepsSceneIdAndPendingConfirmation()
        {
            var adapter = new MetaImageTrackingAdapter();
            adapter.RegisterReference(null, 0.069f, "test");
            adapter.Observe(Pose.identity, 0.069f, "test", 0.0, 0.0);

            Assert.AreEqual("test", adapter.AnchorId);
            Assert.IsFalse(adapter.IsTracked);
        }

        [Test]
        public void Loader_ParsesAsciiGaussianPlyHeaderAndVertex()
        {
            string ply = string.Join("\n",
                "ply",
                "format ascii 1.0",
                "element vertex 1",
                "property float x",
                "property float y",
                "property float z",
                "property float f_dc_0",
                "property float f_dc_1",
                "property float f_dc_2",
                "property float opacity",
                "property float scale_0",
                "property float scale_1",
                "property float scale_2",
                "property float rot_0",
                "property float rot_1",
                "property float rot_2",
                "property float rot_3",
                "end_header",
                "1 -2 3 0 0 0 0 0 0 0 0 0 0 0 1");

            var points = GaussianSplatLoader.ParsePly(Encoding.UTF8.GetBytes(ply));

            Assert.AreEqual(1, points.Count);
            Assert.AreEqual(new Vector3(1f, 2f, 3f), points[0].Position);
            Assert.Greater(points[0].Opacity, 0f);
        }
    }
}
