// Sekai.OutGameBGMController
namespace Sekai;

class OutGameBGMController
{
    public OutGameBGMController(int poolMax = 3)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.OutGameBGMController.Initialize);
    }

    private void CalcNextIndex()
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private void ClearSoundBundles()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;

    B4:
        // cmp x20, x9
        if (ArmCondition.GE) goto B7;
        UnresolvedCall();
        if (x8 != 0) goto B4;

    B6:
        UnresolvedCall();

    B7:
        return;
    }

    private bool Exists(string assetBundleName)
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp x21, x22
        if (ArmCondition.GE) goto B6;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        // cmp x21, x22
        return Result();
    }

    public string GetCurrentBGMAssetBundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B8;
        // cmp w9, w10
        if (ArmCondition.GE) goto B7;
        // cmp w9, w10
        if (ArmCondition.HS) goto B9;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private void Initialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B9;

    B6:

    B7:
        // cmp x21, w9, sxtw
        if (ArmCondition.GE) goto B10;
        UnresolvedCall();
        if (x8 != 0) goto B7;

    B9:
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        SoundManager.StopLoadSound(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.SoundManager.UnlockWorkingNameForce);
    }

    public bool IsPlayingBGM(string assetBundleName, string bgmName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (x0 == 0) goto B17;
        BGMPlayer.GetBGMName(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x8 == 0) goto B17;
        // cmp w9, w10
        if (ArmCondition.GE) goto B15;
        // cmp w9, w10
        if (ArmCondition.HS) goto B18;
        goto B16;

    B14:
        return Result();

    B15:

    B16:
        TailCall(System.String.op_Equality);

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    public void LoadAndPlay(string assetBundleName, string bgmName, bool isFadeLoop = true, int priority = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B1:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B27;
        UnresolvedCall();
        if (x8 == 0) goto B31;

    B5:
        // cmp x27, w9, sxtw
        if (ArmCondition.GE) goto B9;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B26;
        if (x8 != 0) goto B5;
        goto B31;

    B9:
        // cmp w10, w9
        if (ArmCondition.HS) goto B32;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        SoundManager.UnloadSoundBundle(/* … */);
        if (x8 == 0) goto B31;
        // cmp w9, w10
        if (ArmCondition.HS) goto B32;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if (w0 != 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        SoundManager.LoadSoundBundle(/* … */);
        if (w0 == 0) goto B23;

    B20:
        OutGameBGMController.PlayBGM(/* … */);
        if (x8 == 0) goto B31;
        // cmp w9, w10
        if (ArmCondition.HS) goto B32;
        UnresolvedCall();

    B23:
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B1;
        goto B2;

    B26:
        TailCall(Sekai.OutGameBGMController.PlayBGM);

    B27:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B31;
        TailCall(Unresolved);

    B30:
        return;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

    public void LoadAndPlayAsync(string assetBundleName, string bgmName, bool isFadeLoop = true, float startTime = 0, int priority = 0)
    {
        // Generated implementations: 1, 168 bytes total.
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
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if (x8 == 0) goto B12;

    B9:
        // cmp x22, w9, sxtw
        if (ArmCondition.GE) goto B13;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B22;
        if (x8 != 0) goto B9;

    B12:
        UnresolvedCall();

    B13:
        // cmp w10, w9
        if (ArmCondition.HS) goto B23;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        SoundManager.UnloadSoundBundle(/* … */);
        if (x8 == 0) goto B12;
        // cmp w9, w10
        if (ArmCondition.HS) goto B23;
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B12;
        TailCall(Sekai.SoundManager.LoadSoundBundleAsync);

    B22:
        TailCall(Sekai.OutGameBGMController.PlayBGM);

    B23:
        UnresolvedCall();
    }

    public void PauseBGM()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.Pause);

    B4:
        UnresolvedCall();
    }

    private void PlayBGM(string bgmName, bool isFadeLoop, float startTime = 0, int priority = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w22 == 0) goto B5;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.PlayBGMFadeLoop);

    B5:
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.PlayBGM);

    B7:
        UnresolvedCall();
    }

    public void ResumeBGM()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.Resume);

    B4:
        UnresolvedCall();
    }

    public void UnloadAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        goto B5;

    B4:
        if (x8 == 0) goto B12;

    B5:
        // cmp x22, x9
        if (ArmCondition.GE) goto B11;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B12;
        // cmp x22, x9
        if (ArmCondition.HS) goto B13;
        if (x0 == 0) goto B12;
        SoundManager.UnloadSoundBundle(/* … */);
        goto B4;

    B11:
        TailCall(Sekai.OutGameBGMController.Initialize);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public void UnloadAll(string ignoreBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        goto B5;

    B4:
        if (x8 == 0) goto B19;

    B5:
        // cmp x25, x9
        if (ArmCondition.GE) goto B18;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x8 == 0) goto B19;
        // cmp x25, x9
        if (ArmCondition.HS) goto B20;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B19;
        goto B4;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B19;
        // cmp x25, x9
        if (ArmCondition.HS) goto B20;
        if (x0 == 0) goto B19;
        SoundManager.UnloadSoundBundle(/* … */);
        if (x8 == 0) goto B19;
        // cmp x25, x9
        if (ArmCondition.HS) goto B20;
        UnresolvedCall();
        goto B4;

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    public float get_FadeTime()
    {
        return Result();
    }

    public bool get_IsLoading()
    {
        // cmp w8, #2
        return Result();
    }

    public bool get_IsPaused()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.get_IsPausedBGM);

    B4:
        UnresolvedCall();
    }

    public float get_LoopFadeTime()
    {
        return Result();
    }

    public void set_FadeTime(float value)
    {
        return;
    }

    public void set_LoopFadeTime(float value)
    {
        return;
    }

}
