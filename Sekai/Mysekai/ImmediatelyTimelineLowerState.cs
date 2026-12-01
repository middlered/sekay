// Sekai.Mysekai.ImmediatelyTimelineLowerState
namespace Sekai.Mysekai;

class ImmediatelyTimelineLowerState
{
    public ImmediatelyTimelineLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, string timelineAssetBundleName, string timelineAssetName, MysekaiUniqueID fixtureUId, NPCAvatarPresenter mainCharacter, ICollection<NPCAvatarPresenter> npcAvatarPresenters, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        Mysekai.FixtureManager.GetFixture(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<ApiData.MasterMysekaiCharacterTalkFixtureTimeline>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        goto B8;

    B7:

    B8:
        Mysekai.NPCAvatarAITalkData.CreateImmediatelyTimelineTalkData(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        if (x0 == 0) goto B20;
        Mysekai.NPCAvatarAIModel.SetTweetId(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        Mysekai.NPCAvatarAIModel.SetAITalkDataDirectly(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        Mysekai.FixtureController.SetNPCOnlyTalkUsingFlag(/* … */);
        if (x0 == 0) goto B20;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        Mysekai.FixtureManager.ReleaseUsingFixture(/* … */);

    B9:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ClearAITalkData);

    B12:
        UnresolvedCall();
    }

    protected override void OnUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        if (w8 != 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        return;

    B4:

    B5:
        return;
    }

    private UniTaskVoid PlayTimelineBridgeAsync()
    {
        // Async MoveNext: 904 bytes, 49 blocks, 18 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.Mysekai.NPCFixtureTimelineUtility.PlaySingleFixtureTimelineAsync x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 916 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public override bool get_CanBeRecruited()
    {
        return Result();
    }

    public override bool get_CanInterrupt()
    {
        return Result();
    }

}
