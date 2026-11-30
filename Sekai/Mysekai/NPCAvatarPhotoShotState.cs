// Sekai.Mysekai.NPCAvatarPhotoShotState
namespace Sekai.Mysekai;

class NPCAvatarPhotoShotState
{
    public NPCAvatarPhotoShotState(NPCAvatarPresenter presenter, NPCAvatarModel model, CancellationToken ct)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private UniTask CallCharacterEventExecuteAsync()
    {
        // Async MoveNext: 3292 bytes, 205 blocks, 91 conditional branches.
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.HideEmoticonAsync x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Generated implementations: 2, 3304 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        Mysekai.EventDispatcher.Remove(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public UniTask OnEndAsync()
    {
        // Async MoveNext: 428 bytes, 24 blocks, 11 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ResetFacial x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.Stop x1
        // Generated implementations: 2, 440 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnEnter()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterMysekaiPhotoGameCharacterUnitCall(/* … */);
        if (w8 == 0) goto B8;
        if (x21 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public void OnReceiveCallCharacterEventData(MysekaiEventDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (x8 == 0) goto B11;
        // cmp w9, w8
        if (ArmCondition.NE) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    protected override void OnUpdateState()
    {
        return;
    }

    private UniTask PlayAnimationBySequenceNumber(CancellationToken ct)
    {
        // Async MoveNext: 2188 bytes, 135 blocks, 56 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiPhotoGameCharacterUnitCall x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeAnimation x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeEyePattern x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeLipSyncPattern x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.HideEmoticonAsync x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 2240 bytes total.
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

    public UniTask PlayEmoticon(MasterMysekaiPhotoGameCharacterUnitCall animationData, CancellationToken ct)
    {
        // Async MoveNext: 1048 bytes, 67 blocks, 30 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ShowEmoticonAsync x1
        // Generated implementations: 2, 1060 bytes total.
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

    private UniTask ReactionCharacterAsync(CancellationToken ct)
    {
        // Async MoveNext: 1928 bytes, 128 blocks, 48 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Mysekai.MysekaiUtility.GetRotateTime x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DoLookAtAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.GetViewTransform x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetIKEnabled x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetIKTargetAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.Stop x2
        // Async call: UnityEngine.Component.get_transform x2
        // Async call: UnityEngine.Transform.get_position x2
        // Generated implementations: 2, 1940 bytes total.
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

    public override bool get_CanIntercept()
    {
        return Result();
    }

    public override NPCActionStateType get_CurrentActionStateType()
    {
        return Result();
    }

}
