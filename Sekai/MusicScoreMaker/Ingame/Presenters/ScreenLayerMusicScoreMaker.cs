// Sekai.MusicScoreMaker.Ingame.Presenters.ScreenLayerMusicScoreMaker
namespace Sekai.MusicScoreMaker.Ingame.Presenters;

class ScreenLayerMusicScoreMaker
{
    public ScreenLayerMusicScoreMaker()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private UniTask CreateMusicScore(CancellationToken token)
    {
        // Async MoveNext: 2640 bytes, 192 blocks, 80 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.SetFullComboDataHash x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CreateMusicScore x3
        // Generated implementations: 2, 2652 bytes total.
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

    private void Dispose()
    {
        if (x0 == 0) goto B4;
        MusicScoreMaker.Ingame.Views.MusicScoreMakerView.Dispose(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.Dispose);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B4:
        if (x20 == 0) goto B11;
        // cmp w11, w9
        if (ArmCondition.HS) goto B8;
        // cmp w11, w9
        if (ArmCondition.LO) goto B9;

    B7:
        // cmp x9, x8
        goto B10;

    B8:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B7;

    B9:

    B10:
        UnresolvedCall();

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask OnBootAsync()
    {
        // Async MoveNext: 1956 bytes, 109 blocks, 41 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 3, 2088 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnExitScene()
    {
        ScreenLayer.OnExitScene(/* … */);
        if (x0 == 0) goto B6;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ExecuteAutoSaveMusicScore(/* … */);

    B6:
        if (x0 == 0) goto B4;
        MusicScoreMaker.Ingame.Views.MusicScoreMakerView.Dispose(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.Dispose);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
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

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B4;

    B3:
        return;

    B4:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B17;
        MusicScoreMaker.Ingame.Views.MusicScoreMakerView.ReactivatePreviewAfterTransition(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent>(/* … */);
        if (x20 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.PauseMusicEvent>(/* … */);
        if (x20 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        return;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        if (x8 == 0) goto B16;
        // cmp w8, #0xbc0
        if (ArmCondition.NE) goto B16;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        WordingManager.Get(/* … */);
        DialogUtility.ShowCommonSubWindowDialog(/* … */);

    B16:
        TailCall(Sekai.ScreenLayer.OnInitComponent);

    B17:
        UnresolvedCall();
    }

    private UniTask Setup()
    {
        // Async MoveNext: 2664 bytes, 170 blocks, 67 conditional branches.
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel..ctor x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.Create x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.RestoreQuantizeDivision x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.Setup x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ShowPreviewStartDialog x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Generated implementations: 2, 2676 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool get_IsSetupComplete()
    {
        return Result();
    }

}
