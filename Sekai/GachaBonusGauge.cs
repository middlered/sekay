// Sekai.GachaBonusGauge
namespace Sekai;

class GachaBonusGauge
{
    public GachaBonusGauge()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Empty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        UnityEngine.UI.Image.set_fillAmount(/* … */);
        if (x19 == 0) goto B6;
        TailCall(UnityEngine.UI.Image.set_fillAmount);

    B6:
        UnresolvedCall();
    }

    public void Setup(int gachaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        UserDataManager.GetGachaBonusPoint(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B14;
        // cmp w9, #1
        if (ArmCondition.NE) goto B14;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B14:
        UnresolvedCall();
        if (x8 == 0) goto B10;
        TailCall(Sekai.GachaBonusGauge.UpdateGauge);

    B9:
        TailCall(Sekai.GachaBonusGauge.Empty);

    B10:
        UnresolvedCall();
    }

    public void SetupAnimation(int gachaId, int spinCount, float delay, bool isOnce)
    {
        // Generated implementations: 4, 428 bytes total.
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
        if (x19 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        UserDataManager.GetGachaBonusPoint(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B22;
        UserDataManager.TryGetTemporaryCache<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B22;
        UnresolvedCall();
        GachaBonusGauge.UpdateGauge(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        SoundManager.PlaySE(/* … */);
        // fcmp s0, s1
        // fcmp s0, s2
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayCall);

    B19:
        TailCall(Sekai.GachaBonusGauge.Empty);

    B20:
        if (x1 == 0) goto B22;
        TailCall(Sekai.GachaBonusGauge.UpdateGauge);

    B22:
        UnresolvedCall();
    }

    public void StopAnimation()
    {
        if (x8 == 0) goto B7;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        TailCall(Unresolved);
    }

    private void UpdateGauge(float value, bool updateText = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B5;
        System.Single.ToString(/* … */);
        if (x20 == 0) goto B8;
        CallIndirect(x9);

    B5:
        if (x0 == 0) goto B8;
        UnityEngine.UI.Image.set_fillAmount(/* … */);
        if (x19 == 0) goto B8;
        UnityEngine.UI.Image.set_fillAmount(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

}
