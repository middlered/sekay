// Sekai.SuperVirtualLive.LobbyPianoKey
namespace Sekai.SuperVirtualLive;

class LobbyPianoKey
{
    public LobbyPianoKey()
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
        if (x0 == 0) goto B9;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B9;
        UnityEngine.MaterialPropertyBlock.SetColor(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.Renderer.SetPropertyBlock(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        SuperVirtualLive.LobbyPianoKey.UpdateLight(/* … */);
        if (x0 == 0) goto B2;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B2:
        return;
    }

    public void Play(Vector3 stepPosition, CriAtomEx3dListener listener)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        SoundDefine.GetLobbyPianoSE(/* … */);
        if (x21 == 0) goto B10;
        SoundManager.PlayVirtualLive3DSE(/* … */);
        if (x0 == 0) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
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

    B10:
        UnresolvedCall();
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

    public Collider get_Collider()
    {
        return Result();
    }

    private void set_Collider(Collider value)
    {
        TailCall(Unresolved);
    }

}
