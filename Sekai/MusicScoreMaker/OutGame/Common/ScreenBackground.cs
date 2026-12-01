// Sekai.MusicScoreMaker.OutGame.Common.ScreenBackground
namespace Sekai.MusicScoreMaker.OutGame.Common;

class ScreenBackground
{
    public ScreenBackground()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ApplyDifficulty(MusicDifficulty difficulty)
    {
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

    B2:
        // cmp w20, #3
        if (ArmCondition.GT) goto B8;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B13;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B20;
        // cmp w20, #3
        if (ArmCondition.NE) goto B18;
        if (w8 != 0) goto B17;
        goto B16;

    B8:
        // cmp w20, #4
        if (ArmCondition.EQ) goto B15;
        // cmp w20, #5
        if (ArmCondition.EQ) goto B22;
        // cmp w20, #6
        if (ArmCondition.NE) goto B18;
        if (w8 != 0) goto B17;
        goto B16;

    B13:
        if (w8 != 0) goto B17;
        goto B16;

    B15:
        if (w8 != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        ColorUtility.Create(/* … */);
        ColorUtility.Create(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.ScreenBackground.FadeDifficultyColors);

    B18:
        if (w8 != 0) goto B17;
        goto B16;

    B20:
        if (w8 != 0) goto B17;
        goto B16;

    B22:
        if (w8 != 0) goto B17;
        goto B16;
    }

    private void ApplyPreviewBackgroundSize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        // cmp x9, x8
        if (w8 == 0) goto B8;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B6:
        return;

    B7:
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B9:
        if (x20 == 0) goto B13;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B13;
        UnityEngine.RectTransform.SetSizeWithCurrentAnchors(/* … */);
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.RectTransform.SetSizeWithCurrentAnchors);

    B13:
        UnresolvedCall();
    }

    private void ApplyVisiblePreview(bool active)
    {
        // Generated implementations: 2, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (w21 == 0) goto B6;
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnStart<object>(/* … */);
        goto B7;

    B6:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);

    B7:
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        OutGameEventDispatcher.Remove<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        OutGameEventDispatcher.Remove<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        if (x0 == 0) goto B8;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void FadeDifficultyColors(Color targetBottomColor, Color targetTopColor)
    {
        // Generated implementations: 2, 188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x19 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x21 != 0) goto B12;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        DG.Tweening.DOTween.To(/* … */);
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MusicScoreMaker.OutGame.Common.ScreenBackground.ApplyDifficulty(/* … */);
        MusicScoreMaker.OutGame.Common.ScreenBackground.ApplyVisiblePreview(/* … */);
        MusicScoreMaker.OutGame.Common.ScreenBackground.ApplyPreviewBackgroundSize(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        OutGameEventDispatcher.Register<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        TailCall(Sekai.OutGameEventDispatcher.Register<__Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
    }

    private void OnDifficultyBackgroundChange(DifficultyBackgroundChangeEvent eventData)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.ScreenBackground.ApplyDifficulty);

    B2:
        UnresolvedCall();
    }

    private void OnPreviewBackgroundVisibilityChange(PreviewBackgroundVisibilityChangeEvent eventData)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.ScreenBackground.ApplyVisiblePreview);

    B2:
        UnresolvedCall();
    }

}
