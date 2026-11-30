// Sekai.Mysekai.SiteEnvironmentManager
namespace Sekai.Mysekai;

class SiteEnvironmentManager
{
    public SiteEnvironmentManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    public UniTask CreateEnvironmentAsync(MysekaiSiteView siteView, string siteName, int phenomenaId)
    {
        // Async MoveNext: 1228 bytes, 77 blocks, 35 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewManager.CreateEnvironmentAsync x1
        // Generated implementations: 2, 1240 bytes total.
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

    public UniTask CrossFade(EnvironmentCrossFieldParam environmentCrossFieldParam)
    {
        // Async MoveNext: 2128 bytes, 134 blocks, 55 conditional branches.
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
        // Generated implementations: 3, 2180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ResetSiteExtension()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B19;
        UnresolvedCall();
        Mysekai.SiteEnvironmentViewManager.SetSiteExtension(/* … */);
        return;

    B7:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        UnresolvedCall();
    }

    public void SetSiteExtension(EnvironmentSiteExtensionData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        if (x0 == 0) goto B17;
        Mysekai.SiteEnvironmentViewManager.SetSiteExtension(/* … */);
        return;

    B5:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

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
