// Sekai.UnitLogoTabSubWindowDialog
namespace Sekai;

class UnitLogoTabSubWindowDialog
{
    public UnitLogoTabSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void ChangeControlEnable(bool isEnable)
    {
        if (x9 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x10 == 0) goto B8;
        if (x10 == 0) goto B8;
        if (ArmCondition.NE) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.UIPartsLeftTabListBase.Refresh);

    B8:
        UnresolvedCall();
    }

    public override void Close()
    {
        if (x0 == 0) goto B5;
        UnityEngine.Transform.SetParent(/* … */);
        if (w8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x20 == 0) goto B5;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        SubWindowDialog.HideImmediately(/* … */);
        TailCall(Sekai.DialogBase.DestroyMyself);

    B5:
        UnresolvedCall();
    }

    public int GetTabIdByUnitName(UnitType unitType)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B5;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public override void Hide()
    {
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        TailCall(Sekai.SubWindowDialog.Hide);

    B4:
        UnresolvedCall();
    }

    private void OnTabSelected(UnitLogoTabSubWindowDialog.TabCellData viewData)
    {
        if (x8 == 0) goto B4;
        CallIndirect(x9);
        if (x19 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.UIPartsLogoThumbnail.Setup);

    B4:
        UnresolvedCall();
    }

    public override void Open()
    {
        DialogBase.OpenPreprocess(/* … */);
        TailCall(Sekai.SubWindowDialog.HideImmediately);
    }

    private void ReleaseStoryList()
    {
        if (x0 == 0) goto B5;
        UnityEngine.Transform.SetParent(/* … */);
        if (w8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x19 == 0) goto B5;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B5:
        UnresolvedCall();
    }

    private void SetArrowObject(bool shows)
    {
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    protected override void SetCanvasGroup(bool isActive)
    {
        return;
    }

    private void SetStoryList(RectTransform storyListRectTransform)
    {
        UnresolvedCall();
        if (x0 == 0) goto B6;
        _ = UnityEngine.Transform.parent;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnityEngine.Transform.SetParent(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x19 == 0) goto B6;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B6:
        UnresolvedCall();
    }

    private void SetUnitTabCanvasGroup(bool shows, float duration = 0.2)
    {
        if (x0 == 0) goto B2;
        // cmp w1, #0
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B2:
        UnresolvedCall();
    }

    public void SetUnreadBadge(List<MasterEvent> masterEvents)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B84;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x10 == 0) goto B84;
        if (x10 == 0) goto B84;
        if (ArmCondition.NE) goto B5;

    B8:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B79;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x21 == 0) goto B84;
        UserDataManager.GetArchiveEventEpisodeIdByStatus(/* … */);
        if (x20 == 0) goto B84;
        if (x9 == 0) goto B70;
        // cmp w8, #1
        if (ArmCondition.LT) goto B72;
        goto B15;

    B14:
        // cmp w22, w8
        if (ArmCondition.GE) goto B73;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B84;
        if (x0 == 0) goto B84;
        MasterDataManager.GetMasterEventStoryIdsByUnit(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B19;

    B18:
        if (ArmCondition.GE) goto B50;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B45;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B47;
        if (x22 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if (x23 == 0) goto B49;
        // cmp w8, #1
        if (x21 == 0) goto B18;
        if (ArmCondition.LT) goto B19;

    B34:
        if (x8 == 0) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        // cmp w25, w8
        if (ArmCondition.LT) goto B34;
        goto B19;

    B38:
        if (x8 == 0) goto B52;
        goto B19;

    B40:

    B41:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B80;
        // cmp w20, #0xc
        if (ArmCondition.EQ) goto B14;
        if (w20 == 0) goto B14;
        goto B79;

    B45:
        UnresolvedCall();
        goto B86;

    B46:
        UnresolvedCall();
        goto B86;

    B47:
        UnresolvedCall();
        goto B86;

    B48:
        UnresolvedCall();
        goto B86;

    B49:
        UnresolvedCall();
        goto B86;

    B50:
        if (x8 != 0) goto B53;

    B51:
        UnresolvedCall();
        goto B86;

    B52:
        UnresolvedCall();
        goto B86;

    B53:
        UnresolvedCall();
        goto B86;
        goto B67;
        goto B67;
        goto B67;
        goto B68;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;

    B67:

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        goto B41;

    B70:
        // cmp w8, #1
        if (ArmCondition.GE) goto B82;
        goto B74;

    B72:

    B73:
        if (x20 == 0) goto B84;

    B74:
        if (w8 == 0) goto B81;
        if (x8 == 0) goto B84;
        if (x8 == 0) goto B84;
        if (x0 == 0) goto B84;
        UI.UIPartsLeftTabListBase.Refresh(/* … */);

    B79:
        return;

    B80:
        UnresolvedCall();

    B81:
        UnresolvedCall();

    B82:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B84;
        if (x0 != 0) goto B85;

    B84:
        UnresolvedCall();

    B85:
        MasterDataManager.GetMasterEventStoryIdsByUnit(/* … */);
        UnresolvedCall();

    B86:

    B87:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(Action<UnitLogoTabSubWindowDialog.TabCellData> onSelectTab, UnitLogoTabSubWindowDialog.TabCellData[] tabCellData, UIPartsLeftTabListCellBase.ViewData[] logoData, UnitLogoTabSubWindowDialog.TabCellData currentTabData, RectTransform storyListRectTransform)
    {
        // Generated implementations: 2, 352 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        SubWindowDialog.Initialize(/* … */);
        UnitLogoTabSubWindowDialog.SetStoryList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B11;
        UnresolvedCall();
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        UnresolvedCall();
        if (x8 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        UIPartsLogoThumbnail.Setup(/* … */);
        if (x0 == 0) goto B11;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        // cmp w1, #0
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B11:
        UnresolvedCall();
    }

    public override void Show()
    {
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        TailCall(Sekai.SubWindowDialog.Show);

    B4:
        UnresolvedCall();
    }

    private void SwitchDisplayed()
    {
        // cmp w8, #0
        TailJumpIndirect(x2);
    }

    public bool get_IsDisplayed()
    {
        return Result();
    }

}
