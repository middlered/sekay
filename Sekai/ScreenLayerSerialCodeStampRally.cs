// Sekai.ScreenLayerSerialCodeStampRally
namespace Sekai;

class ScreenLayerSerialCodeStampRally
{
    public ScreenLayerSerialCodeStampRally()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<ScreenLayerSerialCodeStampRallyPresenter>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B15;

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogError(/* … */);
        return;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        goto B7;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        ScreenLayerSerialCodeStampRallyPresenter.Setup(/* … */);
        if (x0 == 0) goto B20;
        ScreenLayerSerialCodeStampRallyPresenter.PrepareDisplay(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B20:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenLayerSerialCodeStampRallyPresenter.Dispose);

    B5:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenLayerSerialCodeStampRallyPresenter.Dispose);

    B5:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if (x8 == 0) goto B9;
        CallIndirect(x9);

    B9:
        if (x0 == 0) goto B6;
        ScreenLayerSerialCodeStampRallyPresenter.ExecuteReceiveProcess(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B6:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public UniTask<ScreenLayerSerialCodeStampRallyResult> WaitFinish()
    {
        // Async MoveNext: 992 bytes, 54 blocks, 20 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ScreenLayerSerialCodeStampRallyPresenter.get_ShouldRefreshArea x1
        // Async call: Sekai.ScreenLayerSerialCodeStampRallyResult..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1136 bytes total.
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

}
