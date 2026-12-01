// Sekai.ScreenLayerSoloLiveMusicSelectBase
namespace Sekai;

class ScreenLayerSoloLiveMusicSelectBase
{
    protected ScreenLayerSoloLiveMusicSelectBase()
    {
        TailCall(Sekai.ScreenLayerMusicSelectBase..ctor);
    }

    private void CancelShuffleCts()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        TailCall(Unresolved);
    }

    private UniTask ExecuteShuffle<T>(T picked, CancellationToken ct)
    {
        if (x8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected void ForceStopShuffle()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        UnresolvedCall();
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicSelect.ResetScrollVelocity);

    B5:
        UnresolvedCall();
    }

    protected override MenuScreenType GetNextUIForward()
    {
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayerMusicSelectBase.OnBoot);
    }

    public override void OnClickDecide()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.ScreenLayerMusicSelectBase.OnClickDecide);
    }

    protected override void OnClickFilter()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.ScreenLayerMusicSelectBase.OnClickFilter);
    }

    public void OnClickMusicAchievement()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.ScreenLayerSoloLiveMusicSelectBase.OpenMusicAchievementDialog);
    }

    protected void OnClickShuffleButton()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B8;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B8;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        _ = System.Threading.CancellationTokenSource.Token;
        ScreenLayerSoloLiveMusicSelectBase.ExecuteShuffle<object>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    protected override void OnDifficultyUpdating()
    {
        ScreenLayerMusicSelectBase.OnDifficultyUpdating(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        UnresolvedCall();
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicSelect.ResetScrollVelocity);

    B5:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        ScreenLayerMusicSelectBase.OnExited(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        UnresolvedCall();
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicSelect.ResetScrollVelocity);

    B5:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        ScreenLayerMusicSelectBase.OnInitComponent(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        UnresolvedCall();
        if (x0 == 0) goto B6;
        MusicSelect.ResetScrollVelocity(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.MusicSelect.RefreshJackets);

    B6:
        UnresolvedCall();
    }

    protected override void OnSelectCellCategoryTabList(CategoryTabType data)
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        UnresolvedCall();
        if (x0 == 0) goto B5;
        MusicSelect.ResetScrollVelocity(/* … */);
        TailCall(Sekai.ScreenLayerMusicSelectBase.OnSelectCellCategoryTabList);

    B5:
        UnresolvedCall();
    }

    protected virtual void OnShuffleEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        ScreenLayerFreeLiveCellPhone.HideShuffleView(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.EnableTapScreen(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.MusicSelect.SetUserInteractable);

    B8:
        UnresolvedCall();
    }

    protected virtual void OnShuffleStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        ScreenLayerFreeLiveCellPhone.ShowShuffleView(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.DisableTapScreen(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.MusicSelect.SetUserInteractable);

    B8:
        UnresolvedCall();
    }

    public void OpenMusicAchievementDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.MusicAchievementsDialog.SetUp);

    B9:
        UnresolvedCall();
    }

    protected override void SetupCellPhoneView(MusicViewDataBase cellData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B15:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B6:
        if (x20 == 0) goto B11;
        _ = MusicViewDataBase.MusicId;
        if (x0 == 0) goto B13;
        _ = MasterMusicVocalModel.Id;
        if (x0 == 0) goto B13;
        _ = MusicSelectSortFilterData.SortType;
        CallIndirect(x9);
        _ = ScreenLayerMusicSelectBase.ExistsReleasedMusic;
        UnresolvedCall();
        CallConstructor<ScreenLayerFreeLiveCellPhone.MusicSelectData>(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.SetMusicData);

    B11:
        if (x0 == 0) goto B13;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.SetupEmpty);

    B13:
        UnresolvedCall();
    }

    protected bool get_IsShuffling()
    {
        return Result();
    }

    private void set_IsShuffling(bool value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 2.
}
