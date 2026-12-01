// Sekai.ScreenLayerEventRanking
namespace Sekai;

class ScreenLayerEventRanking
{
    public ScreenLayerEventRanking()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private UniTask<EventRankingPageViewModel> ConnectDataService(EventRankingAPIType type)
    {
        // Async MoveNext: 804 bytes, 32 blocks, 10 conditional branches.
        // Async call: Sekai.EventRankingPageViewModel..ctor x1
        // Async call: Sekai.Service.EventRankingDataService.Connect x1
        // Generated implementations: 2, 896 bytes total.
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

    private UniTask<EventRankingPageViewModel> GetEventRankingBorder()
    {
        // Async MoveNext: 796 bytes, 31 blocks, 9 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.EventRankingPageViewModel..ctor x1
        // Async call: Sekai.Service.EventRankingDataService.GetEventRankingBorder x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Generated implementations: 2, 888 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask GetRewardCondition()
    {
        // Async MoveNext: 1020 bytes, 64 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.EventRanking.Data.EventRankingRewardData.GetRewardConditionAsync x1
        // Async call: Sekai.WorldBloomChapterUtility.IsFinalChapterEvent x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Generated implementations: 2, 1032 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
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
        // Async MoveNext: 3144 bytes, 217 blocks, 82 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.EventRanking.EventRankingContent.GetCharacterTabCurrentCharacterId x4
        // Async call: Sekai.EventRankingRewardDialog.SetContentIndex x4
        // Async call: Sekai.EventRankingRewardDialog.SetupAsync x4
        // Async call: Sekai.EventUtility.GetEventState x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x2
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Generated implementations: 2, 3156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void OnInitComponent()
    {
        // Async MoveNext: 1928 bytes, 112 blocks, 42 conditional branches.
        // Async call: Sekai.EventRanking.Data.EventRankingRewardData..ctor x1
        // Async call: Sekai.EventRanking.EventRankingContent.Initialize x1
        // Async call: Sekai.EventRanking.EventRankingContent.Refresh x1
        // Async call: Sekai.EventUtility.GetMasterEventStandbyScreenDisplayInSession x1
        // Async call: Sekai.EventUtility.GetUserEventPoint x1
        // Async call: Sekai.ScreenLayerEventRanking.GetRewardCondition x1
        // Async call: Sekai.Service.EventRankingDataService..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1940 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

}
