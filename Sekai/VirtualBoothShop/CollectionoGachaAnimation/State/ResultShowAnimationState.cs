// Sekai.VirtualBoothShop.CollectionoGachaAnimation.State.ResultShowAnimationState
namespace Sekai.VirtualBoothShop.CollectionoGachaAnimation.State;

class ResultShowAnimationState
{
    public ResultShowAnimationState(CustomProfileCollectionGachaExecuteResponse response, ScreenLayerCollectionGachaSpinAnimation.IAnimationStateForward stateForward, IReadOnlyList<Transform> showRoots, CancellationToken token)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private UniTask DisableUnusedShowRoots(int showItemCount)
    {
        // Async MoveNext: 1284 bytes, 88 blocks, 36 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1296 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void LoadItemImage(GameObject target, int resourceId)
    {
        // Generated implementations: 2, 260 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B23;
        if (x20 == 0) goto B23;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        _ = MasterDataManager.CustomProfileResourcesTable;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetCustomProfileCollectionThumbnailName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        UI.UITextureLoader.Load(/* … */);
        return;

    B11:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B13:
        if (w8 == 0) goto B21;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogError(/* … */);
        return;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B23:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    public void OnExit()
    {
        return;
    }

    public void OnUpdate()
    {
        return;
    }

    private UniTask ShowResultItemsAsync()
    {
        // Async MoveNext: 3720 bytes, 237 blocks, 88 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.AssetBundleNames.GetCustomProfileCollectionGachaSpinAnimationName x1
        // Async call: Sekai.AssetManager.LoadAssetBundle<object> x1
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: Sekai.SoundManager.StopSE x1
        // Async call: Sekai.VirtualBoothShop.CollectionoGachaAnimation.State.ResultShowAnimationState.LoadItemImage x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x2
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.TimeSpan.FromMilliseconds x1
        // Async call: UnityEngine.Object.Instantiate<object> x2
        // Generated implementations: 2, 3732 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
