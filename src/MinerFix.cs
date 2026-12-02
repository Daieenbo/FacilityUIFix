using System;
using Duckov.UI;
using UnityEngine;
using UnityEngine.UI;

namespace FacilityUIFix
{
    /// <summary>
    /// 比特币矿机 BitcoinMinerView：显卡槽（ItemSlotCollectionDisplay）在布局里高度写死为 178.4，
    /// 而 4 行 × 120 的格子需要 524，导致下两排被裁掉。
    /// 修复：给槽位区补一个 LayoutElement 的首选高度，让外层 VerticalLayoutGroup 自动把它和 StatsAndSlots 撑开。
    /// </summary>
    public class MinerFix : MonoBehaviour
    {
        private BitcoinMinerView _view;
        private ItemSlotCollectionDisplay _slots;
        private LayoutElement _element;
        private float _lastHeight = -1f;
        private bool _loggedError;
        private bool _loggedLayout;

        public void Init(BitcoinMinerView view)
        {
            _view = view;
            if (_slots != null) return;

            _slots = view.transform
                .Find("Miner/Content/StatsAndSlots/ItemSlotCollectionDisplay")
                ?.GetComponent<ItemSlotCollectionDisplay>();
            if (_slots == null) _slots = Refl.Field<ItemSlotCollectionDisplay>(view, "minerSlotsDisplay");
            if (_slots == null)
            {
                foreach (var c in view.GetComponentsInChildren<ItemSlotCollectionDisplay>(true))
                {
                    var p = c.transform;
                    while (p != null)
                    {
                        if (p.name == "StatsAndSlots") { _slots = c; break; }
                        p = p.parent;
                    }
                    if (_slots != null) break;
                }
            }

            if (_slots == null) return;
            _element = _slots.GetComponent<LayoutElement>();
            if (_element == null) _element = _slots.gameObject.AddComponent<LayoutElement>();
        }

        private void LateUpdate()
        {
            if (_view == null)
            {
                Destroy(this);
                return;
            }

            if (!_view.open)
            {
                _loggedLayout = false;
                return;
            }

            try
            {
                if (_slots == null) Init(_view);
                if (_slots == null || _element == null) return;

                float height = LayoutMath.MeasureSlotsHeight(_slots);
                if (height > 1f && Mathf.Abs(height - _lastHeight) > 0.5f)
                {
                    _lastHeight = height;
                    _element.minHeight = height;
                    _element.preferredHeight = height;
                    _element.flexibleHeight = -1f;
                    if (!_loggedLayout)
                    {
                        _loggedLayout = true;
                        if (Config.Current.verbose) Debug.Log(string.Format("[FacilityUIFix] Miner slots height set to {0:F1}", height));
                    }
                }
            }
            catch (Exception ex)
            {
                if (!_loggedError)
                {
                    _loggedError = true;
                    Debug.LogError("[FacilityUIFix] MinerFix failed: " + ex);
                }
            }
        }
    }
}
