// Sekai.LoginBonusFrontCover
namespace Sekai;

class LoginBonusFrontCover
{
    public LoginBonusFrontCover()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide(Action onFinishCallBack)
    {
        // Generated implementations: 2, 140 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Material.SetTexture(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        SoundManager.PlaySEOneShot(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B7:
        UnresolvedCall();
    }

    public void OnClickButton()
    {
        return;
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Material.SetTexture);

    B6:
        UnresolvedCall();
    }

    public void Show(Action onFinishCallBack)
    {
        // Generated implementations: 2, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Material.SetTexture(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B6:
        UnresolvedCall();
    }

}
