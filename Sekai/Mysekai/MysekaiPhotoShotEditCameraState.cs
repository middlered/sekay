// Sekai.Mysekai.MysekaiPhotoShotEditCameraState
namespace Sekai.Mysekai;

class MysekaiPhotoShotEditCameraState
{
    public MysekaiPhotoShotEditCameraState(Action hideHUDCallback)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        TailCall(Unresolved);
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x0 == 0) goto B11;
        Mysekai.FieldCamera.ChangeState(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Mysekai.MysekaiUtility.EnableGestureLayer(/* … */);
        Mysekai.MysekaiUtility.EnableJoyStick(/* … */);
        if (x8 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void OnExit()
    {
        return;
    }

    public void OnUpdate()
    {
        return;
    }

    public void Refresh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUtility.EnableGestureLayer(/* … */);
        TailCall(Sekai.Mysekai.MysekaiUtility.EnableJoyStick);
    }

}
