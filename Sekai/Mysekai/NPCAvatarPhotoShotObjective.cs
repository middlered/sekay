// Sekai.Mysekai.NPCAvatarPhotoShotObjective
namespace Sekai.Mysekai;

class NPCAvatarPhotoShotObjective
{
    public NPCAvatarPhotoShotObjective(NPCBehaviourReferences reference)
    {
        TailCall(Sekai.Mysekai.NPCObjectiveBase..ctor);
    }

    public override UniTask ExecuteAsync()
    {
        // Async MoveNext: 788 bytes, 41 blocks, 15 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarPhotoShotObjective.TryWaitForExitPhotoShotMode x1
        // Async call: Sekai.Mysekai.NPCAvatarStateMachine.ChangeStatus x1
        // Generated implementations: 2, 800 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnCancel()
    {
        return;
    }

    protected override void OnDispose()
    {
        return;
    }

    private UniTask<bool> TryWaitForExitPhotoShotMode(NPCBehaviourReferences reference, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1396 bytes, 91 blocks, 35 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.GameStateManager.HasContext x1
        // Async call: Sekai.Mysekai.NPCAvatarModel.SetPhotoShotMode x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceUpdateBirthdayWaitTalk x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceUpdateObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetImmediatelyExecuteNextObjective x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1584 bytes total.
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
        UnresolvedCall();
        return Result();
    }

    protected override bool get_CanCancel()
    {
        return Result();
    }

    public override string get_ObjectiveName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

}
