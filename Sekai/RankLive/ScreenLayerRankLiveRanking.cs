// Sekai.RankLive.ScreenLayerRankLiveRanking
namespace Sekai.RankLive;

class ScreenLayerRankLiveRanking
{
    public ScreenLayerRankLiveRanking()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Service.RankLiveRankingDataService>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private UniTask<EventRankingPageViewModel> ConnectDataService(EventRankingAPIType type)
    {
        // Async MoveNext: 800 bytes, 32 blocks, 10 conditional branches.
        // Async call: Sekai.EventRankingPageViewModel..ctor x1
        // Async call: Sekai.Service.RankLiveRankingDataService.Connect x1
        // Generated implementations: 2, 892 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnClickReward(EventRankingContent.PageType pageType, bool existsScore, int rank)
    {
        // Async MoveNext: 1028 bytes, 60 blocks, 23 conditional branches.
        // Async call: Sekai.RankLiveRewardDialog.SetContentIndex x1
        // Async call: Sekai.RankLiveRewardDialog.Setup x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 1040 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        // Async MoveNext: 1200 bytes, 66 blocks, 25 conditional branches.
        // Async call: Sekai.EventRanking.EventRankingContent.Initialize x1
        // Async call: Sekai.EventRanking.EventRankingContent.Refresh x1
        // Async call: Sekai.OutGameController.PlayBgm x1
        // Async call: Sekai.RankMatchUtility.GetMasterRankMatchSeasonLast x1
        // Async call: Sekai.RankMatchUtility.GetUserRankMatchSeasonLast x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0xfa
        if (ArmCondition.EQ) goto B15;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0xfd
        if (ArmCondition.EQ) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B16;
        OutGameController.PlayBgm(/* … */);

    B15:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B16:
        UnresolvedCall();
    }

}
