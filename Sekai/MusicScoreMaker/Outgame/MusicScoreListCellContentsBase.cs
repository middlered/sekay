// Sekai.MusicScoreMaker.Outgame.MusicScoreListCellContentsBase
namespace Sekai.MusicScoreMaker.Outgame;

class MusicScoreListCellContentsBase
{
    protected MusicScoreListCellContentsBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeVisible(bool isActive)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        // cmp w19, #0
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B3:
        UnresolvedCall();
    }

    public Tween DoChangeHighlight(bool isActive, float duration)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (w21 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        // tst w8, #1

    B7:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B8:
        UnresolvedCall();
    }

    public void SetActive(bool isActive)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        // cmp w19, #0
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B3:
        UnresolvedCall();
    }

}
