// Sekai.Mysekai.NPCAvatarAfterEditLayoutHighPriorityTalkReactionObjective
namespace Sekai.Mysekai;

class NPCAvatarAfterEditLayoutHighPriorityTalkReactionObjective
{
    static NPCAvatarAfterEditLayoutHighPriorityTalkReactionObjective()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public NPCAvatarAfterEditLayoutHighPriorityTalkReactionObjective(NPCBehaviourReferences reference)
    {
        TailCall(Sekai.Mysekai.NPCObjectiveBase..ctor);
    }

    public override UniTask ExecuteAsync()
    {
        // Async MoveNext: 2584 bytes, 181 blocks, 69 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x2
        // Async call: Sekai.Mysekai.FixtureController.get_GlobalPosition x1
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.get_TargetFixture x2
        // Async call: Sekai.Mysekai.NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DoLookAtAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceSetAITalkData x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.GetAIModelForCreateTalk x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.HideEmoticonAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.IsOverPrioritySomeCharacter x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetCanInterruptTalkData x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetImmediatelyExecuteNextObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ShowEmoticonAsync x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 2596 bytes total.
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
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        Mysekai.NPCAvatarPresenter.HideEmoticonAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B6:
        UnresolvedCall();
    }

    protected override void OnDispose()
    {
        return;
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
