// Sekai.LiveMissionDetailDialog
namespace Sekai;

class LiveMissionDetailDialog
{
    public LiveMissionDetailDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private MissionDetailCell CreateCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    protected override void OnClickCancel()
    {
        TailJumpIndirect(x2);
    }

    protected override void OnClickOK()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        TailJumpIndirect(x2);
    }

    public void Setup(LiveMissionViewData viewData)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B80;
        if (x0 == 0) goto B6;
        _ = UserLiveMissionModel.Progress;
        if (x20 != 0) goto B7;
        goto B80;

    B6:
        if (x20 == 0) goto B80;

    B7:
        _ = MasterLiveMissionModel.Requirement;
        // cmp w22, w0
        // cmp w22, #0
        _ = MasterLiveMissionModel.Sentence;
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B80;
        CallIndirect(x9);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B80;
        CallIndirect(x9);
        _ = MasterLiveMissionModel.Exist;
        if (w0 == 0) goto B76;
        _ = MasterLiveMissionModel.Rewards;
        if (x0 == 0) goto B80;
        // cmp w8, #1
        if (ArmCondition.LT) goto B76;
        goto B18;

    B16:
        MissionDetailCell.Setup(/* … */);

    B17:
        // cmp w20, w8
        if (ArmCondition.GE) goto B76;

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B80;
        if (x0 == 0) goto B80;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B17;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B17;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if (x24 == 0) goto B80;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x0 == 0) goto B80;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B80;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B80;
        UnityEngine.GameObject.SetActive(/* … */);
        MissionDetailCell.Setup(/* … */);
        // cmp x25, x8
        if (ArmCondition.LT) goto B26;
        goto B17;

    B33:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B80;
        // cmp w8, #1
        if (ArmCondition.LT) goto B56;
        goto B41;

    B37:

    B38:
        if (x8 == 0) goto B80;
        UnresolvedCall();

    B40:
        // cmp w23, w8
        if (ArmCondition.GE) goto B56;

    B41:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x26 == 0) goto B80;
        if (x0 == 0) goto B80;
        MasterDataManager.GetMasterCostume3D(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x27 == 0) goto B80;
        if (x0 == 0) goto B80;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B80;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B37;
        // cmp w8, #2
        if (ArmCondition.NE) goto B40;
        goto B38;

    B50:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;

    B52:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B55;
        // cmp w8, #2
        if (ArmCondition.NE) goto B40;
        goto B38;

    B55:
        goto B38;

    B56:
        if (x22 == 0) goto B80;
        // cmp w8, #1
        if (ArmCondition.LT) goto B61;
        LiveMissionDetailDialog.CreateCell(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B80;
        if (x26 == 0) goto B80;
        MissionDetailCell.Setup(/* … */);

    B61:
        if (x24 == 0) goto B80;
        // cmp w8, #1
        if (ArmCondition.LT) goto B66;
        LiveMissionDetailDialog.CreateCell(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B80;
        if (x25 == 0) goto B80;
        MissionDetailCell.Setup(/* … */);

    B66:
        if (x23 == 0) goto B80;
        // cmp w8, #1
        if (ArmCondition.LT) goto B71;
        LiveMissionDetailDialog.CreateCell(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B80;
        if (x24 == 0) goto B80;
        MissionDetailCell.Setup(/* … */);

    B71:
        if (x22 == 0) goto B80;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        LiveMissionDetailDialog.CreateCell(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B80;
        if (x23 != 0) goto B16;
        goto B80;

    B76:
        if (x0 == 0) goto B80;
        // cmp x8, #0
        UI.CustomButton.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();

    B79:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B80:
        UnresolvedCall();
    }

    private UniTask SetupScrollRect()
    {
        // Async MoveNext: 1016 bytes, 63 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Generated implementations: 2, 1028 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public LiveMissionViewData get_viewData()
    {
        return Result();
    }

    private void set_viewData(LiveMissionViewData value)
    {
        TailCall(Unresolved);
    }

}
