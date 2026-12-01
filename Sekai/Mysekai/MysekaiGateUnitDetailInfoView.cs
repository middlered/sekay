// Sekai.Mysekai.MysekaiGateUnitDetailInfoView
namespace Sekai.Mysekai;

class MysekaiGateUnitDetailInfoView
{
    public MysekaiGateUnitDetailInfoView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Mysekai.MysekaiGateDetailInfoViewBase<__Il2CppFullySharedGenericType>..ctor);
    }

    public UniTask PlayLevelUpEffectAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1092 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void RefreshGateChangeIntervalBalloon()
    {
        if (x8 == 0) goto B10;
        Mysekai.MysekaiGateUtility.IsAllowedToChangeGate(/* … */);
        if (w0 == 0) goto B3;
        if (x20 == 0) goto B7;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B10:
        return;

    B3:
        if (x8 == 0) goto B7;
        Mysekai.MysekaiGateUnitDetailInfoViewDataModel.GetChangeGateWaitingTime(/* … */);
        if (x20 == 0) goto B7;
        UIPartsBalloon.set_MessageText(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B7:
        UnresolvedCall();
    }

    public override void Release()
    {
        if (x19 == 0) goto B3;
        if (x0 == 0) goto B3;
        Mysekai.Object3DPreview.Release(/* … */);
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        TailCall(Sekai.Extensions.TransformExtensions.DestroyAllChildren);

    B3:
        UnresolvedCall();
    }

    private void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UI.CustomTextMesh.SetText(/* … */);
        if (x22 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B18;
        Mysekai.MysekaiGateUnitDetailLevelUpView.Setup(/* … */);
        if (x8 == 0) goto B18;
        if (x21 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        Mysekai.MysekaiGateUnitDetailInfoView.SetupLevelUpMaterialView(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UIPartsBalloon.set_Enable(/* … */);
        Mysekai.MysekaiGateUnitDetailInfoView.RefreshGateChangeIntervalBalloon(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        Mysekai.MysekaiGateUnitDetailInfoView.SetupSettingButton(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public override void Setup(MysekaiGateUnitDetailInfoViewDataModel viewDataModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiGateUnitDetailInfoView.Setup);
    }

    private void SetupBalloon()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        UIPartsBalloon.set_Enable(/* … */);
        TailCall(Sekai.Mysekai.MysekaiGateUnitDetailInfoView.RefreshGateChangeIntervalBalloon);

    B3:
        UnresolvedCall();
    }

    private void SetupLevelUpMaterialView()
    {
        if (x8 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(Sekai.Mysekai.MysekaiGateUnitDetailLevelUpMaterialView.Setup);

    B10:
        UnresolvedCall();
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
        TailCall(Sekai.Mysekai.MysekaiGateUnitDetailInfoView.RefreshGateChangeIntervalBalloon);
    }

}
