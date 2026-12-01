// Sekai.Mysekai.MysekaiPhotoShotEditAvatarState
namespace Sekai.Mysekai;

class MysekaiPhotoShotEditAvatarState
{
    public MysekaiPhotoShotEditAvatarState(Action showHUDCallback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        UnresolvedCall();
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);
    }

    private UniTask EnterProcessAsync()
    {
        // Async MoveNext: 1232 bytes, 74 blocks, 31 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FieldCamera.ChangeState x1
        // Async call: Sekai.Mysekai.MysekaiUtility.EnableGestureLayer x1
        // Async call: Sekai.Mysekai.MysekaiUtility.EnableJoyStick x1
        // Generated implementations: 2, 1244 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    public void OnExit()
    {
        Mysekai.MysekaiPhotoShotEditAvatarState.RemoveTripod(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);
        TailCall(Sekai.Mysekai.MysekaiPhotoShotEditAvatarState.ResetPlayerState);
    }

    public void OnUpdate()
    {
        return;
    }

    private UniTask PrepareAsyncIfNeeded()
    {
        // Async MoveNext: 1932 bytes, 128 blocks, 49 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Mysekai.MysekaiPhotoShotEditAvatarState.ResetPlayerState x1
        // Async call: Sekai.Mysekai.MysekaiPhotoShotEditAvatarState.SetupTripod x1
        // Async call: Sekai.Mysekai.MysekaiPhotoShotUtility.GetStartPosInTripodMode x1
        // Async call: Sekai.Mysekai.MysekaiPhotoShotUtility.GetTargetPosInTripodMode x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeStateAutoMove x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.LookAt x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.ForceSetPosition x1
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 3, 1988 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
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

    private void RemoveTripod()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x20 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x19 == 0) goto B16;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B15;

    B13:
        return;

    B14:

    B15:
        TailJumpIndirect(x4);

    B16:
        UnresolvedCall();
    }

    private void ResetPlayerState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B7;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);
        Mysekai.PlayerAvatarPresenter.ChangeState(/* … */);
        Mysekai.PlayerAvatarPresenter.SetMoveEnabled(/* … */);
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.SetMoveEnabled);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void SetupTripod()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x21 == 0) goto B12;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.eulerAngles;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        if (x19 == 0) goto B15;
        if (x9 == 0) goto B17;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B17:
        UnresolvedCall();
        goto B18;

    B12:
        return;

    B13:

    B18:
        TailJumpIndirect(x4);

    B15:
        UnresolvedCall();
    }

}
