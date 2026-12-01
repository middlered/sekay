// Sekai.Mysekai.AfterEditReactionLowerState
namespace Sekai.Mysekai;

class AfterEditReactionLowerState
{
    public AfterEditReactionLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected override void OnEnter()
    {
        // Generated implementations: 4, 188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        if (x0 == 0) goto B39;
        MasterDataManager.GetAfterEditLayoutTalks(/* … */);
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x21 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x21 != 0) goto B22;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterMysekaiCharacterTalkTweets(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B38;
        if (x9 == 0) goto B39;
        if (x0 == 0) goto B39;
        Mysekai.NPCAvatarAIModel.SetTweetId(/* … */);
        if (x8 == 0) goto B39;
        if (x21 == 0) goto B39;
        _ = Mysekai.NPCAvatarPresenter.Position;
        Mysekai.NPCAvatarAITalkDataFactory.CreateAfterEditTalkData(/* … */);
        if (x20 == 0) goto B39;
        Mysekai.NPCAvatarAIModel.SetAITalkDataDirectly(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        if (x20 == 0) goto B37;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        Mysekai.MysekaiUtility.GetRotateTime(/* … */);
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B39;
        Mysekai.NPCAvatarPresenter.DoLookAtAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B37:

    B38:
        return;

    B39:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        Mysekai.NPCTweetUtility.HideTweet(/* … */);
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ClearAITalkData);

    B3:
        UnresolvedCall();
    }

    protected override void OnUpdate()
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        if (w8 != 0) goto B6;
        TailCall(Sekai.Mysekai.AfterEditReactionLowerState.UpdateLookingAt);

    B4:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B6;
        Mysekai.NPCTweetUtility.HideTweet(/* … */);

    B6:
        return;

    B7:
        return;
    }

    private void UpdateLookingAt()
    {
        if (x0 == 0) goto B8;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B8;
        _ = Mysekai.NPCActionModel.IsRotating;
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B8;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);
        Mysekai.NPCTweetUtility.ShowTweet(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.NPCTweetUtility.PlayTweetAnimation(/* … */);

    B6:

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void UpdateTweeting()
    {
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B2;
        Mysekai.NPCTweetUtility.HideTweet(/* … */);

    B2:
        return;
    }

    public override bool get_CanInterrupt()
    {
        return Result();
    }

}
