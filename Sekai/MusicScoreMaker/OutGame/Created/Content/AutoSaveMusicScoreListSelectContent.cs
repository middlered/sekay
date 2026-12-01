// Sekai.MusicScoreMaker.OutGame.Created.Content.AutoSaveMusicScoreListSelectContent
namespace Sekai.MusicScoreMaker.OutGame.Created.Content;

class AutoSaveMusicScoreListSelectContent
{
    public AutoSaveMusicScoreListSelectContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>..ctor);
    }

    private void CreateRestartProcess()
    {
        // Generated implementations: 1, 184 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.Threading.CancellationToken.None;
        if (x20 == 0) goto B24;
        MusicScoreMaker.OutGame.Created.Content.AutoSaveMusicScoreListSelectModel.GetLoadResultBySelected(/* … */);
        if (x0 == 0) goto B12;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetMenuBGMName(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        SoundManager.AddUnloadIgnoreSoundBundle(/* … */);
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.RequestTransitionToInGame(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B24;
        TailCall(Unresolved);

    B12:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B14:
        if (w8 == 0) goto B22;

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
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B24:
        UnresolvedCall();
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

    private void OnCreateRestart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.ExecuteWithPublishLimitConfirmation);
    }

    protected override UniTask OnPostBootAsync(CancellationToken ct)
    {
        // Async MoveNext: 1776 bytes, 107 blocks, 45 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.Content.AutoSaveMusicScoreListSelectContent.ExecuteWithLoadingAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.Content.AutoSaveMusicScoreListSelectView.Refresh x1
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
        if (ArmCondition.LT) goto B26;
        goto B22;

    B21:
        // cmp x23, w9, sxtw
        if (ArmCondition.GE) goto B24;

    B22:
        if (x0 == 0) goto B21;
        // cmp w8, w20
        MusicScoreMaker.Outgame.AutoSaveMusicScoreSlotCellData.ApplySelected(/* … */);
        goto B21;

    B24:
        if (x8 == 0) goto B12;

    B26:
        // cmp w20, #0
        if (x0 == 0) goto B12;
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.Content.AutoSaveMusicScoreListSelectView.RefreshSlotSelected);

    B12:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 3.
}
