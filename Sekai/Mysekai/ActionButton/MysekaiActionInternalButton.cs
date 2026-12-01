// Sekai.Mysekai.ActionButton.MysekaiActionInternalButton
namespace Sekai.Mysekai.ActionButton;

class MysekaiActionInternalButton
{
    static MysekaiActionInternalButton()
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

    public MysekaiActionInternalButton()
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
        if (w8 == 0) goto B5;
        TailCall(Sekai.UI.CustomSelectableDefine.SetDefalutValue);

    B5:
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

    protected virtual void KillPressTween()
    {
        if (x0 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B3:
        return;
    }

    private IEnumerator LongPressCoroutine()
    {
        // Generated implementations: 6, 624 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    protected override void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.UI.Selectable.OnDisable(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 == 0) goto B8;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B5:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;

    B6:
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionInternalButton.OnFinishedControlSelectable);

    B7:
        Mysekai.ActionButton.MysekaiActionInternalButton.ShowCover(/* … */);
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B9:
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected override void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.UI.Selectable.OnEnable(/* … */);
        Mysekai.ActionButton.MysekaiActionInternalButton.HideCover(/* … */);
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
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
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

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B15;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UI.CustomSelectableDefine.CheckPointerClickAction(/* … */);
        if (w0 == 0) goto B9;
        UnityEngine.UI.Button.OnPointerClick(/* … */);

    B9:
        if (x1 == 0) goto B15;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        TailCall(Unresolved);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UI.CustomSelectableDefine.CheckPointerClickAction(/* … */);
        if (w0 == 0) goto B15;
        TailCall(UnityEngine.UI.Button.OnPointerClick);

    B15:
        return;
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B14;
        UnityEngine.UI.Selectable.OnPointerDown(/* … */);
        CallIndirect(x9);
        if (w0 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B6;
        goto B17;

    B6:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B16:
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;

    B9:
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionInternalButton.StartLongPressCoroutine);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B11:
        if (x0 == 0) goto B15;

    B17:
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        UnityEngine.UI.Selectable.OnPointerExit(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        Mysekai.ActionButton.MysekaiActionInternalButton.OnFinishedControlSelectable(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x1 == 0) goto B4;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        TailCall(Unresolved);

    B4:
        return;
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        UnityEngine.UI.Selectable.OnPointerUp(/* … */);
        Mysekai.ActionButton.MysekaiActionInternalButton.OnFinishedControlSelectable(/* … */);

    B2:
        if (x1 == 0) goto B4;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        TailCall(Unresolved);

    B4:
        return;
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
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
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

    private void StartLongPressCoroutine()
    {
        if (x1 == 0) goto B2;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.realtimeSinceStartup;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        TailCall(Unresolved);
    }

    private void StopLongPressCoroutine()
    {
        if (x1 == 0) goto B5;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        TailCall(Unresolved);

    B5:
        return;
    }

    public Graphic get_CoverImage()
    {
        return Result();
    }

    public bool get_EnableLongPress()
    {
        return Result();
    }

    public SeType get_SE()
    {
        return Result();
    }

    public void set_CoverImage(Graphic value)
    {
        TailCall(Unresolved);
    }

    public void set_EnableLongPress(bool value)
    {
        return;
    }

    public void set_SE(SeType value)
    {
        return;
    }

}
