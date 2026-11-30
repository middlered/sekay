// Sekai.Live2D.Live2DCloudController
namespace Sekai.Live2D;

class Live2DCloudController
{
    public Live2DCloudController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailJumpIndirect(x2);
    }

    public override void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.Destroy(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        return;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        goto B3;

    B8:
        UnresolvedCall();
    }

    public void SetOffset(Vector2 offset)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Material.SetTextureOffset);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B6:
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
        if (x21 == 0) goto B19;
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x21 == 0) goto B19;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Material.GetColor(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B18;

    B15:
        if (x20 == 0) goto B19;

    B16:
        UnityEngine.Material.SetFloat(/* … */);
        Live2D.Live2DCloudController.StartWeightAnimation(/* … */);
        return;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B18:
        UnresolvedCall();
        if (x20 != 0) goto B16;

    B19:
        UnresolvedCall();
    }

    private void StartWeightAnimation()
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

    private void UpdateParam()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Material.SetFloat);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}
