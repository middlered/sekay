// Sekai.Mysekai.MysekaiPhotoFrameSelectState
namespace Sekai.Mysekai;

class MysekaiPhotoFrameSelectState
{
    public MysekaiPhotoFrameSelectState(MysekaiSelectFrameView selectFrameView)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x19 == 0) goto B12;
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B12;
        Mysekai.MysekaiPhotoShotAnimation.Dispose(/* … */);
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUtility.EnableJoyStick(/* … */);
        Mysekai.MysekaiUtility.EnableGestureLayer(/* … */);
        if (x0 == 0) goto B14;
        Mysekai.MysekaiSelectFrameView.Refresh(/* … */);
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x8 == 0) goto B14;
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        if (x19 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if (x19 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B15:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

    public void SetPhotoTexture(Texture2D photoTexture)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

}
