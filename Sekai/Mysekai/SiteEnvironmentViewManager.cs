// Sekai.Mysekai.SiteEnvironmentViewManager
namespace Sekai.Mysekai;

class SiteEnvironmentViewManager
{
    public SiteEnvironmentViewManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    public void CancelClossFade()
    {
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B9;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void ChangePlainBgTexture(Texture2D texture)
    {
        if (x8 == 0) goto B2;
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlainBackground.ChangeTexture);

    B2:
        UnresolvedCall();
    }

    public UniTask CreateEnvironmentAsync(MysekaiSiteView siteView, string siteName, int phenomenaId)
    {
        // Async MoveNext: 1820 bytes, 122 blocks, 50 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Mysekai.MysekaiPhenomenaSEManager.PlaySitePhenomenaSE x1
        // Async call: Sekai.Mysekai.MysekaiPhenomenaSEManager.StopSitePhenomenaSE x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiUtility.IsPlaySitePhenomenaSound x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.CreateEnvironmentAsync x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1832 bytes total.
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
        // Async MoveNext: 1104 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void DisableFog(bool disableFog)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    public SiteEnvironmentEffector GetGlobalSkyEffect()
    {
        if (x8 == 0) goto B2;
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public SiteUniqueEffectController GetSiteUniqueEffectController(MysekaiSiteView siteView)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.SiteEnvironmentViewController.GetSiteUniqueEffectController);

    B6:
        UnresolvedCall();
    }

    public void ResetGlobalDissolve()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void SetGridColor(GridColorProfile colorProfile)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void SetSiteExtension(EnvironmentSiteExtensionData data)
    {
        if (x8 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void SetTreasureShadowIntensity(int treasureIndex, float intensity)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.SiteEnvironmentViewController.SetTreasureShadowIntensity);

    B6:
        UnresolvedCall();
    }

    public void SetTreasureShadowPosition(int treasureIndex, Vector3 treasurePosition)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.SiteEnvironmentViewController.SetTreasureShadowPosition);

    B6:
        UnresolvedCall();
    }

    public void Setup(SiteEnvironmentViewController viewController)
    {
        TailCall(Unresolved);
    }

    public void SetupPlainBackgroundCamera(Camera camera)
    {
        if (x8 == 0) goto B2;
        if (x20 == 0) goto B2;
        if (x0 == 0) goto B2;
        _ = UnityEngine.MeshFilter.mesh;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Mysekai.PlainBackground.SetupVertices);

    B2:
        UnresolvedCall();
    }

    public void ShowPlainBackground(MysekaiSiteType siteType)
    {
        if (x8 == 0) goto B2;
        if (x0 == 0) goto B2;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        // cmp w8, #3
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B4:
        if (w8 == 0) goto B12;

    B5:
        if (x8 != 0) goto B13;
        goto B77;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        _ = UnityEngine.Time.deltaTime;
        if (x20 == 0) goto B77;
        Mysekai.SiteEnvironmentViewController.OnUpdate(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B12:
        UnresolvedCall();
        if (x8 == 0) goto B77;

    B13:
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;
        goto B27;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (w8 == 0) goto B22;

    B19:
        if (x8 != 0) goto B23;
        goto B77;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B22:
        UnresolvedCall();
        if (x8 == 0) goto B77;

    B23:
        if (x8 == 0) goto B77;
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        if (w9 == 0) goto B83;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;

    B27:
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B28:
        if (w8 == 0) goto B48;

    B29:
        if (x8 != 0) goto B84;
        goto B77;

    B83:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B32:
        if ((w8 & (1UL << 0)) == 0) goto B36;
        if (w8 == 0) goto B37;

    B34:
        if (x8 != 0) goto B38;
        goto B77;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B37:
        UnresolvedCall();
        if (x8 == 0) goto B77;

    B38:
        if (x19 == 0) goto B77;
        Mysekai.SiteEnvironmentViewController.RefreshGridColor(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B43;
        if (w8 == 0) goto B44;

    B41:
        if (x8 != 0) goto B45;
        goto B77;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B41;

    B44:
        UnresolvedCall();
        if (x8 == 0) goto B77;

    B45:
        if (x0 == 0) goto B77;
        Mysekai.Data.SiteEnvironmentConfig.ResetGridDirtyFlag(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B48:
        UnresolvedCall();
        if (x8 == 0) goto B77;

    B84:
        if (w9 == 0) goto B86;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B53;
        goto B65;

    B86:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B65;

    B53:
        if ((w8 & (1UL << 0)) == 0) goto B57;
        if (w8 == 0) goto B58;

    B55:
        if (x8 != 0) goto B59;
        goto B77;

    B57:
        UnresolvedCall();
        if (w8 != 0) goto B55;

    B58:
        UnresolvedCall();
        if (x8 == 0) goto B77;

    B59:
        if (x8 == 0) goto B77;
        // cmp w8, #1
        if (ArmCondition.NE) goto B65;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w8 & (1UL << 0)) == 0) goto B66;
        if (w8 == 0) goto B67;

    B63:
        if (x8 != 0) goto B68;
        goto B77;

    B65:
        return;

    B66:
        UnresolvedCall();
        if (w8 != 0) goto B63;

    B67:
        UnresolvedCall();
        if (x8 == 0) goto B77;

    B68:
        if (x19 == 0) goto B77;
        Mysekai.HUD.MysekaiGridManager.UpdateGridColor(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B73;
        if (w8 == 0) goto B74;

    B71:
        if (x8 != 0) goto B75;
        goto B77;

    B73:
        UnresolvedCall();
        if (w8 != 0) goto B71;

    B74:
        UnresolvedCall();
        if (x8 == 0) goto B77;

    B75:
        if (x0 == 0) goto B77;
        TailCall(Sekai.Mysekai.HUD.GridColorProfile.ResetFlags);

    B77:
        UnresolvedCall();
    }

    private SiteEnvironmentConfig get_CurrentSiteEnvironmentConfig()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private GridColorProfile get_GridColorProfile()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public ShaderDebugColorMode get_ShaderDebugMode()
    {
        return Result();
    }

    public Transform get_ViewControllerTransform()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Component.get_transform);

    B5:
        UnresolvedCall();
    }

    private void set_GridColorProfile(GridColorProfile value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void set_ShaderDebugMode(ShaderDebugColorMode value)
    {
        return;
    }

}
