// Sekai.Mysekai.MysekaiGateSkinDetailInfoView
namespace Sekai.Mysekai;

class MysekaiGateSkinDetailInfoView
{
    public MysekaiGateSkinDetailInfoView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Mysekai.MysekaiGateDetailInfoViewBase<__Il2CppFullySharedGenericType>..ctor);
    }

    private UniTask<FixtureController> CreateFixtureGateAsync(CancellationToken ct)
    {
        // Async MoveNext: 956 bytes, 46 blocks, 15 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Sekai.Mysekai.FixtureController.SetupDummy x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureGateAsync x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.GetMysekaiGateFixtureId x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 2, 1048 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void Release()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.Object3DPreview.Release);

    B5:
        UnresolvedCall();
    }

    private void Setup()
    {
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        UI.CustomTextMesh.SetText(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        Mysekai.MysekaiGateSkinDetailInfoView.SetupReleaseMaterial(/* … */);
        Mysekai.MysekaiGateSkinDetailInfoView.SetupReleaseButton(/* … */);
        Mysekai.MysekaiGateSkinDetailInfoView.SetupChangeButton(/* … */);
        Mysekai.MysekaiGateSkinDetailInfoView.SetupBalloon(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public override void Setup(MysekaiGateSkinDetailInfoViewDataModel viewDataModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiGateSkinDetailInfoView.Setup);
    }

    private UniTask Setup3DPreview()
    {
        // Async MoveNext: 916 bytes, 46 blocks, 16 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: Sekai.Mysekai.MysekaiGateSkinDetailInfoView.CreateFixtureGateAsync x1
        // Async call: Sekai.Mysekai.Object3DPreview.Setup x1
        // Generated implementations: 2, 928 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupBalloon()
    {
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UIPartsBalloon.set_Enable(/* … */);
        if (x8 == 0) goto B10;
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B10;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B6:
        if (x0 == 0) goto B10;
        UIPartsBalloon.set_Enable(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(Sekai.UIPartsBalloon.set_MessageText);

    B10:
        UnresolvedCall();
    }

    private void SetupCell(int dataIndex, GameObject obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B8;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w9, w19
        if (ArmCondition.LS) goto B9;
        if (x0 == 0) goto B8;
        Mysekai.MysekaiGateLevelUpMaterialCell.Setup(/* … */);
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private void SetupChangeButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B12;
        // cmp w9, #1
        if (ArmCondition.NE) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B12;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B9:
        return;

    B10:
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B12:
        UnresolvedCall();
    }

    private void SetupReleaseButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B12;
        if ((w9 & (1UL << 0)) == 0) goto B15;
        return;

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B12;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B10:
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B12:
        UnresolvedCall();
    }

    private void SetupReleaseMaterial()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B15:
        UnresolvedCall();
    }

}
