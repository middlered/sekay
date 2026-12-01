// Sekai.Mysekai.GreetingLowerState
namespace Sekai.Mysekai;

class GreetingLowerState
{
    public GreetingLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private bool IsMatchCharacter(MasterMysekaiCharacterTalkTweetGreeting greeting)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterMysekaiCharacterTalkTweetWithoutRelatedTalk(/* … */);
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B8;
        // cmp w9, w8

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private bool IsMatchCondition(MasterMysekaiCharacterTalkTweetGreeting greeting, int visitCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterMysekaiGreetingConditon(/* … */);
        if (x0 == 0) goto B8;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        // cmp w9, w19
        if (w8 == 0) goto B8;
        // cmp w8, w19
        // ccmp w9, w19, #0, gt

    B8:
        return Result();

    B9:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        // cmp w8, w9
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    protected override void OnEnter()
    {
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
        if (x0 == 0) goto B39;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        if (x0 == 0) goto B39;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);
        Mysekai.GreetingLowerState.SelectGreetingTweetId(/* … */);
        if (w0 == 0) goto B34;
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        Mysekai.NPCAvatarAIModel.SetTweetId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterMysekaiCharacterTalkTweet(/* … */);
        if (x0 == 0) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        if (x22 == 0) goto B15;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x21 == 0) goto B39;
        Mysekai.NPCAvatarPresenter.SetIKTarget(/* … */);
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B39;
        Mysekai.NPCAvatarPresenter.DoLookAtAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B15:
        Mysekai.GreetingLowerState.SetExpressions(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B39;
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        UnresolvedCall();
        CallConstructor<Mysekai.TweetHUDEvent>(/* … */);
        if (x21 == 0) goto B39;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x0 == 0) goto B39;
        Mysekai.NPCAvatarPresenter.ChangeAnimation(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if (x0 == 0) goto B39;
        Mysekai.NPCAvatarPresenter.ShowEmoticonAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B23:
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        Mysekai.NPCAvatarAIModel.SetTweetType(/* … */);
        goto B34;

    B26:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B28:
        if (w8 == 0) goto B37;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        CP.LogUtility.LogError(/* … */);

    B34:
        return;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B39:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        UnresolvedCall();
        CallConstructor<Mysekai.TweetHUDEvent>(/* … */);
        if (x20 == 0) goto B15;
        Mysekai.EventDispatcher.Publish(/* … */);

    B6:
        if (x0 == 0) goto B15;
        Mysekai.NPCAvatarPresenter.ResetFacial(/* … */);
        if (x0 == 0) goto B15;
        Mysekai.NPCAvatarPresenter.HideEmoticonAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B15;
        Mysekai.NPCAvatarPresenter.SetIKTarget(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.NPCAvatarAIModel.SetTweetType(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.NPCAvatarAIModel.SetGreeting(/* … */);
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.NPCAvatarModel.SetCompleteFirstTalk);

    B15:
        UnresolvedCall();
    }

    protected override void OnUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;
        if (w8 != 0) goto B4;
        TailCall(Sekai.Mysekai.GreetingLowerState.UpdateGreeting);

    B3:

    B4:
        return;
    }

    private int SelectGreetingTweetId()
    {
        // Generated implementations: 2, 172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetAllMysekaiGreeting(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMysekaiCharacterTalkTweetWithoutRelatedTalk(/* … */);
        if (x0 == 0) goto B11;
        goto B11;

    B10:

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private void SetExpressions(MasterMysekaiCharacterTalkTweet masterTweet)
    {
        if (x1 == 0) goto B8;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x0 == 0) goto B8;
        Mysekai.NPCAvatarPresenter.ChangeEyePattern(/* … */);

    B4:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ChangeLipSyncPattern);

    B8:
        UnresolvedCall();
    }

    private void UpdateGreeting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (x20 == 0) goto B8;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B8;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x21 == 0) goto B26;
        Mysekai.NPCAvatarPresenter.SetIKTarget(/* … */);
        // fcmp s0, s1
        if (ArmCondition.GT) goto B10;
        goto B14;

    B8:
        if (x0 == 0) goto B26;
        Mysekai.NPCAvatarPresenter.SetIKTarget(/* … */);
        // fcmp s0, s1
        if (ArmCondition.LE) goto B14;

    B10:
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        UnresolvedCall();
        CallConstructor<Mysekai.TweetHUDEvent>(/* … */);
        if (x21 == 0) goto B26;
        Mysekai.EventDispatcher.Publish(/* … */);

    B14:
        if (x20 == 0) goto B23;
        if (x0 == 0) goto B26;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        // fcmp s0, s1
        if (ArmCondition.GT) goto B24;

    B23:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B25;

    B24:

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    public override bool get_CanInterrupt()
    {
        return Result();
    }

}
