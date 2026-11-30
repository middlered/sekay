// Sekai.UIPartsBlurMusicJacket
namespace Sekai;

class UIPartsBlurMusicJacket
{
    public UIPartsBlurMusicJacket()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Blur(Texture2D texture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B10;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;
        goto B13;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        if (x20 == 0) goto B20;
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B11:
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnityEngine.Object.set_hideFlags(/* … */);

    B13:
        if (x20 == 0) goto B20;
        _ = UnityEngine.Object.name;
        if (x23 == 0) goto B20;
        UnityEngine.Object.set_name(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Graphics.Blit(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B20:
        UnresolvedCall();
    }

    public void Change(MasterMusicAllModel all, Action onChanged)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x19 == 0) goto B17;
        _ = MasterMusicAllModel.Id;
        if (x23 == 0) goto B17;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x0 == 0) goto B17;
        if (w0 != 0) goto B10;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        MusicUtility.GetDefaultVocal(/* … */);
        if (x0 == 0) goto B17;
        _ = MasterMusicVocalModel.Id;

    B10:
        if (x22 == 0) goto B17;
        UnresolvedCall();
        _ = MasterMusicAllModel.Music;
        _ = MasterMusicAllModel.MusicVocals;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UIPartsBlurMusicJacket.IsUpdateNeeded(/* … */);
        if (w0 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        goto B16;

    B15:
        CP.SystemUtility.SafeCallback(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        _ = UnityEngine.RectTransform.rect;
        _ = UnityEngine.RectTransform.rect;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UIUtility.GetHoldedAspectScaleSize(/* … */);
        TailCall(UnityEngine.Transform.set_localScale);

    B8:
        UnresolvedCall();
    }

    private bool IsUpdateNeeded(MasterMusicModel masterMusic, MasterMusicVocalModel masterMusicVocal)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B8;
        _ = MasterMusicModel.Id;
        if (x22 == 0) goto B9;
        _ = MasterMusicModel.Id;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B10;

    B6:

    B7:
        return Result();

    B8:
        return Result();

    B9:

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        // cmp w21, w24
        if (ArmCondition.NE) goto B7;
        if (w8 == 0) goto B7;
        if (x0 == 0) goto B30;
        _ = MasterMusicVocalModel.Id;
        if (x19 == 0) goto B24;
        _ = MasterMusicVocalModel.Id;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B22:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B24:
        if ((w9 & (1UL << 0)) == 0) goto B22;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        // cmp w20, w19
        // ccmp w8, #0, #4, eq
        return Result();

    B30:
        UnresolvedCall();
    }

    private UniTaskVoid LoadJacketAsync(MasterMusicAllModel masterMusicAll)
    {
        // Async MoveNext: 972 bytes, 59 blocks, 24 conditional branches.
        // Async call: Sekai.AssetBundleNames.GetMusicJacketThumbnailName x1
        // Async call: Sekai.MusicUtility.GetJacketResourceInfo x1
        // Async call: Sekai.UIPartsBlurMusicJacket.LoadJacketAsync x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public UniTask LoadJacketAsync(string assetBundleName, string fileName)
    {
        // Async MoveNext: 1492 bytes, 81 blocks, 31 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SystemUtility.SafeCallback x1
        // Async call: Sekai.LruAssetCache<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetHandle x1
        // Async call: Sekai.LruAssetCacheHandle<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: Sekai.LruAssetCacheHandle<__Il2CppFullySharedGenericType>.GetResultAsync x1
        // Async call: Sekai.UIPartsBlurMusicJacket.Blur x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Object.op_Equality x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Release()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        LruAssetCacheHandle<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.RenderTexture.Release(/* … */);

    B4:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B11;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();

    B11:
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 4.
}
