// Sekai.ScenarioSideFadePlayer
namespace Sekai;

class ScenarioSideFadePlayer
{
    public ScenarioSideFadePlayer()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void OnPlayFinished(Action onFinished)
    {
        // cmp w8, #7
        // ccmp w8, #0, #4, ls
        if (ArmCondition.EQ) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);

    B3:
        if (x19 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void Play(ScenarioSideFadePlayer.FadeType fadeType, float duration, Action onFinished)
    {
        // Generated implementations: 1, 128 bytes total.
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
        if (x21 == 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B43;
        // cmp w22, #7
        if (ArmCondition.HI) goto B34;
        TailJumpIndirect(x10);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        goto B17;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        goto B33;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:

    B17:
        goto B37;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        goto B37;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        goto B37;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        goto B37;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        goto B37;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:

    B33:
        goto B37;

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:

    B37:
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B44;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x22 == 0) goto B41;
        // cmp x9, x8
        if (ArmCondition.NE) goto B41;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        return;

    B41:
        UnresolvedCall();
        goto B67;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        goto B67;

    B44:
        UnresolvedCall();
        goto B67;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        CP.LogUtility.LogException(/* … */);
        TailCall(Sekai.ScenarioSideFadePlayer.OnPlayFinished);

    B66:
        UnresolvedCall();
        UnresolvedCall();

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();
        UnresolvedCall();
    }

}
