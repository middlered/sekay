// Sekai.Mysekai.HarvestSiteResource
namespace Sekai.Mysekai;

class HarvestSiteResource
{
    public HarvestSiteResource(int siteId)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    private static string GetNavMeshResourcePath(MysekaiSiteType siteType)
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
        // cmp w19, #8
        if (ArmCondition.HS) goto B4;
        TailCall(System.String.Concat);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask Load(CancellationToken ct)
    {
        // Async MoveNext: 1776 bytes, 105 blocks, 43 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSite x1
        // Async call: Sekai.Mysekai.HarvestSiteResource.PreloadNavMeshData x1
        // Async call: Sekai.Mysekai.HarvestSiteResource.PreloadPrefab x1
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 1788 bytes total.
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

    private UniTask PreloadNavMeshData(int siteId, MysekaiSiteType siteType, string siteAssetBundleName, string resourceName, CancellationToken ct)
    {
        // Async MoveNext: 2208 bytes, 115 blocks, 42 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.TimeoutController..ctor x1
        // Async call: Cysharp.Threading.Tasks.TimeoutController.Timeout x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<object> x1
        // Async call: Sekai.Mysekai.HarvestSiteResource.GetNavMeshResourcePath x1
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Resources.Load<object> x1
        // Generated implementations: 2, 2220 bytes total.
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

    public NavMeshData get_NavMeshData()
    {
        return Result();
    }

    public GameObject get_SitePrefab()
    {
        return Result();
    }

    private void set_NavMeshData(NavMeshData value)
    {
        TailCall(Unresolved);
    }

    private void set_SitePrefab(GameObject value)
    {
        TailCall(Unresolved);
    }

}
