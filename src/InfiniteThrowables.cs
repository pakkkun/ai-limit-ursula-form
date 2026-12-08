using HarmonyLib;
using Il2Cpp;
using Il2CppArchiveDef;
using Il2CppGameDef;
using Il2CppPalmPioneer;
using Il2CppInterop.Runtime;

namespace UrsulaForm
{
    internal static class InfiniteThrowables
    {
        internal const int EnvenomedNeedleId = 11;
        internal const int PhosphorousDartId = 12;

        private static ItemInfo _needleFallback;
        private static ItemInfo _dartFallback;

        internal static bool IsTarget(int itemId)
        {
            return itemId == EnvenomedNeedleId || itemId == PhosphorousDartId;
        }

        internal static ItemInfo GetFallback(int itemId, ItemInfo previous = null)
        {
            ItemInfo fallback = itemId == EnvenomedNeedleId
                ? _needleFallback ?? (_needleFallback = new ItemInfo())
                : _dartFallback ?? (_dartFallback = new ItemInfo());

            fallback.ItemID = itemId;
            fallback.ItemCount = 1;
            fallback.UniqueId = previous != null ? previous.UniqueId : 0;
            return fallback;
        }
    }

    [HarmonyPatch(typeof(ItemInfo), "get_Define")]
    internal static class ThrowableDefinePatch
    {
        private static void Postfix(ref ItemDefine __result)
        {
            if (__result != null && InfiniteThrowables.IsTarget(__result.ID))
                __result.IsInfinite = true;
        }
    }

    [HarmonyPatch(typeof(BackPackManager), "GetItemInfo")]
    internal static class ThrowableQuickSlotPatch
    {
        private static void Postfix(int id, ref ItemInfo __result)
        {
            if (!InfiniteThrowables.IsTarget(id))
                return;

            if (__result == null || __result.ItemCount <= 0)
                __result = InfiniteThrowables.GetFallback(id, __result);
        }
    }

    [HarmonyPatch(typeof(UI_UsePropTip), "Show")]
    internal static class ThrowableMenuUsePatch
    {
        private static void Prefix(ref IUIInfo info)
        {
            ItemInfo item = info == null ? null : info.TryCast<ItemInfo>();
            if (item != null && InfiniteThrowables.IsTarget(item.ItemID) && item.ItemCount <= 0)
                info = InfiniteThrowables.GetFallback(item.ItemID, item).Cast<IUIInfo>();
        }
    }

    [HarmonyPatch(typeof(Info_Item), "ShowCount")]
    internal static class ThrowableDetailCountPatch
    {
        private static void Postfix(Info_Item __instance, ItemDefine define)
        {
            if (define == null || !InfiniteThrowables.IsTarget(define.ID))
                return;

            if (__instance.CarryingCount != null)
                __instance.CarryingCount.text = string.Empty;
            if (__instance.StorageCount != null)
                __instance.StorageCount.text = string.Empty;
        }
    }
}
