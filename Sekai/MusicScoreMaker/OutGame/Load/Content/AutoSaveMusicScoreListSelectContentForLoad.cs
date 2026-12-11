// Sekai.MusicScoreMaker.OutGame.Load.Content.AutoSaveMusicScoreListSelectContentForLoad
namespace Sekai.MusicScoreMaker.OutGame.Load.Content;

class AutoSaveMusicScoreListSelectContentForLoad
{
    public AutoSaveMusicScoreListSelectContentForLoad()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>..ctor);
    }

    private void ExecuteLoad()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = System.Threading.CancellationToken.None;
        if (x19 == 0) goto B7;

    B23:
        MusicScoreMaker.OutGame.Created.Content.AutoSaveMusicScoreListSelectModel.GetLoadResultBySelected(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.RequestTransitionToInGame);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.None;
        if (x19 != 0) goto B23;

    B7:
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogError);

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;
    }

    private UniTask ExecuteWithLoadingAsync(Func<CancellationToken, UniTask> modelOperation, CancellationToken ct)
    {
        // Async MoveNext: 1596 bytes, 97 blocks, 37 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewBase<object>.PlayLoadingInAsync x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 1608 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnLoad()
    {
        TailCall(Sekai.MusicScoreMaker.OutGame.Load.Content.AutoSaveMusicScoreListSelectContentForLoad.ExecuteLoad);
    }

    protected override UniTask OnPostBootAsync(CancellationToken ct)
    {
        // Async MoveNext: 1776 bytes, 107 blocks, 45 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.Content.AutoSaveMusicScoreListSelectView.Refresh x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Load.Content.AutoSaveMusicScoreListSelectContentForLoad.ExecuteWithLoadingAsync x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 3, 1980 bytes total.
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

    protected override UniTask OnPostSetupAsync(CancellationToken ct)
    {
        // Async MoveNext: 1100 bytes, 59 blocks, 25 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.Content.AutoSaveMusicScoreListSelectView.Setup x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override UniTask OnPreBootAsync(CancellationToken ct)
    {
        // Async MoveNext: 1088 bytes, 70 blocks, 29 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewBase<object>.InitializeLoading x1
        // Generated implementations: 2, 1100 bytes total.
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

    private void OnSelectedSlotCell(int slotNumber)
    {
        if (x21 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x22 == 0) goto B12;
        // cmp w9, #1
        if (ArmCondition.LT) goto B41;
        goto B37;

    B36:
        // cmp x23, w9, sxtw
        if (ArmCondition.GE) goto B39;

    B37:
        if (x0 == 0) goto B36;
        // cmp w8, w20
        MusicScoreMaker.Outgame.AutoSaveMusicScoreSlotCellData.ApplySelected(/* … */);
        goto B36;

    B39:
        if (x8 == 0) goto B12;

    B41:
        // cmp w20, #0
        if (x0 == 0) goto B12;
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.Content.AutoSaveMusicScoreListSelectView.RefreshSlotSelected);

    B12:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
