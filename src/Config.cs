using System;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace FacilityUIFix
{
    /// <summary>
    /// 用户可调参数，与 dll 同目录的 FacilityUIFix.json 一一对应。
    /// 首次运行若文件不存在会自动生成一份默认配置。
    /// </summary>
    [Serializable]
    public class Config
    {
        /// <summary>面板顶部与展位第一行之间的留白（UI 单位）。</summary>
        public float topInset = 16f;

        /// <summary>展位区与下方物品区之间的间距。</summary>
        public float gap = 18f;

        /// <summary>物品区底部与面板底边之间的留白。</summary>
        public float bottomInset = 16f;

        /// <summary>为 true 时在 Player.log 输出布局数值，便于排查问题；默认关闭，只记录错误。</summary>
        public bool verbose = false;

        private static Config _current;

        public static Config Current
        {
            get { return _current ?? (_current = Load()); }
        }

        public static string FilePath
        {
            get
            {
                string dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                return Path.Combine(dir, "FacilityUIFix.json");
            }
        }

        private static Config Load()
        {
            var cfg = new Config();
            try
            {
                string path = FilePath;
                if (File.Exists(path))
                {
                    var parsed = JsonUtility.FromJson<Config>(File.ReadAllText(path));
                    if (parsed != null) cfg = parsed;
                }
                else
                {
                    File.WriteAllText(path, JsonUtility.ToJson(cfg, true));
                }

                cfg.topInset = Mathf.Clamp(cfg.topInset, 0f, 200f);
                cfg.gap = Mathf.Clamp(cfg.gap, 0f, 200f);
                cfg.bottomInset = Mathf.Clamp(cfg.bottomInset, 0f, 200f);

                if (cfg.verbose) Debug.Log(string.Format(
                    "[FacilityUIFix] config loaded: topInset={0} gap={1} bottomInset={2} ({3})",
                    cfg.topInset, cfg.gap, cfg.bottomInset, path));
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[FacilityUIFix] config load failed, using defaults: " + ex.Message);
            }
            return cfg;
        }
    }
}
