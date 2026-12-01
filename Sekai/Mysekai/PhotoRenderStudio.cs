// Sekai.Mysekai.PhotoRenderStudio
namespace Sekai.Mysekai;

class PhotoRenderStudio
{
    public PhotoRenderStudio()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UniTask CaptureAsync()
    {
        // Async MoveNext: 1224 bytes, 69 blocks, 28 conditional branches.
        // Async call: UnityEngine.Camera.Render x1
        // Async call: UnityEngine.Camera.set_targetTexture x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.RenderTexture..ctor x1
        // Generated implementations: 2, 1236 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void CaptureFinish()
    {
        if (x0 == 0) goto B3;
        UnityEngine.Camera.set_targetTexture(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public UniTask<RenderTexture> ExecuteAsync(UIPartsPhotoThumbnail.ViewData viewData)
    {
        // Async MoveNext: 2740 bytes, 161 blocks, 64 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 2848 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    private UniTask SetupPhoto(UIPartsPhotoThumbnail.ViewData viewData)
    {
        // Async MoveNext: 1068 bytes, 63 blocks, 25 conditional branches.
        // Async call: CP.GameObjectUtility.DestroyInTransform x1
        // Async call: CP.GameObjectUtility.Instantiate<object> x1
        // Async call: Sekai.UIPartsPhotoThumbnail.SetupAsync x1
        // Async call: UnityEngine.Resources.Load<object> x1
        // Generated implementations: 2, 1080 bytes total.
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

    private IEnumerator WaitForEndOfFrame()
    {
        // Generated implementations: 6, 288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    private UniTask WaitForRendering()
    {
        // Async MoveNext: 988 bytes, 56 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 2, 1000 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static PhotoRenderStudio get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B10:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();

    B9:
        return Result();
    }

}
