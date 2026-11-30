// Sekai.Mysekai.SiteEnvironmentAssetBundleLoader
namespace Sekai.Mysekai;

class SiteEnvironmentAssetBundleLoader
{
    public SiteEnvironmentAssetBundleLoader()
    {
        TailCall(System.Object..ctor);
    }

    private static string GetBundleName(string siteAssetBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(System.String.Concat);
    }

    public static UniTask<EnvironmentLoadData> LoadEnvironmentDataAsync(string siteAssetBundleName, int phenomenaId, CancellationToken ct)
    {
        // Async MoveNext: 4544 bytes, 265 blocks, 86 conditional branches.
        // Async call: CP.LogUtility.LogError x5
        // Async call: CP.SingletonMonoBehaviour<object>.get_ExistsInstance x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: RampTextureGenerator.RampTexture.GetSkyBottomColor x1
        // Async call: Sekai.AssetBundleLoader.ExistsAsset x9
        // Async call: Sekai.AssetBundleManager.ExistsBundleFile x1
        // Async call: Sekai.AssetBundleNames.GetSiteEnvironmentGlobalName x1
        // Async call: Sekai.AssetBundleNames.GetSiteEnvironmentUniqueName x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x3
        // Async call: Sekai.Mysekai.SiteEnvironmentUtility.GetPhenomenaAssetBundleName x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Concat x9
        // Async call: System.String.Format x2
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: UnityEngine.Object.op_Equality x11
        // Async call: UnityEngine.Resources.Load<object> x1
        // Generated implementations: 2, 4636 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
