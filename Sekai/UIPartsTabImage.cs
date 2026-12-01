// Sekai.UIPartsTabImage
namespace Sekai;

class UIPartsTabImage
{
    public UIPartsTabImage()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.localScale;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B7:
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        UIPartsTabImage.On(/* … */);
        return;

    B10:
        UIPartsTabImage.Off(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void Change(bool isOn)
    {
        if (w1 == 0) goto B2;
        TailCall(Sekai.UIPartsTabImage.On);

    B2:
        TailCall(Sekai.UIPartsTabImage.Off);
    }

    private void KillPressTween()
    {
        if (x0 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B3:
        return;
    }

    private void Off()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x19 == 0) goto B9;
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    private void On()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x19 == 0) goto B9;
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    protected void OnDisable()
    {
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Transform.set_localScale);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    protected void OnEnable()
    {
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Transform.set_localScale);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void OnPointerDown(PointerEventData pointerEventData)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B9:
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        TailCall(Unresolved);

    B10:
        return;
    }

    public void OnPointerUp(PointerEventData pointerEventData)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        TailCall(Unresolved);

    B9:
        return;
    }

    private void ResetScale()
    {
        if (x0 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B3:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_localScale);

    B5:
        UnresolvedCall();
    }

    private void ScalePointerDown()
    {
        if (x0 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        TailCall(Unresolved);
    }

    private void ScalePointerUp()
    {
        if (x0 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B3:
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        TailCall(Unresolved);
    }

    public Vector3 get_BaseScale()
    {
        return Result();
    }

    public bool get_IsOn()
    {
        return Result();
    }

    public bool get_IsShowBadge()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B3:
        UnresolvedCall();
    }

    public void set_BaseScale(Vector3 value)
    {
        return;
    }

    public void set_IsOn(bool value)
    {
        if (w1 == 0) goto B2;
        TailCall(Sekai.UIPartsTabImage.On);

    B2:
        TailCall(Sekai.UIPartsTabImage.Off);
    }

    public void set_IsShowBadge(bool value)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

}
