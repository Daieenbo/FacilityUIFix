using System;
using Duckov.UI;
using UnityEngine;
using UnityEngine.UI;

namespace FacilityUIFix
{
    /// <summary>
    /// 陈列柜 / 枪械展示架 / 假人 共用 ShowcaseView。
    /// 原界面：右侧 InteractionPanel 整块 ScrollRect，内容里依次是"展位区(高度写死 178.4)"与"物品网格(60 格)"，
    /// 展位 3 行被裁掉大半，物品与展位共用一个滚动条。
    /// 修复：冻结外层滚动，把展位区撑到实际所需高度固定在顶部，物品网格移入新的独立 ScrollRect（带竖向滚动条）。
    /// </summary>
    public class ShowcaseFix : MonoBehaviour
    {
        private static float TopInset { get { return Config.Current.topInset; } }
        private static float Gap { get { return Config.Current.gap; } }
        private static float BottomInset { get { return Config.Current.bottomInset; } }

        private ShowcaseView _view;
        private ItemSlotCollectionDisplay _slots;
        private LayoutElement _slotsLe;
        private ScrollRect _slotsScroll;
        private InventoryDisplay _target;

        private RectTransform _slotsRt;
        private RectTransform _content;
        private RectTransform _scrollRt;
        private RectTransform _viewportRt;
        private RectTransform _targetRt;
        private ScrollRect _inner;
        private Scrollbar _scrollbar;
        private bool _built;
        private bool _loggedError;
        private bool _loggedLayout;

        private float _lastSlotsHeight = -1f;
        private float _lastScrollHeight = -1f;
        private float _lastContentHeight = -1f;

        public void Init(ShowcaseView view)
        {
            _view = view;
            if (_slots == null)
            {
                _slots = view.transform
                    .Find("Content/InteractionPanel/Scroll View/Viewport/Content/ItemSlotCollectionDisplay")
                    ?.GetComponent<ItemSlotCollectionDisplay>();
            }
            if (_slots == null) _slots = Refl.Field<ItemSlotCollectionDisplay>(view, "slotsDisplay");
            if (_slots == null) _slots = FindByAncestor<ItemSlotCollectionDisplay>(view.transform, "InteractionPanel");

            if (_target == null)
            {
                _target = view.transform
                    .Find("Content/InteractionPanel/Scroll View/Viewport/Content/InventoryDisplay")
                    ?.GetComponent<InventoryDisplay>();
            }
            if (_target == null) _target = Refl.Field<InventoryDisplay>(view, "inventoryDisplay_Target");
            if (_target == null) _target = FindByName<InventoryDisplay>(view.transform, "InventoryDisplay", "InteractionPanel");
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
                if (_slots == null || _target == null) Init(_view);
                if (_slots == null || _target == null) return;

                if (!_built && !Build()) return;
                Enforce();
            }
            catch (Exception ex)
            {
                if (!_loggedError)
                {
                    _loggedError = true;
                    Debug.LogError("[FacilityUIFix] ShowcaseFix failed: " + ex);
                }
            }
        }

        private bool Build()
        {
            _slotsRt = _slots.transform as RectTransform;
            _slotsLe = _slots.GetComponent<LayoutElement>() ?? _slots.gameObject.AddComponent<LayoutElement>();
            _slotsScroll = _slots.GetComponent<ScrollRect>();
            if (_slotsScroll != null)
            {
                _slotsScroll.StopMovement();
                _slotsScroll.vertical = false;
            }
            if (_slotsRt == null) return false;

            _content = _slotsRt.parent as RectTransform;
            if (_content == null) return false;

            var viewport = _content.parent as RectTransform;
            if (viewport == null) return false;

            // 1) 冻结外层整块滚动
            var outer = _content.GetComponentInParent<ScrollRect>();
            if (outer != null)
            {
                outer.StopMovement();
                outer.vertical = false;
                outer.horizontal = false;
                outer.enabled = false;
                if (outer.verticalScrollbar != null) outer.verticalScrollbar.gameObject.SetActive(false);
            }

            // 2) 内容区改为铺满视口，手动定位子项
            var vlg = _content.GetComponent<VerticalLayoutGroup>();
            if (vlg != null) vlg.enabled = false;
            var csf = _content.GetComponent<ContentSizeFitter>();
            if (csf != null) csf.enabled = false;
            _content.anchorMin = Vector2.zero;
            _content.anchorMax = Vector2.one;
            _content.offsetMin = Vector2.zero;
            _content.offsetMax = Vector2.zero;

            _slotsRt.anchorMin = new Vector2(0f, 1f);
            _slotsRt.anchorMax = new Vector2(1f, 1f);
            _slotsRt.pivot = new Vector2(0.5f, 1f);
            _slotsRt.anchoredPosition = new Vector2(0f, -TopInset);

            // 3) 新建物品网格的独立滚动容器
            var scrollGo = new GameObject("FacilityUIFix_ItemScroll", typeof(RectTransform), typeof(ScrollRect));
            _scrollRt = (RectTransform)scrollGo.transform;
            _scrollRt.SetParent(_content, false);
            _scrollRt.anchorMin = new Vector2(0f, 1f);
            _scrollRt.anchorMax = new Vector2(1f, 1f);
            _scrollRt.pivot = new Vector2(0.5f, 1f);
            _scrollRt.anchoredPosition = Vector2.zero;
            _inner = scrollGo.GetComponent<ScrollRect>();

            var viewportGo = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            _viewportRt = (RectTransform)viewportGo.transform;
            _viewportRt.SetParent(_scrollRt, false);
            _viewportRt.anchorMin = Vector2.zero;
            _viewportRt.anchorMax = Vector2.one;
            _viewportRt.offsetMin = Vector2.zero;
            _viewportRt.offsetMax = Vector2.zero;

            _targetRt = (RectTransform)_target.transform;
            _targetRt.SetParent(_viewportRt, false);
            _targetRt.anchorMin = new Vector2(0f, 1f);
            _targetRt.anchorMax = new Vector2(1f, 1f);
            _targetRt.pivot = new Vector2(0.5f, 1f);
            _targetRt.anchoredPosition = Vector2.zero;

            _inner.viewport = _viewportRt;
            _inner.content = _targetRt;
            _inner.horizontal = false;
            _inner.vertical = true;
            _inner.movementType = ScrollRect.MovementType.Clamped;
            _inner.inertia = true;
            _inner.decelerationRate = 0.135f;
            _inner.scrollSensitivity = 40f;

            // 4) 复用原竖向滚动条的视觉（克隆一份，避免与原 ScrollRect 的事件纠缠）
            if (outer != null && outer.verticalScrollbar != null)
            {
                var source = outer.verticalScrollbar;
                var clone = Instantiate(source.gameObject, _scrollRt, false);
                clone.name = "Scrollbar Vertical";
                clone.SetActive(true);
                foreach (var t in clone.GetComponentsInChildren<Transform>(true)) t.gameObject.SetActive(true);
                var rt = (RectTransform)clone.transform;
                rt.anchorMin = new Vector2(1f, 0f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(1f, 0.5f);
                rt.sizeDelta = new Vector2(12f, -16f);
                rt.anchoredPosition = new Vector2(-6f, 0f);
                rt.localScale = Vector3.one;

                _scrollbar = clone.GetComponent<Scrollbar>();
                if (_scrollbar != null)
                {
                    _scrollbar.direction = Scrollbar.Direction.BottomToTop;
                    _inner.verticalScrollbar = _scrollbar;
                    _inner.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
                }
            }

            _built = true;
            return true;
        }

        private void Enforce()
        {
            float slotsHeight = LayoutMath.MeasureSlotsHeight(_slots);
            if (slotsHeight > 1f && Mathf.Abs(slotsHeight - _lastSlotsHeight) > 0.5f)
            {
                _lastSlotsHeight = slotsHeight;
                _slotsRt.sizeDelta = new Vector2(0f, slotsHeight);
                _slotsLe.minHeight = slotsHeight;
                _slotsLe.preferredHeight = slotsHeight;
                _slotsLe.flexibleHeight = -1f;
            }

            float available = _content.rect.height - TopInset - _lastSlotsHeight - Gap - BottomInset;
            float scrollHeight = Mathf.Max(120f, available);
            if (Mathf.Abs(scrollHeight - _lastScrollHeight) > 0.5f)
            {
                _lastScrollHeight = scrollHeight;
                _scrollRt.sizeDelta = new Vector2(0f, scrollHeight);
            }

            _scrollRt.anchoredPosition = new Vector2(0f, -(TopInset + _lastSlotsHeight + Gap));

            float contentHeight = LayoutMath.MeasureInventoryHeight(_target);
            if (contentHeight > 1f && Mathf.Abs(contentHeight - _lastContentHeight) > 0.5f)
            {
                _lastContentHeight = contentHeight;
                _targetRt.sizeDelta = new Vector2(0f, contentHeight);
            }

            if (!_loggedLayout && _lastSlotsHeight > 0f && _lastContentHeight > 0f)
            {
                _loggedLayout = true;
                if (Config.Current.verbose) Debug.Log(string.Format(
                    "[FacilityUIFix] Showcase fixed: slots={0:F1} scroll={1:F1} content={2:F1} viewport={3:F1} root={4}",
                    _lastSlotsHeight, _lastScrollHeight, _lastContentHeight, _content.rect.height, _viewportRt.parent.name));
            }

            bool targetVisible = _target.gameObject.activeSelf;
            if (_scrollRt.gameObject.activeSelf != targetVisible)
            {
                _scrollRt.gameObject.SetActive(targetVisible);
            }
        }

        private static T FindByAncestor<T>(Transform root, string ancestorName) where T : Component
        {
            foreach (var c in root.GetComponentsInChildren<T>(true))
            {
                var p = c.transform;
                while (p != null)
                {
                    if (p.name == ancestorName) return c;
                    p = p.parent;
                }
            }
            return null;
        }

        private static T FindByName<T>(Transform root, string namePrefix, string ancestorName) where T : Component
        {
            foreach (var c in root.GetComponentsInChildren<T>(true))
            {
                if (!c.name.StartsWith(namePrefix, StringComparison.Ordinal)) continue;
                var p = c.transform;
                while (p != null)
                {
                    if (p.name == ancestorName) return c;
                    p = p.parent;
                }
            }
            return null;
        }
    }
}
