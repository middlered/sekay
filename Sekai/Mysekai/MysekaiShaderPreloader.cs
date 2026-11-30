// Sekai.Mysekai.MysekaiShaderPreloader
namespace Sekai.Mysekai;

class MysekaiShaderPreloader
{
    static MysekaiShaderPreloader()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static UniTask DisposeAsync()
    {
        // Async MoveNext: 1224 bytes, 71 blocks, 32 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Core.ProgressiveShaderPreloader.Destroy x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1364 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask<ShaderVariantCollection> LoadShaderVariantCollection(string bundleName)
    {
        // Async MoveNext: 772 bytes, 24 blocks, 8 conditional branches.
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<object> x1
        // Generated implementations: 2, 864 bytes total.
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
        return Result();
    }

    public static UniTask<bool> PreloadShaders(CancellationToken ct)
    {
        // Async MoveNext: 1216 bytes, 59 blocks, 22 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Core.ProgressiveShaderPreloader.WarmupShaderVariant x1
        // Async call: Sekai.Mysekai.MysekaiShaderPreloader.LoadShaderVariantCollection x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1308 bytes total.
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
        return Result();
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

    public static int get_WarmupCount()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static void set_WarmupCount(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

}
