// Sekai.BGMPlayer
namespace Sekai;

class BGMPlayer
{
    public BGMPlayer(SoundManager.AddPlayerHandler addPlayerCallback, int playbackPoolSize)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B6;

    B9:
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
        if (x0 != 0) goto B9;

    B6:
        UnresolvedCall();
    }

    private IEnumerator BpmEventCoroutine(int channnelIndex)
    {
        // Generated implementations: 6, 724 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<BGMPlayer.<BpmEventCoroutine>d__87>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public void Cleanup3DPlayer()
    {
        if (x0 == 0) goto B3;
        CriWare.CriAtomExPlayer.Set3dSource(/* … */);
        if (x0 == 0) goto B3;
        TailCall(CriWare.CriAtomExPlayer.Set3dListener);

    B3:
        UnresolvedCall();
    }

    protected override void CreatePlayer(SoundManager.AddPlayerHandler addPlayerCallback, string playerPrefixName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        if (x20 == 0) goto B13;

    B5:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        // cmp w8, #1
        CallIndirect(x8);
        if (x25 == 0) goto B14;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B8:
        // cmp w24, w8
        if (ArmCondition.HS) goto B11;
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.LT) goto B5;

    B10:
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();

    B13:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);

    B14:
        UnresolvedCall();
    }

    public override void Destroy()
    {
        if (x0 == 0) goto B3;
        CriWare.CriAtomExOutputAnalyzer.DetachExPlayer(/* … */);
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        CriWare.CriAtomExOutputAnalyzer.DetachExPlayer(/* … */);
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
    }

    public string GetBGMName(int index)
    {
        if (x8 == 0) goto B3;
        // cmp w9, w1
        if (ArmCondition.LS) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    public int GetBGMStackCount(int index)
    {
        if (x8 == 0) goto B3;
        // cmp w9, w1
        if (ArmCondition.LS) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    public BGMPlayer.ChannnelInfo GetChannnelInfo(int index)
    {
        if (x9 == 0) goto B3;
        // cmp w10, w1
        if (ArmCondition.LS) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    public void GetIngameSpectrumLevels(ref float[] buffers)
    {
        if (x0 == 0) goto B2;
        TailCall(CriWare.CriAtomExOutputAnalyzer.GetSpectrumLevels);

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Array.Clear);

    B4:
        UnresolvedCall();
    }

    public float GetRmslevel(int channnel = 0)
    {
        if (x0 == 0) goto B5;
        TailCall(CriWare.CriAtomExOutputAnalyzer.GetRms);

    B5:
        UnresolvedCall();
    }

    public void GetSpectrumLevels(ref float[] buffers)
    {
        if (x0 == 0) goto B5;
        TailCall(CriWare.CriAtomExOutputAnalyzer.GetSpectrumLevels);

    B5:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B61:
        CriPlayer.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<CriWare.CriAtomExOutputAnalyzer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B53;
        // cmp w9, #2
        if (ArmCondition.LS) goto B51;
        UnresolvedCall();
        if (x0 == 0) goto B53;
        CriWare.CriAtomExPlayer.AttachFader(/* … */);
        if (x0 == 0) goto B53;
        CriWare.CriAtomExPlayer.SetSoundRendererType(/* … */);
        if (x8 == 0) goto B53;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B51;
        UnresolvedCall();
        if (x0 == 0) goto B53;
        CriWare.CriAtomExPlayer.AttachFader(/* … */);
        if (x0 == 0) goto B53;
        CriWare.CriAtomExPlayer.SetSoundRendererType(/* … */);
        if (x8 == 0) goto B53;
        // cmp w9, #4
        if (ArmCondition.LS) goto B51;
        UnresolvedCall();
        if (x0 == 0) goto B53;
        CriWare.CriAtomExPlayer.SetSoundRendererType(/* … */);
        if (x8 == 0) goto B53;
        if (w9 == 0) goto B51;
        if (x22 == 0) goto B53;
        UnresolvedCall();
        if (w8 == 0) goto B51;
        UnresolvedCall();
        if (x10 == 0) goto B53;

    B19:
        if (w11 == 0) goto B51;
        if (x10 == 0) goto B53;
        // cmp x8, x11
        if (ArmCondition.GE) goto B24;
        if (x10 != 0) goto B19;
        goto B53;

    B24:
        if (x8 == 0) goto B53;
        if (w9 == 0) goto B51;
        if (x0 == 0) goto B53;
        CriWare.CriAtomExPlayer.SetSoundRendererType(/* … */);
        if (x8 == 0) goto B53;
        if (w9 == 0) goto B51;
        if (x0 == 0) goto B53;
        CriWare.CriAtomExPlayer.AttachFader(/* … */);
        if (x8 == 0) goto B53;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B51;
        if (x22 == 0) goto B53;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B51;
        UnresolvedCall();
        if (x10 == 0) goto B53;

    B36:
        // tst w11, #0xfffffffe
        if (ArmCondition.EQ) goto B51;
        if (x10 == 0) goto B53;
        // cmp x8, x11
        if (ArmCondition.GE) goto B41;
        if (x10 != 0) goto B36;

    B53:
        UnresolvedCall();

    B41:
        if (x8 == 0) goto B53;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B51;
        if (x0 == 0) goto B53;
        CriWare.CriAtomExPlayer.SetSoundRendererType(/* … */);
        if (x8 == 0) goto B53;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B51;
        if (x0 == 0) goto B53;
        CriWare.CriAtomExPlayer.AttachFader(/* … */);
        if (x8 == 0) goto B53;
        if (w9 == 0) goto B51;
        if (x0 == 0) goto B53;
        CriWare.CriAtomExOutputAnalyzer.AttachExPlayer(/* … */);
        UnresolvedCall();
        CallConstructor<CriWare.CriAtomExOutputAnalyzer>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B53;
        TailCall(CriWare.CriAtomExOutputAnalyzer.AttachExPlayer);

    B51:
        UnresolvedCall();
    }

    public bool IsIngamePlayerFading()
    {
        if (x0 == 0) goto B2;
        TailCall(CriWare.CriAtomExPlayer.IsFading);

    B2:
        UnresolvedCall();
    }

    public void Pause()
    {
        if (x8 == 0) goto B7;
        if (w9 == 0) goto B8;
        if (x0 == 0) goto B7;
        CriWare.CriAtomExPlayer.Pause(/* … */);
        if (x8 == 0) goto B7;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B8;
        if (x0 == 0) goto B7;
        TailCall(CriWare.CriAtomExPlayer.Pause);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public void PauseIngame(long time)
    {
        if (x0 == 0) goto B3;
        CriWare.CriAtomExPlayer.SetStartTime(/* … */);
        if (x0 == 0) goto B3;
        TailCall(CriWare.CriAtomExPlayer.Pause);

    B3:
        UnresolvedCall();
    }

    public void PauseVirtualLive()
    {
        if (x0 == 0) goto B5;
        TailCall(CriWare.CriAtomExPlayer.Pause);

    B5:
        UnresolvedCall();
    }

    public CriAtomExPlayback PlayCrossFade(int channnelIndex, string cueName, float fadeTime, float startTime, int priority = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #2
        if (ArmCondition.LT) goto B29;
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B5:
        if (w8 == 0) goto B24;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogError(/* … */);

    B29:
        CP.SystemUtility.StopCoroutine(/* … */);
        CP.SystemUtility.StopCoroutine(/* … */);
        CriPlayer.GetPlaybackIndex(/* … */);
        if (x8 == 0) goto B25;
        // cmp w9, w19
        if (ArmCondition.LS) goto B26;
        CP.CRI.CriCorePlayer.PlayCoreFade(/* … */);
        if (x25 == 0) goto B25;
        // cmp w23, w8
        if (ArmCondition.HS) goto B26;
        if (x8 == 0) goto B25;
        // cmp w9, w19
        if (ArmCondition.LS) goto B26;
        UnresolvedCall();
        if (x8 == 0) goto B25;
        if (x9 == 0) goto B25;
        // cmp w23, w10
        if (ArmCondition.HS) goto B26;
        // cmp w10, w19
        if (ArmCondition.LS) goto B26;
        return Result();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B24:
        UnresolvedCall();
        goto B6;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    public CriAtomExPlayback PlayForIngame(string cueName, float startTime, bool loop = false)
    {
        TailCall(CP.CRI.CriCorePlayer.PlayCore);
    }

    public CriAtomExPlayback PlayForIngameFade(string cueName, float fadeTime, float startTime)
    {
        TailCall(CP.CRI.CriCorePlayer.PlayCoreFade);
    }

    public CriAtomExPlayback PlayForVR(string cueName, float startTime)
    {
        TailCall(CP.CRI.CriCorePlayer.PlayCore);
    }

    public CriAtomExPlayback PlayForVirtualLive3D(string cueName, float startTime, CriAtomEx3dListener listener, Vector3 position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CriWare.CriAtomEx3dSource>(/* … */);
        if (x22 == 0) goto B11;
        CriWare.CriAtomEx3dSource.SetPosition(/* … */);
        CriWare.CriAtomEx3dSource.SetMinMaxDistance(/* … */);
        CriWare.CriAtomEx3dSource.Update(/* … */);
        if (x0 == 0) goto B11;
        CriWare.CriAtomExPlayer.SetPanType(/* … */);
        if (x0 == 0) goto B11;
        CriWare.CriAtomExPlayer.Set3dSource(/* … */);
        if (x0 == 0) goto B11;
        CriWare.CriAtomExPlayer.Set3dListener(/* … */);
        CriPlayer.GetPlaybackIndex(/* … */);
        CP.CRI.CriCorePlayer.PlayCore(/* … */);
        if (x22 == 0) goto B11;
        // cmp w21, w8
        if (ArmCondition.HS) goto B12;
        if (x9 == 0) goto B11;
        // cmp w21, w10
        if (ArmCondition.HS) goto B12;
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public CriAtomExPlayback PopPlay(int channnelIndex, float fadeTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B79;
        // cmp w9, w19
        if (ArmCondition.LS) goto B80;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        // cmp w19, #1
        if (ArmCondition.LE) goto B14;
        if (x8 == 0) goto B71;
        if ((w8 & (1UL << 0)) == 0) goto B72;

    B8:
        if (w8 == 0) goto B73;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);

    B14:
        CP.SystemUtility.StopCoroutine(/* … */);
        CP.SystemUtility.StopCoroutine(/* … */);
        if (x8 == 0) goto B79;
        // cmp w9, w19
        if (ArmCondition.LS) goto B80;
        if (x10 == 0) goto B79;
        // cmp w9, #1
        if (ArmCondition.LT) goto B82;

    B19:
        // cmp w12, w11
        if (ArmCondition.EQ) goto B85;
        if (ArmCondition.NE) goto B19;

    B82:
        if (x8 == 0) goto B79;
        // cmp w23, w9
        if (ArmCondition.LO) goto B35;
        goto B80;

    B24:
        if (x8 == 0) goto B67;
        if ((w8 & (1UL << 0)) == 0) goto B68;

    B26:
        if (w8 == 0) goto B69;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B84;
        UnresolvedCall();

    B84:
        goto B65;

    B85:
        if (x8 == 0) goto B79;
        // cmp w23, w9
        if (ArmCondition.HS) goto B80;
        // cmp w23, w9
        if (ArmCondition.HS) goto B80;

    B35:
        CP.CRI.CriCorePlayer.HasCueSheet(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        CriPlayer.GetPlaybackIndex(/* … */);
        if (x8 == 0) goto B79;
        // cmp w9, w19
        if (ArmCondition.LS) goto B80;
        if (x9 == 0) goto B79;
        // cmp w10, w19
        if (ArmCondition.LS) goto B80;
        if (x9 == 0) goto B79;
        // cmp w23, w10
        if (ArmCondition.HS) goto B80;
        CP.CRI.CriCorePlayer.PlayCoreFade(/* … */);
        if (x26 == 0) goto B79;
        // cmp w21, w8
        if (ArmCondition.HS) goto B80;
        if (x8 == 0) goto B79;
        // cmp w9, w19
        if (ArmCondition.LS) goto B80;
        if (x9 == 0) goto B79;
        // cmp w23, w10
        if (ArmCondition.HS) goto B80;
        UnresolvedCall();
        if (x8 == 0) goto B79;
        if (x9 == 0) goto B79;
        // cmp w21, w10
        if (ArmCondition.HS) goto B80;
        // cmp w10, w19
        if (ArmCondition.LS) goto B80;
        goto B66;

    B53:
        if (x8 == 0) goto B79;
        // cmp w9, w19
        if (ArmCondition.LS) goto B80;
        if (x8 == 0) goto B79;
        // cmp w23, w9
        if (ArmCondition.HS) goto B80;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B75;
        if ((w8 & (1UL << 0)) == 0) goto B76;

    B59:
        if (w8 == 0) goto B77;

    B60:
        if ((w8 & (1UL << 0)) != 0) goto B62;

    B61:
        UnresolvedCall();

    B62:
        if (w8 != 0) goto B87;
        UnresolvedCall();

    B87:

    B65:
        CP.LogUtility.LogError(/* … */);

    B66:
        return Result();

    B67:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B68:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B69:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B71:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B72:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B73:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B75:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B59;

    B76:
        UnresolvedCall();
        if (w8 != 0) goto B60;

    B77:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B61;
        goto B62;

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();
    }

    public CriAtomExPlayback PrepareForIngame(string cueName, float startTime, bool loop = false)
    {
        TailCall(CP.CRI.CriCorePlayer.PrepareCore);
    }

    public CriAtomExPlayback PushPlay(int channnelIndex, string cueName, float fadeTime, float startTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B76;
        // cmp w9, w19
        if (ArmCondition.LS) goto B77;
        // cmp w8, #2
        if (ArmCondition.GE) goto B22;
        // cmp w19, #2
        if (ArmCondition.LT) goto B14;
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B43;

    B8:
        if (w8 == 0) goto B44;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);

    B14:
        CP.SystemUtility.StopCoroutine(/* … */);
        CP.SystemUtility.StopCoroutine(/* … */);
        if (x8 == 0) goto B76;
        // cmp w9, w19
        if (ArmCondition.LS) goto B77;
        if (x10 == 0) goto B76;
        // cmp w9, #1
        if (ArmCondition.LT) goto B84;

    B19:
        // cmp w12, w11
        if (ArmCondition.EQ) goto B34;
        // cmp w9, w26
        if (ArmCondition.NE) goto B19;
        goto B84;

    B22:
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B24:
        if (w8 == 0) goto B32;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogError(/* … */);
        goto B75;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B34:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x8 == 0) goto B76;
        // cmp w9, w19
        if (ArmCondition.LS) goto B77;
        if (x27 == 0) goto B76;
        if (x8 == 0) goto B76;
        // cmp w26, w9
        if (ArmCondition.HS) goto B77;
        CriWare.CriAtomExPlayback.GetTime(/* … */);
        // cmp w25, w8
        if (ArmCondition.LO) goto B59;
        goto B77;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B46:
        CP.CRI.CriCorePlayer.GetCueInfo(/* … */);
        if (x0 == 0) goto B54;
        if (x8 == 0) goto B76;
        // cmp w26, w9
        if (ArmCondition.HS) goto B77;
        CriWare.CriAtomExPlayback.GetTime(/* … */);
        if (x8 == 0) goto B76;
        // cmp w9, w19
        if (ArmCondition.LS) goto B77;
        if (x27 == 0) goto B76;
        // cmp w25, w8
        if (ArmCondition.HS) goto B77;
        goto B59;

    B54:
        if (x8 == 0) goto B76;
        // cmp w9, w19
        if (ArmCondition.LS) goto B77;
        if (x27 == 0) goto B76;
        // cmp w25, w8
        if (ArmCondition.HS) goto B77;

    B59:

    B84:
        CriPlayer.GetPlaybackIndex(/* … */);
        if (x8 == 0) goto B76;
        // cmp w9, w19
        if (ArmCondition.LS) goto B77;
        if (x9 == 0) goto B76;
        // cmp w10, w19
        if (ArmCondition.LS) goto B77;
        if (x10 == 0) goto B76;
        // cmp w25, w11
        if (ArmCondition.HS) goto B77;
        UnresolvedCall();
        CP.CRI.CriCorePlayer.PlayCoreFade(/* … */);
        if (x25 == 0) goto B76;
        // cmp w22, w8
        if (ArmCondition.HS) goto B77;
        if (x8 == 0) goto B76;
        // cmp w9, w19
        if (ArmCondition.LS) goto B77;
        UnresolvedCall();
        if (x8 == 0) goto B76;
        if (x9 == 0) goto B76;
        // cmp w22, w10
        if (ArmCondition.HS) goto B77;
        // cmp w10, w19
        if (ArmCondition.LS) goto B77;

    B75:
        return Result();

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();
    }

    public void ResetOutGameStackCount()
    {
        if (x8 == 0) goto B5;
        // cmp w9, #1
        if (ArmCondition.LT) goto B4;
        // cmp x9, #1
        if (ArmCondition.EQ) goto B4;

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void Resume()
    {
        if (x8 == 0) goto B7;
        if (w9 == 0) goto B8;
        if (x0 == 0) goto B7;
        CriWare.CriAtomExPlayer.Resume(/* … */);
        if (x8 == 0) goto B7;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B8;
        if (x0 == 0) goto B7;
        TailCall(CriWare.CriAtomExPlayer.Resume);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public void ResumeIngame(long time)
    {
        if (x0 == 0) goto B3;
        CriWare.CriAtomExPlayer.SetStartTime(/* … */);
        if (x0 == 0) goto B3;
        TailCall(CriWare.CriAtomExPlayer.Resume);

    B3:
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

    public void SetAisacVolume(float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        TailCall(CriWare.CriAtomExCategory.SetAisacControl);
    }

    public void SetFirstBlockIndex(int channnelIndex, int blockIndex)
    {
        if (x8 == 0) goto B4;
        // cmp w9, w1
        if (ArmCondition.LS) goto B5;
        if (x0 == 0) goto B4;
        TailCall(CriWare.CriAtomExPlayer.SetFirstBlockIndex);

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    public void SetIngamePlayerFadeInTime(int ms)
    {
        if (x0 == 0) goto B2;
        TailCall(CriWare.CriAtomExPlayer.SetFadeInTime);

    B2:
        UnresolvedCall();
    }

    public void SetValueToBGMAISAC(int channnelIndex, string controlName, float aisacValue)
    {
        if (x8 == 0) goto B4;
        // cmp w9, w1
        if (ArmCondition.LS) goto B5;
        if (x19 == 0) goto B4;
        CriWare.CriAtomExPlayer.SetAisacControl(/* … */);
        TailCall(CriWare.CriAtomExPlayer.UpdateAll);

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    public void SetupBPMEventHandler(int channnelIndex, int bpm)
    {
        if (x8 == 0) goto B6;
        // cmp w9, w1
        if (ArmCondition.LS) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<BGMPlayer.<BpmEventCoroutine>d__87>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public void StartFadeLoop(int channelIndex, float fadeTime)
    {
        CP.SystemUtility.StopCoroutine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<BGMPlayer.<StartFadeLoopCore>d__71>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B4:
        UnresolvedCall();
    }

    private IEnumerator StartFadeLoopCore(int channelIndex, float fadeTime)
    {
        // Generated implementations: 6, 884 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<BGMPlayer.<StartFadeLoopCore>d__71>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public void StopBgmFadeOut(int channnelIndex, float fadeTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        // cmp w9, w19
        if (ArmCondition.LS) goto B8;
        CP.CRI.CriCorePlayer.StopCoreFade(/* … */);
        if (x8 == 0) goto B7;
        // cmp w9, w19
        if (ArmCondition.LS) goto B8;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public void StopBgmFadeOutForVR(float fadeTime)
    {
        TailCall(CP.CRI.CriCorePlayer.StopCoreFade);
    }

    public void StopFadeLoop()
    {
        TailCall(CP.SystemUtility.StopCoroutine);
    }

    public void StopIngame()
    {
        if (x0 == 0) goto B2;
        TailCall(CriWare.CriAtomExPlayer.Stop);

    B2:
        UnresolvedCall();
    }

    public void StopIngamePlayerWithFade(float fadeTimeSec)
    {
        if (x0 == 0) goto B3;
        // fcmp s0, s1
        CriWare.CriAtomExPlayer.SetFadeOutTime(/* … */);
        if (x0 == 0) goto B3;
        TailCall(CriWare.CriAtomExPlayer.Stop);

    B3:
        UnresolvedCall();
    }

    public void UpdateVirtualLiveAisac(string controlName, float value)
    {
        if (x0 == 0) goto B3;
        CriWare.CriAtomExPlayer.SetAisacControl(/* … */);
        if (x0 == 0) goto B3;
        TailCall(CriWare.CriAtomExPlayer.UpdateAll);

    B3:
        UnresolvedCall();
    }

    public void add_OnTick1Beat(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void add_OnTick2Beat(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void add_OnTick4Beat(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void add_OnTick8Beat(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public float get_AisacVolume()
    {
        return Result();
    }

    public MonoBehaviour get_CoroutineExecutor()
    {
        return Result();
    }

    public long get_Interval1Beat()
    {
        return Result();
    }

    public long get_Interval2Beat()
    {
        return Result();
    }

    public long get_Interval4Beat()
    {
        return Result();
    }

    public long get_Interval8Beat()
    {
        return Result();
    }

    public bool get_IsPaused()
    {
        if (x8 == 0) goto B9;
        if (w9 == 0) goto B10;
        if (x0 == 0) goto B9;
        CriWare.CriAtomExPlayer.IsPaused(/* … */);
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B9;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B10;
        if (x0 == 0) goto B9;
        TailCall(CriWare.CriAtomExPlayer.IsPaused);

    B8:
        return Result();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public bool get_IsPausedIngameBGM()
    {
        if (x0 == 0) goto B2;
        TailCall(CriWare.CriAtomExPlayer.IsPaused);

    B2:
        UnresolvedCall();
    }

    public bool get_IsPlaying()
    {
        if (x8 == 0) goto B9;
        if (w9 == 0) goto B10;
        if (x0 == 0) goto B9;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B5;
        return Result();

    B5:
        if (x8 == 0) goto B9;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B10;
        if (x0 == 0) goto B9;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        // cmp w0, #2
        return Result();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public bool get_IsPlayingIngameBGM()
    {
        if (x0 == 0) goto B2;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        // cmp w0, #2
        return Result();

    B2:
        UnresolvedCall();
    }

    public void remove_OnTick1Beat(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void remove_OnTick2Beat(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void remove_OnTick4Beat(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void remove_OnTick8Beat(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void set_AisacVolume(float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        TailCall(CriWare.CriAtomExCategory.SetAisacControl);
    }

    public void set_CoroutineExecutor(MonoBehaviour value)
    {
        TailCall(Unresolved);
    }

    private void set_Interval1Beat(long value)
    {
        return;
    }

    private void set_Interval2Beat(long value)
    {
        return;
    }

    private void set_Interval4Beat(long value)
    {
        return;
    }

    private void set_Interval8Beat(long value)
    {
        return;
    }

}
