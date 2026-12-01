// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreInfoContent
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class MusicScoreInfoContent
{
    public MusicScoreInfoContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>..ctor);
    }

    public override void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.Dispose(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>.Dispose);

    B4:
        UnresolvedCall();
    }

    private UniTask LoadAndSetupMusicScoreAsync(CancellationToken ct)
    {
        // Async MoveNext: 3692 bytes, 229 blocks, 94 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewBase<object>.FinishLoading x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewBase<object>.PlayLoadingInAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.FadeInAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.SetupForDetail x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 3704 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask LoadMusicScoreDataCoreAsync(CancellationToken ct)
    {
        // Async MoveNext: 940 bytes, 45 blocks, 16 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.ConvertToMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateBookmarkedIdSet x1
        // Async call: Sekai.Service.CustomMusicScorePublishedSearchByIdService..ctor x1
        // Async call: Sekai.Service.CustomMusicScorePublishedSearchByIdService.ExecuteAsync x1
        // Generated implementations: 2, 952 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnDecideButtonClicked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfo.AppliedMusicScoreData;
        if (x0 == 0) goto B12;
        if (x20 == 0) goto B13;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.TransitionForPlay(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnMusicScoreDeleted(string id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.RemoveDeletedMusicScoreFromLocalCache(/* … */);
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if (x19 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B10:
        UnresolvedCall();
    }

    protected override void OnPause()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.OnPause(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>.OnPause);

    B4:
        UnresolvedCall();
    }

    protected override UniTask OnPostBootAsync(CancellationToken ct)
    {
        // Async MoveNext: 1564 bytes, 92 blocks, 38 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.RemoveDeletedMusicScoreFromLocalCache x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.ShowMusicScoreDeletedError x1
        // Async call: System.Action..ctor x1
        // Async call: System.String.IsNullOrEmpty x1
        // Generated implementations: 3, 1776 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override UniTask OnPostExitAsync(CancellationToken ct)
    {
        // Async MoveNext: 1096 bytes, 69 blocks, 29 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.Dispose x1
        // Generated implementations: 2, 1108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override UniTask OnPreBootAsync(CancellationToken ct)
    {
        // Async MoveNext: 2432 bytes, 156 blocks, 65 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.FadeOutAsync x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 2444 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnResume()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>.OnResume(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.OnResumeForDetail);

    B4:
        UnresolvedCall();
    }

    private void OnToCreatorButtonClicked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfo.AppliedMusicScoreData;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopBootData>(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>.PushContentWithTapGuard);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.CancelPrepareSyncPlayback);

    B2:
        UnresolvedCall();
    }

    protected override UniTask PlayBootAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 2324 bytes, 138 blocks, 57 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>.PlayBootAnimationAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.FadeInAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.SetupForDetail x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 2336 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool get_ShouldLoadMusicScoreData()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        if (x8 == 0) goto B4;
        System.String.IsNullOrEmpty(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
