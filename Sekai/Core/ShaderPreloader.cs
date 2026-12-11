// Sekai.Core.ShaderPreloader
namespace Sekai.Core;

class ShaderPreloader
{
    private static ShaderVariantCollection GetAssetBundleShaderVariantCollection(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetShaderGroupName(/* … */);
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(Sekai.AssetBundleUtility.LoadAsset<object>);
    }

    private static ShaderVariantCollection GetResourcesShaderVariantCollection(string resourceName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.Format(/* … */);
        TailCall(UnityEngine.Resources.Load<object>);
    }

    public static UniTask PreloadShadersInLive()
    {
        // Async MoveNext: 3792 bytes, 207 blocks, 92 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Core.ShaderPreloader.GetAssetBundleShaderVariantCollection x5
        // Async call: Sekai.Core.ShaderPreloader.TryGetAssetBundleShaderVariantCollection x1
        // Async call: System.String.Format x3
        // Async call: UnityEngine.Object.op_Equality x6
        // Async call: UnityEngine.Resources.Load<object> x2
        // Async call: UnityEngine.ShaderVariantCollection.WarmUp x6
        // Async call: UnityEngine.ShaderVariantCollection.get_isWarmedUp x6
        // Generated implementations: 2, 3804 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask ProgressiveWarmupShaderVariant(ShaderVariantCollection s, int variantCount)
    {
        // Async MoveNext: 1800 bytes, 108 blocks, 45 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Core.ProgressiveShaderPreloader.WarmupShaderVariant x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Object.Destroy x1
        // Async call: UnityEngine.ShaderVariantCollection.get_isWarmedUp x1
        // Generated implementations: 3, 1840 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void SetupLoadingStatus(ShaderPreloader.PreloadStatus status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    private static bool TryGetAssetBundleShaderVariantCollection(string assetName, out ShaderVariantCollection shaderVariantCollection)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetShaderGroupName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        AssetBundleManager.CheckNeedsDownloadWithDependencies(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B8:
        goto B12;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleUtility.LoadAsset<object>(/* … */);

    B12:
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

    private static void WarmUpWhenNotLoaded(ShaderVariantCollection shaderVariantCollection)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (x19 == 0) goto B10;
        _ = UnityEngine.ShaderVariantCollection.isWarmedUp;
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B8:
        return;

    B9:
        TailCall(UnityEngine.ShaderVariantCollection.WarmUp);

    B10:
        UnresolvedCall();
    }

    public static bool get_ShouldWait()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;

    B8:
        // cmp w8, #2
        return Result();
    }

    public static ShaderPreloader.PreloadStatus get_Status()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    private static void set_Status(ShaderPreloader.PreloadStatus value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

}
