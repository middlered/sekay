// Sekai.Mysekai.MainNPCAvatarSomeNpcFixtureActionState
namespace Sekai.Mysekai;

class MainNPCAvatarSomeNpcFixtureActionState
{
    public MainNPCAvatarSomeNpcFixtureActionState(NPCAvatarPresenter presenter, NPCAvatarModel model, CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void CancelForMulti()
    {
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x0 == 0) goto B4;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B5;
        TailCall(System.Threading.CancellationTokenSource.Dispose);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void DisposeCancellationToken()
    {
        if (x0 == 0) goto B2;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B2:
        TailCall(Unresolved);
    }

    protected override void OnEnd()
    {
        TailCall(Unresolved);
    }

    protected override void OnEnter()
    {
        // Async MoveNext: 1604 bytes, 86 blocks, 35 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>.get_Value x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1616 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void OnUpdateState()
    {
        return;
    }

    private UniTask ShowMainNPCTimelineAsync()
    {
        // Async MoveNext: 2972 bytes, 221 blocks, 84 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.MasterDataManager.GetMasterFixture x1
        // Async call: Sekai.MasterDataManager.GetMysekaiFixtureTimelinesByGroupId x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x1
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList x1
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.ConvertNPCAvatarAITalkDataToNPCAvatarAITalkDataPayload x1
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.get_TargetFixture x1
        // Async call: Sekai.Mysekai.Timeline.FixtureTimelineFactory.CreateFixtureTimelineForNPCAsync x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.String.Concat x2
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 3, 3012 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowTimelineAsync()
    {
        // Async MoveNext: 1524 bytes, 87 blocks, 38 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Generated implementations: 3, 1688 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void TryCancel()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B4;
        TailCall(System.Threading.CancellationTokenSource.Dispose);

    B3:
        return;

    B4:
        UnresolvedCall();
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
