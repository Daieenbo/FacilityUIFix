using System;
using UnityEngine;

namespace FacilityUIFix
{
    /// <summary>监听所有界面打开事件，给需要修复的设施界面挂上对应的布局修复组件。</summary>
    public class Fixer : MonoBehaviour
    {
        private bool _subscribed;

        private void Awake()
        {
            try
            {
                Duckov.UI.ManagedUIElement.onOpen += OnOpen;
                _subscribed = true;
            }
            catch (Exception ex)
            {
                Debug.LogError("[FacilityUIFix] subscribe failed: " + ex);
            }
        }

        private void OnDestroy()
        {
            if (_subscribed)
            {
                Duckov.UI.ManagedUIElement.onOpen -= OnOpen;
                _subscribed = false;
            }
        }

        private static void OnOpen(Duckov.UI.ManagedUIElement element)
        {
            try
            {
                if (element is Duckov.UI.ShowcaseView showcase)
                {
                    var fix = showcase.GetComponent<ShowcaseFix>();
                    if (fix == null) fix = showcase.gameObject.AddComponent<ShowcaseFix>();
                    fix.Init(showcase);
                }
                else if (element is BitcoinMinerView miner)
                {
                    var fix = miner.GetComponent<MinerFix>();
                    if (fix == null) fix = miner.gameObject.AddComponent<MinerFix>();
                    fix.Init(miner);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("[FacilityUIFix] OnOpen failed: " + ex);
            }
        }
    }
}
