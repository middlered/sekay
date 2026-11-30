// Sekai.SuperVirtualLive.LobbyShineTile
namespace Sekai.SuperVirtualLive;

class LobbyShineTile
{
    static LobbyShineTile()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public LobbyShineTile()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B8;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.Renderer.SetPropertyBlock(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void Play()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        TailCall(Unresolved);
    }

    public void SetRimColor(Color rimColor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B8;
        UnityEngine.MaterialPropertyBlock.SetColor(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B8:
        UnresolvedCall();
    }

    public void Stop()
    {
        if (x0 == 0) goto B2;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B2:
        return;
    }

    private void UpdateLight(float power)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B8;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B8:
        UnresolvedCall();
    }

}
