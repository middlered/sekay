// Sekai.ScreenLayerInventory
namespace Sekai;

class ScreenLayerInventory
{
    public ScreenLayerInventory()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private InventoryContent.PageType GetInitialPageType(ScreenLayerInventory.BootArg.InitialBehaviour initialBehaviour)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B5;
        // cmp w19, #1
        if (ArmCondition.NE) goto B6;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w10, w9
        if (ArmCondition.LO) goto B5;
        // cmp x8, x0
        if (ArmCondition.EQ) goto B6;

    B5:
        UnresolvedCall();
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);

    B6:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B8:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        if (x8 == 0) goto B7;
        ScreenLayerInventory.GetInitialPageType(/* … */);
        if (x0 == 0) goto B7;
        // cmp w1, w8
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        Menu.InventoryContent.SelectPage(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Menu.InventoryContent.InitializeDisplay);

    B7:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        // Async MoveNext: 1168 bytes, 70 blocks, 26 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Menu.InventoryContent.Initialize x1
        // Async call: Sekai.ScreenManager.ShowBackground x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 1180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

}
