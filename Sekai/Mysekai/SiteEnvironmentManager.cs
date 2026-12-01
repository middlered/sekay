// Sekai.Mysekai.SiteEnvironmentManager
namespace Sekai.Mysekai;

class SiteEnvironmentManager
{
    public SiteEnvironmentManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    public UniTask CreateEnvironmentAsync(MysekaiSiteView siteView, string siteName, int phenomenaId)
    {
        // Async MoveNext: 1192 bytes, 74 blocks, 32 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewManager.CreateEnvironmentAsync x1
        // Generated implementations: 2, 1204 bytes total.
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

    public UniTask CrossFade(EnvironmentCrossFieldParam environmentCrossFieldParam)
    {
        // Async MoveNext: 2108 bytes, 131 blocks, 52 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSites x1
        // Async call: Sekai.Mysekai.MysekaiPhenomenaSEManager.PlaySitePhenomenaSE x1
        // Async call: Sekai.Mysekai.MysekaiPhenomenaSEManager.StopSitePhenomenaSE x1
        // Async call: Sekai.Mysekai.MysekaiUtility.IsPlaySitePhenomenaSound x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewManager.CrossFade x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x1
        // Generated implementations: 3, 2156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ResetSiteExtension()
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x19 == 0) goto B19;
        Mysekai.SiteEnvironmentViewManager.SetSiteExtension(/* … */);
        return;

    B7:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B26;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        TailCall(CP.LogUtility.LogError);

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B26:
        UnresolvedCall();
        goto B24;

    B19:
        UnresolvedCall();
    }

    public void SetSiteExtension(EnvironmentSiteExtensionData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (x0 == 0) goto B17;
        Mysekai.SiteEnvironmentViewManager.SetSiteExtension(/* … */);
        return;

    B5:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B21;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B21:
        UnresolvedCall();
        goto B19;

    B17:
        UnresolvedCall();
    }

    public void Setup(SiteEnvironmentViewController viewController, SiteEnvironmentViewManager manager, Camera camera)
    {
        UnresolvedCall();
        Mysekai.SiteEnvironmentBuilder.SetupSiteEnvironment(/* … */);
        return;
    }

    public int get_CurrentPhenomenaId()
    {
        return Result();
    }

    private void set_CurrentPhenomenaId(int value)
    {
        return;
    }

}
