using Duckov.UI;
using UnityEngine;
using UnityEngine.UI;

namespace FacilityUIFix
{
    /// <summary>布局尺寸计算工具。</summary>
    internal static class LayoutMath
    {
        /// <summary>
        /// 槽位区（ItemSlotCollectionDisplay）应该占用的高度：
        /// 行数由格子数与 GridLayoutGroup 列数决定，不依赖游戏里写死的 178.4。
        /// </summary>
        public static float MeasureSlotsHeight(ItemSlotCollectionDisplay display)
        {
            if (display == null) return 0f;

            var entriesParent = Refl.Field<Transform>(display, "entriesParent");
            GridLayoutGroup grid = null;
            if (entriesParent != null) grid = entriesParent.GetComponent<GridLayoutGroup>();
            if (grid == null) grid = display.GetComponentInChildren<GridLayoutGroup>(true);
            if (grid == null) return 0f;

            var gridRt = (RectTransform)grid.transform;
            int count = 0;
            for (int i = 0; i < gridRt.childCount; i++)
            {
                var child = gridRt.GetChild(i);
                if (child.gameObject.activeSelf) count++;
            }

            var pad = grid.padding;
            float rowHeight = grid.cellSize.y;
            float spacingY = grid.spacing.y;

            if (count <= 0) return pad.top + pad.bottom + rowHeight;

            int columns;
            if (grid.constraint == GridLayoutGroup.Constraint.FixedColumnCount)
            {
                columns = Mathf.Max(1, grid.constraintCount);
            }
            else if (grid.constraint == GridLayoutGroup.Constraint.FixedRowCount)
            {
                columns = Mathf.Max(1, Mathf.CeilToInt(count / (float)Mathf.Max(1, grid.constraintCount)));
            }
            else
            {
                float usable = gridRt.rect.width - pad.horizontal + grid.spacing.x;
                float step = grid.cellSize.x + grid.spacing.x;
                columns = step > 0.01f ? Mathf.Max(1, Mathf.FloorToInt((usable + 0.01f) / step)) : Mathf.Max(1, count);
            }

            int rows = Mathf.CeilToInt(count / (float)columns);
            return pad.top + pad.bottom + rows * rowHeight + Mathf.Max(0, rows - 1) * spacingY;
        }

        /// <summary>
        /// 物品网格（InventoryDisplay）滚动内容应有的高度，优先用 LayoutElement / 布局组给出的首选高度。
        /// </summary>
        public static float MeasureInventoryHeight(InventoryDisplay display)
        {
            if (display == null) return 0f;
            var rt = (RectTransform)display.transform;
            float preferred = LayoutUtility.GetPreferredHeight(rt);
            if (preferred < 50f) preferred = rt.rect.height;
            return preferred;
        }
    }
}
