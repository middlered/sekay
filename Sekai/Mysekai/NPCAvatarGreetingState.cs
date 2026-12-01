// Sekai.Mysekai.NPCAvatarGreetingState
namespace Sekai.Mysekai;

class NPCAvatarGreetingState
{
    static NPCAvatarGreetingState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public NPCAvatarGreetingState(NPCAvatarPresenter presenter, NPCAvatarModel model, CancellationToken ct)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void Complete()
    {
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        Mysekai.NPCAvatarAIModel.SetTweetType(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        Mysekai.NPCAvatarAIModel.SetGreeting(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.NPCAvatarModel.SetCompleteFirstTalk(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private bool IsMatchCharacter(MasterMysekaiCharacterTalkTweetGreeting greeting)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B19;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterMysekaiCharacterTalkTweetWithoutRelatedTalk(/* … */);
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B19;
        // cmp w9, w8
        return Result();

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        UnresolvedCall();
    }

    private bool IsMatchCharacterPhenomenaTimePeriod(MasterMysekaiCharacterTalkTweetGreetingCondition condition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x19 == 0) goto B5;
        // cmp w8, w9
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool IsMatchCharacterVisitCount(MasterMysekaiCharacterTalkTweetGreetingCondition condition, int visitCount)
    {
        if (x1 == 0) goto B5;
        // cmp w9, w2
        // cmp w8, w2
        // ccmp w9, w2, #0, gt
        // cmp w8, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool IsMatchCondition(MasterMysekaiCharacterTalkTweetGreeting greeting, int visitCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B15;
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
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        // cmp w8, w9
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    protected override void OnEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        Mysekai.NPCAvatarPresenter.IsDisposed(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        UnresolvedCall();
        CallConstructor<Mysekai.TweetHUDEvent>(/* … */);
        if (x20 == 0) goto B13;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.NPCAvatarPresenter.ResetFacial(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.NPCAvatarPresenter.HideEmoticonAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.NPCAvatarPresenter.SetIKTarget(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        Mysekai.NPCAvatarAIModel.SetTweetType(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarGreetingState.Complete);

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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        Mysekai.NPCAvatarAIModel.SetTweetType(/* … */);
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        Mysekai.NPCAvatarAIModel.SetTweetType(/* … */);
        if (x8 == 0) goto B54;
        Mysekai.NPCAvatarGreetingState.SetGreetingsTweetId(/* … */);
        if (x0 == 0) goto B54;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        if (x21 == 0) goto B14;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x20 == 0) goto B54;
        Mysekai.NPCAvatarPresenter.SetIKTarget(/* … */);
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B54;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B54;
        Mysekai.NPCAvatarPresenter.DoLookAtAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B14:
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        MasterDataManager.GetMasterMysekaiCharacterTalkTweet(/* … */);
        UnresolvedCall();
        if (x1 == 0) goto B35;
        Mysekai.NPCAvatarGreetingState.SetExpressions(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B54;
        if (x9 == 0) goto B54;
        if (x0 == 0) goto B54;
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B54;
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        UnresolvedCall();
        CallConstructor<Mysekai.TweetHUDEvent>(/* … */);
        if (x20 == 0) goto B54;
        Mysekai.EventDispatcher.Publish(/* … */);
        goto B45;

    B27:
        if (x8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B29:
        if (w8 == 0) goto B48;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        TailCall(CP.LogUtility.LogError);

    B35:
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B50;
        if ((w8 & (1UL << 0)) == 0) goto B51;

    B39:
        if (w8 == 0) goto B52;

    B40:
        if ((w8 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        CP.LogUtility.LogError(/* … */);

    B45:
        return;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B39;

    B51:
        UnresolvedCall();
        if (w8 != 0) goto B40;

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B54:
        UnresolvedCall();
    }

    protected override void OnUpdateState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B63:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B39;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        if (x0 == 0) goto B8;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B8;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x20 == 0) goto B62;
        goto B10;

    B8:
        if (x0 == 0) goto B62;

    B10:
        Mysekai.NPCAvatarPresenter.SetIKTarget(/* … */);
        if (w8 == 0) goto B14;
        // fcmp s8, s0
        if (ArmCondition.GE) goto B15;

    B12:
        if (x8 != 0) goto B16;
        goto B62;

    B14:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.LT) goto B12;

    B15:
        Mysekai.NPCAvatarGreetingState.Complete(/* … */);
        if (x8 == 0) goto B62;

    B16:
        if (x8 == 0) goto B62;
        // cmp w8, #2
        if (ArmCondition.NE) goto B39;
        if (x8 == 0) goto B40;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        if (x0 == 0) goto B62;
        Mysekai.NPCAvatarPresenter.ChangeAnimation(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        _ = Mysekai.NPCAvatarPresenter.UniqueID;
        if (x20 == 0) goto B62;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x8 == 0) goto B62;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        if (x8 == 0) goto B62;
        if (x20 == 0) goto B62;
        Mysekai.NPCAvatarPresenter.ShowEmoticonAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B28:

    B29:
        if (x0 == 0) goto B62;
        _ = Mysekai.NPCAvatarPresenter.Position;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();

    B66:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B50;

    B39:
        TailCall(Sekai.Mysekai.NPCAvatarGreetingState.Complete);

    B40:
        if (x8 == 0) goto B58;
        if ((w8 & (1UL << 0)) == 0) goto B59;

    B42:
        if (w8 == 0) goto B60;

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetTweetType);

    B50:
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        // fcmp s8, s0
        if (ArmCondition.LE) goto B57;
        // cmp w8, #1
        if (ArmCondition.NE) goto B57;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        UnresolvedCall();
        CallConstructor<Mysekai.TweetHUDEvent>(/* … */);
        if (x20 == 0) goto B62;
        Mysekai.EventDispatcher.Publish(/* … */);

    B57:
        return;

    B58:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B42;

    B59:
        UnresolvedCall();
        if (w8 != 0) goto B43;

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B62:
        UnresolvedCall();
    }

    private MasterMysekaiCharacterTalkTweetGreeting SelectTweetGreeting(int visitCount)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetAllMysekaiGreeting(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    private void SetExpressions(MasterMysekaiCharacterTalkTweet masterMysekaiCharacterTalkTweet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B20;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B28;
        if (x8 == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B39;

    B6:
        if (w8 == 0) goto B40;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B31;

    B12:
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B43;

    B14:
        if (w8 == 0) goto B44;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TailCall(CP.LogUtility.LogError);

    B20:
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B22:
        if (w8 == 0) goto B36;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        TailCall(CP.LogUtility.LogError);

    B28:
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        Mysekai.NPCAvatarPresenter.ChangeEyePattern(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B12;

    B31:
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ChangeLipSyncPattern);

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B46:
        UnresolvedCall();
    }

    private void SetGreetingsTweetId(int visitCont)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.NPCAvatarGreetingState.SelectTweetGreeting(/* … */);
        if (x0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterMysekaiCharacterTalkTweetWithoutRelatedTalk(/* … */);
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetTweetId);

    B8:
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
