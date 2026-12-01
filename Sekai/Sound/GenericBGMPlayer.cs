// Sekai.Sound.GenericBGMPlayer
namespace Sekai.Sound;

class GenericBGMPlayer
{
    public GenericBGMPlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
        TailCall(Sekai.Sound.GenericBGMPlayer.Unload);
    }

    private void DisposeInternal(bool isPopBGM)
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
        TailCall(Sekai.Sound.GenericBGMPlayer.Unload);
    }

    public void DisposeWithoutPopBGM()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
        TailCall(Sekai.Sound.GenericBGMPlayer.Unload);
    }

    public void Load(string soundBundleName, string soundFileName, Action<bool> onLoadCompleted, bool isFadeLoop = false, float loopFadeTime = 0.5)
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
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B7:
        if (w8 == 0) goto B28;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        goto B22;

    B13:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B23;
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B16:
        if (w8 == 0) goto B32;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:

    B22:
        TailCall(CP.LogUtility.LogError);

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        SoundManager.AddUnloadIgnoreSoundBundle(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B34;
        TailCall(Sekai.SoundManager.LoadSoundBundleAsync);

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B34:
        UnresolvedCall();
    }

    private void OnFinishedLoad(bool isSuccess)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (w1 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        SoundManager.PushBGM(/* … */);

    B6:
        if (x8 == 0) goto B8;
        CallIndirect(x9);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void PopBGM()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        SoundManager.PopBGM(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void PushBGM()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        SoundManager.PushBGM(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void Reload(string soundBundleName, string soundFileName, Action<bool> onPushCompleted, bool isFadeLoop = false, float loopFadeTime = 0.5)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B4;

    B3:
        return;

    B4:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B7:
        if (w8 == 0) goto B37;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        goto B22;

    B13:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B23;
        if (x8 == 0) goto B40;
        if ((w8 & (1UL << 0)) == 0) goto B41;

    B16:
        if (w8 == 0) goto B42;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:

    B22:
        TailCall(CP.LogUtility.LogError);

    B23:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B39;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B39;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        // cmp w8, #1
        if (ArmCondition.NE) goto B30;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        SoundManager.PopBGM(/* … */);

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        SoundManager.PushBGM(/* … */);
        if (x19 == 0) goto B3;
        CallIndirect(x8);
        goto B3;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B39:
        Sound.GenericBGMPlayer.Unload(/* … */);
        TailCall(Sekai.Sound.GenericBGMPlayer.Load);

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B44:
        UnresolvedCall();
    }

    public void Unload(float delay = 0.25, bool isPopBGM = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        SoundManager.RemoveUnloadIgnoreSoundBundle(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        SoundManager.UnloadSoundBundle(/* … */);
        if (w20 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        SoundManager.PopBGM(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

}
