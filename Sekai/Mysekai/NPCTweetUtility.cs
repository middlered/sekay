// Sekai.Mysekai.NPCTweetUtility
namespace Sekai.Mysekai;

class NPCTweetUtility
{
    public static int ApplyCommonSomeCharacterTweetExpression(MasterMysekaiCharacterTalk masterTalk, MasterMysekaiCharacterTalkTweet masterTweet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        if (x19 == 0) goto B6;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return Result();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMysekaiTalkSomeCharacterTimelineByTalkId(/* … */);
        if (x0 == 0) goto B6;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B6;
        _ = Mysekai.NPCHFSMController.EnableFileLog;
        if (w0 == 0) goto B18;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        Mysekai.NPCAvatarEyeDataStore.FindBy(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.NPCAvatarDefaultFacialDataStore.FindBy(/* … */);
        Mysekai.NPCAvatarEyeDataStore.FindBy(/* … */);

    B18:
        Mysekai.NPCAvatarPresenter.ChangeEyePattern(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        Mysekai.NPCAvatarDefaultFacialDataStore.FindBy(/* … */);
        goto B24;

    B22:
        return Result();

    B23:

    B24:
        Mysekai.NPCAvatarPresenter.ChangeLipSyncPattern(/* … */);
        Mysekai.NPCAvatarPresenter.SetTweetExpressionLocked(/* … */);
        return Result();

    B25:
        UnresolvedCall();
    }

    private static bool CanApplyTweetExpression(NPCAvatarPresenter presenter, string patternName)
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        if (x19 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public static void FlushLog()
    {
        return;
    }

    public static void HideTweet(NPCAvatarPresenter presenter, NPCAvatarModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        Mysekai.NPCAvatarPresenter.IsDisposed(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B9;
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        UnresolvedCall();
        CallConstructor<Mysekai.TweetHUDEvent>(/* … */);
        if (x21 == 0) goto B9;
        Mysekai.EventDispatcher.Publish(/* … */);
        Mysekai.NPCAvatarPresenter.HideEmoticonAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetTweetType);

    B9:
        UnresolvedCall();
    }

    public static void InitLog()
    {
        return;
    }

    public static void Log(string message)
    {
        return;
    }

    public static void PlayTweetAnimation(NPCAvatarPresenter presenter, MasterMysekaiCharacterTalkTweet master)
    {
        if (x1 == 0) goto B5;
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarPresenter.ChangeAnimation(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        Mysekai.NPCAvatarPresenter.ShowEmoticonAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B5:
        UnresolvedCall();
    }

    public static void ResetTweetExpression(int characterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ResetFacial);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public static MasterMysekaiCharacterTalkTweet ShowTweet(NPCAvatarPresenter presenter, NPCAvatarModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B23;
        if (x0 == 0) goto B23;
        Mysekai.NPCAvatarAIModel.SetTweetType(/* … */);
        if (x20 == 0) goto B23;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        if (x8 == 0) goto B23;
        if (w21 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterMysekaiCharacterTalkTweet(/* … */);
        if (x0 == 0) goto B22;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        Mysekai.NPCAvatarPresenter.ChangeEyePattern(/* … */);

    B12:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        Mysekai.NPCAvatarPresenter.ChangeLipSyncPattern(/* … */);

    B15:
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.position;
        goto B20;

    B17:
        goto B22;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        UnresolvedCall();
        CallConstructor<Mysekai.TweetHUDEvent>(/* … */);
        if (x22 == 0) goto B23;
        Mysekai.EventDispatcher.Publish(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
    }

}
