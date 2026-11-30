// Sekai.UI.CustomInputField
namespace Sekai.UI;

class CustomInputField
{
    public CustomInputField()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.UI.InputField..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.UI.InputField..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.UI.Selectable.Awake(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UI.CustomSelectableDefine.SetDefalutValue(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.UI.InputField.OnValidateInput>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B6;
        // cmp x9, x1
        if (ArmCondition.NE) goto B7;

    B6:
        TailCall(UnityEngine.UI.InputField.set_onValidateInput);

    B7:
        UnresolvedCall();
    }

    protected override void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.UI.InputField.OnValidateInput>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B4;
        // cmp x9, x1
        if (ArmCondition.NE) goto B5;

    B4:
        TailCall(UnityEngine.UI.InputField.set_onValidateInput);

    B5:
        UnresolvedCall();
    }

    protected override void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.UI.InputField.OnDisable(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.InputManager.FinishControlSelectable);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void OnEndEdit(string str)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        if (x20 == 0) goto B15;
        // cmp w9, w8
        if (ArmCondition.LE) goto B6;
        return;

    B6:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B8;
        if (w8 == 0) goto B9;

    B8:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B15:
        UnresolvedCall();
    }

    private void OnFinishedControlSelectable()
    {
        return;
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        InputManager.EnableTouchControl(/* … */);
        if (w0 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        InputManager.ReleaseTouchControl(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UI.CustomSelectableDefine.CheckPointerClickAction(/* … */);
        if (w0 == 0) goto B10;
        TailCall(UnityEngine.UI.InputField.OnPointerClick);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        InputManager.EnableControledTouchCount(/* … */);
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = InputManager.ControledSelectable;
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:

    B8:
        return;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        InputManager.RegisterTouchControl(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B12;
        InputManager.StartControlSelectable(/* … */);
        TailCall(UnityEngine.UI.InputField.OnPointerDown);

    B12:
        UnresolvedCall();
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.UI.Selectable.OnPointerExit(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        InputManager.EnableTouchControl(/* … */);
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        InputManager.ReleaseTouchControl(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.InputManager.FinishControlSelectable);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        InputManager.EnableTouchControl(/* … */);
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        InputManager.FinishControlSelectable(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    protected char ValidateInput(string text, int charIndex, char addedChar)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Char.ToString(/* … */);
        _ = System.Environment.NewLine;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (w8 == 0) goto B9;
        if (w8 == 0) goto B10;
        System.Char.IsSurrogate(/* … */);
        if (w0 == 0) goto B9;

    B8:

    B9:
        return Result();

    B10:
        UnresolvedCall();
        System.Char.IsSurrogate(/* … */);
        if (w0 != 0) goto B8;
        goto B9;
    }

}
