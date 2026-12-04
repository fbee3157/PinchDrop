using PinchDrop.Choreography;
using PinchDrop.Core;
using NUnit.Framework;
using UnityEngine;

namespace PinchDrop.Tests
{
    public class PureLogicTests
    {
        [Test]
        public void SceneEntry_UsesRequestedLanguageTitle()
        {
            var entry = new SceneEntry { title = "中文标题", titleEN = "English Title" };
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
    }
}
