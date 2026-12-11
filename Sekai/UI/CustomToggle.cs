// Sekai.UI.CustomToggle
namespace Sekai.UI;

class CustomToggle
{
    public CustomToggle()
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Lazy<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B10;
        UnresolvedCall();
        TailCall(UnityEngine.UI.Toggle..ctor);

    B10:
        UnresolvedCall();
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        UnityEngine.UI.Selectable.Awake(/* … */);
        if (w8 == 0) goto B8;

    B7:
        TailCall(Sekai.UI.CustomSelectableDefine.SetDefalutValue);

    B3:
        UnresolvedCall();
        UnityEngine.UI.Selectable.Awake(/* … */);
        if (w8 != 0) goto B7;

    B8:
        UnresolvedCall();
        TailCall(Sekai.UI.CustomSelectableDefine.SetDefalutValue);
    }

    public void HideCover()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B6:
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);

    B12:
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B14;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
        goto B27;

    B26:
        UnresolvedCall();

    B27:

    B28:
        UnresolvedCall();
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.UI.Toggle.OnDisable(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B6;
        _ = System.Lazy<__Il2CppFullySharedGenericType>.Value;
        UI.CustomToggle.ShowCover(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnEnable()
    {
        UnityEngine.UI.Toggle.OnEnable(/* … */);
        TailCall(Sekai.UI.CustomToggle.HideCover);
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B18;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B18:
        if (w8 == 0) goto B21;
        UI.CustomSelectableDefine.CheckPointerClickAction(/* … */);
        if (w0 != 0) goto B11;
        goto B13;

    B21:
        UnresolvedCall();
        UI.CustomSelectableDefine.CheckPointerClickAction(/* … */);
        if (w0 == 0) goto B13;

    B11:
        UnityEngine.UI.Toggle.OnPointerClick(/* … */);
        if (x8 == 0) goto B13;
        TailJumpIndirect(x2);

    B13:
        return;
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        UnityEngine.UI.Selectable.OnPointerDown(/* … */);
        _ = UnityEngine.UI.Selectable.currentSelectionState;
        // cmp w0, #2
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        UnityEngine.UI.Selectable.OnPointerUp(/* … */);
        _ = UnityEngine.UI.Selectable.currentSelectionState;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B3;
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;
    }

    public void SetCaptionText(string caption)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B11:
        if (x20 == 0) goto B8;
        UITextUtility.ChangeNonBreakingSpace(/* … */);
        TailJumpIndirect(x3);

    B8:
        UnresolvedCall();
    }

    public void SetOptionalCoverImage(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        // cmp w19, w21
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:
        return;
    }

    private void ShowCover(Color color)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B25;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B6:
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);

    B12:
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        CallIndirect(x9);
        goto B15;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
