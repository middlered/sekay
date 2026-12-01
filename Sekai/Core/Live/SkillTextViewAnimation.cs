// Sekai.Core.Live.SkillTextViewAnimation
namespace Sekai.Core.Live;

class SkillTextViewAnimation
{
    static SkillTextViewAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public SkillTextViewAnimation()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Clear()
    {
        Core.Live.SkillTextViewAnimation.Fade(/* … */);
        if (x0 == 0) goto B16;
        TMPro.TMP_Text.set_alpha(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B16;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B7;
        Core.Live.SkillTextViewThumbnail.SetActive(/* … */);

    B7:
        if (x0 == 0) goto B9;
        Core.Live.SkillTextViewThumbnail.SetActive(/* … */);

    B9:
        if (x0 == 0) goto B11;
        Core.Live.SkillTextViewThumbnail.FadeOutImmediate(/* … */);

    B11:
        if (x0 == 0) goto B13;
        Core.Live.SkillTextViewThumbnail.FadeOutImmediate(/* … */);

    B13:
        if (x0 == 0) goto B16;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.SpriteRenderer.set_color);

    B16:
        UnresolvedCall();
    }

    private void CreateAnimation()
    {
        // Generated implementations: 5, 660 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B25;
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

    B25:
        UnresolvedCall();
        CallConstructor<Core.Live.SkillTextViewAnimation.<>c__DisplayClass22_0>(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Transform.localPosition;
        // cmp w8, #0
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnPlay<object>(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        // cmp w9, #1
        if (ArmCondition.NE) goto B29;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x22 == 0) goto B24;
        Core.Live.SkillTextViewThumbnail.FadeIn(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B24;
        Core.Live.SkillTextViewThumbnail.FadeIn(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        goto B31;

    B29:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B31:

    B32:
        DG.Tweening.ShortcutExtensions43.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions.DOLocalMoveX(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        if (x0 == 0) goto B24;
        Core.Live.SkillTextViewThumbnail.FadeOut(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B24;
        Core.Live.SkillTextViewThumbnail.FadeOut(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions43.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions.DOLocalMoveX(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions43.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions.DOLocalMoveX(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);

    B20:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendCallback(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions.DOLocalMoveX(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions43.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetAutoKill<object>);

    B24:
        UnresolvedCall();
    }

    public void Execute(bool isEncore = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B6;
        UnityEngine.Transform.set_localScale(/* … */);
        DG.Tweening.TweenExtensions.Restart(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B6;
        TailCall(Sekai.SoundManager.PlayIngameSEOneShot);

    B6:
        UnresolvedCall();
    }

    private void Fade(SpriteRenderer[] spriteRenderers, float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        goto B6;

    B5:
        // cmp w20, w8
        if (ArmCondition.GE) goto B14;

    B6:
        if (x0 == 0) goto B15;
        _ = UnityEngine.SpriteRenderer.color;
        if (w8 == 0) goto B19;
        // fcmp s3, s4
        if (ArmCondition.MI) goto B5;
        goto B11;

    B19:
        UnresolvedCall();
        // fcmp s3, s4
        if (ArmCondition.MI) goto B5;

    B11:
        // cmp w20, w8
        if (ArmCondition.HS) goto B16;
        if (x0 == 0) goto B15;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        goto B5;

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public void Initialize(bool isReferenceSkill = false)
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B13:
        if (x0 != 0) goto B17;
        goto B10;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B16:
        UnresolvedCall();
        if (x22 == 0) goto B10;

    B17:
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        Core.Live.SkillTextViewAnimation.CreateAnimation(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

}
