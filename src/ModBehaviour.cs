using UnityEngine;

namespace FacilityUIFix
{
    /// <summary>
    /// 模组入口：游戏按 info.ini 的 name 查找 "FacilityUIFix.ModBehaviour"。
    /// </summary>
    public class ModBehaviour : Duckov.Modding.ModBehaviour
    {
        protected override void OnAfterSetup()
        {
            base.OnAfterSetup();
            var go = new GameObject("FacilityUIFix");
            Object.DontDestroyOnLoad(go);
            go.AddComponent<Fixer>();
            if (Config.Current.verbose) Debug.Log("[FacilityUIFix] loaded, waiting for facility views.");
        }
    }
}
