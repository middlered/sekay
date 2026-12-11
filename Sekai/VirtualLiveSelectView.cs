// Sekai.VirtualLiveSelectView
namespace Sekai;

class VirtualLiveSelectView
{
    public VirtualLiveSelectView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public ListViewItem GetFirstItem()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.GetFirstItem);

    B5:
        UnresolvedCall();
    }

    public UniTask Initialize(PhotonCCUStatus ccuStatus, Action<VirtualLiveSelectData.Setting> clickAction, Action<VirtualLiveSelectData.Setting> infoAction, Action<VirtualLiveSelectData.Setting> createAction)
    {
        // Async MoveNext: 1312 bytes, 73 blocks, 28 conditional branches.
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.VirtualLive.LiveSelect.Data.VirtualLiveSelectData..ctor x1
        // Async call: Sekai.VirtualLive.LiveSelect.Data.VirtualLiveSelectData.Create x1
        // Async call: Sekai.VirtualLiveSelectView.SetCellData x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Generated implementations: 2, 1324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask LoadResource()
    {
        // Async MoveNext: 3052 bytes, 157 blocks, 56 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleManager.CheckNeedsDownloadWithDependencies x1
        // Async call: Sekai.AssetBundleNames.GetVirtualLiveBannerBundleName x3
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: Sekai.AssetManager.LoadAssetBundleAsync x1
        // Async call: Sekai.StreamingLive.Utility.StreamingLiveUtility.LoadScheduleStatus x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x2
        // Generated implementations: 6, 3476 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected virtual void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B8;
        // cmp x8, x1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallIndirect(x9);
        return;

    B8:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B6;
        // cmp x9, x1
        if (ArmCondition.NE) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    private void ResetListViewContentPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B4:
        UnresolvedCall();
    }

    private void SetCellData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B13;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B13;

    B6:
        UI.ListView.SetContentPosition(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x21 != 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B9:
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B13:
        UnresolvedCall();
    }

    public List<VirtualLiveSelectData.Setting> get_Lives()
    {
        return Result();
    }

}
