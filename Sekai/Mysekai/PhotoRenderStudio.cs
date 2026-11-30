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
        // Async MoveNext: 1272 bytes, 72 blocks, 31 conditional branches.
        // Async call: UnityEngine.Camera.Render x1
        // Async call: UnityEngine.Camera.set_targetTexture x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.RenderTexture..ctor x1
        // Generated implementations: 2, 1284 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        // Async MoveNext: 2844 bytes, 169 blocks, 72 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 2952 bytes total.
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

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    private UniTask SetupPhoto(UIPartsPhotoThumbnail.ViewData viewData)
    {
        // Async MoveNext: 1112 bytes, 66 blocks, 28 conditional branches.
        // Async call: CP.GameObjectUtility.DestroyInTransform x1
        // Async call: CP.GameObjectUtility.Instantiate<object> x1
        // Async call: Sekai.UIPartsPhotoThumbnail.SetupAsync x1
        // Async call: UnityEngine.Resources.Load<object> x1
        // Generated implementations: 2, 1124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        // Async MoveNext: 1036 bytes, 59 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 2, 1048 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        if (w0 != 0) goto B6;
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

    B6:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();

    B9:
        return Result();
    }

}
