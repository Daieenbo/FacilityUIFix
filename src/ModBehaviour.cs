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

            // 固定输出一条加载成功信息（不受 verbose 影响），方便用户确认模组是否生效。
            Config cfg = Config.Current;
            string version = string.IsNullOrEmpty(info.version) ? "?" : info.version;
            Debug.Log(string.Format(
                "[FacilityUIFix] v{0} 加载成功：比特币矿机 / 陈列柜 / 枪械展示架 / 假人 界面修复已就绪（留白 top={1} gap={2} bottom={3}，verbose={4}）",
                version, cfg.topInset, cfg.gap, cfg.bottomInset, cfg.verbose));
        }
    }
}
