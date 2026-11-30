// Sekai.Mysekai.NPCAvatarNoneTalkObjective
namespace Sekai.Mysekai;

class NPCAvatarNoneTalkObjective
{
    public NPCAvatarNoneTalkObjective(NPCBehaviourReferences reference)
    {
        TailCall(Sekai.Mysekai.NPCObjectiveBase..ctor);
    }

    public override UniTask ExecuteAsync()
    {
        // Async MoveNext: 3116 bytes, 254 blocks, 89 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Sekai.Mysekai.FixtureController.SetActionPointUsingState x1
        // Async call: Sekai.Mysekai.FixtureController.get_ActionPoints x2
        // Async call: Sekai.Mysekai.FixtureController.get_GlobalPosition x1
        // Async call: Sekai.Mysekai.NPCAvatarAIModel.SetImmediatelyExecuteNextObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.get_TargetFixture x8
        // Async call: Sekai.Mysekai.NPCAvatarModel.ForceUpdateObjective x3
        // Async call: Sekai.Mysekai.NPCAvatarMoveExecutor.MoveAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarNoneTalkObjective.TryPlayTimelineAsync x1
        // Async call: System.Array.FindIndex<__Il2CppFullySharedGenericType> x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 4, 3300 bytes total.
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
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarModel.ForceUpdateObjective);

    B3:
        UnresolvedCall();
    }

    protected override void OnDispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = Mysekai.FixtureController.ViewObject;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.FixtureManager.ReleaseUsingFixture);

    B7:
        UnresolvedCall();
    }

    private UniTask<bool> TryPlayTimelineAsync(CancellationToken objectiveCancellationToken)
    {
        // Async MoveNext: 1032 bytes, 58 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.Mysekai.NPCAvatarStateMachine.ChangeStatus x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1184 bytes total.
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
