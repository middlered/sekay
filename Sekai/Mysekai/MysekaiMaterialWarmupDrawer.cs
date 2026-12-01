// Sekai.Mysekai.MysekaiMaterialWarmupDrawer
namespace Sekai.Mysekai;

class MysekaiMaterialWarmupDrawer
{
    public MysekaiMaterialWarmupDrawer()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (x8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (w8 == 0) goto B10;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);

    B7:
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B5;
        goto B6;
    }

    public static MysekaiMaterialWarmupDrawer Create(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B4:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B6:
        if (w8 == 0) goto B18;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(UnityEngine.Object.Instantiate<object>);

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B18:
        UnresolvedCall();
        goto B7;
    }

    public UniTask ExecuteWarmup(Camera cam, CancellationToken ct)
    {
        // Async MoveNext: 2444 bytes, 136 blocks, 52 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: CP.SingletonMonoBehaviour<object>.get_ExistsInstance x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleLoader.LoadResources<object> x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownload_Old x1
        // Async call: Sekai.AssetManager.Dispose x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.OperationCanceledException..ctor x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Generated implementations: 3, 2464 bytes total.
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

    private bool TryLoadMaterials(AssetBundleLoader loader, out Material[] materials)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        AssetBundleLoader.LoadResources<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B5;
        // cmp x8, #0
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (x8 == 0) goto B19;
        // cmp w9, w8
        if (ArmCondition.GE) goto B17;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.forward;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Camera.nearClipPlane;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B19;
        // cmp w9, w10
        if (ArmCondition.HS) goto B20;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Graphics.DrawMesh(/* … */);
        goto B18;

    B17:

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

}
