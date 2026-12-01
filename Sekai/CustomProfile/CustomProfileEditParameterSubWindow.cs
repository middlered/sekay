// Sekai.CustomProfile.CustomProfileEditParameterSubWindow
namespace Sekai.CustomProfile;

class CustomProfileEditParameterSubWindow
{
    public CustomProfileEditParameterSubWindow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private void ApplyShapeParameterLayout(bool isIconOther)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (x0 == 0) goto B11;
        _ = UnityEngine.RectTransform.anchoredPosition;

    B3:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if ((w20 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B8:

    B9:
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B11:
        UnresolvedCall();
    }

    private void ChangeBackground(CustomProfileEditParameterSubWindow.BackgroundSize size)
    {
        if (w1 == 0) goto B4;
        // cmp w1, #1
        if (ArmCondition.NE) goto B6;
        if (x20 != 0) goto B8;
        goto B10;

    B4:
        if (x20 != 0) goto B8;
        goto B10;

    B6:
        if (x0 == 0) goto B10;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B10;

    B8:
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x19 == 0) goto B10;
        _ = UnityEngine.RectTransform.sizeDelta;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B10:
        UnresolvedCall();
    }

    public void ChangeEditTarget(ProfileContentViewBase target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B72:
        UnresolvedCall();
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B4:
        UnresolvedCall();

    B5:
        CallIndirect(x8);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B73;

    B69:
        if ((w9 & (1UL << 0)) != 0) goto B73;

    B11:
        UnresolvedCall();

    B73:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B6;
        if (x9 == 0) goto B4;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;
        goto B4;

    B18:
        goto B5;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B89;
        CallIndirect(x9);
        // cmp w0, #7
        if (ArmCondition.EQ) goto B85;
        // cmp w0, #9
        // ccmp w0, #0xe, #4, ne
        if (ArmCondition.NE) goto B26;
        if (x0 == 0) goto B89;
        UnresolvedCall();
        if (x21 == 0) goto B89;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x21 == 0) goto B89;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        CallIndirect(x9);
        // cmp w0, #0xe
        CustomProfile.CustomProfileEditParameterSubWindow.ApplyShapeParameterLayout(/* … */);

    B26:
        if (x0 == 0) goto B89;

    B78:
        _ = UnityEngine.Component.gameObject;
        CallIndirect(x9);
        if (x21 == 0) goto B89;
        // cmp w0, #7
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B89;
        _ = UnityEngine.Component.gameObject;
        CallIndirect(x9);
        // cmp w0, #9
        if (ArmCondition.NE) goto B81;
        goto B82;

    B81:
        CallIndirect(x9);
        // cmp w0, #0xe

    B82:
        if (x21 == 0) goto B89;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B89;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B39;

    B37:
        UnresolvedCall();

    B38:
        CallIndirect(x8);

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if ((w9 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B70:
        if ((w9 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B90;
        if (x9 == 0) goto B37;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;
        goto B37;

    B51:
        goto B38;

    B52:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B84:
        CustomProfile.CustomProfileEditParameterSubWindow.UpdateParameters(/* … */);
        return;

    B85:
        if (x0 == 0) goto B89;
        UnresolvedCall();
        if (x21 == 0) goto B89;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x21 == 0) goto B89;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 != 0) goto B78;

    B89:
        UnresolvedCall();

    B90:
        UnresolvedCall();
        goto B59;
        goto B59;
        goto B64;
        goto B64;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        goto B68;
        goto B64;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B84;
        UnresolvedCall();

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Close()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);
        TailCall(Sekai.SubWindowDialog.Close);

    B4:
        UnresolvedCall();
    }

    protected override void CloseProcess()
    {
        TailJumpIndirect(x2);
    }

    public void ResetOnClickCloseEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);
    }

    public void SetOnClickCloseEvent(UnityAction onclick)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);
    }

    public override void Setup(CustomProfileSubWindowData data)
    {
        if (x1 == 0) goto B4;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.CustomProfile.CustomProfileEditParameterSubWindow.ChangeEditTarget);

    B4:
        UnresolvedCall();
    }

    public override void Show()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);
        TailCall(Sekai.SubWindowDialog.Show);

    B2:
        UnresolvedCall();
    }

    public void UpdateParameters()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B4:
        UnresolvedCall();

    B5:
        CallIndirect(x8);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B21;
        if (x9 == 0) goto B4;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;
        goto B4;

    B18:
        goto B5;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public ProfileContentViewBase get_EditTarget()
    {
        return Result();
    }

    public Action<ProfileContentViewBase> get_OnUpdateTarget()
    {
        return Result();
    }

    public void set_OnUpdateTarget(Action<ProfileContentViewBase> value)
    {
        TailCall(Unresolved);
    }

}
