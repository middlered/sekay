// Sekai.UI.Dialog.CommentListDialogCellBase
namespace Sekai.UI.Dialog;

class CommentListDialogCellBase
{
    protected CommentListDialogCellBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual void Awake()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        return;
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetBodyText(string body)
    {
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    public void SetBodyTextHorizontalOverflow(HorizontalWrapMode wrapMode)
    {
        // cmp w1, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.UI.Dialog.CommentListDialogCellBase.SetOverflowText);

    B2:
        return;
    }

    protected virtual void SetCommentToggle(bool isOpen)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;

    B4:
        return;

    B5:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B4;
        CallIndirect(x9);
        return;
    }

    private void SetOverflowText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B20;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x20 == 0) goto B20;
        CallIndirect(x9);
        // fcmp s8, s0
        if (ArmCondition.MI) goto B19;
        if (x21 == 0) goto B20;
        // cmp w8, #0x29
        if (ArmCondition.LT) goto B10;
        System.String.Substring(/* … */);

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        if (x0 == 0) goto B20;

    B14:
        if ((w22 & (1UL << 31)) != 0) goto B19;
        if (x21 == 0) goto B20;
        System.String.Remove(/* … */);
        if (x0 == 0) goto B20;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        CallIndirect(x9);
        // fcmp s8, s0
        if (ArmCondition.HI) goto B14;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public void SetUserNameText(string userName)
    {
        System.String.IsNullOrEmpty(/* … */);
        if (w8 == 0) goto B4;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected virtual void SetupToggle(Nullable<bool> toggleArrowStatus)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if (w8 == 0) goto B19;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B31;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);

    B16:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B31;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B19:
        if (x0 == 0) goto B31;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnityEngine.Object.Destroy(/* … */);
        return;

    B27:
        if (w8 != 0) goto B23;
        goto B22;

    B29:
        if (w8 != 0) goto B26;
        goto B25;

    B31:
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

    public Action<bool> get_OnChangeToggleButton()
    {
        return Result();
    }

    public bool get_isDrag()
    {
        return Result();
    }

    public void set_OnChangeToggleButton(Action<bool> value)
    {
        TailCall(Unresolved);
    }

    public void set_isDrag(bool value)
    {
        return;
    }

}
