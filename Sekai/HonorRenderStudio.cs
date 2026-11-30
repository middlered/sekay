// Sekai.HonorRenderStudio
namespace Sekai;

class HonorRenderStudio
{
    public HonorRenderStudio()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CaptureFinish()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        UnityEngine.Camera.set_targetTexture(/* … */);
        if (x21 == 0) goto B11;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);

    B11:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B13;
        TailCall(UnityEngine.Object.Destroy);

    B13:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B14:
        UnresolvedCall();
    }

    private static HonorRenderStudio Create()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Object.set_name(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static RenderTexture CreateToSetupToStartCapture(MasterBondsHonor master, HonorViewType viewType, int level, int bondsHonorWordId)
    {
        HonorRenderStudio.Create(/* … */);
        if (x0 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        HonorUtility.Instantiate(/* … */);
        UnresolvedCall();
        TailCall(Sekai.HonorRenderStudio.StartCapture);

    B6:
        UnresolvedCall();
    }

    public static RenderTexture CreateToSetupToStartCapture(MasterHonor master, int level, int missionProgress)
    {
        HonorRenderStudio.Create(/* … */);
        if (x0 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        HonorUtility.Instantiate(/* … */);
        UnresolvedCall();
        TailCall(Sekai.HonorRenderStudio.StartCapture);

    B6:
        UnresolvedCall();
    }

    private UniTask FinishCaptureAsync()
    {
        // Async MoveNext: 1120 bytes, 65 blocks, 29 conditional branches.
        // Async call: Sekai.HonorRenderStudio.CaptureFinish x1
        // Generated implementations: 2, 1132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void Setup(MasterHonor master, int level, int missionProgress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        HonorUtility.Instantiate(/* … */);
        TailCall(Unresolved);
    }

    private void SetupBonds(MasterBondsHonor master, HonorViewType viewType, int level, int bondsHonorWordId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        HonorUtility.Instantiate(/* … */);
        TailCall(Unresolved);
    }

    private RenderTexture StartCapture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B10;
        UnityEngine.Camera.set_targetTexture(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Camera.Render(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private UniTask WaitForEndOfFrameAsync()
    {
        // Async MoveNext: 572 bytes, 28 blocks, 11 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Generated implementations: 2, 584 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask WaitForRendering()
    {
        // Async MoveNext: 1316 bytes, 74 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1504 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
