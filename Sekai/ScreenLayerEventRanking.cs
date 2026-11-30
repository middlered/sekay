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
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask GetRewardCondition()
    {
        // Async MoveNext: 1056 bytes, 67 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.EventRanking.Data.EventRankingRewardData.GetRewardConditionAsync x1
        // Async call: Sekai.WorldBloomChapterUtility.IsFinalChapterEvent x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Generated implementations: 2, 1068 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        // Async MoveNext: 3184 bytes, 218 blocks, 82 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.EventRanking.EventRankingContent.GetCharacterTabCurrentCharacterId x4
        // Async call: Sekai.EventRankingRewardDialog.SetContentIndex x4
        // Async call: Sekai.EventRankingRewardDialog.SetupAsync x4
        // Async call: Sekai.EventUtility.GetEventState x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x2
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Generated implementations: 2, 3196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void OnInitComponent()
    {
        // Async MoveNext: 2120 bytes, 120 blocks, 49 conditional branches.
        // Async call: Sekai.EventRanking.Data.EventRankingRewardData..ctor x1
        // Async call: Sekai.EventRanking.EventRankingContent.Initialize x1
        // Async call: Sekai.EventRanking.EventRankingContent.Refresh x1
        // Async call: Sekai.EventUtility.GetMasterEventStandbyScreenDisplayInSession x1
        // Async call: Sekai.EventUtility.GetUserEventPoint x1
        // Async call: Sekai.Service.EventRankingDataService..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 2132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
