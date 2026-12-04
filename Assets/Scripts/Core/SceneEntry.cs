using System;
using UnityEngine;

namespace PinchDrop.Core
{
    /// <summary>One row of StreamingAssets/SceneAssets/Scenes.json.</summary>
    [Serializable]
    public class SceneEntry
    {
        public string id;
        public string title;
        public string photo;
        public string model;
        public string prop;
        public string propTitle;
        public string sourcePhoto;
        public string titleEN;
        public string propTitleEN;
        public int? pointBudget;

        public string DisplayTitle(AppLanguage language)
        {
            return language == AppLanguage.Chinese ? title : (string.IsNullOrEmpty(titleEN) ? title : titleEN);
        }

        public string DisplayPropTitle(AppLanguage language)
        {
            return language == AppLanguage.Chinese
                ? propTitle
                : (string.IsNullOrEmpty(propTitleEN) ? propTitle : propTitleEN);
        }

        public bool UsesLeafBed => id == "00-autumn";
    }
}
