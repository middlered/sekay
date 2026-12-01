// Sekai.Menu.BookPageChanger
namespace Sekai.Menu;

class BookPageChanger
{
    public BookPageChanger()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private Vector2 CalcMoveValue(PointerEventData eventData, bool isInputEnd)
    {
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        if (x0 == 0) goto B12;

    B4:
        // cmp w22, w8
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x8, x19
        if (ArmCondition.EQ) goto B19;
        if (x0 != 0) goto B4;

    B12:
        UnresolvedCall();

    B13:
        if ((w20 & (1UL << 0)) != 0) goto B36;
        if (x19 == 0) goto B12;
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        goto B30;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B29;
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();

    B29:

    B30:
        return Result();
    }

    private void InitAutoInterval()
    {
        return;
    }

    private void InitByMode()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;

    B2:
        return;
    }

    public void Next()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        SoundManager.PlaySEOneShot(/* … */);
        if (x19 == 0) goto B13;
        // cmp w8, #0
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.GE) goto B7;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B10;
        goto B9;

    B7:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B11;

    B9:
        // tst x8, #1
        goto B12;

    B10:
        goto B12;

    B11:

    B12:
        TailCall(Sekai.UI.Book.BookView.SetPageAnim);

    B13:
        UnresolvedCall();
    }

    public virtual void OnBeginDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        return;

    B7:
        Menu.BookPageChanger.CalcMoveValue(/* … */);
        // cmp w20, #1
        if (ArmCondition.NE) goto B4;
        _ = UnityEngine.Screen.dpi;

    B4:
        TailCall(Sekai.Menu.BookPageChanger.OnMove);
    }

    public virtual void OnDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        return;

    B7:
        Menu.BookPageChanger.CalcMoveValue(/* … */);
        // cmp w20, #1
        if (ArmCondition.NE) goto B4;
        _ = UnityEngine.Screen.dpi;

    B4:
        TailCall(Sekai.Menu.BookPageChanger.OnMove);
    }

    public virtual void OnEndDrag(PointerEventData eventData)
    {
        Menu.BookPageChanger.CalcMoveValue(/* … */);
        // cmp w20, #0
        _ = UnityEngine.Screen.width;
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        _ = UnityEngine.Screen.dpi;

    B2:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.localScale;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B11;
        // fcmp s8, s0
        if (ArmCondition.MI) goto B7;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B7;

    B7:
        if (x19 == 0) goto B18;
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.GE) goto B12;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B15;
        goto B14;

    B11:
        return;

    B12:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B16;

    B14:
        // tst x8, #1
        goto B17;

    B15:
        goto B17;

    B16:

    B17:
        TailCall(Sekai.UI.Book.BookView.SetPageAnim);

    B18:
        UnresolvedCall();
    }

    private void OnInputAction(PointerEventData eventData, bool isInputEnd)
    {
        Menu.BookPageChanger.CalcMoveValue(/* … */);
        // cmp w20, #1
        if (ArmCondition.NE) goto B2;
        _ = UnityEngine.Screen.dpi;

    B2:
        TailCall(Sekai.Menu.BookPageChanger.OnMove);
    }

    private void OnMove(Vector2 move)
    {
        if ((w8 & (1UL << 0)) == 0) goto B45;
        if ((w8 & (1UL << 0)) == 0) goto B46;

    B43:
        // fcmp s8, s0
        if (ArmCondition.EQ) goto B5;
        goto B6;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B46:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.NE) goto B6;

    B5:
        // fcmp s9, s0
        if (ArmCondition.EQ) goto B37;

    B6:
        if (x0 == 0) goto B40;
        _ = UnityEngine.Transform.localScale;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B12;
        if (x8 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        _ = UnityEngine.Screen.width;
        if (x20 == 0) goto B40;
        // cmp w23, #0
        UI.Book.BookView.AddCurrentPageIndex(/* … */);
        goto B14;

    B12:
        if (x20 == 0) goto B40;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B14:
        if (x0 == 0) goto B40;
        _ = UnityEngine.Transform.localScale;
        // fcmp s8, #0.0
        if (ArmCondition.PL) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x20 == 0) goto B40;

    B20:
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B21:
        if (x20 == 0) goto B40;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s0, s8
        if (ArmCondition.LE) goto B30;
        if (x0 == 0) goto B40;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B27;
        if (x20 == 0) goto B40;
        _ = UnityEngine.RectTransform.anchoredPosition;
        goto B29;

    B27:
        if (x20 == 0) goto B40;
        _ = UnityEngine.RectTransform.anchoredPosition;

    B29:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B30:
        if (x0 == 0) goto B40;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B40;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s0, s8
        if (ArmCondition.LE) goto B37;
        if (x0 == 0) goto B40;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s1, #0.0
        if (ArmCondition.LE) goto B38;
        if (x20 == 0) goto B40;
        _ = UnityEngine.RectTransform.anchoredPosition;
        goto B20;

    B37:
        return;

    B38:
        if (x20 == 0) goto B40;
        _ = UnityEngine.RectTransform.anchoredPosition;
        goto B20;

    B40:
        UnresolvedCall();
    }

    public void OnPinchScale(PointerGestureData data)
    {
        if (x1 == 0) goto B12;
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B14;

    B2:
        return;

    B14:
        if (x20 == 0) goto B12;
        _ = UnityEngine.Transform.localScale;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = ClientConfig.Inventory.PamphletPinchOutMinScale;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.localScale;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B8;
        _ = ClientConfig.Inventory.PamphletPinchOutMinScale;
        _ = ClientConfig.Inventory.PamphletPinchOutMinScale;
        if (x20 != 0) goto B11;
        goto B12;

    B8:
        if (x20 == 0) goto B12;
        _ = UnityEngine.Transform.localScale;
        _ = ClientConfig.Inventory.PamphletPinchOutMaxScale;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B2;
        _ = ClientConfig.Inventory.PamphletPinchOutMaxScale;
        _ = ClientConfig.Inventory.PamphletPinchOutMaxScale;
        if (x20 == 0) goto B12;

    B11:
        TailCall(UnityEngine.Transform.set_localScale);

    B12:
        UnresolvedCall();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B12;

    B6:
        if (w8 == 0) goto B13;

    B7:
        _ = UnityEngine.EventSystems.EventSystem.current;
        if (x0 == 0) goto B14;

    B8:
        // fcmp s0, s1
        if (ArmCondition.GT) goto B11;
        if (x8 == 0) goto B11;
        TailJumpIndirect(x2);

    B11:
        return;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B13:
        UnresolvedCall();
        _ = UnityEngine.EventSystems.EventSystem.current;
        if (x0 != 0) goto B8;

    B14:
        UnresolvedCall();
    }

    public void Prev()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        SoundManager.PlaySEOneShot(/* … */);
        if (x19 == 0) goto B13;
        // cmp w8, #0
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.GE) goto B7;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B10;
        goto B9;

    B7:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B11;

    B9:
        // tst x8, #1
        goto B12;

    B10:
        goto B12;

    B11:

    B12:
        TailCall(Sekai.UI.Book.BookView.SetPageAnim);

    B13:
        UnresolvedCall();
    }

    public void Release()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.Book.BookView.Release);

    B5:
        UnresolvedCall();
    }

    private void SetPage(int pageIndex)
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.Book.BookView.set_CurrentPageIndex);

    B8:
        UnresolvedCall();
    }

    public void SetPageAnim(float value)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.Book.BookView.SetPageAnim);

    B5:
        UnresolvedCall();
    }

    public void Setup(List<Texture> textures, bool isHalf = false, bool isCanClose = true, int defaultPage = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B14;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.rect;
        if (x24 == 0) goto B14;
        UI.Book.BookView.Setup(/* … */);
        if (x21 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        // cmp w22, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (w22 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        Menu.BookPageChanger.SetPage(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void Setup(PamphletBuildData buildData)
    {
        if (x1 == 0) goto B5;
        TailCall(Sekai.Menu.BookPageChanger.Setup);

    B5:
        UnresolvedCall();
    }

    public int get_CurrentPage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (w8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        System.Math.Round(/* … */);
        // fcmp d0, d1
        return Result();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        goto B6;

    B10:
        UnresolvedCall();
    }

    public float get_CurrentPosition()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.Book.BookView.get_CurrentPosition);

    B5:
        UnresolvedCall();
    }

    public Action<float> get_OnChangePageCell()
    {
        return Result();
    }

    public Action get_OnClick()
    {
        return Result();
    }

    public Action<BookView, float> get_OnSetCurrentPage()
    {
        return Result();
    }

    public int get_ViewCount()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.Book.BookView.get_ViewCount);

    B5:
        UnresolvedCall();
    }

    public void set_OnChangePageCell(Action<float> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClick(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnSetCurrentPage(Action<BookView, float> value)
    {
        TailCall(Unresolved);
    }

}
