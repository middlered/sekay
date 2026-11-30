// Sekai.Mysekai.MysekaiBGMPlayerView
namespace Sekai.Mysekai;

class MysekaiBGMPlayerView
{
    public MysekaiBGMPlayerView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B54;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B54;
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x0 == 0) goto B54;
        UnityEngine.UI.Image.set_sprite(/* … */);

    B7:
        if (x8 == 0) goto B54;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x8 == 0) goto B54;
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x0 == 0) goto B54;
        UnityEngine.UI.Image.set_sprite(/* … */);

    B12:
        if (x8 == 0) goto B54;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x8 == 0) goto B54;
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x0 == 0) goto B54;
        UnityEngine.UI.RawImage.set_texture(/* … */);

    B17:
        if (x8 == 0) goto B54;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x8 == 0) goto B54;
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x0 == 0) goto B54;
        UnityEngine.UI.RawImage.set_texture(/* … */);

    B22:
        if (x8 == 0) goto B54;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        if (x8 == 0) goto B54;
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x0 == 0) goto B54;
        UnityEngine.UI.RawImage.set_texture(/* … */);

    B27:
        if (x8 == 0) goto B54;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        if (x8 == 0) goto B54;
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x0 == 0) goto B54;
        UnityEngine.UI.RawImage.set_texture(/* … */);

    B32:
        if (x8 == 0) goto B54;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        if (x8 == 0) goto B54;
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x0 == 0) goto B54;
        UnityEngine.UI.RawImage.set_texture(/* … */);

    B37:
        if (x22 == 0) goto B54;
        // cmp w8, #1
        if (ArmCondition.LT) goto B44;
        goto B41;

    B40:
        // cmp w23, w8
        if (ArmCondition.GE) goto B44;

    B41:
        if (x20 == 0) goto B54;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B40;
        UnityEngine.Resources.UnloadAsset(/* … */);
        UnityEngine.UI.RawImage.set_texture(/* … */);
        goto B40;

    B44:
        LruAssetCacheHandle<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 == 0) goto B54;
        UIPartsBlurMusicJacket.Release(/* … */);
        if (w8 == 0) goto B48;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B49;
        goto B51;

    B48:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B51;

    B49:
        if (x0 == 0) goto B54;
        Mysekai.MysekaiBGMRecordPlayer.Dispose(/* … */);
        UnresolvedCall();

    B51:
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        CallIndirect(x9);
        if (x20 == 0) goto B54;
        TailCall(Sekai.AssetManager.DisposeImmediate);

    B54:
        UnresolvedCall();
    }

    public void Init(Action onPlayBgm, Action onStopBgm)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        UIPartsBlurMusicJacket.Initialize(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.SystemFixtureIcon.Setup(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        Mysekai.MysekaiBGMPlayerView.SetupImages(/* … */);
        if (x22 == 0) goto B10;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        Mysekai.MysekaiBGMRecordPlayer.Setup(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return;

    B10:
        UnresolvedCall();
    }

    public void LoadAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        AssetManager.LoadAssetBundle(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private UniTask LoadJacket(string assetBundleName, string fileName)
    {
        // Async MoveNext: 1600 bytes, 101 blocks, 36 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.LruAssetCache<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetHandle x1
        // Async call: Sekai.LruAssetCacheHandle<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: Sekai.LruAssetCacheHandle<__Il2CppFullySharedGenericType>.GetResultAsync x1
        // Async call: Sekai.UIPartsBlurMusicJacket.LoadJacketAsync x1
        // Async call: Sekai.UIPartsBlurMusicJacket.Release x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Behaviour.set_enabled x4
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x4
        // Async call: UnityEngine.UI.RawImage.set_texture x2
        // Generated implementations: 2, 1612 bytes total.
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

    public void LoopRecord()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiBGMRecordPlayer.LoopRecord);

    B2:
        UnresolvedCall();
    }

    public UniTask PlayInAsync(CancellationToken token)
    {
        // Async MoveNext: 1164 bytes, 69 blocks, 30 conditional branches.
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 2, 1176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayOutAsync(CancellationToken token)
    {
        // Async MoveNext: 1256 bytes, 74 blocks, 32 conditional branches.
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1268 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayPauseAsync(CancellationToken token)
    {
        // Async MoveNext: 1232 bytes, 72 blocks, 32 conditional branches.
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 2, 1244 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayResumeAsync(CancellationToken token)
    {
        // Async MoveNext: 1852 bytes, 116 blocks, 51 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiBGMPlayerView.PlayInAsync x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x2
        // Generated implementations: 2, 1864 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetCollaborationText(MysekaiBGMPlayerViewDataModel viewDataModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        if (w8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterMusicCollaboration(/* … */);
        if (x0 == 0) goto B12;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        _ = TMPro.TMP_Text.transform;
        if (w8 == 0) goto B14;
        if (x19 == 0) goto B15;

    B11:
        // cmp x9, x8
        TailCall(UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate);

    B12:
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        UnresolvedCall();
        if (x19 != 0) goto B11;

    B15:
        TailCall(UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate);

    B16:
        UnresolvedCall();
    }

    public void SetPlaying()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiBGMRecordPlayer.SetPlaying);

    B2:
        UnresolvedCall();
    }

    private void SetPlayingObjectsActive(bool isActive)
    {
        if (x21 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B3;

    B5:
        if (x20 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B8:
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void Setup(MysekaiBGMPlayerViewDataModel viewDataModel)
    {
        if (x1 == 0) goto B7;
        Mysekai.MysekaiBGMPlayerView.LoadJacket(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B8;
        MusicInfoContent.Setup(/* … */);
        Mysekai.MysekaiBGMPlayerView.SetPlayingObjectsActive(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 == 0) goto B6;
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B6:
        TailCall(Sekai.Mysekai.MysekaiBGMPlayerView.SetCollaborationText);

    B7:
        TailCall(Sekai.Mysekai.MysekaiBGMPlayerView.SetupEmpty);

    B8:
        UnresolvedCall();
    }

    private void SetupEmpty()
    {
        if (x0 == 0) goto B10;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B10;
        MusicInfoContent.SetupEmpty(/* … */);
        Mysekai.MysekaiBGMPlayerView.SetPlayingObjectsActive(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    private void SetupImages()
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
        if (x21 == 0) goto B25;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B25;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.UI.Image.set_type(/* … */);
        if (x21 == 0) goto B25;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B25;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.UI.Image.set_type(/* … */);
        if (x24 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B11:
        if (x21 == 0) goto B25;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B25;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B11;

    B14:
        if (x21 == 0) goto B25;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B25;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x21 == 0) goto B25;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B25;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x21 == 0) goto B25;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B25;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x21 == 0) goto B25;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B25;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B25;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B25:
        UnresolvedCall();
    }

}
