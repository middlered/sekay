// Sekai.SEPlayer
namespace Sekai;

class SEPlayer
{
    public SEPlayer(SoundManager.AddPlayerHandler addPlayerCallback, int playbackPoolSize)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B6;

    B3:
        CallIndirect(x9);
        CallConstructor<CriPlayer>(/* … */);
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void AttachFader(int playerIndex = 2)
    {
        if (x8 == 0) goto B4;
        // cmp w9, w1
        if (ArmCondition.LS) goto B5;
        if (x0 == 0) goto B4;
        TailCall(CriWare.CriAtomExPlayer.AttachFader);

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    public void Cleanup3DPlayers()
    {
        if (x8 == 0) goto B37;
        // cmp x9, #6
        if (ArmCondition.LS) goto B38;
        if (x20 == 0) goto B37;
        CriWare.CriAtomExPlayer.Set3dSource(/* … */);
        CriWare.CriAtomExPlayer.Set3dListener(/* … */);
        if (x8 == 0) goto B37;
        // tst w9, #0xfffffff8
        if (ArmCondition.EQ) goto B38;
        if (x20 == 0) goto B37;
        CriWare.CriAtomExPlayer.Set3dSource(/* … */);
        CriWare.CriAtomExPlayer.Set3dListener(/* … */);
        if (x8 == 0) goto B37;
        // cmp x9, #9
        if (ArmCondition.LO) goto B38;
        if (x20 == 0) goto B37;
        CriWare.CriAtomExPlayer.Set3dSource(/* … */);
        CriWare.CriAtomExPlayer.Set3dListener(/* … */);
        if (x8 == 0) goto B37;
        // cmp x9, #0xa
        if (ArmCondition.LO) goto B38;
        if (x20 == 0) goto B37;
        CriWare.CriAtomExPlayer.Set3dSource(/* … */);
        CriWare.CriAtomExPlayer.Set3dListener(/* … */);
        if (x8 == 0) goto B37;
        // cmp x9, #0xb
        if (ArmCondition.LO) goto B38;
        if (x20 == 0) goto B37;
        CriWare.CriAtomExPlayer.Set3dSource(/* … */);
        CriWare.CriAtomExPlayer.Set3dListener(/* … */);
        if (x8 == 0) goto B37;
        // cmp x9, #0xc
        if (ArmCondition.LO) goto B38;
        if (x20 == 0) goto B37;
        CriWare.CriAtomExPlayer.Set3dSource(/* … */);
        CriWare.CriAtomExPlayer.Set3dListener(/* … */);
        if (x8 == 0) goto B37;
        // cmp x9, #0xd
        if (ArmCondition.LO) goto B38;
        if (x20 == 0) goto B37;
        CriWare.CriAtomExPlayer.Set3dSource(/* … */);
        CriWare.CriAtomExPlayer.Set3dListener(/* … */);
        if (x8 == 0) goto B37;
        // cmp x9, #0xe
        if (ArmCondition.LO) goto B38;
        if (x20 == 0) goto B37;
        CriWare.CriAtomExPlayer.Set3dSource(/* … */);
        CriWare.CriAtomExPlayer.Set3dListener(/* … */);
        if (x8 == 0) goto B37;
        // cmp x9, #0xf
        if (ArmCondition.LO) goto B38;
        if (x20 == 0) goto B37;
        CriWare.CriAtomExPlayer.Set3dSource(/* … */);
        CriWare.CriAtomExPlayer.Set3dListener(/* … */);
        if (x8 == 0) goto B37;
        // tst w9, #0xfffffff0
        if (ArmCondition.EQ) goto B38;
        if (x20 == 0) goto B37;
        CriWare.CriAtomExPlayer.Set3dSource(/* … */);
        CriWare.CriAtomExPlayer.Set3dListener(/* … */);
        if (x8 == 0) goto B37;
        // cmp x9, #0x11
        if (ArmCondition.LO) goto B38;
        if (x20 == 0) goto B37;
        CriWare.CriAtomExPlayer.Set3dSource(/* … */);
        CriWare.CriAtomExPlayer.Set3dListener(/* … */);
        if (x8 == 0) goto B37;
        // cmp x9, #0x12
        if (ArmCondition.LO) goto B38;
        if (x19 == 0) goto B37;
        CriWare.CriAtomExPlayer.Set3dSource(/* … */);
        TailCall(CriWare.CriAtomExPlayer.Set3dListener);

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

    public void FadeVolume(float fadeTime = 0.25, float volume = 1)
    {
        // Generated implementations: 2, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.DoTweenExtention.SafeKill(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.To(/* … */);
        TailCall(Unresolved);
    }

    public CriAtomExPlayer GetPlayer3D()
    {
        if (x8 == 0) goto B53;
        // cmp w9, w10
        if (ArmCondition.HS) goto B54;
        if (x20 == 0) goto B53;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B52;
        if (x8 == 0) goto B53;
        // cmp w9, w10
        if (ArmCondition.HS) goto B54;
        if (x20 == 0) goto B53;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B52;
        if (x8 == 0) goto B53;
        // cmp w9, w10
        if (ArmCondition.HS) goto B54;
        if (x20 == 0) goto B53;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B52;
        if (x8 == 0) goto B53;
        // cmp w9, w10
        if (ArmCondition.HS) goto B54;
        if (x20 == 0) goto B53;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B52;
        if (x8 == 0) goto B53;
        // cmp w9, w10
        if (ArmCondition.HS) goto B54;
        if (x20 == 0) goto B53;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B52;
        if (x8 == 0) goto B53;
        // cmp w9, w10
        if (ArmCondition.HS) goto B54;
        if (x20 == 0) goto B53;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B52;
        if (x8 == 0) goto B53;
        // cmp w9, w10
        if (ArmCondition.HS) goto B54;
        if (x20 == 0) goto B53;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B52;
        if (x8 == 0) goto B53;
        // cmp w9, w10
        if (ArmCondition.HS) goto B54;
        if (x20 == 0) goto B53;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B52;
        if (x8 == 0) goto B53;
        // cmp w9, w10
        if (ArmCondition.HS) goto B54;
        if (x20 == 0) goto B53;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B52;
        if (x8 == 0) goto B53;
        // cmp w9, w10
        if (ArmCondition.HS) goto B54;
        if (x20 == 0) goto B53;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B52;
        if (x8 == 0) goto B53;
        // cmp w9, w10
        if (ArmCondition.HS) goto B54;
        if (x20 == 0) goto B53;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B52;
        if (x8 == 0) goto B53;
        // cmp w9, w10
        if (ArmCondition.HS) goto B54;
        if (x20 == 0) goto B53;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B52;
        if (x8 == 0) goto B53;
        // cmp w9, w10
        if (ArmCondition.HS) goto B54;
        if (x20 == 0) goto B53;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);

    B52:
        return Result();

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if (x8 == 0) goto B11;
        if (w9 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B11;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B11;
        // cmp w9, #4
        if (ArmCondition.LS) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        CriWare.CriAtomExPlayer.AttachFader(/* … */);
        if (x8 == 0) goto B11;
        // cmp w9, #2
        if (ArmCondition.LS) goto B12;
        if (x0 == 0) goto B11;
        TailCall(CriWare.CriAtomExPlayer.AttachFader);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public bool IsFadingVirtualLiveLoop()
    {
        if (x0 == 0) goto B5;
        TailCall(CriWare.CriAtomExPlayer.IsFading);

    B5:
        UnresolvedCall();
    }

    public void Pause()
    {
        if (x8 == 0) goto B4;
        // cmp w9, #2
        if (ArmCondition.LS) goto B5;
        if (x0 == 0) goto B4;
        TailCall(CriWare.CriAtomExPlayer.Pause);

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    public void PauseIngame()
    {
        if (x0 == 0) goto B5;
        TailCall(CriWare.CriAtomExPlayer.Pause);

    B5:
        UnresolvedCall();
    }

    public void PauseVirtualLive()
    {
        if (x0 == 0) goto B5;
        TailCall(CriWare.CriAtomExPlayer.Pause);

    B5:
        UnresolvedCall();
    }

    public CriAtomExPlayback Play(string cueName, float volume = 1, float startTime = 0, int playerIndex = 1)
    {
        CriPlayer.GetPlaybackIndex(/* … */);
        if (x8 == 0) goto B7;
        // cmp w9, w22
        if (ArmCondition.LS) goto B8;
        CP.CRI.CriCorePlayer.PlayCore(/* … */);
        if (x23 == 0) goto B7;
        // cmp w19, w8
        if (ArmCondition.HS) goto B8;
        if (x9 == 0) goto B7;
        // cmp w19, w10
        if (ArmCondition.HS) goto B8;
        return Result();

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public CriAtomExPlayback PlayFade(string cueName, float fadeTime = 0.25, float volume = 1, int playerIndex = 2)
    {
        CriPlayer.GetPlaybackIndex(/* … */);
        if (x8 == 0) goto B7;
        // cmp w9, w22
        if (ArmCondition.LS) goto B8;
        CP.CRI.CriCorePlayer.PlayCoreFade(/* … */);
        if (x23 == 0) goto B7;
        // cmp w19, w8
        if (ArmCondition.HS) goto B8;
        if (x9 == 0) goto B7;
        // cmp w19, w10
        if (ArmCondition.HS) goto B8;
        return Result();

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public CriAtomExPlayback PlayFadeOneShot(string cueName, float fadeTime = 0.25, float volume = 1)
    {
        CriPlayer.GetPlaybackIndex(/* … */);
        if (x8 == 0) goto B7;
        // cmp w9, #2
        if (ArmCondition.LS) goto B8;
        CP.CRI.CriCorePlayer.PlayCoreFadeOneShot(/* … */);
        if (x22 == 0) goto B7;
        // cmp w19, w8
        if (ArmCondition.HS) goto B8;
        if (x9 == 0) goto B7;
        // cmp w19, w10
        if (ArmCondition.HS) goto B8;
        return Result();

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public CriAtomExPlayback PlayForIngame(string cueName, float volume = 1, float startTime = 0)
    {
        CriPlayer.GetPlaybackIndex(/* … */);
        CP.CRI.CriCorePlayer.PlayCore(/* … */);
        if (x22 == 0) goto B5;
        // cmp w19, w8
        if (ArmCondition.HS) goto B6;
        if (x9 == 0) goto B5;
        // cmp w19, w10
        if (ArmCondition.HS) goto B6;
        return Result();

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public ValueTuple<CriAtomExPlayback, Action> PlayForMysekai3D(string cueName, Vector3 position, CriAtomEx3dListener listener, float volume = 1, float startTime = 0)
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<SEPlayer.<>c__DisplayClass28_0>(/* … */);
        SEPlayer.GetPlayer3D(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CriWare.CriAtomEx3dSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        CriWare.CriAtomEx3dSource.SetPosition(/* … */);
        if (x0 == 0) goto B13;
        CriWare.CriAtomEx3dSource.Update(/* … */);
        if (x0 == 0) goto B13;
        CriWare.CriAtomExPlayer.SetPanType(/* … */);
        if (x0 == 0) goto B13;
        CriWare.CriAtomExPlayer.Set3dSource(/* … */);
        if (x0 == 0) goto B13;
        CriWare.CriAtomExPlayer.Set3dListener(/* … */);
        CriPlayer.GetPlaybackIndex(/* … */);
        CP.CRI.CriCorePlayer.PlayCore(/* … */);
        if (x24 == 0) goto B13;
        // cmp w22, w8
        if (ArmCondition.HS) goto B14;
        if (x9 == 0) goto B13;
        // cmp w22, w10
        if (ArmCondition.HS) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    public CriAtomExPlayback PlayForVirtualLive(string cueName, float volume = 1, float startTime = 0)
    {
        CriPlayer.GetPlaybackIndex(/* … */);
        CP.CRI.CriCorePlayer.PlayCore(/* … */);
        if (x22 == 0) goto B5;
        // cmp w19, w8
        if (ArmCondition.HS) goto B6;
        if (x9 == 0) goto B5;
        // cmp w19, w10
        if (ArmCondition.HS) goto B6;
        return Result();

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public CriAtomExPlayback PlayForVirtualLive3D(string cueName, Vector3 position, CriAtomEx3dListener listener, float volume = 1, float startTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        SEPlayer.GetPlayer3D(/* … */);
        UnresolvedCall();
        CallConstructor<CriWare.CriAtomEx3dSource>(/* … */);
        if (x23 == 0) goto B9;
        CriWare.CriAtomEx3dSource.SetPosition(/* … */);
        CriWare.CriAtomEx3dSource.Update(/* … */);
        if (x22 == 0) goto B9;
        CriWare.CriAtomExPlayer.SetPanType(/* … */);
        CriWare.CriAtomExPlayer.Set3dSource(/* … */);
        CriWare.CriAtomExPlayer.Set3dListener(/* … */);
        CriPlayer.GetPlaybackIndex(/* … */);
        CP.CRI.CriCorePlayer.PlayCore(/* … */);
        if (x23 == 0) goto B9;
        // cmp w21, w8
        if (ArmCondition.HS) goto B10;
        if (x9 == 0) goto B9;
        // cmp w21, w10
        if (ArmCondition.HS) goto B10;
        return Result();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public CriAtomExPlayback PlayForVirtualLiveLoop(string cueName, float fadeOutTime = 0, float volume = 1, float startTime = 0)
    {
        CriPlayer.GetPlaybackIndex(/* … */);
        CP.CRI.CriCorePlayer.PlayCoreFade(/* … */);
        if (x22 == 0) goto B5;
        // cmp w19, w8
        if (ArmCondition.HS) goto B6;
        if (x9 == 0) goto B5;
        // cmp w19, w10
        if (ArmCondition.HS) goto B6;
        return Result();

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public void PlayOneShot(string cueName, int priority = 0)
    {
        if (x8 == 0) goto B3;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B4;
        TailCall(CP.CRI.CriCorePlayer.PlayCoreSimple);

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    public CriAtomExPlayer PlayOneShotForIngame(string cueName, float startTime)
    {
        CP.CRI.CriCorePlayer.PlayCoreSimple(/* … */);
        return Result();
    }

    public void PlayOneShotForIngame(string cueName)
    {
        TailCall(CP.CRI.CriCorePlayer.PlayCoreSimple);
    }

    public void PlayOneShotForVirtualLive(string cueName, float startTime = 0)
    {
        TailCall(CP.CRI.CriCorePlayer.PlayCoreSimple);
    }

    public void Resume()
    {
        if (x8 == 0) goto B4;
        // cmp w9, #2
        if (ArmCondition.LS) goto B5;
        if (x0 == 0) goto B4;
        TailCall(CriWare.CriAtomExPlayer.Resume);

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    public void ResumeIngame()
    {
        if (x0 == 0) goto B5;
        TailCall(CriWare.CriAtomExPlayer.Resume);

    B5:
        UnresolvedCall();
    }

    public void ResumePreparedPlaybackIngame()
    {
        if (x0 == 0) goto B5;
        TailCall(CriWare.CriAtomExPlayer.Resume);

    B5:
        UnresolvedCall();
    }

    public void ResumeVirtualLive()
    {
        if (x0 == 0) goto B5;
        TailCall(CriWare.CriAtomExPlayer.Resume);

    B5:
        UnresolvedCall();
    }

    public CriAtomExPlayback SamplePlay(string cueName, float volume = 1)
    {
        CriPlayer.GetPlaybackIndex(/* … */);
        if (x8 == 0) goto B7;
        // cmp w9, #5
        if (ArmCondition.LS) goto B8;
        CP.CRI.CriCorePlayer.PlayCore(/* … */);
        if (x22 == 0) goto B7;
        // cmp w19, w8
        if (ArmCondition.HS) goto B8;
        if (x9 == 0) goto B7;
        // cmp w19, w10
        if (ArmCondition.HS) goto B8;
        return Result();

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public void SetVirtualLivePlayerVolume(float volume)
    {
        if (x0 == 0) goto B3;
        CriWare.CriAtomExPlayer.SetVolume(/* … */);
        if (x0 == 0) goto B3;
        TailCall(CriWare.CriAtomExPlayer.SetVolume);

    B3:
        UnresolvedCall();
    }

    public void SetVolumeForSpecificPlayerIndex(CriAtomExPlayback playback, int playerIndex, float value)
    {
        if (x8 == 0) goto B7;
        // cmp w9, w2
        if (ArmCondition.LS) goto B8;
        if (x0 == 0) goto B7;
        CriWare.CriAtomExPlayer.SetVolume(/* … */);
        if (x8 == 0) goto B7;
        // cmp w9, w20
        if (ArmCondition.LS) goto B8;
        if (x0 == 0) goto B7;
        TailCall(CriWare.CriAtomExPlayer.Update);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public void StopAll()
    {
        if (x8 == 0) goto B20;
        goto B4;

    B3:
        if (x8 == 0) goto B20;

    B4:
        // cmp x20, x9
        if (ArmCondition.GE) goto B9;
        CriWare.CriAtomExPlayback.GetStatus(/* … */);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B3;
        if (x8 == 0) goto B20;
        // cmp x20, x9
        if (ArmCondition.HS) goto B23;
        CriWare.CriAtomExPlayback.Stop(/* … */);
        goto B3;

    B9:
        if (x8 == 0) goto B20;
        goto B12;

    B11:
        if (x8 == 0) goto B20;

    B12:
        // cmp w20, w9
        if (ArmCondition.GE) goto B19;
        if (x0 == 0) goto B20;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B20;
        // cmp w20, w9
        if (ArmCondition.HS) goto B23;
        if (x0 == 0) goto B20;
        CriWare.CriAtomExPlayer.Stop(/* … */);
        goto B11;

    B19:
        return;

    B20:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    public void StopFade(float fadeTime = 0.25)
    {
        CriPlayer.GetPlaybackIndex(/* … */);
        if (x8 == 0) goto B3;
        // cmp w9, #2
        if (ArmCondition.LS) goto B4;
        TailCall(CP.CRI.CriCorePlayer.StopCoreFade);

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    public void StopForVirtualLiveLoop(float fadeOutTime = 0)
    {
        TailCall(CP.CRI.CriCorePlayer.StopCoreFade);
    }

    public void UpdateMysekaiAisac(string controlName, float value)
    {
        if (x8 == 0) goto B7;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B8;
        if (x0 == 0) goto B7;
        CriWare.CriAtomExPlayer.SetAisacControl(/* … */);
        if (x8 == 0) goto B7;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B8;
        if (x0 == 0) goto B7;
        TailCall(CriWare.CriAtomExPlayer.UpdateAll);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public void UpdateVirtualLiveAisac(string controlName, float value)
    {
        if (x0 == 0) goto B5;
        CriWare.CriAtomExPlayer.SetAisacControl(/* … */);
        if (x0 == 0) goto B5;
        CriWare.CriAtomExPlayer.UpdateAll(/* … */);
        if (x0 == 0) goto B5;
        CriWare.CriAtomExPlayer.SetAisacControl(/* … */);
        if (x0 == 0) goto B5;
        TailCall(CriWare.CriAtomExPlayer.UpdateAll);

    B5:
        UnresolvedCall();
    }

    public float get_FadePlayerVolume()
    {
        if (x8 == 0) goto B4;
        // cmp w9, #2
        if (ArmCondition.LS) goto B5;
        if (x0 == 0) goto B4;
        TailCall(CriWare.CriAtomExPlayer.GetParameterFloat32);

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    public void set_FadePlayerVolume(float value)
    {
        if (x8 == 0) goto B7;
        // cmp w9, #2
        if (ArmCondition.LS) goto B8;
        if (x0 == 0) goto B7;
        CriWare.CriAtomExPlayer.SetVolume(/* … */);
        if (x8 == 0) goto B7;
        // cmp w9, #2
        if (ArmCondition.LS) goto B8;
        if (x0 == 0) goto B7;
        TailCall(CriWare.CriAtomExPlayer.UpdateAll);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

}
