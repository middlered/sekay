// Sekai.CrossFader
namespace Sekai;

class CrossFader
{
    public CrossFader()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AlphaTween(float endValue, TweenCallback onComplete, TweenCallback onKill)
    {
        // Generated implementations: 2, 76 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);

    B9:
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        DG.Tweening.DOTween.Kill(/* … */);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetId<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnKill<object>);

    B13:
        UnresolvedCall();
    }

    public void Change(Texture texture, Action<CrossFader.FinishedStatus> onFinished)
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.HI) goto B6;
        // tst w8, w9
        if (ArmCondition.EQ) goto B6;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(Sekai.CrossFader.CrossFade);

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void CrossFade(Texture texture, TweenCallback onComplete, TweenCallback onKill)
    {
        // Generated implementations: 3, 228 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x22 == 0) goto B19;
        UnityEngine.Material.SetTexture(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        DG.Tweening.DOTween.Kill(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Material.GetFloat(/* … */);
        // fcmp s0, s1
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x23 == 0) goto B19;
        UnityEngine.Material.SetFloat(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetId<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnKill<object>);

    B19:
        UnresolvedCall();
    }

    private string GetCrossFadeTweenId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = UnityEngine.Object.name;
        TailCall(System.String.Concat);
    }

    public void Hide(Action<CrossFader.FinishedStatus> onFinished)
    {
        // Generated implementations: 2, 188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B5;
        // cmp w8, #3
        if (ArmCondition.NE) goto B6;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(Sekai.CrossFader.AlphaTween);
    }

    public void Initialize()
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        TailCall(Sekai.CrossFader.Hide);

    B3:
        UnresolvedCall();
    }

    private void SetTexture(Texture texture)
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B2:
        UnresolvedCall();
    }

    public void Show(Action<CrossFader.FinishedStatus> onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B10;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B7:
        if (x8 == 0) goto B15;
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;

    B10:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B16:
        // cmp w8, #2
        if (ArmCondition.NE) goto B14;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(Sekai.CrossFader.AlphaTween);

    B15:
        UnresolvedCall();
    }

    public void Show(Texture texture, Action<CrossFader.FinishedStatus> onFinished)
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
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.EQ) goto B7;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(Sekai.CrossFader.CrossFade);

    B8:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        CrossFader.CrossFade(/* … */);
        return;

    B7:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        CrossFader.CrossFade(/* … */);
        goto B11;

    B9:
        UnresolvedCall();
        if (x0 == 0) goto B12;
        UnityEngine.UI.RawImage.set_texture(/* … */);

    B11:
        TailCall(Sekai.CrossFader.Show);

    B12:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 5.
}
