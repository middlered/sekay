// Sekai.Core.Live.CollaborationComboVoicePlayer
namespace Sekai.Core.Live;

class CollaborationComboVoicePlayer
{
    public CollaborationComboVoicePlayer(bool shouldPlayVoice)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.CollaborationComboVoiceModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Core.Live.CollaborationComboVoicePlayer.InitializeCueDurationCache);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
    }

    private void DisposeCancellationTokenSource()
    {
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);
    }

    public string GetComboVoiceCueName(int comboCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Core.Live.CollaborationComboVoiceModel.GetMatchedComboVoiceThresholdCount);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private float GetCueDuration(int comboCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    private void InitializeCueDurationCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B82:
        // cmp w8, #1
        if (ArmCondition.NE) goto B51;
        CriWare.CriAtom.GetAcb(/* … */);
        if (x0 == 0) goto B51;
        if (x8 == 0) goto B55;
        if (x21 == 0) goto B56;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        if (x0 == 0) goto B52;
        goto B15;

    B14:
        if (x21 == 0) goto B52;

    B15:
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if (x21 == 0) goto B53;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        if ((w9 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B83:
        if ((w9 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B84;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B84:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        CriWare.CriAtomExAcb.GetCueInfo(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if (x0 == 0) goto B54;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B14;

    B42:
        if (x20 == 0) goto B50;

    B43:
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        goto B49;

    B48:

    B49:
        CallIndirect(x8);

    B50:
        if (x19 != 0) goto B57;

    B51:
        return;

    B52:
        UnresolvedCall();
        goto B80;

    B53:
        UnresolvedCall();
        goto B80;

    B54:
        UnresolvedCall();
        goto B80;

    B55:
        UnresolvedCall();
        goto B80;

    B56:
        UnresolvedCall();
        goto B80;

    B57:
        UnresolvedCall();
        goto B80;
        goto B62;
        goto B62;
        goto B62;
        goto B62;

    B62:
        goto B76;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;

    B71:
        // cmp w20, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B43;
        goto B50;

    B75:
        UnresolvedCall();

    B76:
        // cmp w20, #1
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B79;
        UnresolvedCall();
        goto B51;

    B79:
        UnresolvedCall();
        UnresolvedCall();

    B80:
        UnresolvedCall();

    B81:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void PlayComboVoice(int comboCount)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B20:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (x0 == 0) goto B18;
        Core.Live.CollaborationComboVoiceModel.GetMatchedComboVoiceThresholdCount(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B21:
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        SoundManager.PlayIngameVoiceOneShot(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private UniTask WaitVoiceEnd(CancellationToken cancellationToken, float voiceDuration)
    {
        // Async MoveNext: 1200 bytes, 73 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool get_IsPlaying()
    {
        // cmp w8, #1
        return Result();
    }

}
