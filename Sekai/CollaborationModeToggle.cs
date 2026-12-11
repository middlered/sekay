// Sekai.CollaborationModeToggle
namespace Sekai;

class CollaborationModeToggle
{
    public CollaborationModeToggle()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ApplyResourcesDownloadResult()
    {
        if (x8 == 0) goto B12;
        if ((w9 & (1UL << 0)) == 0) goto B11;
        if (x0 == 0) goto B12;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        TailCall(Sekai.CollaborationModeToggle.ShowAssetBundleImage);

    B11:
        TailCall(Sekai.CollaborationModeToggle.HideAssetBundleImage);

    B12:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        SoundManager.UnloadSoundBundleRefCount(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.AssetManager.Dispose);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void HideAssetBundleImage()
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    private UniTask<CollaborationModeToggleResourceLoadResult> LoadResourcesAsync()
    {
        // Async MoveNext: 3732 bytes, 212 blocks, 78 conditional branches.
        // Async call: CP.LogUtility.LogError x6
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.AssetBundleManager.CheckNeedsDownloadWithDependencies x1
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.CollaborationModeToggleResourceLoadResult..ctor x1
        // Async call: Sekai.CollaborationModeToggleResourceLoadResult.CreateFailedResult x1
        // Async call: Sekai.SoundManager.LoadSoundBundle x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x6
        // Async call: System.String.Concat x2
        // Async call: UnityEngine.Object.op_Equality x3
        // Generated implementations: 4, 3876 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.CollaborationModeToggle.Dispose);
    }

    private void OnToggleOff()
    {
        MusicCollaborationModeCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicCollaborationModeCacheData.SaveToStorage);

    B2:
        UnresolvedCall();
    }

    private void OnToggleOn()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w19, #1
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B10;
        goto B8;

    B6:
        if (x0 == 0) goto B10;

    B8:
        SoundManager.PlaySEOneShot(/* … */);
        MusicCollaborationModeCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.MusicCollaborationModeCacheData.SaveToStorage);

    B10:
        UnresolvedCall();
    }

    public void Setup(MasterMusicAllModel musicAll)
    {
        _ = UnityEngine.Component.gameObject;
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B8;
        _ = MasterMusicAllModel.ExistsCollaborationMode;
        if ((w0 & (1UL << 0)) == 0) goto B6;
        UnresolvedCall();
        CollaborationModeToggle.SetupToggle(/* … */);
        CollaborationModeToggle.HideAssetBundleImage(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    private UniTask SetupCoreAsync()
    {
        // Async MoveNext: 836 bytes, 39 blocks, 14 conditional branches.
        // Async call: Sekai.CollaborationModeToggle.ApplyResourcesDownloadResult x1
        // Async call: Sekai.CollaborationModeToggle.Dispose x1
        // Async call: Sekai.CollaborationModeToggle.LoadResourcesAsync x1
        // Generated implementations: 2, 848 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupToggle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MusicCollaborationModeCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        // cmp w8, #1
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void ShowAssetBundleImage()
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    public void SwitchIsTouchable(bool isTouchable)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B5:
        UnresolvedCall();
    }

}
