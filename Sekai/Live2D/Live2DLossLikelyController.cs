// Sekai.Live2D.Live2DLossLikelyController
namespace Sekai.Live2D;

class Live2DLossLikelyController
{
    public Live2DLossLikelyController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailJumpIndirect(x2);
    }

    public override void Destroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B5:
        if (w8 == 0) goto B10;

    B6:
        UnityEngine.Object.Destroy(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        return;

    B8:
        DG.Tweening.TweenExtensions.Kill(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B10:
        UnresolvedCall();
        goto B6;

    B11:
        UnresolvedCall();
    }

    public override void Setup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        UnityEngine.Resources.Load<object>(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x21 == 0) goto B13;
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B13;
        UnityEngine.Material.GetColor(/* … */);
        Live2D.Live2DLossLikelyController.StartAlphaAnimation(/* … */);
        UnityEngine.Random.Range(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void StartAlphaAnimation()
    {
        // Generated implementations: 2, 180 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Random.Range(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetLoops<object>(/* … */);
        UnityEngine.Random.Range(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Random.Range(/* … */);
        // cmp w0, #0x31
        if (ArmCondition.GT) goto B7;
        UnityEngine.Random.Range(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B18;
        UnityEngine.Material.SetTextureOffset(/* … */);

    B7:
        UnityEngine.Random.Range(/* … */);
        // cmp w0, #0x96
        if (ArmCondition.LT) goto B13;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B13;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B18;
        UnityEngine.Material.SetFloat(/* … */);
        goto B17;

    B13:
        UnityEngine.Random.Range(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Random.Range(/* … */);
        if (x20 == 0) goto B18;
        UnityEngine.Material.SetFloat(/* … */);
        UnityEngine.Random.Range(/* … */);

    B17:
        _ = UnityEngine.Time.deltaTime;
        return;

    B18:
        UnresolvedCall();
    }

    public float get_LineRate()
    {
        return Result();
    }

    public void set_LineRate(float value)
    {
        return;
    }

}
