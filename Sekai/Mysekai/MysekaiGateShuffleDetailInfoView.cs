// Sekai.Mysekai.MysekaiGateShuffleDetailInfoView
namespace Sekai.Mysekai;

class MysekaiGateShuffleDetailInfoView
{
    public MysekaiGateShuffleDetailInfoView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Mysekai.MysekaiGateDetailInfoViewBase<__Il2CppFullySharedGenericType>..ctor);
    }

    private void RefreshGateChangeIntervalBalloon()
    {
        if (x8 == 0) goto B4;
        Mysekai.MysekaiGateUtility.IsAllowedToChangeGate(/* … */);
        if (w0 == 0) goto B5;
        if (x20 == 0) goto B9;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B4:
        return;

    B5:
        if (x8 == 0) goto B9;
        Mysekai.MysekaiGateShuffleDetailInfoViewDataModel.GetChangeGateWaitingTime(/* … */);
        if (x20 == 0) goto B9;
        UIPartsBalloon.set_MessageText(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B9:
        UnresolvedCall();
    }

    public override void Release()
    {
        if (x0 == 0) goto B2;
        Mysekai.Object3DPreview.Release(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    private void Setup()
    {
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        Mysekai.MysekaiGateShuffleDetailInfoView.RefreshGateChangeIntervalBalloon(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        Mysekai.MysekaiGateShuffleDetailInfoView.SetupSettingButton(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public override void Setup(MysekaiGateShuffleDetailInfoViewDataModel viewDataModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiGateShuffleDetailInfoView.Setup);
    }

    private void SetupBalloon()
    {
        TailCall(Sekai.Mysekai.MysekaiGateShuffleDetailInfoView.RefreshGateChangeIntervalBalloon);
    }

    private UniTask SetupPreviewAsync(MysekaiGateModel mysekaiGateModel)
    {
        // Async MoveNext: 1176 bytes, 57 blocks, 20 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Mysekai.FixtureController.SetupDummy x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureGateAsync x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.GetMysekaiGateFixtureId x1
        // Async call: Sekai.Mysekai.Object3DPreview.Setup x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 2, 1188 bytes total.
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

    private void SetupSettingButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        UnresolvedCall();
    }

    private void SetupShowDetailButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private void Update()
    {
        TailCall(Sekai.Mysekai.MysekaiGateShuffleDetailInfoView.RefreshGateChangeIntervalBalloon);
    }

}
