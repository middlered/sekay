// Sekai.UI.CustomButton
namespace Sekai.UI;

class CustomButton
{
    static CustomButton()
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Lazy<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public CustomButton()
    {
        TailCall(UnityEngine.UI.Button..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.UI.Selectable.Awake(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Transform.localScale;
        if (w8 == 0) goto B12;
        TailCall(Sekai.UI.CustomSelectableDefine.SetDefalutValue);

    B12:
        UnresolvedCall();
        TailCall(Sekai.UI.CustomSelectableDefine.SetDefalutValue);

    B6:
        UnresolvedCall();
    }

    public void ChangeOtherSE(string seName)
    {
        TailCall(Unresolved);
    }

    protected virtual void CustomPointerDown()
    {
        return;
    }

    protected virtual void CustomPointerUp()
    {
        return;
    }

    protected void ForceReleasePress()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        InputManager.ReleaseTouchControl(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        InputManager.IsControllingSelectable(/* … */);
        if (w0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        InputManager.FinishControlSelectable(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        InputManager.CancelLongPressCheck(/* … */);

    B12:
        if (x0 == 0) goto B15;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B15;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B15:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x8 == 0) goto B20;
        goto B26;

    B20:
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        goto B27;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B24:
        if (x0 == 0) goto B29;

    B26:
        CallIndirect(x9);

    B27:

    B28:
        return;

    B29:
        UnresolvedCall();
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

    private UniTask HoldRepeatUniTask(CancellationToken token)
    {
        // Async MoveNext: 2140 bytes, 141 blocks, 59 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.TimeSpan.FromSeconds x2
        // Generated implementations: 2, 2152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected virtual void KillPressTween()
    {
        if (x0 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B3:
        return;
    }

    protected override void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.UI.Selectable.OnDisable(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        if (w8 == 0) goto B9;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B5:
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.InputManager.FinishControlSelectable);

    B8:
        UI.CustomButton.ShowCover(/* … */);
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B10:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    protected override void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.UI.Selectable.OnEnable(/* … */);
        UI.CustomButton.HideCover(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnFinishedControlSelectable()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B5;
        CallIndirect(x9);
        return;

    B5:
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        return;

    B11:
        UnresolvedCall();
    }

    private void OnHoldPress()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UI.CustomSelectableDefine.PlaySE(/* … */);
        TailCall(CP.SystemUtility.SafeCallback);

    B6:
        return;
    }

    private void OnLongPress()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        SoundManager.PlaySEOneShot(/* … */);
        TailCall(CP.SystemUtility.SafeCallback);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        InputManager.EnableTouchControl(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B25:
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        InputManager.ReleaseTouchControl(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        UI.CustomSelectableDefine.CheckPointerClickAction(/* … */);
        if (w0 == 0) goto B13;
        UnityEngine.UI.Button.OnPointerClick(/* … */);

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        TailCall(Sekai.InputManager.CancelLongPressCheck);

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        UI.CustomSelectableDefine.CheckPointerClickAction(/* … */);
        if (w0 == 0) goto B19;
        TailCall(UnityEngine.UI.Button.OnPointerClick);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public override void OnPointerDown(PointerEventData eventData)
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
        if (ArmCondition.EQ) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        InputManager.EnableControledTouchCount(/* … */);
        if (w0 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        _ = InputManager.ControledSelectable;
        if (w0 == 0) goto B8;

    B28:
        // cmp w8, #1
        if (ArmCondition.NE) goto B37;

    B8:
        UnityEngine.UI.Selectable.OnPointerDown(/* … */);
        CallIndirect(x9);
        if (w0 == 0) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        InputManager.RegisterTouchControl(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B27;
        InputManager.StartControlSelectable(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B30;
        goto B21;

    B37:

    B38:
        return;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;
        if (x0 == 0) goto B27;

    B21:
        CallIndirect(x9);

    B33:
        // cmp w8, #1
        if (ArmCondition.NE) goto B40;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        InputManager.CancelLongPressCheck(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B27;
        // cmp x8, #0
        InputManager.StartLongPressCheck(/* … */);

    B40:
        // cmp w8, #1
        if (ArmCondition.NE) goto B38;
        if (x0 == 0) goto B43;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B43:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B27;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.UI.Selectable.OnPointerExit(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        InputManager.EnableTouchControl(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        InputManager.ReleaseTouchControl(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        InputManager.FinishControlSelectable(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        InputManager.CancelLongPressCheck(/* … */);

    B16:
        if (x0 == 0) goto B18;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B18:
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        InputManager.EnableTouchControl(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;

    B6:
        UnityEngine.UI.Selectable.OnPointerUp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        InputManager.FinishControlSelectable(/* … */);

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        InputManager.CancelLongPressCheck(/* … */);
        if (x0 == 0) goto B14;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B14:
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    private void PlayPressEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (x0 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
    }

    private void PlayReleaseEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (x0 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
    }

    public void ResetScale()
    {
        CallIndirect(x9);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.set_localScale);

    B2:
        UnresolvedCall();
    }

    public void ScalePointerDown()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetActive(bool isActive)
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B13;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B11;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetHoldRepeatEvent(Action action)
    {
        TailCall(Unresolved);
    }

    public void SetInteraction(ButtonViewInteractionBase buttonViewInteraction)
    {
        TailCall(Unresolved);
    }

    public void SetInterval(InputManager.IntervalUseType intervalType)
    {
        return;
    }

    public void SetPressScaleRatio(float ratio)
    {
        return;
    }

    public void ShowCover()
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (w9 == 0) goto B49;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B49:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B36;
        _ = System.Lazy<__Il2CppFullySharedGenericType>.Value;
        if (x20 == 0) goto B36;
        CallIndirect(x9);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);

    B17:
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if ((w9 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x0 == 0) goto B32;
        _ = System.Lazy<__Il2CppFullySharedGenericType>.Value;
        CallIndirect(x9);
        goto B19;

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        return;

    B32:
        UnresolvedCall();
        goto B35;

    B33:
        UnresolvedCall();
        goto B35;

    B34:
        UnresolvedCall();

    B35:

    B36:
        UnresolvedCall();
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B5;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void StopHoldRepeat()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        TailCall(Unresolved);
    }

    public Vector3 get_BaseScale()
    {
        return Result();
    }

    protected ButtonViewInteractionBase get_ButtonViewInteraction()
    {
        return Result();
    }

    public Graphic get_CoverImage()
    {
        return Result();
    }

    public bool get_EnableHoldRepeat()
    {
        return Result();
    }

    public bool get_EnableLongPress()
    {
        return Result();
    }

    public GraphicRaycaster get_GraphicRaycaster()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if ((w8 & (1UL << 0)) == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B4:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public float get_HoldRepeatInterval()
    {
        return Result();
    }

    public SeType get_SE()
    {
        return Result();
    }

    public CustomButton.ShapeType get_Shape()
    {
        return Result();
    }

    public CustomImage get_ShapeButtonImage()
    {
        return Result();
    }

    public CustomImage get_ShapeRectDotImage()
    {
        return Result();
    }

    public CustomText get_ShapeRectText()
    {
        return Result();
    }

    public void set_BaseScale(Vector3 value)
    {
        return;
    }

    public void set_CoverImage(Graphic value)
    {
        TailCall(Unresolved);
    }

    public void set_EnableHoldRepeat(bool value)
    {
        return;
    }

    public void set_EnableLongPress(bool value)
    {
        return;
    }

    public void set_HoldRepeatInterval(float value)
    {
        return;
    }

    public void set_SE(SeType value)
    {
        return;
    }

    public void set_Shape(CustomButton.ShapeType value)
    {
        return;
    }

    public void set_ShapeButtonImage(CustomImage value)
    {
        TailCall(Unresolved);
    }

    public void set_ShapeRectDotImage(CustomImage value)
    {
        TailCall(Unresolved);
    }

    public void set_ShapeRectText(CustomText value)
    {
        TailCall(Unresolved);
    }

}
