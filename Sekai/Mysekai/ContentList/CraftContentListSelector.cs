// Sekai.Mysekai.ContentList.CraftContentListSelector
namespace Sekai.Mysekai.ContentList;

class CraftContentListSelector
{
    static CraftContentListSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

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

    private void ApplyMissionIconSizeByActiveTabCount()
    {
        // Generated implementations: 1, 188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B22;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #4
        if (ArmCondition.NE) goto B13;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:

    B16:
        if (x20 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B20;

    B19:
        // cmp x21, w8, sxtw
        if (ArmCondition.GE) goto B22;

    B20:
        if (x19 == 0) goto B19;
        Mysekai.ContentList.ContentListSelectorCell.SetMissionIconScale(/* … */);
        Mysekai.ContentList.ContentListSelectorCell.SetMissionIconPositionOffset(/* … */);
        goto B19;

    B22:
        return;

    B23:
        UnresolvedCall();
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
        Mysekai.ContentList.ContentListSelector.Initialize(/* … */);
        if (x22 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;

    B6:
        if (x0 == 0) goto B41;
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B6;

    B52:
        Mysekai.ContentList.ContentListSelector.SetTabCellHorizontalFitUnconstrained(/* … */);
        Mysekai.ContentList.CraftContentListSelector.SetupBirthdayAnniversaryTabCell(/* … */);
        Mysekai.ContentList.CraftContentListSelector.SetupLimitedTermTabCell(/* … */);
        Mysekai.ContentList.CraftContentListSelector.ApplyMissionIconSizeByActiveTabCount(/* … */);
        if (x0 == 0) goto B41;
        TailCall(Sekai.UI.UIPartsTabGroup.RefreshLines);

    B41:
        UnresolvedCall();
    }

    private void SetupBirthdayAnniversaryTabCell(ContentListType[] tabGroupTypes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.IReadOnlyListExtensions.IndexOf<__Il2CppFullySharedGenericType>(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMysekaiBlueprintsTermInSession(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:

    B9:
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        // cmp w20, w9
        if (ArmCondition.HS) goto B22;
        if (x0 == 0) goto B21;
        UI.UIPartsSelectorCellBase<object>.SetActive(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B16;
        Mysekai.ContentList.CraftContentListSelector.ShowBirthdayAnniversaryBadgeIfNeeded(/* … */);

    B15:
        return;

    B16:
        Mysekai.ContentList.CraftContentListSelector.SetMissionTarget(/* … */);
        if (x0 == 0) goto B21;
        // cmp w8, w20
        if (ArmCondition.NE) goto B15;
        UI.UIPartsTabGroup.SetSelectedIndex(/* … */);
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B15;
        CallIndirect(x9);
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    private void SetupLimitedTermTabCell(ContentListType[] tabGroupTypes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.IReadOnlyListExtensions.IndexOf<__Il2CppFullySharedGenericType>(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMysekaiBlueprintsTermInSession(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:

    B8:
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        // cmp w20, w9
        if (ArmCondition.HS) goto B21;
        if (x0 == 0) goto B20;
        UI.UIPartsSelectorCellBase<object>.SetActive(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B15;
        Mysekai.ContentList.CraftContentListSelector.ShowLimitedTermCraftBadgeIfNeeded(/* … */);

    B14:
        return;

    B15:
        Mysekai.ContentList.CraftContentListSelector.SetMissionTarget(/* … */);
        if (x0 == 0) goto B20;
        // cmp w8, w20
        if (ArmCondition.NE) goto B14;
        UI.UIPartsTabGroup.SetSelectedIndex(/* … */);
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B14;
        CallIndirect(x9);
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public void ShowBirthdayAnniversaryBadgeIfNeeded()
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

    public void ShowLimitedTermCraftBadgeIfNeeded()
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
        MasterDataManager.GetMysekaiBlueprintsTermInSession(/* … */);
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
