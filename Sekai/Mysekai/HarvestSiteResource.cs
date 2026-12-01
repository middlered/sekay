// Sekai.Mysekai.HarvestSiteResource
namespace Sekai.Mysekai;

class HarvestSiteResource
{
    public HarvestSiteResource(int siteId)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public UniTask Load(CancellationToken ct)
    {
        // Async MoveNext: 1072 bytes, 64 blocks, 26 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSite x1
        // Async call: Sekai.Mysekai.HarvestSiteResource.PreloadPrefab x1
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 1084 bytes total.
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

    private UniTask PreloadPrefab(int siteId, string siteAssetBundleName, string resourceName, CancellationToken ct)
    {
        // Async MoveNext: 2228 bytes, 111 blocks, 39 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.TimeoutController..ctor x1
        // Async call: Cysharp.Threading.Tasks.TimeoutController.Timeout x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<object> x1
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 2240 bytes total.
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

    public GameObject get_SitePrefab()
    {
        return Result();
    }

    private void set_SitePrefab(GameObject value)
    {
        TailCall(Unresolved);
    }

}
