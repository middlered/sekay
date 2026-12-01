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
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B69:
        // cmp w20, #2
        if (ArmCondition.GT) goto B81;
        if (w20 == 0) goto B105;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B106;
        // cmp w20, #2
        if (ArmCondition.NE) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B78;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B76;
        UnresolvedCall();

    B76:
        if (x0 == 0) goto B40;
        SoundManager.PlayIngameVoiceOneShot(/* … */);

    B78:
        if (w8 != 0) goto B80;
        UnresolvedCall();

    B80:
        TailCall(Sekai.Live.LiveResultView.Fade);

    B81:
        // cmp w20, #3
        if (ArmCondition.EQ) goto B95;
        // cmp w20, #4
        if (ArmCondition.EQ) goto B111;
        // cmp w20, #5
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B86;
        UnresolvedCall();

    B86:
        if (x0 == 0) goto B40;
        SoundManager.PlayIngameSE(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B92;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B90;
        UnresolvedCall();

    B90:
        if (x0 == 0) goto B40;
        SoundManager.PlayIngameVoiceOneShot(/* … */);

    B92:
        if (w8 != 0) goto B94;
        UnresolvedCall();

    B94:
        TailCall(Sekai.Live.LiveResultView.Fade);

    B95:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B97;
        UnresolvedCall();

    B97:
        if (x0 == 0) goto B40;
        SoundManager.PlayIngameSE(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B101;
        UnresolvedCall();

    B101:
        if (x0 == 0) goto B40;
        SoundManager.PlayIngameVoiceOneShot(/* … */);

    B4:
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
        if (w8 != 0) goto B104;
        UnresolvedCall();

    B104:
        CP.LogUtility.LogError(/* … */);

    B105:
        return;

    B106:
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B109;
        UnresolvedCall();

    B109:
        if (x0 == 0) goto B40;
        SoundManager.PlayIngameVoiceOneShot(/* … */);

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(Sekai.Live.LiveResultView.Fade);

    B111:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B113;
        UnresolvedCall();

    B113:
        if (x0 == 0) goto B40;
        SoundManager.PlayIngameSE(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B68;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B117;
        UnresolvedCall();

    B117:
        if (x0 == 0) goto B40;
        SoundManager.PlayIngameVoiceOneShot(/* … */);

    B68:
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
        // Generated implementations: 1, 404 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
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

    public void Setup(bool shouldPlayVoiceSE)
    {
        return;
    }

    public void Unload()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B11;

    B8:
        if (x0 == 0) goto B6;

    B9:
        TailCall(Sekai.AssetManager.Dispose);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B8;

    B11:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        UnresolvedCall();
    }

}
