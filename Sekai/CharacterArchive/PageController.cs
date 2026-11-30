// Sekai.CharacterArchive.PageController
namespace Sekai.CharacterArchive;

class PageController
{
    public PageController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ClearPage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        Menu.BookPageChanger.Release(/* … */);
        if (x8 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        SRF.SRFTransformExtensions.DestroyChildren(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (w0 == 0) goto B9;
        // cmp w2, #1
        if (ArmCondition.LT) goto B10;
        System.Array.Clear(/* … */);
        goto B10;

    B9:

    B10:
        if (x21 == 0) goto B23;
        goto B13;

    B12:
        UnityEngine.Object.Destroy(/* … */);
        if (x21 == 0) goto B23;

    B13:
        // cmp w20, w8
        if (ArmCondition.GE) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B12;
        UnresolvedCall();
        goto B12;

    B17:
        UnresolvedCall();
        if (w0 == 0) goto B20;
        // cmp w2, #1
        if (ArmCondition.LT) goto B21;
        System.Array.Clear(/* … */);
        goto B21;

    B20:

    B21:

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    private CharacterArchivePageBase GeneratePage(int index)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<CharacterArchive.PageController.<>c__DisplayClass35_0>(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B11;
        // cmp w9, w10
        if (ArmCondition.HS) goto B12;
        if (x0 == 0) goto B11;
        UI.RenderTextureRenderer.GeneratePage<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B11;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B11;
        UnresolvedCall();
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    private bool IsViewIndex(float viewIndex, int index)
    {
        // fcmp s1, s2
        // fcmp s0, s2
        return Result();
    }

    private void LateUpdate()
    {
        // Generated implementations: 3, 140 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B54;
        _ = Menu.BookPageChanger.CurrentPosition;
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        CallConstructor<CharacterArchive.PageController.<>c__DisplayClass34_0>(/* … */);
        if (x21 == 0) goto B54;
        // cmp w8, #1
        if (ArmCondition.LT) goto B56;
        goto B8;

    B7:
        // cmp w1, w8
        if (ArmCondition.GE) goto B56;

    B8:
        if (x0 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // fcmp s9, s0
        if (ArmCondition.GE) goto B14;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        goto B20;

    B14:
        if (x22 == 0) goto B54;
        UI.RenderTextureRenderer.SetCanvasEnable(/* … */);

    B16:
        if (x0 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B54;
        UI.RenderTextureRenderer.UpdateNeedRender(/* … */);
        goto B7;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B20:
        if (x22 == 0) goto B54;
        _ = UI.RenderTextureRenderer.IsRendering;
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x22 == 0) goto B25;
        if (x23 == 0) goto B54;
        UnityEngine.Object.GetInstanceID(/* … */);
        CallIndirect(x8);
        goto B26;

    B25:
        if (x23 == 0) goto B54;

    B26:
        goto B16;

    B56:
        UnresolvedCall();
        CallConstructor<CharacterArchive.PageController.<>c__DisplayClass34_1>(/* … */);
        if (x21 == 0) goto B54;
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;
        goto B32;

    B30:
        CharacterArchive.PageController.RefreshPage(/* … */);

    B31:
        // cmp w1, w8
        if (ArmCondition.GE) goto B52;

    B32:
        if (x0 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // fcmp s9, s0
        if (ArmCondition.GE) goto B36;
        if (x0 == 0) goto B54;
        UI.RenderTextureRenderer.SetCanvasEnable(/* … */);
        goto B31;

    B36:
        if (x0 == 0) goto B54;
        if (w8 == 0) goto B31;
        UI.RenderTextureRenderer.SetCanvasEnable(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        if (w8 == 0) goto B43;
        if (x23 == 0) goto B44;

    B41:
        if (x22 != 0) goto B47;
        goto B54;

    B43:
        UnresolvedCall();
        if (x23 != 0) goto B41;

    B44:
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B54;

    B47:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (w8 == 0) goto B50;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B30;
        goto B51;

    B50:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B30;

    B51:
        CharacterArchive.PageController.GeneratePage(/* … */);
        goto B31;

    B52:

    B53:
        return;

    B54:
        UnresolvedCall();
    }

    public void OnBoot(Action<int> onStopRefreshCoroutine)
    {
        // Generated implementations: 3, 920 bytes total.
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
        UnresolvedCall();
        CharacterArchive.PageController.ClearPage(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B25;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B25;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        goto B16;

    B15:
        // cmp w21, w8
        if (ArmCondition.GE) goto B24;

    B16:
        if (x9 == 0) goto B25;
        // cmp w21, w9
        if (ArmCondition.LT) goto B15;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        UnresolvedCall();
        goto B15;

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    private void OnSetCurrentPage(BookView bookView, float index)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.UI.Book.BookView.SetPageAnim);

    B2:
        UnresolvedCall();
    }

    private void RefreshPage(CharacterArchivePageBase page, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<CharacterArchive.PageController.<>c__DisplayClass36_0>(/* … */);
        if (x19 == 0) goto B12;
        UnityEngine.Object.GetInstanceID(/* … */);
        if (x23 == 0) goto B12;
        CallIndirect(x8);
        if (x8 == 0) goto B12;
        CallIndirect(x9);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x23 == 0) goto B12;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        UI.RenderTextureRenderer.SetNeedRender(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        return;

    B12:
        UnresolvedCall();
    }

    public void RefreshPage(CharacterArchivePageBase pagePrefab, int pageCount, Action<CharacterArchivePageBase, int> addPage, int defaultPage = 0, Action<List<CharacterArchivePageBase>, int> onChangePage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        if (x24 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B9;

    B5:
        if (w8 == 0) goto B8;
        UnresolvedCall();
        TailCall(Sekai.CharacterArchive.PageController.RefreshPage);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RefreshPage(CharacterArchivePageBase[] pagePrefab, int pageCount, Action<CharacterArchivePageBase, int> addPage, int defaultPage = 0, Action<List<CharacterArchivePageBase>, int> onChangePage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B59:
        UnresolvedCall();
        CallConstructor<CharacterArchive.PageController.<>c__DisplayClass32_0>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;

    B5:
        // cmp w25, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B8;
        UI.RenderTextureRenderer.Refresh(/* … */);
        if (x0 != 0) goto B5;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w20, #0
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.UI.Slider.set_maxValue(/* … */);
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B8;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        CharacterArchive.PageController.SetArrows(/* … */);
        CharacterArchive.PageController.UIFadeIn(/* … */);
        SRF.SRFTransformExtensions.DestroyChildren(/* … */);
        if (x24 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B19;
        // cmp w2, #1
        if (ArmCondition.LT) goto B20;
        System.Array.Clear(/* … */);
        goto B20;

    B19:

    B20:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w20, #1
        if (ArmCondition.LT) goto B32;
        if (x22 == 0) goto B53;

    B23:
        if (x26 == 0) goto B8;
        // cmp w25, w8
        if (ArmCondition.LT) goto B28;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x26 == 0) goto B8;

    B28:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, w9
        if (ArmCondition.HS) goto B52;
        if (x0 == 0) goto B8;
        UI.RenderTextureRenderer.GenerateTexture<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B8;
        UnresolvedCall();
        // cmp w20, w25
        if (ArmCondition.NE) goto B23;

    B32:
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        Menu.BookPageChanger.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B42;
        // cmp w2, #1
        if (ArmCondition.LT) goto B40;
        System.Array.Clear(/* … */);

    B40:
        // cmp w20, #1
        if (ArmCondition.GE) goto B43;
        goto B51;

    B42:
        // cmp w20, #1
        if (ArmCondition.LT) goto B51;

    B43:
        goto B45;

    B44:
        // cmp w20, w22
        if (ArmCondition.EQ) goto B51;

    B45:
        // fcmp s1, s2
        if (ArmCondition.LT) goto B44;
        CharacterArchive.PageController.GeneratePage(/* … */);
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B8;
        UI.RenderTextureRenderer.SetCanvasEnable(/* … */);
        // cmp w21, #1
        if (ArmCondition.GT) goto B44;
        if (x23 == 0) goto B8;
        CallIndirect(x9);
        CharacterArchive.PageController.SetInputActions(/* … */);
        goto B44;

    B51:
        return;

    B52:
        UnresolvedCall();

    B53:
        if (x20 == 0) goto B8;
        // cmp w8, #0
        if (ArmCondition.GT) goto B58;
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B8;

    B58:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    public void RefreshPage(int pageIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<CharacterArchive.PageController.<>c__DisplayClass30_0>(/* … */);
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CharacterArchive.PageController.RefreshPage(/* … */);
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UI.RenderTextureRenderer.SetCanvasEnable(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        return;

    B8:
        UnresolvedCall();
    }

    private void SetArrows(float index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // fcmp s8, s0
        UnresolvedCall();
        if (x8 == 0) goto B26;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B26;
        CallIndirect(x9);
        if (x8 == 0) goto B26;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B11;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B26;

    B9:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        goto B22;

    B11:
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B16;
        // fcmp s0, s8
        if (ArmCondition.LS) goto B23;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        goto B19;

    B16:
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;

    B19:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;

    B22:
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B23:
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B9;

    B26:
        UnresolvedCall();
    }

    private void SetInputActions(CharacterArchivePageBase page, int dummyIndex)
    {
        // Generated implementations: 11, 2664 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B83:
        UnresolvedCall();
        CallConstructor<CharacterArchive.PageController.<>c__DisplayClass37_0>(/* … */);
        if (x19 == 0) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B57;
        CallIndirect(x9);
        if (x0 == 0) goto B57;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B25;
        // cmp w12, w10
        if (ArmCondition.HS) goto B27;
        // cmp w12, w10
        if (ArmCondition.LO) goto B28;

    B11:
        // cmp x10, x9
        UnresolvedCall();
        if (x8 != 0) goto B29;
        goto B33;

    B13:
        if (x8 == 0) goto B57;

    B15:
        // cmp x24, x8
        if (ArmCondition.GE) goto B8;
        UnresolvedCall();
        CallConstructor<CharacterArchive.PageController.<>c__DisplayClass37_1>(/* … */);
        if (x21 == 0) goto B57;
        UnresolvedCall();
        if (x8 == 0) goto B57;
        // cmp x24, x9
        if (ArmCondition.HS) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B57;
        if (x0 == 0) goto B57;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B57;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B57;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 != 0) goto B15;
        goto B57;

    B25:
        UnresolvedCall();
        if (x8 != 0) goto B29;
        goto B33;

    B27:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B11;

    B28:
        UnresolvedCall();
        if (x8 == 0) goto B33;

    B29:
        // cmp w11, w10
        if (ArmCondition.LO) goto B33;
        // cmp x9, x8
        if (ArmCondition.NE) goto B33;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B58;

    B32:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B69;

    B33:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;

    B34:
        return;

    B35:
        if (x0 == 0) goto B57;

    B37:
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w24, w0
        if (ArmCondition.GE) goto B34;
        UnresolvedCall();
        CallConstructor<CharacterArchive.PageController.<>c__DisplayClass37_4>(/* … */);
        if (x21 == 0) goto B57;
        UnresolvedCall();
        if (x0 == 0) goto B57;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B57;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B57;
        if (x0 == 0) goto B57;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B57;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B57;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B57;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B57;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B57;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B57;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B57;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B57;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B57;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B57;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B57;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B57;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B57;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 != 0) goto B37;

    B57:
        UnresolvedCall();

    B58:
        if (x8 == 0) goto B57;

    B60:
        // cmp w22, w8
        if (ArmCondition.GE) goto B32;
        UnresolvedCall();
        CallConstructor<CharacterArchive.PageController.<>c__DisplayClass37_2>(/* … */);
        if (x21 == 0) goto B57;
        UnresolvedCall();
        if (x8 == 0) goto B57;
        // cmp w22, w9
        if (ArmCondition.HS) goto B82;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        // cmp w22, w9
        if (ArmCondition.HS) goto B82;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 != 0) goto B60;
        goto B57;

    B69:
        if (x8 == 0) goto B57;

    B71:
        // cmp w22, w8
        if (ArmCondition.GE) goto B33;
        UnresolvedCall();
        CallConstructor<CharacterArchive.PageController.<>c__DisplayClass37_3>(/* … */);
        if (x21 == 0) goto B57;
        UnresolvedCall();
        if (x8 == 0) goto B57;
        // cmp w22, w9
        if (ArmCondition.HS) goto B82;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        // cmp w22, w9
        if (ArmCondition.HS) goto B82;
        if (x22 == 0) goto B57;
        if (x0 == 0) goto B57;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 != 0) goto B71;
        goto B57;

    B82:
        UnresolvedCall();
    }

    private void UIFadeIn(int viewCount)
    {
        // Generated implementations: 1, 156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #0
        if (ArmCondition.LE) goto B8;
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);

    B8:
        if (x0 == 0) goto B10;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B10:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void UIFadeOut()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);
    }

    private bool get_showsUI()
    {
        return Result();
    }

    private void set_showsUI(bool value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 4.
}
