// Sekai.Mysekai.ScreenLayerMysekaiGate
namespace Sekai.Mysekai;

class ScreenLayerMysekaiGate
{
    public ScreenLayerMysekaiGate()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.ScreenLayerMysekaiGatePresenter>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
        // cmp w1, #1
        if (ArmCondition.NE) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B11:
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGatePresenter.Release);

    B2:
        return;
    }

    protected override void OnInitComponent()
    {
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGate.Setup);
    }

    private UniTask OnLevelUpGate()
    {
        // Async MoveNext: 1188 bytes, 82 blocks, 34 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiGatePresenter.PlayLevelUpEffectAsync x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiGatePresenter.Refresh x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Generated implementations: 2, 1200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask OnSkinReleased(MysekaiGateSkinModel mysekaiGateSkinModel)
    {
        // Async MoveNext: 1400 bytes, 95 blocks, 38 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Mysekai.MysekaiGateSkinReleaseDialog.Setup x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiGatePresenter.PlaySkinReleaseEffectAsync x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiGatePresenter.Refresh x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: Sekai.WordingManager.Get x1
        // Generated implementations: 2, 1412 bytes total.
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

    private void Setup()
    {
        // Generated implementations: 2, 388 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.MonoBehaviour.destroyCancellationToken;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGatePresenter.Setup);

    B4:
        UnresolvedCall();
    }

}
