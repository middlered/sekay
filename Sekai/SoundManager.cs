// Sekai.SoundManager
namespace Sekai;

class SoundManager
{
    public SoundManager()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<CP.CRI.CriCore<object>>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    protected CriAtomExPlayer AddPlayerResourcePool(string playerName, bool enableAudioSyncedTimer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CriWare.CriAtomExPlayer>(/* … */);
        UnresolvedCall();
        CP.CRI.CriCore<object>.AddPlayer(/* … */);
        return Result();
    }

    public void AddUnloadIgnoreSoundBundle(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (x0 == 0) goto B7;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add);

    B7:
        UnresolvedCall();
    }

    public void CleanupVirtualLive3DPlayers()
    {
        if (x0 == 0) goto B5;
        SEPlayer.Cleanup3DPlayers(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.BGMPlayer.Cleanup3DPlayer);

    B5:
        UnresolvedCall();
    }

    public void ClearUnloadIgnoreSoundBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
    }

    public IEnumerator DelayCall(float delayTime, Action onFinish)
    {
        // Generated implementations: 6, 332 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator DelayInitialize()
    {
        // Generated implementations: 6, 248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    protected void DestroyPlayerResourcePool(string playerName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(CP.CRI.CriCore<object>.DestroyPlayer);
    }

    public uint FadePlaySE(string cueName, float fadeTime, float vol = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B13;
        SEPlayer.PlayFade(/* … */);
        if (x0 == 0) goto B13;
        CP.CRI.PlaybackManager.Add(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B13;
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B9:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    public uint FadePlaySEOneShot(string cueName, float fadeTime, float volume = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B13;
        SEPlayer.PlayFadeOneShot(/* … */);
        if (x0 == 0) goto B13;
        CP.CRI.PlaybackManager.Add(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B13;
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B9:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void FadeSEVolume(float fadeTime, float vol = 1)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.SEPlayer.FadeVolume);

    B5:
        UnresolvedCall();
    }

    public void FadeStopSE(float fadeTime)
    {
        if (x19 == 0) goto B13;
        CriPlayer.GetPlaybackIndex(/* … */);
        if (x8 == 0) goto B13;
        // cmp w9, #2
        if (ArmCondition.LS) goto B14;
        TailCall(CP.CRI.CriCorePlayer.StopCoreFade);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    public void FadeValueToBGMAISAC(string cueName, string controlName, float value)
    {
        // Generated implementations: 2, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B22;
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

    B22:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.Kill(/* … */);
        SoundManager.HasChangeBgmAisacValue(/* … */);
        if (w0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        DG.Tweening.DOTween.To(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetId<object>);

    B10:
        UnresolvedCall();
        if (x0 == 0) goto B18;
        if (x19 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B13:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(CP.LogUtility.LogError);

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    public long GetAudioSyncedUnityTimer()
    {
        _ = UnityEngine.Time.time;
        if (x20 == 0) goto B3;
        AudioSyncedUnityTimer.Execute(/* … */);
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public BGMPlayer.ChannnelInfo GetBGMInfo()
    {
        if (x0 == 0) goto B8;
        TailCall(Sekai.BGMPlayer.GetChannnelInfo);

    B8:
        UnresolvedCall();
    }

    public long GetCueLength(string cueName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B14;
        if (x19 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B10:
        if (w8 == 0) goto B15;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public string[] GetCueSheetArray(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public string GetCurrentBGMName()
    {
        if (x0 == 0) goto B8;
        TailCall(Sekai.BGMPlayer.GetBGMName);

    B8:
        UnresolvedCall();
    }

    public int GetCurrentBGMStack()
    {
        if (x0 == 0) goto B8;
        TailCall(Sekai.BGMPlayer.GetBGMStackCount);

    B8:
        UnresolvedCall();
    }

    public float GetCurrentBGMVolume()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Nullable<CriAtomExPlayback> GetPlayback(uint playBackId)
    {
        if (x0 == 0) goto B5;
        TailCall(CP.CRI.PlaybackManager.Get);

    B5:
        UnresolvedCall();
    }

    public SoundBundleBuildData GetSoundBundleBuildData(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B5;
        UnresolvedCall();
        TailJumpIndirect(x3);

    B5:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B7:
        if (w8 == 0) goto B16;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        AssetManager.Dispose(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B18:
        UnresolvedCall();
    }

    public long GetTime(uint id = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        CP.CRI.PlaybackManager.Get(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B9:
        return Result();

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        CriWare.CriAtomExPlayback.GetTime(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    public long GetTimeSyncedWithAudio(uint id = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        CP.CRI.PlaybackManager.Get(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B9:
        return Result();

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        CriWare.CriAtomExPlayback.GetTimeSyncedWithAudio(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    public float GetVolume(SoundDefine.SeCategoryType category)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Enum.ToString(/* … */);
        CriWare.CriAtomExCategory.GetVolume(/* … */);
        return Result();
    }

    private bool HasChangeBgmAisacValue(string cueName, string controlName, float value)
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

    B2:
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B14;
        if (x22 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w8 == 0) goto B18;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        // fcmp s0, #0.0
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B24;

    B14:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B20;
        goto B22;

    B18:
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B22;

    B20:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B24:
        return Result();

    B22:
        UnresolvedCall();
    }

    private void Initialize()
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
        CP.CRI.CriCore<object>.Setup(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B39;
        // cmp w24, #2
        if (ArmCondition.NE) goto B41;
        goto B42;

    B39:
        // cmp w24, #1
        if (ArmCondition.NE) goto B41;
        goto B42;

    B41:

    B42:
        UnresolvedCall();
        CallConstructor<BGMPlayer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B45;
        // cmp w25, #2
        if (ArmCondition.NE) goto B47;
        goto B63;

    B45:
        // cmp w25, #1
        if (ArmCondition.NE) goto B47;
        goto B63;

    B47:

    B63:
        UnresolvedCall();
        CallConstructor<SEPlayer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B65;
        // cmp w22, #2
        if (ArmCondition.NE) goto B53;
        goto B54;

    B65:
        // cmp w22, #1
        if (ArmCondition.NE) goto B53;
        goto B54;

    B53:

    B54:
        UnresolvedCall();
        CallConstructor<VoicePlayer>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnresolvedCall();
        SoundManager.SetupVolume(/* … */);
        UnresolvedCall();
        CallConstructor<CriWare.CriAtomExPlayer>(/* … */);
        UnresolvedCall();
        CP.CRI.CriCore<object>.AddPlayer(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B31:
        UnresolvedCall();
    }

    public bool IsFadingVirtualLiveLoop()
    {
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(CriWare.CriAtomExPlayer.IsFading);

    B8:
        UnresolvedCall();
    }

    public bool IsIngameBGMFading()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.BGMPlayer.IsIngamePlayerFading);

    B2:
        UnresolvedCall();
    }

    public bool IsLoadedSoundBundle(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey);

    B4:
        UnresolvedCall();
    }

    public bool IsMuted(SoundDefine.SeCategoryType category)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Enum.ToString(/* … */);
        CriWare.CriAtomExCategory.IsMuted(/* … */);
        return Result();
    }

    public override void Load(string cueSheetName, string acbFileName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(CP.CRI.CriCore<object>.Load);
    }

    private void LoadAcbFromAssetLoader(string bundleName, AssetBundleLoader soundAssetLoader, SoundBundleBuildData buildData)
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
        if (x23 == 0) goto B84;
        if (x8 == 0) goto B81;
        if (x8 == 0) goto B81;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x9 == 0) goto B84;
        // cmp w8, #1
        if (ArmCondition.LT) goto B75;
        goto B110;

    B109:
        // cmp w23, w8
        if (ArmCondition.GE) goto B75;

    B110:
        if (x20 == 0) goto B84;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B20;
        if (w8 != 0) goto B132;
        if (x19 == 0) goto B84;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B49;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B109;
        goto B50;

    B20:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B114;
        if (x19 == 0) goto B82;
        if (x24 == 0) goto B83;

    B24:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B84;
        _ = UnityEngine.TextAsset.bytes;
        if (x0 == 0) goto B84;
        UnresolvedCall();
        // cmp w28, w8
        if (ArmCondition.LT) goto B24;
        UnresolvedCall();
        if (x24 != 0) goto B30;
        goto B84;

    B114:
        UnresolvedCall();
        if (x24 == 0) goto B84;

    B30:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if ((w9 & (1UL << 0)) != 0) goto B97;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B115;

    B97:
        if ((w9 & (1UL << 0)) != 0) goto B115;

    B36:
        UnresolvedCall();

    B115:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B64;
        _ = UnityEngine.TextAsset.bytes;
        if (x0 == 0) goto B65;
        _ = UnityEngine.TextAsset.bytes;
        System.Array.Copy(/* … */);
        goto B31;

    B40:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B41:
        if (x0 == 0) goto B84;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B116;
        CallIndirect(x9);

    B116:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        System.Runtime.InteropServices.GCHandle.Alloc(/* … */);
        if (x0 == 0) goto B84;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        if (w0 == 0) goto B118;
        // cmp w2, #1
        if (ArmCondition.LT) goto B119;
        System.Array.Clear(/* … */);
        goto B119;

    B118:

    B119:
        if (x0 != 0) goto B123;
        goto B84;

    B49:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B109;

    B50:
        if (x0 == 0) goto B84;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B53;
        CallIndirect(x9);

    B53:
        if (x24 == 0) goto B84;
        _ = UnityEngine.TextAsset.bytes;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        System.Runtime.InteropServices.GCHandle.Alloc(/* … */);
        if (x0 == 0) goto B84;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B84;

    B123:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B84;
        if ((w8 & (1UL << 0)) != 0) goto B126;
        UnresolvedCall();

    B126:
        _ = System.Runtime.InteropServices.GCHandle.IsAllocated;
        if (w0 == 0) goto B130;
        _ = System.Runtime.InteropServices.GCHandle.Target;
        if (x0 == 0) goto B130;
        UnresolvedCall();
        if (x0 != 0) goto B131;
        goto B134;

    B130:

    B131:
        CP.CRI.CriCore<object>.AddCueSheet(/* … */);

    B132:
        if (x25 == 0) goto B84;
        UnresolvedCall();
        goto B109;

    B64:
        UnresolvedCall();
        goto B87;

    B65:
        UnresolvedCall();
        goto B87;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B88;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x26 == 0) goto B41;
        UnresolvedCall();

    B75:
        if (x0 == 0) goto B84;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w8 == 0) goto B79;
        if (x0 == 0) goto B84;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B81;

    B79:
        if (x0 == 0) goto B84;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B81:
        return;

    B83:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B86;

    B84:
        UnresolvedCall();

    B82:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();

    B134:
        UnresolvedCall();

    B86:
        _ = UnityEngine.TextAsset.bytes;
        UnresolvedCall();

    B87:

    B88:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool LoadSoundBundle(string bundleName, bool unloadAssetLoader = true)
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
        if (x0 == 0) goto B74;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B5;
        goto B10;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B22;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B31;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B32;

    B9:

    B10:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        goto B85;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B22:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B56;
        if ((w8 & (1UL << 0)) == 0) goto B57;

    B24:
        if (w8 == 0) goto B58;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogError(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;
        AssetManager.Dispose(/* … */);
        goto B85;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B32:
        if (x23 == 0) goto B74;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B98;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B60;
        if (x0 == 0) goto B74;
        _ = BGMPlayer.IsPlaying;
        if (w0 == 0) goto B88;
        SoundManager.StopBGM(/* … */);

    B88:
        if (x8 == 0) goto B43;
        System.Runtime.InteropServices.GCHandle.Free(/* … */);

    B43:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        CriWare.CriAtomEx.UnregisterAcf(/* … */);
        if (x24 == 0) goto B74;
        _ = UnityEngine.TextAsset.bytes;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        System.Runtime.InteropServices.GCHandle.Alloc(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B74;
        if ((w8 & (1UL << 0)) != 0) goto B93;
        UnresolvedCall();

    B93:
        _ = System.Runtime.InteropServices.GCHandle.IsAllocated;
        if (w0 == 0) goto B99;
        _ = System.Runtime.InteropServices.GCHandle.Target;
        if (x0 == 0) goto B100;
        UnresolvedCall();
        if (x0 != 0) goto B100;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B57:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B58:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B60:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B70;
        if ((w8 & (1UL << 0)) == 0) goto B71;

    B62:
        if (w8 == 0) goto B72;

    B63:
        if ((w8 & (1UL << 0)) != 0) goto B65;

    B64:
        UnresolvedCall();

    B65:
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:
        CP.LogUtility.LogError(/* … */);

    B98:
        SoundManager.LoadAcbFromAssetLoader(/* … */);
        if (w20 == 0) goto B68;

    B54:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;
        AssetManager.Dispose(/* … */);

    B68:

    B85:
        return Result();

    B99:

    B100:
        CriWare.CriAtomEx.RegisterAcf(/* … */);
        SoundManager.LoadAcbFromAssetLoader(/* … */);
        if (w20 != 0) goto B54;
        goto B68;

    B70:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B62;

    B71:
        UnresolvedCall();
        if (w8 != 0) goto B63;

    B72:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B64;
        goto B65;

    B74:
        UnresolvedCall();
    }

    public void LoadSoundBundleAsync(string bundleName, Action<bool> onFinished, bool unloadAssetLoader = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    public IEnumerator LoadSoundBundleAsyncCore(string bundleName, Action<bool> onFinished, bool unloadAssetLoader = true)
    {
        // Generated implementations: 6, 2724 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool LoadSoundBundleRefCount(string bundleName, bool unloadAssetLoader = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B6:
        if (x22 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return Result();

    B10:
        SoundManager.LoadSoundBundle(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    private void LockWorkingName(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);

    B2:
        if (x0 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (x0 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
        return;
    }

    protected override void OnInitialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    public void Pause()
    {
        if (x0 == 0) goto B6;
        BGMPlayer.Pause(/* … */);
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w9, #2
        if (ArmCondition.LS) goto B16;
        if (x0 == 0) goto B6;
        TailCall(CriWare.CriAtomExPlayer.Pause);

    B6:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public void PauseIngame(long time)
    {
        if (x0 == 0) goto B6;
        BGMPlayer.PauseIngame(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(CriWare.CriAtomExPlayer.Pause);

    B6:
        UnresolvedCall();
    }

    public bool PausePlayback(uint id)
    {
        if (x0 == 0) goto B5;
        TailCall(CP.CRI.PlaybackManager.Pause);

    B5:
        UnresolvedCall();
    }

    public void PauseVirtualLive()
    {
        if (x0 == 0) goto B5;
        BGMPlayer.PauseVirtualLive(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(CriWare.CriAtomExPlayer.Pause);

    B5:
        UnresolvedCall();
    }

    public uint Play3DSE(string cueName, CriAtomEx3dListener listener, Vector3 position, float volume = 1, float startTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B14;
        SEPlayer.PlayForMysekai3D(/* … */);
        if (x0 == 0) goto B14;
        CP.CRI.PlaybackManager.Add(/* … */);
        goto B13;

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B14;
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B9:
        if (w8 == 0) goto B15;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public uint PlayBGM(string cueName, float fadeTime = 0.25, bool isSameBGMRewind = false, Action callback, float startTime = 0, int priority = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w23 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B20;
        BGMPlayer.GetBGMName(/* … */);
        System.String.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B7:
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x0 == 0) goto B20;
        BGMPlayer.PlayCrossFade(/* … */);
        if (x0 == 0) goto B20;
        CP.CRI.PlaybackManager.Add(/* … */);

    B28:
        return Result();

    B11:
        UnresolvedCall();
        if (x0 == 0) goto B20;
        if (x19 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B14:
        if (w8 == 0) goto B21;
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
    }

    public uint PlayBGMFadeLoop(string cueName, float loopFadeTime = 0.5, float crossFadeTime = 0.25, bool isSameBGMRewind = false, Action callback, float startTime = 0, int priority = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w23 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B21;
        BGMPlayer.GetBGMName(/* … */);
        System.String.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B7:
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (x0 == 0) goto B21;
        BGMPlayer.PlayCrossFade(/* … */);
        if (x0 == 0) goto B21;
        CP.CRI.PlaybackManager.Add(/* … */);
        if (x0 == 0) goto B21;
        BGMPlayer.StartFadeLoop(/* … */);
        goto B26;

    B12:
        UnresolvedCall();
        if (x0 == 0) goto B21;
        if (x19 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B15:
        if (w8 == 0) goto B22;
        UnresolvedCall();
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CP.LogUtility.LogError(/* … */);

    B26:
        return Result();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

    public uint PlayEnvironmentSE(string cueName, float fadeTime, float volume, int playerIndex = 2)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        // cmp w9, w21
        if (ArmCondition.LS) goto B19;
        if (x0 == 0) goto B18;
        CriWare.CriAtomExPlayer.AttachFader(/* … */);
        if (x0 == 0) goto B18;
        SEPlayer.PlayFade(/* … */);
        if (x0 == 0) goto B18;
        CP.CRI.PlaybackManager.Add(/* … */);
        return Result();

    B10:
        UnresolvedCall();
        if (x0 == 0) goto B18;
        if (x19 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B13:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    public uint PlayForIngameFadeBGM(string cueName, float fadeTime, float startTime, Action callback)
    {
        if (x0 == 0) goto B3;
        BGMPlayer.PlayForIngameFade(/* … */);
        if (x8 == 0) goto B3;
        CP.CRI.PlaybackManager.Add(/* … */);
        return Result();

    B3:
        UnresolvedCall();
    }

    public uint PlayIngameBGM(string cueName, float startTime, Action callback, bool loop = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        BGMPlayer.PlayForIngame(/* … */);
        if (x8 == 0) goto B5;
        CP.CRI.PlaybackManager.Add(/* … */);
        UnresolvedCall();
        CallConstructor<AudioSyncedUnityTimer>(/* … */);
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public uint PlayIngameSE(string cueName)
    {
        if (x0 == 0) goto B3;
        SEPlayer.PlayForIngame(/* … */);
        if (x8 == 0) goto B3;
        CP.CRI.PlaybackManager.Add(/* … */);
        return Result();

    B3:
        UnresolvedCall();
    }

    public void PlayIngameSEOneShot(string cueName)
    {
        if (x0 == 0) goto B5;
        TailCall(CP.CRI.CriCorePlayer.PlayCoreSimple);

    B5:
        UnresolvedCall();
    }

    public void PlayIngameVoiceOneShot(string cueName)
    {
        if (x0 == 0) goto B5;
        TailCall(CP.CRI.CriCorePlayer.PlayCoreSimple);

    B5:
        UnresolvedCall();
    }

    public uint PlaySE(string cueName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B13;
        SEPlayer.Play(/* … */);
        if (x0 == 0) goto B13;
        CP.CRI.PlaybackManager.Add(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B13;
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B9:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    public uint PlaySE(string cueName, float vol)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B13;
        SEPlayer.Play(/* … */);
        if (x0 == 0) goto B13;
        CP.CRI.PlaybackManager.Add(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B13;
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B9:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    public uint PlaySE(string cueName, float volume = 1, float startTime = 0, int playerIndex = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B14;
        SEPlayer.Play(/* … */);
        if (x0 == 0) goto B14;
        CP.CRI.PlaybackManager.Add(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B14;
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B9:
        if (w8 == 0) goto B15;
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void PlaySEOneShot(string cueName, int priority = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        if (x20 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B6:
        if (w8 == 0) goto B22;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CP.LogUtility.LogError(/* … */);

    B10:
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B14:
        if (x0 == 0) goto B44;
        if (x8 == 0) goto B44;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B20;
        CP.CRI.CriCorePlayer.PlayCoreSimple(/* … */);
        return;

    B44:
        UnresolvedCall();
        goto B38;

    B19:
        UnresolvedCall();
        goto B38;

    B20:
        UnresolvedCall();
        goto B38;

    B21:
        UnresolvedCall();
        goto B38;

    B22:
        UnresolvedCall();
        goto B38;

    B23:
        UnresolvedCall();
        goto B38;

    B24:
        UnresolvedCall();
        UnresolvedCall();
        goto B38;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        CP.LogUtility.LogException(/* … */);
        return;

    B37:
        UnresolvedCall();
        UnresolvedCall();

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
    }

    public uint PlayVRBGM(string cueName, float startTime, Action callback)
    {
        if (x0 == 0) goto B3;
        BGMPlayer.PlayForVR(/* … */);
        if (x8 == 0) goto B3;
        CP.CRI.PlaybackManager.Add(/* … */);
        return Result();

    B3:
        UnresolvedCall();
    }

    public uint PlayVirtualLive3DBGM(string cueName, float startTime, Vector3 position, CriAtomEx3dListener listener, Action callback)
    {
        if (x0 == 0) goto B3;
        BGMPlayer.PlayForVirtualLive3D(/* … */);
        if (x8 == 0) goto B3;
        CP.CRI.PlaybackManager.Add(/* … */);
        return Result();

    B3:
        UnresolvedCall();
    }

    public uint PlayVirtualLive3DSE(string cueName, Vector3 position, CriAtomEx3dListener listener, Action callback)
    {
        if (x0 == 0) goto B3;
        SEPlayer.PlayForVirtualLive3D(/* … */);
        if (x8 == 0) goto B3;
        CP.CRI.PlaybackManager.Add(/* … */);
        return Result();

    B3:
        UnresolvedCall();
    }

    public uint PlayVirtualLiveLoopSE(string cueName, float fadeOutTime = 0, float startTime = 0, Action callback)
    {
        if (x0 == 0) goto B3;
        SEPlayer.PlayForVirtualLiveLoop(/* … */);
        if (x8 == 0) goto B3;
        CP.CRI.PlaybackManager.Add(/* … */);
        return Result();

    B3:
        UnresolvedCall();
    }

    public uint PlayVirtualLiveSE(string cueName, Action callback)
    {
        if (x0 == 0) goto B3;
        SEPlayer.PlayForVirtualLive(/* … */);
        if (x8 == 0) goto B3;
        CP.CRI.PlaybackManager.Add(/* … */);
        return Result();

    B3:
        UnresolvedCall();
    }

    public void PlayVirtualLiveSEOneShot(string cueName, float startTime)
    {
        if (x0 == 0) goto B5;
        TailCall(CP.CRI.CriCorePlayer.PlayCoreSimple);

    B5:
        UnresolvedCall();
    }

    public uint PlayVoice(string cueName, float volume = 1, Action<CriAtomExOutputAnalyzer> onPlay, Action onFinish, Action onNotFound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B15;
        VoicePlayer.Play(/* … */);
        if (x0 == 0) goto B15;
        CP.CRI.PlaybackManager.Add(/* … */);
        goto B22;

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B15;
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B9:
        if (w8 == 0) goto B16;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        if (x19 == 0) goto B21;
        CallIndirect(x8);

    B21:

    B22:
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask PlayVoiceAsync(string cueName, float volume = 1)
    {
        // Async MoveNext: 1436 bytes, 83 blocks, 33 conditional branches.
        // Async call: CP.CRI.CriCore<object>.ExistsCueName x1
        // Async call: CP.CRI.PlaybackManager.Add x1
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.VoicePlayer.PlayTuple x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1544 bytes total.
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

    public uint PlayVoiceFixedVolume(string cueName, float volume = 1, Action<CriAtomExOutputAnalyzer> onPlay, Action onFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B14;
        VoicePlayer.PlayFixedVolume(/* … */);
        if (x0 == 0) goto B14;
        CP.CRI.PlaybackManager.Add(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B14;
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B9:
        if (w8 == 0) goto B15;
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public uint PlayVoiceForMysekai(string cueName, float startTime = 0, float volume = 1, Action<CriAtomExOutputAnalyzer> onPlay, Action onFinish, Action onNotFound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B15;
        VoicePlayer.PlayForMysekai(/* … */);
        if (x0 == 0) goto B15;
        CP.CRI.PlaybackManager.Add(/* … */);
        goto B22;

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B15;
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B9:
        if (w8 == 0) goto B16;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        if (x19 == 0) goto B21;
        CallIndirect(x8);

    B21:

    B22:
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    public uint PlayVoiceForVirtualLive(string cueName, float startTime, Action<CriAtomExOutputAnalyzer> onPlay, Action onFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B14;
        VoicePlayer.PlayForVirtualLive(/* … */);
        if (x0 == 0) goto B14;
        CP.CRI.PlaybackManager.Add(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B14;
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B9:
        if (w8 == 0) goto B15;
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public uint PopBGM(float fadeTime = 0.25, Action callback)
    {
        if (x0 == 0) goto B3;
        BGMPlayer.PopPlay(/* … */);
        if (x8 == 0) goto B3;
        CP.CRI.PlaybackManager.Add(/* … */);
        return Result();

    B3:
        UnresolvedCall();
    }

    public uint PrepareIngameBGM(string cueName, float startTime, Action callback, bool loop = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        BGMPlayer.PrepareForIngame(/* … */);
        if (x8 == 0) goto B5;
        CP.CRI.PlaybackManager.Add(/* … */);
        UnresolvedCall();
        CallConstructor<AudioSyncedUnityTimer>(/* … */);
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public uint PushBGM(string cueName, float fadeTime = 0.25, bool isSameBGMRewind = false, Action callback, bool isFadeLoop = false, float loopFadeTime = 0.5)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w23 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B22;
        BGMPlayer.GetBGMName(/* … */);
        System.String.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B7:
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (x0 == 0) goto B22;
        BGMPlayer.PushPlay(/* … */);
        if (x0 == 0) goto B22;
        CP.CRI.PlaybackManager.Add(/* … */);
        if (w20 == 0) goto B32;
        if (x0 == 0) goto B22;
        BGMPlayer.StartFadeLoop(/* … */);

    B32:

    B33:
        return Result();

    B13:
        UnresolvedCall();
        if (x0 == 0) goto B22;
        if (x19 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B16:
        if (w8 == 0) goto B23;
        UnresolvedCall();
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Register1BeatEvent(Action callback)
    {
        if (x0 == 0) goto B12;
        TailCall(Sekai.BGMPlayer.add_OnTick1Beat);

    B12:
        UnresolvedCall();
    }

    public void Register2BeatEvent(Action callback)
    {
        if (x0 == 0) goto B12;
        TailCall(Sekai.BGMPlayer.add_OnTick2Beat);

    B12:
        UnresolvedCall();
    }

    public void Register4BeatEvent(Action callback)
    {
        if (x0 == 0) goto B12;
        TailCall(Sekai.BGMPlayer.add_OnTick4Beat);

    B12:
        UnresolvedCall();
    }

    public void Register8BeatEvent(Action callback)
    {
        if (x0 == 0) goto B12;
        TailCall(Sekai.BGMPlayer.add_OnTick8Beat);

    B12:
        UnresolvedCall();
    }

    protected override void RemoveCueSheet(string cueSheetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.CRI.CriCore<object>.RemoveCueSheet(/* … */);
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B11;
        System.Runtime.InteropServices.GCHandle.Free(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
        goto B24;

    B10:
        UnresolvedCall();
        goto B24;

    B11:
        UnresolvedCall();
        goto B24;

    B12:
        UnresolvedCall();
        goto B24;
        goto B18;
        goto B18;
        goto B18;
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogException(/* … */);
        return;

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RemoveUnloadIgnoreSoundBundle(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void ResetOutGameBGMStack()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.BGMPlayer.ResetOutGameStackCount);

    B2:
        UnresolvedCall();
    }

    public void Resume()
    {
        if (x0 == 0) goto B6;
        BGMPlayer.Resume(/* … */);
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w9, #2
        if (ArmCondition.LS) goto B16;
        if (x0 == 0) goto B6;
        TailCall(CriWare.CriAtomExPlayer.Resume);

    B6:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public void ResumeIngame(long time)
    {
        if (x0 == 0) goto B6;
        BGMPlayer.ResumeIngame(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(CriWare.CriAtomExPlayer.Resume);

    B6:
        UnresolvedCall();
    }

    public void ResumeIngameSe()
    {
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(CriWare.CriAtomExPlayer.Resume);

    B8:
        UnresolvedCall();
    }

    public bool ResumePlayback(uint id)
    {
        if (x0 == 0) goto B5;
        TailCall(CP.CRI.PlaybackManager.Resume);

    B5:
        UnresolvedCall();
    }

    public void ResumePreparedPlaybackIngame()
    {
        if (x0 == 0) goto B5;
        BGMPlayer.ResumePreparedPlaybackIngame(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(CriWare.CriAtomExPlayer.Resume);

    B5:
        UnresolvedCall();
    }

    public void ResumeVirtualLive()
    {
        if (x0 == 0) goto B5;
        BGMPlayer.ResumeVirtualLive(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(CriWare.CriAtomExPlayer.Resume);

    B5:
        UnresolvedCall();
    }

    public uint SamplePlaySE(string cueName, float vol)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B13;
        SEPlayer.SamplePlay(/* … */);
        if (x0 == 0) goto B13;
        CP.CRI.PlaybackManager.Add(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B13;
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B9:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetAisacVolumeBGM(float value)
    {
        if (x0 == 0) goto B10;
        TailCall(Sekai.BGMPlayer.set_AisacVolume);

    B10:
        UnresolvedCall();
    }

    public void SetAudioSyncedUnityTimer(uint id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        CP.CRI.PlaybackManager.Get(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnresolvedCall();
        CallConstructor<AudioSyncedUnityTimer>(/* … */);
        UnresolvedCall();

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetBGMBlockIndex(uint playbackId, int index)
    {
        if (x0 == 0) goto B5;
        TailCall(CP.CRI.PlaybackManager.SetBlockIndex);

    B5:
        UnresolvedCall();
    }

    public void SetBGMVolume(float volume)
    {
        if (x20 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;

    B23:
        if (x8 == 0) goto B15;
        // cmp x21, x9
        if (ArmCondition.HS) goto B35;
        if (x0 == 0) goto B15;
        CriWare.CriAtomExPlayer.SetVolume(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B23;
        if (x20 == 0) goto B15;

    B28:
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;

    B30:
        if (x8 == 0) goto B15;
        // cmp x19, x9
        if (ArmCondition.HS) goto B35;
        if (x0 == 0) goto B15;
        CriWare.CriAtomExPlayer.UpdateAll(/* … */);
        // cmp x19, x8
        if (ArmCondition.LT) goto B30;

    B34:
        return;

    B15:
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    public void SetCategoryVolume(string categoryName, float volume)
    {
        TailCall(CriWare.CriAtom.SetCategoryVolume);
    }

    public void SetFirstBGMBlockIndex(int index)
    {
        if (x0 == 0) goto B8;
        TailCall(Sekai.BGMPlayer.SetFirstBlockIndex);

    B8:
        UnresolvedCall();
    }

    public void SetIngameBGMFadeInTime(int ms)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.BGMPlayer.SetIngamePlayerFadeInTime);

    B2:
        UnresolvedCall();
    }

    public void SetSeConvertTable(Dictionary<string, string> convertTable)
    {
        TailCall(Unresolved);
    }

    public void SetSoundEffectPlayerVolume(CriAtomExPlayback playback, int playerIndex, float volume)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.SEPlayer.SetVolumeForSpecificPlayerIndex);

    B5:
        UnresolvedCall();
    }

    public void SetValueToBGMAISAC(string cueName, string controlName, float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        SoundManager.HasChangeBgmAisacValue(/* … */);
        if (w0 == 0) goto B16;
        if (x0 == 0) goto B17;
        TailCall(Sekai.BGMPlayer.SetValueToBGMAISAC);

    B9:
        UnresolvedCall();
        if (x0 == 0) goto B17;
        if (x19 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B12:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogError);

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetVirtualLiveSeVolume(float volume)
    {
        if (x19 == 0) goto B10;
        if (x0 == 0) goto B10;
        CriWare.CriAtomExPlayer.SetVolume(/* … */);
        if (x0 == 0) goto B10;
        TailCall(CriWare.CriAtomExPlayer.SetVolume);

    B10:
        UnresolvedCall();
    }

    public void SetVolumeSEPlayer(float volume, float masterVolume)
    {
        if (x19 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;

    B16:
        if (x8 == 0) goto B21;
        // cmp x20, x9
        if (ArmCondition.HS) goto B22;
        if (x0 == 0) goto B21;
        CriWare.CriAtomExPlayer.SetVolume(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B16;

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    public void SetupVolume(float master, float bgm, float se, float voice)
    {
        if (x20 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B35;

    B31:
        if (x8 == 0) goto B22;
        // cmp x21, x9
        if (ArmCondition.HS) goto B50;
        if (x0 == 0) goto B22;
        CriWare.CriAtomExPlayer.SetVolume(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B31;

    B35:
        if (x20 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;

    B38:
        if (x8 == 0) goto B22;
        // cmp x21, x9
        if (ArmCondition.HS) goto B50;
        if (x0 == 0) goto B22;
        CriWare.CriAtomExPlayer.SetVolume(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B38;

    B42:
        if (x19 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B49;

    B45:
        if (x8 == 0) goto B22;
        // cmp x20, x9
        if (ArmCondition.HS) goto B50;
        if (x0 == 0) goto B22;
        CriWare.CriAtomExPlayer.SetVolume(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B45;

    B49:
        return;

    B22:
        UnresolvedCall();

    B50:
        UnresolvedCall();
    }

    public void StartBPMHandling(int bpm)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.BGMPlayer.SetupBPMEventHandler);

    B5:
        UnresolvedCall();
    }

    public void Stop(uint id, bool requireCallBack)
    {
        if (x0 == 0) goto B5;
        TailCall(CP.CRI.PlaybackManager.Stop);

    B5:
        UnresolvedCall();
    }

    public void StopAll()
    {
        if (x0 == 0) goto B3;
        BGMPlayer.StopFadeLoop(/* … */);
        if (x0 == 0) goto B3;
        TailCall(CP.CRI.PlaybackManager.StopAll);

    B3:
        UnresolvedCall();
    }

    public void StopBGM(float fadeTime)
    {
        if (x0 == 0) goto B3;
        BGMPlayer.StopFadeLoop(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.BGMPlayer.StopBgmFadeOut);

    B3:
        UnresolvedCall();
    }

    public void StopBGM(uint id)
    {
        if (x0 == 0) goto B3;
        BGMPlayer.StopFadeLoop(/* … */);
        if (x0 == 0) goto B3;
        TailCall(CP.CRI.PlaybackManager.Stop);

    B3:
        UnresolvedCall();
    }

    public void StopEnvironmentSE(float fadeTime)
    {
        if (x19 == 0) goto B13;
        CriPlayer.GetPlaybackIndex(/* … */);
        if (x8 == 0) goto B13;
        // cmp w9, #2
        if (ArmCondition.LS) goto B14;
        TailCall(CP.CRI.CriCorePlayer.StopCoreFade);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    public void StopIngame()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.BGMPlayer.StopIngame);

    B2:
        UnresolvedCall();
    }

    public void StopIngameBGMWithFade(float fadeTimeSec)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.BGMPlayer.StopIngamePlayerWithFade);

    B2:
        UnresolvedCall();
    }

    public void StopLoadSound()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        TailCall(Unresolved);
    }

    public void StopSE(uint id)
    {
        if (x0 == 0) goto B5;
        TailCall(CP.CRI.PlaybackManager.Stop);

    B5:
        UnresolvedCall();
    }

    public void StopSEAll()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.SEPlayer.StopAll);

    B5:
        UnresolvedCall();
    }

    public void StopVRBGM(float fadeTime)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.BGMPlayer.StopBgmFadeOutForVR);

    B5:
        UnresolvedCall();
    }

    public void StopVirtualLiveLoopSE(float fadeOutTime)
    {
        if (x0 == 0) goto B5;
        TailCall(CP.CRI.CriCorePlayer.StopCoreFade);

    B5:
        UnresolvedCall();
    }

    public void StopVoice(uint playbackId)
    {
        if (w1 == 0) goto B7;
        if (x0 == 0) goto B8;
        TailCall(CP.CRI.PlaybackManager.Stop);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void StopVoiceAll(bool requreCallback = false)
    {
        if (x0 == 0) goto B4;
        TailCall(Sekai.VoicePlayer.StopAll);

    B4:
        UnresolvedCall();
    }

    public long Time(uint id = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        CP.CRI.PlaybackManager.Get(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = CriWare.CriAtomExPlayback.time;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool TryGetAudioSyncedUnityTimer(out long playbackTime)
    {
        if (x20 == 0) goto B3;
        _ = UnityEngine.Time.time;
        AudioSyncedUnityTimer.Execute(/* … */);
        if (x8 == 0) goto B4;

    B3:
        // cmp x20, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public override void Unload(string cueSheetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(CP.CRI.CriCore<object>.Unload);
    }

    public void UnloadSoundBundle(string bundleName)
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

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B20;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        CallIndirect(x9);
        goto B9;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UnloadSoundBundle(string bundleName, bool unloadAssetLoader, bool unloadLoadedAsset = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        SoundManager.UnloadSoundBundle(/* … */);
        if (w21 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.AssetManager.Dispose);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void UnloadSoundBundle(string bundleName, float delay)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    public void UnloadSoundBundleAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B6:
        SoundManager.UnloadSoundBundle(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B6;

    B7:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.BGMPlayer.ResetOutGameStackCount);

    B9:
        UnresolvedCall();
    }

    private IEnumerator UnloadSoundBundleDelay(string bundleName, float delay)
    {
        // Generated implementations: 6, 312 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void UnloadSoundBundleRefCount(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x21 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w22, #0
        if (ArmCondition.LE) goto B19;
        return;

    B7:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        SoundManager.UnloadSoundBundle(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private void UnlockWorkingName(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void UnlockWorkingNameForce()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;

    B4:
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B5:
        UnresolvedCall();
    }

    public void Unregister1BeatEvent(Action callback)
    {
        if (x0 == 0) goto B12;
        TailCall(Sekai.BGMPlayer.remove_OnTick1Beat);

    B12:
        UnresolvedCall();
    }

    public void Unregister2BeatEvent(Action callback)
    {
        if (x0 == 0) goto B12;
        TailCall(Sekai.BGMPlayer.remove_OnTick2Beat);

    B12:
        UnresolvedCall();
    }

    public void Unregister4BeatEvent(Action callback)
    {
        if (x0 == 0) goto B12;
        TailCall(Sekai.BGMPlayer.remove_OnTick4Beat);

    B12:
        UnresolvedCall();
    }

    public void Unregister8BeatEvent(Action callback)
    {
        if (x0 == 0) goto B12;
        TailCall(Sekai.BGMPlayer.remove_OnTick8Beat);

    B12:
        UnresolvedCall();
    }

    public void UpdateMysekaiAisacSE(string controlName, float value)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.SEPlayer.UpdateMysekaiAisac);

    B5:
        UnresolvedCall();
    }

    public void UpdateVirtualLiveAisacBgm(string controlName, float value)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.BGMPlayer.UpdateVirtualLiveAisac);

    B6:
        UnresolvedCall();
    }

    public void UpdateVirtualLiveAisacSe(string controlName, float value)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.SEPlayer.UpdateVirtualLiveAisac);

    B5:
        UnresolvedCall();
    }

    public IEnumerator WaitForLoadSoundBundle(float timeout = 10)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public IEnumerator WaitForLoadSoundBundle(string bundleName, float timeout = 10)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public BGMPlayer get_BGMPlayer()
    {
        return Result();
    }

    public float get_Interval1Beat()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public float get_Interval2Beat()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public float get_Interval4Beat()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public float get_Interval8Beat()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsAudioSyncedUnityTimerEnabled()
    {
        // cmp x8, #0
        return Result();
    }

    public bool get_IsInitialized()
    {
        return Result();
    }

    public bool get_IsPausedBGM()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.BGMPlayer.get_IsPaused);

    B5:
        UnresolvedCall();
    }

    public bool get_IsPausedIngameBGM()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.BGMPlayer.get_IsPausedIngameBGM);

    B2:
        UnresolvedCall();
    }

    public bool get_IsPlayingBGM()
    {
        if (x0 == 0) goto B13;
        TailCall(Sekai.BGMPlayer.get_IsPlaying);

    B13:
        UnresolvedCall();
    }

    public bool get_IsPlayingIngameBGM()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.BGMPlayer.get_IsPlayingIngameBGM);

    B2:
        UnresolvedCall();
    }

    public SEPlayer get_SoundEffectPlayer()
    {
        return Result();
    }

    private void set_IsInitialized(bool value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 12.
}
