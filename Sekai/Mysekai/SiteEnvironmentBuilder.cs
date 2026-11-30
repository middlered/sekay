// Sekai.Mysekai.SiteEnvironmentBuilder
namespace Sekai.Mysekai;

class SiteEnvironmentBuilder
{
    private static void SetupRenderer(Camera camera, EnvironmentLoadData environmentData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B2:
        Core.Rendering.RenderConfig.ApplyMysekaiRP(/* … */);
        if (w8 == 0) goto B14;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B4:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B6:
        if (w8 == 0) goto B23;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(CP.LogUtility.LogError);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B13:
        UnresolvedCall();
        Core.Rendering.RenderConfig.ApplyMysekaiRP(/* … */);
        if (w8 != 0) goto B3;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;

    B15:
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B17:
        if (x20 == 0) goto B28;
        if (w21 == 0) goto B26;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B23:
        UnresolvedCall();
        goto B7;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B25:

    B26:
        UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(/* … */);
        if (x0 == 0) goto B28;
        return;

    B28:
        UnresolvedCall();
    }

    public static UniTask SetupSiteEnvironment(SiteEnvironmentViewController viewController, SiteEnvironmentViewManager manager, MysekaiSiteView siteView, string siteName, int phenomenaId, Camera camera)
    {
        // Async MoveNext: 1000 bytes, 61 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.SiteEnvironmentBuilder.SetupSiteEnvironment x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewManager.CreateEnvironmentAsync x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask SetupSiteEnvironment(SiteEnvironmentViewController viewController, SiteEnvironmentViewManager manager, MysekaiSiteView siteView, string siteName, int phenomenaId, Camera camera, CancellationToken ct)
    {
        // Async MoveNext: 1544 bytes, 71 blocks, 30 conditional branches.
        // Async call: Sekai.Mysekai.SiteEnvironmentAssetBundleLoader.LoadEnvironmentDataAsync x1
        // Async call: Sekai.Mysekai.SiteEnvironmentBuilder.SetupRenderer x1
        // Async call: Sekai.Mysekai.SiteEnvironmentBuilder.SetupSiteEnvironment x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void SetupSiteEnvironment(SiteEnvironmentViewController viewController, SiteEnvironmentViewManager manager, Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        if (x19 == 0) goto B35;
        Mysekai.SiteEnvironmentViewController.Setup(/* … */);
        if (w8 != 0) goto B16;
        goto B19;

    B8:
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B10:
        if (w8 == 0) goto B28;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        if (w8 == 0) goto B19;

    B16:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B17:
        if (x20 == 0) goto B35;
        TailCall(Unresolved);

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B20:
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B22:
        if (w8 == 0) goto B32;

    B23:
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B24:
        if (w8 == 0) goto B34;

    B25:
        TailCall(CP.LogUtility.LogError);

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B34:
        UnresolvedCall();
        goto B25;

    B35:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 4.
}
