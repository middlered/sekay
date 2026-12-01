// Sekai.UI.CommonButtonTapEffect
namespace Sekai.UI;

class CommonButtonTapEffect
{
    public CommonButtonTapEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void FadeIn(float duration)
    {
        // Generated implementations: 3, 124 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        DG.Tweening.ShortcutExtensions46.DOColor(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnStart<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B9:
        DG.Tweening.ShortcutExtensions46.DOColor(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B18;
        if (w8 == 0) goto B13;
        if (x23 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x23 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B19:
        UnresolvedCall();
    }

    private void FadeOut(float duration, Action onComplete)
    {
        // Generated implementations: 7, 724 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        DG.Tweening.ShortcutExtensions46.DOColor(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnKill<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B9:
        DG.Tweening.ShortcutExtensions46.DOColor(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B18;
        if (w8 == 0) goto B13;
        if (x23 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x23 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B19:
        UnresolvedCall();
    }

    public override void OnPressed()
    {
        CallIndirect(x9);
        TailCall(Sekai.UI.CommonButtonTapEffect.FadeIn);
    }

    public override void OnReleased()
    {
        CallIndirect(x9);
        TailCall(Sekai.UI.CommonButtonTapEffect.FadeOut);
    }

    private void SetGlowImage(string buttonTypeName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B11:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        System.String.Concat(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Setup(string buttonTypeName, Color effectButtonColor, Color effectTextColor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UI.CommonButtonTapEffect.SetGlowImage(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        ColorUtility.Create(/* … */);
        return;
    }

}
