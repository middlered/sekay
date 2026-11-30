// Sekai.Live.LiveResultView
namespace Sekai.Live;

class LiveResultView
{
    public LiveResultView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Execute(LiveResultAnimationType liveResultAnimationType)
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
        // cmp w20, #5
        if (ArmCondition.HI) goto B7;
        TailJumpIndirect(x10);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.Live.LiveResultView.Fade);

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B9:
        if (w8 == 0) goto B38;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(Sekai.Live.LiveResultView.Fade);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x20 == 0) goto B40;
        SoundManager.PlayIngameSE(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        TailCall(Sekai.Live.LiveResultView.Fade);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x20 == 0) goto B40;
        SoundManager.PlayIngameSE(/* … */);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        TailCall(Sekai.Live.LiveResultView.Fade);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x20 == 0) goto B40;
        SoundManager.PlayIngameSE(/* … */);
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        TailCall(Sekai.Live.LiveResultView.Fade);

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B40:
        UnresolvedCall();
    }

    private void Fade(string prefabName)
    {
        // Generated implementations: 1, 368 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        DG.Tweening.ShortcutExtensions43.DOColor(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B6:
        UnresolvedCall();
    }

    public void Unload()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        TailCall(Sekai.AssetManager.Dispose);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}
