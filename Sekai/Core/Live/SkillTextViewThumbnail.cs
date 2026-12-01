// Sekai.Core.Live.SkillTextViewThumbnail
namespace Sekai.Core.Live;

class SkillTextViewThumbnail
{
    public SkillTextViewThumbnail()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ChangeAllAlpha(float a)
    {
        if (x20 == 0) goto B10;
        _ = UnityEngine.SpriteRenderer.color;
        if (x0 == 0) goto B10;
        _ = UnityEngine.SpriteRenderer.color;
        if (x0 == 0) goto B10;
        _ = UnityEngine.SpriteRenderer.color;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (x20 == 0) goto B10;
        _ = UnityEngine.SpriteRenderer.color;
        if (x0 == 0) goto B10;
        _ = UnityEngine.SpriteRenderer.color;
        if (x0 == 0) goto B10;
        _ = UnityEngine.SpriteRenderer.color;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (x20 == 0) goto B10;
        _ = UnityEngine.SpriteRenderer.color;
        if (x0 == 0) goto B10;
        _ = UnityEngine.SpriteRenderer.color;
        if (x0 == 0) goto B10;
        _ = UnityEngine.SpriteRenderer.color;
        TailCall(UnityEngine.SpriteRenderer.set_color);

    B10:
        UnresolvedCall();
    }

    public Sequence FadeIn(float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.ShortcutExtensions43.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions43.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions43.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        return Result();
    }

    public void FadeInImmediate()
    {
        TailCall(Sekai.Core.Live.SkillTextViewThumbnail.ChangeAllAlpha);
    }

    public Sequence FadeOut(float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.ShortcutExtensions43.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions43.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions43.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        return Result();
    }

    public void FadeOutImmediate()
    {
        TailCall(Sekai.Core.Live.SkillTextViewThumbnail.ChangeAllAlpha);
    }

    private Sprite GetRaritySprite(CardRarityType rarityType)
    {
        if (x8 == 0) goto B3;
        // cmp w9, w11
        // cmp w9, #0
        // cmp w9, w10
        if (ArmCondition.HS) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    public void Initialize(Sprite thumbnailSprite, CardRarityType rarityType, float size)
    {
        if (x0 == 0) goto B11;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x21 == 0) goto B11;
        UnityEngine.SpriteRenderer.set_size(/* … */);
        if (x8 == 0) goto B11;
        // cmp w9, w11
        // cmp w9, #0
        // cmp w9, w10
        if (ArmCondition.HS) goto B12;
        if (x0 == 0) goto B11;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x19 == 0) goto B11;
        TailCall(UnityEngine.SpriteRenderer.set_size);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public void SetActive(bool isActive)
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    public void SetFrameColor(Color color)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.SpriteRenderer.set_color);

    B5:
        UnresolvedCall();
    }

}
