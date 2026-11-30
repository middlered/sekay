// Sekai.Live2D.Live2DEyeBlinkController
namespace Sekai.Live2D;

class Live2DEyeBlinkController
{
    public Live2DEyeBlinkController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private float EveValueGetter()
    {
        return Result();
    }

    private void EveValueSetter(float v)
    {
        return;
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        CallIndirect(x9);
        return;

    B9:
        UnresolvedCall();
    }

    private void PlayAutoMode()
    {
        if (w8 == 0) goto B3;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B13;
        goto B5;

    B3:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, #0.0
        if (ArmCondition.PL) goto B13;

    B5:
        _ = UnityEngine.Time.deltaTime;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B11;
        goto B11;

    B9:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B11;
        // cmp w8, #0
        UnityEngine.Random.Range(/* … */);

    B11:
        if (x8 == 0) goto B14;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void PlayCommand(float closingTime, float closedTime, float openingTime)
    {
        // Generated implementations: 2, 48 bytes total.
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
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnStart<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Insert(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);

    B6:
        return;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        TailCall(CP.LogUtility.LogException);

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void PlayCommandMode()
    {
        // cmp w8, #2
        if (ArmCondition.NE) goto B2;

    B2:
        if (x8 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
    }

    public void Reset()
    {
        return;
    }

    public void Sleep()
    {
        if (w8 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;

    B2:
        return;

    B3:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B2;

    B4:
        return;
    }

    private void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    public void WakeUp()
    {
        // cmp w8, #3
        if (ArmCondition.NE) goto B2;

    B2:
        return;
    }

    public Live2DEyeBlinkController.Status get_CurrentStatus()
    {
        return Result();
    }

    public float get_MaximumDeviation()
    {
        return Result();
    }

    public float get_Mean()
    {
        return Result();
    }

    public float get_Speed()
    {
        return Result();
    }

    public void set_MaximumDeviation(float value)
    {
        return;
    }

    public void set_Mean(float value)
    {
        return;
    }

    public void set_Speed(float value)
    {
        return;
    }

}
