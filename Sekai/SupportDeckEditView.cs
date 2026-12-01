// Sekai.SupportDeckEditView
namespace Sekai;

class SupportDeckEditView
{
    public SupportDeckEditView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Initialize(SupportDeckEditView.ViewData viewData)
    {
        UnresolvedCall();
        if (x20 == 0) goto B2;
        SupportDeckEditView.SetupView(/* … */);
        SupportDeckEditView.SetupListSize(/* … */);
        SupportDeckEditView.SetActiveArrowButtons(/* … */);
        TailCall(Sekai.SupportDeckEditView.SetCallback);

    B2:
        UnresolvedCall();
    }

    public void MoveNextDeck()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.UIPartsFlexibleTabGroup<object>.MoveNextTab);

    B4:
        UnresolvedCall();
    }

    public void MovePrevDeck()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.UIPartsFlexibleTabGroup<object>.MovePrevTab);

    B4:
        UnresolvedCall();
    }

    private void OnClickCharacterTab(int tabIndex)
    {
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        UI.ListView.GetContentPosition(/* … */);
        if (x21 == 0) goto B13;
        // cmp w22, w8
        if (ArmCondition.HS) goto B14;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        SupportDeckEditView.SetupSupportDeckView(/* … */);
        if (x8 == 0) goto B13;
        // cmp w9, w20
        if (ArmCondition.LS) goto B14;
        if (x0 == 0) goto B13;
        UI.ListView.SetContentPosition(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w10, w9
        if (ArmCondition.LO) goto B26;
        // cmp x8, x1
        if (ArmCondition.NE) goto B26;

    B5:
        if (x8 == 0) goto B25;
        if (x9 == 0) goto B14;
        // cmp w10, w11
        if (ArmCondition.GE) goto B14;
        // cmp w10, w11
        if (ArmCondition.HS) goto B27;
        if (x10 == 0) goto B14;
        if (x9 == 0) goto B25;
        // cmp w11, w20
        if (ArmCondition.LS) goto B27;
        if (x19 == 0) goto B25;
        TailCall(Sekai.SupportDeckEditCardCell.Setup);

    B14:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (w8 == 0) goto B30;
        TailCall(CP.LogUtility.LogError);

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        goto B17;

    B30:
        UnresolvedCall();
        TailCall(CP.LogUtility.LogError);

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    public void ResetListAnchorAll()
    {
        if (x23 == 0) goto B7;

    B2:
        // cmp x21, w8, sxtw
        if (ArmCondition.GE) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        // cmp x21, x8
        if (ArmCondition.HS) goto B14;
        if (x23 != 0) goto B2;

    B7:
        UnresolvedCall();

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x21 == 0) goto B7;
        UI.ListView.SetContentPosition(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailJumpIndirect(x2);

    B14:
        UnresolvedCall();
    }

    private void SetActiveArrowButtons()
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B7;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (x20 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B7;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    private void SetCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private void SetupListSize()
    {
        if (x8 == 0) goto B12;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (w0 == 0) goto B7;
        if (x20 == 0) goto B12;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x20 == 0) goto B12;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x20 == 0) goto B12;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x20 != 0) goto B11;
        goto B12;

    B7:
        if (x20 == 0) goto B12;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x20 == 0) goto B12;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x20 == 0) goto B12;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x20 == 0) goto B12;

    B11:
        _ = UnityEngine.RectTransform.anchoredPosition;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B12:
        UnresolvedCall();
    }

    private void SetupSupportDeckView()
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

    B2:
        if (x0 == 0) goto B28;
        UI.UIPartsCharacterTabGroup.GetCurrentCharacterId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (x8 == 0) goto B28;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (w0 == 0) goto B26;

    B8:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B28;
        UI.ListView.OnExcuteAllCell(/* … */);
        UnresolvedCall();
        if (x9 == 0) goto B28;
        if (x8 == 0) goto B28;
        // cmp w9, w10
        if (ArmCondition.GE) goto B28;
        // cmp w9, w10
        if (ArmCondition.HS) goto B29;
        if (x0 == 0) goto B28;
        SupportDeckData.GetExistCardCount(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B28;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B17:
        if (w8 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B20:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B29;
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        WordingManager.GetFormat(/* … */);
        if (x20 == 0) goto B28;
        CallIndirect(x9);
        if (x0 == 0) goto B28;
        UI.ListView.Show(/* … */);
        return;

    B26:
        if (x0 == 0) goto B28;
        UI.ListView.Hide(/* … */);
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupTab(int defaultIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        WorldBloomChapterUtility.CollectCharacterTabCellViewData(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x8 == 0) goto B16;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (w8 == 0) goto B11;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        TailCall(Unresolved);

    B11:
        if (x0 == 0) goto B16;
        UI.UIPartsFlexibleTabGroup<object>.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B16:
        UnresolvedCall();
    }

    public void SetupView(SupportDeckData[] supportDeckDataArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        SupportDeckEditView.SetupTab(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UI.ListView.CreateViewItem(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        SupportDeckEditView.SetupSupportDeckView(/* … */);
        if (x9 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w9, w10
        if (ArmCondition.HS) goto B12;
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void UpdateView(SupportDeckData[] supportDeckDataArray)
    {
        if (x0 == 0) goto B2;
        UnresolvedCall();
        TailCall(Sekai.SupportDeckEditView.SetupSupportDeckView);

    B2:
        UnresolvedCall();
    }

}
