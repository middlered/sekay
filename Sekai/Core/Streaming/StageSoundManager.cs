// Sekai.Core.Streaming.StageSoundManager
namespace Sekai.Core.Streaming;

class StageSoundManager
{
    public StageSoundManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public static StageSoundManager Create(Transform parent)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B7:
        if (w8 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B12;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.SetParent(/* … */);
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    private ValueTuple<string, float> GetCurrentBGM()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x8 == 0) goto B7;

    B3:
        if (x0 != 0) goto B8;
        goto B13;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x8 != 0) goto B3;

    B7:
        if (x0 == 0) goto B13;

    B8:

    B9:
        // cmp w20, w8
        if (ArmCondition.GE) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        // fcmp s8, s0
        if (ArmCondition.MI) goto B15;
        if (x0 != 0) goto B9;

    B13:
        UnresolvedCall();

    B14:
        goto B16;

    B15:

    B16:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public void PlayBGM()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (w8 == 0) goto B10;
        Core.Streaming.StageSoundManager.StopBGM(/* … */);
        Core.Streaming.StageSoundManager.GetCurrentBGM(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B7;
        SoundManager.PlayIngameBGM(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B10:
        return;

    B7:
        UnresolvedCall();
    }

    public void PlaySe(int seId, float startTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B9;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w22 & (1UL << 0)) == 0) goto B10;
        if (x0 == 0) goto B14;
        SoundManager.IsFadingVirtualLiveLoop(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        SoundManager.PlayVirtualLiveLoopSE(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B8:
        return;

    B9:
        TailCall(Sekai.Core.Streaming.StageSoundManager.StopLoopSe);

    B10:
        if (x0 == 0) goto B14;
        SoundManager.PlayVirtualLiveSEOneShot(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public void Release()
    {
        Core.Streaming.StageSoundManager.StopBGM(/* … */);
        Core.Streaming.StageSoundManager.StopLoopSe(/* … */);
        Core.Streaming.StageSoundManager.StopGayaSe(/* … */);
        Core.Streaming.StageSoundManager.ReleaseSoundBundle(/* … */);
        Core.Streaming.StageSoundManager.ResetUIVolume(/* … */);
        if (x19 == 0) goto B4;
        if (x0 == 0) goto B3;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B3:
        TailCall(Unresolved);

    B4:
        return;
    }

    private void ReleaseSoundBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetStreamingLiveSeName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.UnloadSoundBundle(/* … */);

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetVirtualLiveSEBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if (w0 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        TailCall(Sekai.SoundManager.UnloadSoundBundle);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void ResetUIVolume(bool isFade, float fadeTime = 0.8)
    {
        // Generated implementations: 1, 124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (w20 == 0) goto B7;
        if (w8 == 0) goto B19;
        if (x21 != 0) goto B13;
        goto B20;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        SoundManager.SetCategoryVolume(/* … */);
        goto B14;

    B19:
        UnresolvedCall();
        if (x21 != 0) goto B13;

    B20:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        DG.Tweening.DOVirtual.Float(/* … */);

    B14:

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void Setup(VirtualLiveBootData bootData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.Streaming.StageSoundManager.SetupVolume(/* … */);
        if (x20 == 0) goto B7;
        Core.Streaming.StageSoundManager.SetupSoundBundle(/* … */);
        Core.Streaming.StageSoundManager.SetupGaya(/* … */);
        Core.Streaming.StageSoundManager.SetupSe(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        SoundManager.SetCategoryVolume(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void SetupGaya()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        SoundManager.PlayVirtualLiveSE(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        SoundManager.PlayVirtualLiveSE(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B22;
        SoundManager.UpdateVirtualLiveAisacSe(/* … */);
        goto B7;

    B20:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B21;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupSe(VirtualLiveBootData bootData)
    {
        // Generated implementations: 2, 28 bytes total.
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

    B2:
        if (x20 == 0) goto B21;
        if (x20 == 0) goto B21;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B20;

    B6:
        if (w8 == 0) goto B11;
        if (x21 == 0) goto B12;

    B8:
        if (w8 == 0) goto B15;

    B9:
        if (x22 != 0) goto B19;
        goto B16;

    B11:
        UnresolvedCall();
        if (x21 != 0) goto B8;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B15:
        UnresolvedCall();
        if (x22 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B21;

    B20:
        TailCall(Unresolved);

    B21:
        UnresolvedCall();
    }

    private void SetupSoundBundle(string streamingLiveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        AssetBundleNames.GetStreamingLiveSeName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.LoadSoundBundle(/* … */);

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetVirtualLiveSEBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        return;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        TailCall(Sekai.SoundManager.LoadSoundBundle);

    B15:
        UnresolvedCall();
    }

    private void SetupVolume()
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        SoundManager.SetupVolume(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        SoundManager.SetVirtualLiveSeVolume(/* … */);
        if (w8 == 0) goto B10;
        if (x20 == 0) goto B11;

    B8:
        UnresolvedCall();
        CallConstructor<Core.Streaming.SoundVolumeDucker>(/* … */);
        if (x19 == 0) goto B14;

    B9:
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
        if (x20 != 0) goto B8;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.Streaming.SoundVolumeDucker>(/* … */);
        if (x19 != 0) goto B9;

    B14:
        UnresolvedCall();
    }

    public void StopBGM()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B8;
        SoundManager.Stop(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void StopGayaSe()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        SoundManager.StopSE(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.SoundManager.StopSE);

    B5:
        UnresolvedCall();
    }

    private void StopLoopSe()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B10;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        SoundManager.StopVirtualLiveLoopSE(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void Update()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.Streaming.SoundVolumeDucker.AnalyzeVolume);

    B5:
        UnresolvedCall();
    }

    public void UpdateCheerVolume(float volume)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        // fcmp s8, s0
        // fcmp s8, #0.0
        TailCall(Sekai.SoundManager.UpdateVirtualLiveAisacSe);

    B4:
        UnresolvedCall();
    }

    public void UpdateGayaVolume(float volume)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        // fcmp s8, s0
        // fcmp s8, #0.0
        TailCall(Sekai.SoundManager.UpdateVirtualLiveAisacSe);

    B4:
        UnresolvedCall();
    }

    public void UpdateSeVolume(float volume)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        // fcmp s8, s0
        // fcmp s8, #0.0
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        SoundManager.SetCategoryVolume(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.SoundManager.SetCategoryVolume);

    B5:
        UnresolvedCall();
    }

}
