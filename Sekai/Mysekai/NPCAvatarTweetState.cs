// Sekai.Mysekai.NPCAvatarTweetState
namespace Sekai.Mysekai;

class NPCAvatarTweetState
{
    public NPCAvatarTweetState(NPCAvatarPresenter presenter, NPCAvatarModel model, CancellationToken ct)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected override void OnEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        Mysekai.NPCAvatarPresenter.IsDisposed(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        UnresolvedCall();
        CallConstructor<Mysekai.TweetHUDEvent>(/* … */);
        if (x20 == 0) goto B11;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x0 == 0) goto B11;
        Mysekai.NPCAvatarPresenter.HideEmoticonAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetTweetType);

    B11:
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

    B2:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x8 != 0) goto B8;
        goto B31;

    B5:
        if (x8 == 0) goto B31;
        if (x9 == 0) goto B31;
        if (w9 == 0) goto B19;

    B8:
        if (x0 == 0) goto B31;
        Mysekai.NPCAvatarAIModel.SetTweetType(/* … */);
        if (x0 == 0) goto B31;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterMysekaiCharacterTalkTweet(/* … */);
        UnresolvedCall();
        Mysekai.NPCAvatarTweetState.SetExpressions(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B31;
        if (x9 == 0) goto B31;
        if (x0 == 0) goto B31;
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B31;
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        UnresolvedCall();
        CallConstructor<Mysekai.TweetHUDEvent>(/* … */);
        if (x20 == 0) goto B31;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B19:
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B21:
        if (w8 == 0) goto B29;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        TailCall(CP.LogUtility.LogError);

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B31:
        UnresolvedCall();
    }

    protected override void OnUpdateState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B28;
        if (w8 == 0) goto B10;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B28;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B10;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B28;
        // cmp w8, #3
        if (ArmCondition.NE) goto B16;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B12;

    B16:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetTweetType);

    B12:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B31;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        Mysekai.NPCAvatarPresenter.ChangeAnimation(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        _ = Mysekai.NPCAvatarPresenter.UniqueID;
        if (x20 == 0) goto B28;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x8 == 0) goto B28;
        if (x1 == 0) goto B27;
        if (x0 == 0) goto B28;
        Mysekai.NPCAvatarPresenter.ShowEmoticonAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B27:
        return;

    B31:
        if (ArmCondition.GT) goto B16;

    B14:
        return;

    B28:
        UnresolvedCall();
    }

    private void SetExpressions(MasterMysekaiCharacterTalkTweet masterMysekaiCharacterTalkTweet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B32;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B20;
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B6:
        if (w8 == 0) goto B26;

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
        if (w0 == 0) goto B22;

    B12:
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B14:
        if (w8 == 0) goto B30;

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
        if (x0 == 0) goto B32;
        Mysekai.NPCAvatarPresenter.ChangeEyePattern(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B12;

    B22:
        if (x0 == 0) goto B32;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ChangeLipSyncPattern);

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B32:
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
