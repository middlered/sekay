// Sekai.ScreenLayerCrystalShop
namespace Sekai;

class ScreenLayerCrystalShop
{
    public ScreenLayerCrystalShop()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;
    }

    private UniTaskVoid OnBootAsync(ScreenLayer.BootArgBase bootArg)
    {
        // Async MoveNext: 2428 bytes, 166 blocks, 75 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.Initialize x1
        // Async call: Sekai.Mysekai.MysekaiUtility.HideMysekaiMultiplayUI x1
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Async call: Sekai.ScreenManager.AddScreen x1
        // Async call: Sekai.ScreenManager.GetBootData<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.IsActiveScreen x3
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x7
        // Async call: Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.ChangeToShopHeader x1
        // Async call: System.Action..ctor x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 3, 2528 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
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
        if (x0 == 0) goto B5;
        TailCall(Sekai.CrystalShop.CrystalShopContent.OnExited);

    B5:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        CrystalShop.CrystalShopContent.Setup(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        // cmp w8, #8
        if (ArmCondition.NE) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.MysekaiQualitySettings.SetImageQuality(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
        goto B22;

    B10:
        UnresolvedCall();
        goto B22;
        goto B15;
        goto B15;
        goto B15;
        goto B15;

    B15:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B21;
        UnresolvedCall();
        if (x19 == 0) goto B23;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        TailCall(CP.LogUtility.LogError);

    B21:
        UnresolvedCall();
        UnresolvedCall();

    B22:

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        CrystalShop.CrystalShopContent.SaveReadHistory(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        // cmp w8, #8
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Core.Rendering.RenderConfig.ApplyMysekaiRP(/* … */);

    B10:
        Mysekai.MysekaiQualitySettings.SetImageQuality(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B11:
        UnresolvedCall();
    }

}
