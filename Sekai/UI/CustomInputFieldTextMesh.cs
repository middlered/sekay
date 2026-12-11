// Sekai.UI.CustomInputFieldTextMesh
namespace Sekai.UI;

class CustomInputFieldTextMesh
{
    public CustomInputFieldTextMesh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if (w8 == 0) goto B4;
        TailCall(TMPro.TMP_InputField..ctor);

    B4:
        UnresolvedCall();
        TailCall(TMPro.TMP_InputField..ctor);
    }

    private void ApplyValidatedTextIfValid(string target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        NGWordChecker.CheckNGWords(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return;

    B7:
        TailCall(Unresolved);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.UI.Selectable.Awake(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UI.CustomSelectableDefine.SetDefalutValue(/* … */);
        UnresolvedCall();
        CallConstructor<TMPro.TMP_InputField.OnValidateInput>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B11;
        // cmp x9, x1
        if (ArmCondition.NE) goto B7;

    B11:
        TMPro.TMP_InputField.set_onValidateInput(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        TailCall(Unresolved);

    B13:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    protected override void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<TMPro.TMP_InputField.OnValidateInput>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B7;
        // cmp x9, x1
        if (ArmCondition.NE) goto B5;

    B7:
        TMPro.TMP_InputField.set_onValidateInput(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.RemoveListener);

    B9:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    protected override void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TMPro.TMP_InputField.OnDisable(/* … */);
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
        if (ArmCondition.LT) goto B17;
        if (x20 == 0) goto B15;
        // cmp w9, w8
        if (ArmCondition.LE) goto B17;
        return;

    B17:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        NGWordChecker.CheckNGWords(/* … */);
        if (w0 == 0) goto B6;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        TailCall(Sekai.NGWordChecker.ShowNGWordSubWindow);

    B6:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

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
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UI.CustomSelectableDefine.CheckPointerClickAction(/* … */);
        if (w0 == 0) goto B10;
        TailCall(TMPro.TMP_InputField.OnPointerClick);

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
        if (x0 == 0) goto B16;
        InputManager.EnableControledTouchCount(/* … */);
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        _ = InputManager.ControledSelectable;
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:

    B8:
        return;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        InputManager.RegisterTouchControl(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B16;
        InputManager.StartControlSelectable(/* … */);
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (w0 == 0) goto B14;
        TMPro.TMP_InputField.OnPointerDown(/* … */);

    B14:
        TMPro.TMP_InputField.OnPointerDown(/* … */);
        if (x8 == 0) goto B8;
        TailJumpIndirect(x2);

    B16:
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

    public override void OnSelect(BaseEventData eventData)
    {
        TMPro.TMP_InputField.OnSelect(/* … */);
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnValueChangedInternal(string currentText)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        NGWordChecker.CheckNGWords(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return;

    B7:
        TailCall(Unresolved);
    }

    public void SetActive(bool active)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetAllowEmpty(bool isAllow)
    {
        return;
    }

    public void SetOnSelect(Action OnSelect)
    {
        TailCall(Unresolved);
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Char.IsSurrogate(/* … */);
        if (w0 == 0) goto B9;

    B9:
        return Result();
    }

}
