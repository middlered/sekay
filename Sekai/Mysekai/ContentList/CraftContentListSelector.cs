// Sekai.Mysekai.ContentList.CraftContentListSelector
namespace Sekai.Mysekai.ContentList;

class CraftContentListSelector
{
    public CraftContentListSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void PreInitializeContentList(ContentListBase contentList)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B13;
        if (x20 == 0) goto B8;
        // cmp w11, w9
        if (ArmCondition.HS) goto B10;
        // cmp w11, w9
        if (ArmCondition.LO) goto B11;

    B6:
        // cmp x9, x8
        UnresolvedCall();
        if (x20 != 0) goto B9;
        goto B12;

    B8:
        UnresolvedCall();
        if (x20 == 0) goto B12;

    B9:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B10:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B6;

    B11:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void SelectFirstItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B4;

    B4:
        if (x8 == 0) goto B8;
        // cmp w9, w10
        if (ArmCondition.HS) goto B9;
        Mysekai.ContentList.ContentListSelector.GetContentList<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.ContentList.CraftContentList.SelectFirstItem);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public void SetMissionTarget(int index, bool isMission)
    {
        if (x8 == 0) goto B8;
        // cmp w9, w1
        if (ArmCondition.LE) goto B7;
        if (ArmCondition.LS) goto B9;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public override void Setup(ContentListType[] tabGroupTypes, Action<ContentListBase, object, int> selectContent, bool isCalcColumnCount = true, Action onSelectNull, Action onSelectGenreTab)
    {
        // Generated implementations: 1, 200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B41;
        UnresolvedCall();
        Mysekai.ContentList.ContentListSelector.Initialize(/* … */);
        if (x23 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x0 == 0) goto B41;
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.LT) goto B6;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMysekaiBlueprintsTermInSession(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        goto B45;

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:

    B45:
        Extensions.IReadOnlyListExtensions.IndexOf<__Il2CppFullySharedGenericType>(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B40;
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B41;
        // cmp w0, w9
        if (ArmCondition.HS) goto B42;
        if (x0 == 0) goto B41;
        UI.UIPartsSelectorCellBase<object>.SetActive(/* … */);
        Mysekai.ContentList.CraftContentListSelector.ShowLimitedCraftBadgeIfNeeded(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B48;
        if (x0 == 0) goto B41;
        // cmp w8, w10
        if (ArmCondition.NE) goto B21;
        UI.UIPartsTabGroup.SetSelectedIndex(/* … */);
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B48;
        CallIndirect(x9);

    B48:

    B21:
        if (ArmCondition.LT) goto B40;
        // cmp w11, #1
        if (ArmCondition.NE) goto B30;
        if (x9 == 0) goto B41;
        // cmp w11, w10
        // ccmp w11, w8, #4, ne
        goto B31;

    B30:
        if (x9 == 0) goto B41;

    B31:
        if (x9 == 0) goto B41;
        // cmp w8, w10
        if (ArmCondition.HS) goto B42;
        if (x0 == 0) goto B41;
        UI.UIPartsSelectorCellBase<object>.ShowsLine(/* … */);
        if (x19 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if (x0 != 0) goto B39;
        UnresolvedCall();

    B38:

    B39:
        UnresolvedCall();

    B40:
        return;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
    }

    public void ShowLimitedCraftBadgeIfNeeded()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.IReadOnlyListExtensions.IndexOf<__Il2CppFullySharedGenericType>(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B15;
        Mysekai.ContentList.CraftContentListSelector.SetMissionTarget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetCurrentMasterBirthdayPartyByMysekaiLoginTime(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B16;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B7:
        Mysekai.ContentList.CraftContentListSelector.SetMissionTarget(/* … */);
        goto B15;

    B8:
        if (x21 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B11:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        // cmp w23, w8
        if (ArmCondition.LT) goto B11;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void UpdateCurrentCellDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x9 == 0) goto B5;

    B5:
        // cmp w9, w10
        if (ArmCondition.HS) goto B11;
        if (x0 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.LO) goto B9;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B10;

    B9:
        return;

    B10:
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
    }

}
