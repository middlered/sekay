// Sekai.LivePerformance.CriAtomTimelinePreviewer
namespace Sekai.LivePerformance;

class CriAtomTimelinePreviewer
{
    public CriAtomTimelinePreviewer()
    {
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
        CallConstructor<CriWare.CriAtomEx3dListener>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        CriWare.CriAtomEx3dListener.SetPosition(/* … */);
        if (x0 == 0) goto B7;
        TailCall(CriWare.CriAtomEx3dListener.Update);

    B7:
        UnresolvedCall();
    }

    private void Dispose(bool disposing)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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

    B2:
        if (x0 == 0) goto B34;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B13;
        CriWare.CriAtomExPlayer.Stop(/* … */);
        CriWare.CriAtomExPlayer.Set3dListener(/* … */);
        CriWare.CriAtomExPlayer.Set3dSource(/* … */);
        CallIndirect(x9);

    B13:
        if (x20 == 0) goto B5;
        CallIndirect(x9);
        goto B5;

    B15:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B34;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B20:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B52:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B33;
        CallIndirect(x9);
        goto B20;

    B28:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B29:
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        UnresolvedCall();

    B32:
        return;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B46;
        goto B42;
        goto B46;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        goto B48;

    B45:
        UnresolvedCall();
        goto B50;

    B46:
        // cmp w1, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B29;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        LivePerformance.CriAtomTimelinePreviewer.Dispose(/* … */);
        if (w8 == 0) goto B4;

    B2:
        TailCall(System.GC.SuppressFinalize);

    B3:
        UnresolvedCall();
        LivePerformance.CriAtomTimelinePreviewer.Dispose(/* … */);
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(System.GC.SuppressFinalize);
    }

    protected override void Finalize()
    {
        LivePerformance.CriAtomTimelinePreviewer.Dispose(/* … */);
        System.Object.Finalize(/* … */);

    B1:
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        System.Object.Finalize(/* … */);
        if (x19 == 0) goto B1;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public CriAtomExAcb GetAcb(string cueSheetName, IAtomResolver resolver)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B85;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        goto B21;

    B85:
        if (w8 == 0) goto B91;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B92;

    B87:
        UnityEngine.Object.FindObjectOfType(/* … */);
        if (x0 == 0) goto B16;

    B10:
        // cmp w11, w9
        if (ArmCondition.LO) goto B14;
        // cmp x10, x1
        if (ArmCondition.NE) goto B14;
        // cmp w11, w9
        if (ArmCondition.LO) goto B14;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B17;

    B14:
        UnresolvedCall();

    B91:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B87;

    B92:
        UnresolvedCall();
        UnityEngine.Object.FindObjectOfType(/* … */);
        if (x0 != 0) goto B10;

    B16:

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B24;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:

    B21:
        UnityEngine.Debug.LogWarning(/* … */);

    B22:

    B23:
        return Result();

    B24:
        if (x8 == 0) goto B80;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B33;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CriWare.CriAtomEx.UnregisterAcf(/* … */);
        _ = CriWare.Common.streamingAssetsPath;
        if (x8 == 0) goto B80;
        if (w9 != 0) goto B96;
        UnresolvedCall();

    B96:
        System.IO.Path.Combine(/* … */);
        CriWare.CriAtomEx.RegisterAcf(/* … */);
        if (x8 == 0) goto B80;
        UnresolvedCall();

    B33:
        if (x0 == 0) goto B80;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B37;
        if (x0 == 0) goto B80;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B23;

    B37:
        if (x22 == 0) goto B43;
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B78;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B79;

    B43:
        if (x8 == 0) goto B80;
        if (x28 == 0) goto B80;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B98;

    B47:
        if (w8 == 0) goto B65;

    B48:

    B49:
        UnityEngine.Debug.LogWarning(/* … */);

    B97:
        // cmp w22, w8
        if (ArmCondition.GE) goto B23;

    B98:
        if (x27 == 0) goto B80;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B97;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B99;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B102;

    B55:
        CriWare.CriAtomExAcb.LoadAcbFile(/* … */);
        if (x0 != 0) goto B63;
        goto B47;

    B99:
        _ = CriWare.Common.streamingAssetsPath;
        if (w9 != 0) goto B101;
        UnresolvedCall();

    B101:
        System.IO.Path.Combine(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B55;

    B102:
        _ = CriWare.Common.streamingAssetsPath;
        if (w9 != 0) goto B104;
        UnresolvedCall();

    B104:
        System.IO.Path.Combine(/* … */);
        CriWare.CriAtomExAcb.LoadAcbFile(/* … */);
        if (x0 == 0) goto B47;

    B63:
        if (x0 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B97;

    B65:
        UnresolvedCall();
        goto B48;

    B66:
        UnresolvedCall();
        goto B82;
        // cmp w1, #1
        if (ArmCondition.NE) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B80;
        // cmp w10, w9
        if (ArmCondition.LO) goto B72;
        // cmp x9, x0
        if (ArmCondition.EQ) goto B75;

    B72:
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B74;
        goto B49;

    B74:
        UnresolvedCall();
        goto B49;

    B75:
        UnresolvedCall();
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        UnresolvedCall();
        goto B49;

    B78:

    B79:
        TailJumpIndirect(x3);

    B80:
        UnresolvedCall();

    B81:
        UnresolvedCall();
        UnresolvedCall();

    B82:
        goto B83;

    B83:
        UnresolvedCall();

    B84:
        UnresolvedCall();
        UnresolvedCall();
    }

    private CriAtomExAcb GetAcbDefault(CriAtomCueSheet cuesheet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        _ = CriWare.Common.streamingAssetsPath;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        System.IO.Path.Combine(/* … */);

    B7:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        _ = CriWare.Common.streamingAssetsPath;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        System.IO.Path.Combine(/* … */);

    B11:
        TailCall(CriWare.CriAtomExAcb.LoadAcbFile);

    B12:
        UnresolvedCall();
    }

    public CriAtomExPlayer GetPlayer(Guid trackId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        CallConstructor<LivePerformance.CriAtomTimelinePreviewer.PlayerSource>(/* … */);
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return Result();

    B8:
        UnresolvedCall();
        goto B17;
        // cmp w1, #1
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B16;
        UnresolvedCall();
        if (x19 == 0) goto B15;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void InstanceDispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        LivePerformance.CriAtomTimelinePreviewer.Dispose(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        System.GC.SuppressFinalize(/* … */);
        TailCall(Unresolved);

    B8:
        return;
    }

    public CriAtomExPlayback Play(Guid trackId)
    {
        LivePerformance.CriAtomTimelinePreviewer.GetPlayer(/* … */);
        if (x0 == 0) goto B2;
        TailCall(CriWare.CriAtomExPlayer.Start);

    B2:
        UnresolvedCall();
    }

    public void PlayerUpdateParameter(Guid trackId, CriAtomExPlayback atomExPlayback)
    {
        LivePerformance.CriAtomTimelinePreviewer.GetPlayer(/* … */);
        if (x0 == 0) goto B2;
        TailCall(CriWare.CriAtomExPlayer.Update);

    B2:
        UnresolvedCall();
    }

    public void SetAISAC(Guid trackId, string controlName, float value)
    {
        LivePerformance.CriAtomTimelinePreviewer.GetPlayer(/* … */);
        if (x0 == 0) goto B2;
        TailCall(CriWare.CriAtomExPlayer.SetAisacControl);

    B2:
        UnresolvedCall();
    }

    public void SetCue(Guid trackId, CriAtomExAcb acb, string cueName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(UnityEngine.Debug.LogWarning);

    B7:
        LivePerformance.CriAtomTimelinePreviewer.GetPlayer(/* … */);
        if (x0 == 0) goto B9;
        TailCall(CriWare.CriAtomExPlayer.SetCue);

    B9:
        UnresolvedCall();
    }

    public void SetLoop(Guid trackId, bool sw)
    {
        LivePerformance.CriAtomTimelinePreviewer.GetPlayer(/* … */);
        if (x0 == 0) goto B2;
        TailCall(CriWare.CriAtomExPlayer.Loop);

    B2:
        UnresolvedCall();
    }

    public void SetPitch(Guid trackId, float pitch)
    {
        LivePerformance.CriAtomTimelinePreviewer.GetPlayer(/* … */);
        if (x0 == 0) goto B2;
        TailCall(CriWare.CriAtomExPlayer.SetPitch);

    B2:
        UnresolvedCall();
    }

    public void SetStartTime(Guid trackId, long startTimeMs)
    {
        LivePerformance.CriAtomTimelinePreviewer.GetPlayer(/* … */);
        if (x0 == 0) goto B2;
        TailCall(CriWare.CriAtomExPlayer.SetStartTime);

    B2:
        UnresolvedCall();
    }

    public void SetVolume(Guid trackId, float volume)
    {
        LivePerformance.CriAtomTimelinePreviewer.GetPlayer(/* … */);
        if (x0 == 0) goto B2;
        TailCall(CriWare.CriAtomExPlayer.SetVolume);

    B2:
        UnresolvedCall();
    }

    public void StopAllTracks(bool stopWithoutRelease = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if ((w19 & (1UL << 0)) == 0) goto B17;

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B32;
        CriWare.CriAtomExPlayer.StopWithoutReleaseTime(/* … */);
        goto B4;

    B17:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B33;
        CriWare.CriAtomExPlayer.Stop(/* … */);
        goto B17;

    B30:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        return;

    B32:
        UnresolvedCall();
        goto B34;

    B33:
        UnresolvedCall();

    B34:

    B35:
        UnresolvedCall();
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;

    B44:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B31;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void StopTrack(Guid trackId, bool stopWithoutRelease = true)
    {
        LivePerformance.CriAtomTimelinePreviewer.GetPlayer(/* … */);
        if (w19 == 0) goto B3;
        if (x0 == 0) goto B5;
        TailCall(CriWare.CriAtomExPlayer.StopWithoutReleaseTime);

    B3:
        if (x0 == 0) goto B5;
        TailCall(CriWare.CriAtomExPlayer.Stop);

    B5:
        UnresolvedCall();
    }

    public static CriAtomTimelinePreviewer get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x8 == 0) goto B5;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CallConstructor<LivePerformance.CriAtomTimelinePreviewer>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public static bool get_IsInitialized()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp x8, #0
        return Result();
    }

}
