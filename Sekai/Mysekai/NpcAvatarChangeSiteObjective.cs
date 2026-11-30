// Sekai.Mysekai.NpcAvatarChangeSiteObjective
namespace Sekai.Mysekai;

class NpcAvatarChangeSiteObjective
{
    public NpcAvatarChangeSiteObjective(NPCBehaviourReferences reference)
    {
        TailCall(Sekai.Mysekai.NPCObjectiveBase..ctor);
    }

    public override UniTask ExecuteAsync()
    {
        // Async MoveNext: 2600 bytes, 163 blocks, 76 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Mysekai.EventDispatcher.Register x2
        // Async call: Sekai.Mysekai.NPCAvatarAIModel.ForceUpdateObjective x3
        // Async call: Sekai.Mysekai.NPCAvatarMoveExecutor.MoveAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarStateMachine.ChangeStatus x1
        // Async call: Sekai.Mysekai.NpcAvatarChangeSiteObjective.TryWaitForFirstVisitRoom x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Generated implementations: 2, 2612 bytes total.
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
        TailCall(Sekai.Mysekai.NPCAvatarStateMachine.ChangeStatus);

    B3:
        UnresolvedCall();
    }

    private void OnChangeSite(MysekaiEventDataBase eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        // cmp w0, w10
        if (ArmCondition.EQ) goto B14;
        if (x20 == 0) goto B14;
        // cmp w9, w12
        if (ArmCondition.LO) goto B12;
        // cmp x12, x11
        if (ArmCondition.NE) goto B12;
        // cmp w11, w10
        if (ArmCondition.EQ) goto B12;
        Mysekai.NPCObjectiveBase.TryCancel(/* … */);

    B12:
        // cmp w9, w11
        if (ArmCondition.LO) goto B14;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B15;

    B14:
        return;

    B15:
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        // cmp w9, w8
        if (ArmCondition.EQ) goto B14;
        Mysekai.NPCObjectiveBase.TryCancel(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    protected override void OnDispose()
    {
        return;
    }

    private UniTask<bool> TryWaitForFirstVisitRoom(NPCBehaviourReferences reference, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1032 bytes, 53 blocks, 22 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1172 bytes total.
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
