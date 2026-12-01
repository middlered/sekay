// Sekai.Mysekai.ScreenLayerMysekaiHousingCompetition
namespace Sekai.Mysekai;

class ScreenLayerMysekaiHousingCompetition
{
    public ScreenLayerMysekaiHousingCompetition()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private UniTask BootAsync(ScreenLayer.BootArgBase screenData)
    {
        // Async MoveNext: 1036 bytes, 63 blocks, 26 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.SetupAsync x1
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Generated implementations: 2, 1048 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.Dispose);

    B2:
        return;
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.Dispose);

    B2:
        return;
    }

    protected override void OnExitScene()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.Dispose(/* … */);

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.MysekaiUtility.ChangeActiveMultiPlayUI(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B14;
        if (x9 == 0) goto B16;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B10;

    B16:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B17:
        TailJumpIndirect(x3);

    B14:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.Dispose);

    B2:
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    protected override void OnInitComponent()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.RefreshView);

    B5:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiUtility.ChangeActiveMultiPlayUI(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiUtility.ChangeActiveMultiPlayUI(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;

    B6:
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B13;
        if (x9 == 0) goto B15;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B9;

    B15:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B16:
        TailJumpIndirect(x3);

    B13:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask PlayAnimationAsync()
    {
        // Async MoveNext: 1520 bytes, 101 blocks, 42 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.PlayInAnimationAsync x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.PlayStampAnimationIfNeededAsync x1
        // Generated implementations: 2, 1532 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask WillExitProcessAsync()
    {
        // Async MoveNext: 976 bytes, 63 blocks, 26 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.PlayOutAnimationAsync x1
        // Async call: Sekai.ScreenLayer.ScreenWillExitDone x1
        // Generated implementations: 2, 988 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
