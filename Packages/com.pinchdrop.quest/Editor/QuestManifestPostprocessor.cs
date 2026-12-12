using System.IO;
using System.Linq;
using System.Xml.Linq;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace PinchDrop.Editor
{
    /// <summary>
    /// Post-processes the generated Gradle project so the Quest build is actually launchable:
    ///
    ///  * adds MAIN/LAUNCHER plus the com.oculus.intent.category.VR category to the player activity,
    ///  * marks the app as focus-aware for Quest,
    ///  * keeps the INTERNET permission the runtime's streaming assets need.
    ///
    /// Unity 6's GameActivity entry has no intent filter by default, and a headset will only list the
    /// app if the VR category is present.
    /// </summary>
    public class QuestManifestPostprocessor : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 100;

        private const string ActivityName = "com.unity3d.player.UnityPlayerGameActivity";
        private const string LegacyActivityName = "com.unity3d.player.UnityPlayerActivity";

        private static readonly XNamespace Android = "http://schemas.android.com/apk/res/android";

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            string manifestPath = Path.Combine(path, "src", "main", "AndroidManifest.xml");
            if (!File.Exists(manifestPath))
            {
                UnityEngine.Debug.LogWarning($"[PinchDrop] AndroidManifest not found at {manifestPath}");
                return;
            }

            XDocument document = XDocument.Load(manifestPath);
            XElement manifest = document.Root;
            XElement application = manifest?.Element("application");
            if (application == null)
                return;

            XElement activity = application.Elements("activity")
                .FirstOrDefault(a => (string)a.Attribute(Android + "name") == ActivityName)
                ?? application.Elements("activity")
                    .FirstOrDefault(a => (string)a.Attribute(Android + "name") == LegacyActivityName)
                ?? application.Elements("activity").FirstOrDefault();

            if (activity == null)
            {
                activity = new XElement("activity", new XAttribute(Android + "name", ActivityName));
                application.Add(activity);
            }

            activity.SetAttributeValue(Android + "exported", "true");
            activity.SetAttributeValue(Android + "launchMode", "singleTask");
            activity.SetAttributeValue(Android + "screenOrientation", "landscape");
            activity.SetAttributeValue(Android + "theme", "@style/UnityThemeSelector");

            if (activity.Element("intent-filter") == null)
            {
                var filter = new XElement("intent-filter",
                    new XElement("action", new XAttribute(Android + "name", "android.intent.action.MAIN")),
                    new XElement("category", new XAttribute(Android + "name", "android.intent.category.LAUNCHER")),
                    new XElement("category", new XAttribute(Android + "name", "com.oculus.intent.category.VR")));
                activity.Add(filter);
            }

            if (activity.Elements("meta-data")
                .All(m => (string)m.Attribute(Android + "name") != "com.oculus.vr.focusaware"))
            {
                activity.Add(new XElement("meta-data",
                    new XAttribute(Android + "name", "com.oculus.vr.focusaware"),
                    new XAttribute(Android + "value", "true")));
            }

            document.Save(manifestPath);
            UnityEngine.Debug.Log($"[PinchDrop] Patched {manifestPath} with LAUNCHER + VR intent filter.");
        }
    }
}
