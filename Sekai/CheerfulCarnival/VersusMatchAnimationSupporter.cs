// Sekai.CheerfulCarnival.VersusMatchAnimationSupporter
namespace Sekai.CheerfulCarnival;

class VersusMatchAnimationSupporter
{
    public VersusMatchAnimationSupporter()
    {
        TailCall(Sekai.CommandAnimator..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        _ = UnityEngine.RectTransform.sizeDelta;
        return;

    B8:
        UnresolvedCall();
    }

    public void OnBackgroundFillAnimation(float duration)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.ExistsInstance;
        if (w0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.ExistsInstance;
        if (w0 == 0) goto B13;

    B6:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B13;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        DG.Tweening.ShortcutExtensions46.DOSizeDelta(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B8;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void OnEnd()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void OnPlayBGM()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void OnPlaySpecialMatch()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void PlayIntroVersusMemberSE()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void PlayMusicDecisionSE()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public Action get_OnFinishAll()
    {
        return Result();
    }

    public Action get_OnPlayIntroVersusMemberSE()
    {
        return Result();
    }

    public Action get_OnPlayMusicDecisionSE()
    {
        return Result();
    }

    public Action get_OnRequireBGM()
    {
        return Result();
    }

    public Action get_OnRequireSpecialMatch()
    {
        return Result();
    }

    public void set_OnFinishAll(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPlayIntroVersusMemberSE(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPlayMusicDecisionSE(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnRequireBGM(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnRequireSpecialMatch(Action value)
    {
        TailCall(Unresolved);
    }

}
