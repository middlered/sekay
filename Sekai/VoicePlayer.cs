// Sekai.VoicePlayer
namespace Sekai;

class VoicePlayer
{
    public VoicePlayer(SoundManager.AddPlayerHandler addPlayerCallback, int playbackPoolSize)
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

    public override void Destroy()
    {
        if (x8 == 0) goto B10;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B11;
        if (x0 == 0) goto B10;
        CriWare.CriAtomExOutputAnalyzer.DetachExPlayer(/* … */);
        if (x8 == 0) goto B10;
        // cmp w20, w9
        if (ArmCondition.HS) goto B12;
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x8 == 0) goto B10;
        // cmp w20, w9
        if (ArmCondition.HS) goto B12;
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B10:
        UnresolvedCall();

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public override int GetPlayerIndex()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B13;
        // cmp w8, w10
        if (ArmCondition.HS) goto B23;
        if (x0 == 0) goto B13;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B22;
        if (x8 == 0) goto B13;

    B8:
        // cmp w20, w9
        if (ArmCondition.GE) goto B14;
        // cmp w10, w9
        if (ArmCondition.HS) goto B23;
        if (x0 == 0) goto B13;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B22;
        if (x8 != 0) goto B8;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B18:
        if (w8 == 0) goto B23;
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    private int GetVRPlayerIndex()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B11;
        if (x9 == 0) goto B10;
        // cmp w8, w10
        if (ArmCondition.HS) goto B20;
        if (x0 == 0) goto B10;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B19;
        if (x8 != 0) goto B4;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B15:
        if (w8 == 0) goto B20;
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B19:
        return Result();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B63:
        CriPlayer.Initialize(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CriWare.CriAtomExOutputAnalyzer>(/* … */);
        if (x8 == 0) goto B58;
        if (w9 == 0) goto B59;
        if (x21 == 0) goto B58;
        CriWare.CriAtomExOutputAnalyzer.AttachExPlayer(/* … */);
        if (x22 == 0) goto B58;
        UnresolvedCall();
        if (x0 == 0) goto B60;
        if (w8 == 0) goto B59;
        UnresolvedCall();
        if (x8 == 0) goto B58;
        if (w9 == 0) goto B59;
        if (x0 == 0) goto B58;
        CriWare.CriAtomExPlayer.SetSoundRendererType(/* … */);
        UnresolvedCall();
        CallConstructor<CriWare.CriAtomExOutputAnalyzer>(/* … */);
        if (x8 == 0) goto B58;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B59;
        if (x21 == 0) goto B58;
        CriWare.CriAtomExOutputAnalyzer.AttachExPlayer(/* … */);
        if (x22 == 0) goto B58;
        UnresolvedCall();
        if (x0 == 0) goto B60;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B59;
        UnresolvedCall();
        if (x8 == 0) goto B58;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B59;
        if (x0 == 0) goto B58;
        CriWare.CriAtomExPlayer.SetSoundRendererType(/* … */);
        UnresolvedCall();
        CallConstructor<CriWare.CriAtomExOutputAnalyzer>(/* … */);
        if (x8 == 0) goto B58;
        // cmp x9, #3
        if (ArmCondition.LO) goto B59;
        if (x21 == 0) goto B58;
        CriWare.CriAtomExOutputAnalyzer.AttachExPlayer(/* … */);
        if (x22 == 0) goto B58;
        UnresolvedCall();
        if (x0 == 0) goto B60;
        // cmp x8, #3
        if (ArmCondition.LO) goto B59;
        UnresolvedCall();
        if (x8 == 0) goto B58;
        // cmp x9, #3
        if (ArmCondition.LO) goto B59;
        if (x0 == 0) goto B58;
        CriWare.CriAtomExPlayer.SetSoundRendererType(/* … */);
        UnresolvedCall();
        CallConstructor<CriWare.CriAtomExOutputAnalyzer>(/* … */);
        if (x8 == 0) goto B58;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B59;
        if (x21 == 0) goto B58;
        CriWare.CriAtomExOutputAnalyzer.AttachExPlayer(/* … */);
        if (x20 == 0) goto B58;
        UnresolvedCall();
        if (x0 == 0) goto B60;
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B59;
        UnresolvedCall();
        if (x8 == 0) goto B58;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B59;
        if (x0 == 0) goto B58;
        CriWare.CriAtomExPlayer.SetSoundRendererType(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<CriWare.CriAtomExOutputAnalyzer>(/* … */);
        if (x8 == 0) goto B58;
        // cmp x23, x9
        if (ArmCondition.HS) goto B59;
        if (x22 == 0) goto B58;
        CriWare.CriAtomExOutputAnalyzer.AttachExPlayer(/* … */);
        if (x8 == 0) goto B58;
        // cmp x23, x9
        if (ArmCondition.HS) goto B59;
        if (x27 == 0) goto B58;
        if (x23 == 0) goto B47;
        UnresolvedCall();
        if (x0 == 0) goto B60;

    B47:
        // cmp x25, x8
        if (ArmCondition.HS) goto B59;
        UnresolvedCall();
        if (x23 == 0) goto B58;
        UnresolvedCall();
        if (x0 == 0) goto B60;
        // cmp x25, x8
        if (ArmCondition.HS) goto B59;
        UnresolvedCall();
        if (x8 == 0) goto B58;
        // cmp x25, x9
        if (ArmCondition.HS) goto B59;
        if (x0 == 0) goto B58;
        CriWare.CriAtomExPlayer.SetSoundRendererType(/* … */);
        // cmp x25, #8
        if (ArmCondition.NE) goto B39;
        if (x8 == 0) goto B58;
        // cmp w9, #0xc
        if (ArmCondition.LS) goto B59;
        TailCall(Unresolved);

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
    }

    public CriAtomExPlayback Play(string cueName, float volume = 1, Action<CriAtomExOutputAnalyzer> onPlay)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        CriPlayer.GetPlaybackIndex(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B11;
        // cmp w0, w9
        if (ArmCondition.HS) goto B12;
        CP.CRI.CriCorePlayer.PlayCore(/* … */);
        if (x25 == 0) goto B11;
        // cmp w21, w8
        if (ArmCondition.HS) goto B12;
        if (x8 == 0) goto B11;
        // cmp w23, w9
        if (ArmCondition.HS) goto B12;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B11;
        // cmp w21, w9
        if (ArmCondition.HS) goto B12;
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public CriAtomExPlayback PlayFixedVolume(string cueName, float volume = 1, Action<CriAtomExOutputAnalyzer> onPlay)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        CriPlayer.GetPlaybackIndex(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B11;
        // cmp w0, w9
        if (ArmCondition.HS) goto B12;
        CP.CRI.CriCorePlayer.PlayCore(/* … */);
        if (x25 == 0) goto B11;
        // cmp w21, w8
        if (ArmCondition.HS) goto B12;
        if (x8 == 0) goto B11;
        // cmp w23, w9
        if (ArmCondition.HS) goto B12;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B11;
        // cmp w21, w9
        if (ArmCondition.HS) goto B12;
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public CriAtomExPlayback PlayForMysekai(string cueName, float volume = 1, float startTime = 0, Action<CriAtomExOutputAnalyzer> onPlay)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        CriPlayer.GetPlaybackIndex(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B11;
        // cmp w0, w9
        if (ArmCondition.HS) goto B12;
        CP.CRI.CriCorePlayer.PlayCore(/* … */);
        if (x25 == 0) goto B11;
        // cmp w21, w8
        if (ArmCondition.HS) goto B12;
        if (x8 == 0) goto B11;
        // cmp w23, w9
        if (ArmCondition.HS) goto B12;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B11;
        // cmp w21, w9
        if (ArmCondition.HS) goto B12;
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public CriAtomExPlayback PlayForVirtualLive(string cueName, float volume = 1, float startTime = 0, Action<CriAtomExOutputAnalyzer> onPlay)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        CriPlayer.GetPlaybackIndex(/* … */);
        VoicePlayer.GetVRPlayerIndex(/* … */);
        if (x8 == 0) goto B11;
        // cmp w0, w9
        if (ArmCondition.HS) goto B12;
        CP.CRI.CriCorePlayer.PlayCore(/* … */);
        if (x25 == 0) goto B11;
        // cmp w21, w8
        if (ArmCondition.HS) goto B12;
        if (x8 == 0) goto B11;
        // cmp w22, w9
        if (ArmCondition.HS) goto B12;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B11;
        // cmp w21, w9
        if (ArmCondition.HS) goto B12;
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public void PlayOneShotForIngame(string cueName)
    {
        TailCall(CP.CRI.CriCorePlayer.PlayCoreSimple);
    }

    public ValueTuple<CriAtomExPlayback, int> PlayTuple(string cueName, float volume = 1, Action<CriAtomExOutputAnalyzer> onPlay)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        CriPlayer.GetPlaybackIndex(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B11;
        // cmp w0, w9
        if (ArmCondition.HS) goto B12;
        CP.CRI.CriCorePlayer.PlayCore(/* … */);
        if (x25 == 0) goto B11;
        // cmp w22, w8
        if (ArmCondition.HS) goto B12;
        if (x8 == 0) goto B11;
        // cmp w21, w9
        if (ArmCondition.HS) goto B12;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B11;
        // cmp w22, w9
        if (ArmCondition.HS) goto B12;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public void StopAll(bool requreCallback = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        goto B5;

    B16:
        CP.CRI.PlaybackManager.Stop(/* … */);

    B4:
        if (x8 == 0) goto B18;

    B5:
        // cmp x21, x9
        if (ArmCondition.GE) goto B12;
        CriWare.CriAtomExPlayback.GetStatus(/* … */);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B18;
        // cmp x21, x9
        if (ArmCondition.HS) goto B13;
        if (x0 == 0) goto B18;
        if (x0 != 0) goto B16;

    B18:
        UnresolvedCall();

    B12:
        return;

    B13:
        UnresolvedCall();
    }

}
