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
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiSelectFrameView.Dispose);

    B8:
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
        if (x0 == 0) goto B14;
        Mysekai.MysekaiSelectFrameView.Show(/* … */);
        if (x0 == 0) goto B14;
        Mysekai.MysekaiSelectFrameView.InitToken(/* … */);
        if (x0 == 0) goto B14;
        Mysekai.MysekaiSelectFrameView.PlayPhotoShotAnimation(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B14:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if (x0 == 0) goto B10;
        TailCall(Sekai.Mysekai.MysekaiSelectFrameView.Hide);

    B10:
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
