// Sekai.GachaBonusProvisionRateGroupContent
namespace Sekai;

class GachaBonusProvisionRateGroupContent
{
    public GachaBonusProvisionRateGroupContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.GachaContentBase..ctor);
    }

    private int GetInitialTabIndex(List<MasterGachaBonusItemReceivableRewardGroup> rewardGroups)
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<GachaBonusProvisionRateGroupContent.<>c__DisplayClass12_0>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UserDataManager.GetGachaBonusPoint(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        // cmn w0, #1
        return Result();

    B7:
        UnresolvedCall();
    }

    private void Initialize(MasterGacha master)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B48;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B48:
        UnresolvedCall();
        if (x8 == 0) goto B43;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B43;
        MasterDataManager.GetMasterGachaBonusItemReceivableRewardGroupsByGroupId(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        if (x1 != 0) goto B53;
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B53:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        GachaBonusProvisionRateGroupContent.GetInitialTabIndex(/* … */);
        if (x8 == 0) goto B43;
        if (x21 == 0) goto B43;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B14:
        if (x0 == 0) goto B43;
        UI.UIPartsSelectorCellBase<object>.SetActive(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B14;

    B16:
        if (x20 == 0) goto B43;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B40;

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        // cmp w22, w9
        if (ArmCondition.HS) goto B44;
        UnresolvedCall();
        CallConstructor<UIPartsSelectorCell.ViewData>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B43;
        UnresolvedCall();
        if (x26 == 0) goto B43;
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B45;

    B26:
        if (w8 == 0) goto B44;
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        WordingManager.GetFormat(/* … */);
        if (x25 == 0) goto B43;
        UnresolvedCall();
        if (x19 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B45;
        // cmp w22, w8
        if (ArmCondition.HS) goto B44;
        UnresolvedCall();
        if (x24 == 0) goto B43;
        UI.UIPartsSelectorCellBase<object>.SetActive(/* … */);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B43;
        GachaRecollectionProvisionRateContent.SetGachaBonusRewardGroupMaster(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B43;
        // cmp w22, w8
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B43;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B19;

    B40:
        if (x0 == 0) goto B43;
        UI.UIPartsTabGroup.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B43;
        UnresolvedCall();
        return;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsTargetTab(MasterGachaBonusItemReceivableRewardGroup rewardGroup)
    {
        if (x1 == 0) goto B2;
        _ = ApiData.MasterGachaBonusItemReceivableRewardGroup.GachaBonusRewardType;
        // cmp w8, #2
        return Result();

    B2:
        UnresolvedCall();
    }

    private void OnTabSelect(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, w20
        if (ArmCondition.EQ) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B16;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B16;

    B8:
        // cmp w21, w8
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        // cmp w20, w21
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B8;

    B16:
        UnresolvedCall();

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B15:
        return;
    }

    private void SetCanvasGroupAlpha(float alpha)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public override UniTask Setup(MasterGacha master)
    {
        // Async MoveNext: 1160 bytes, 75 blocks, 30 conditional branches.
        // Async call: Sekai.GachaBonusProvisionRateGroupContent.Initialize x1
        // Async call: Sekai.GachaBonusProvisionRateGroupContent.SetCanvasGroupAlpha x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Generated implementations: 2, 1172 bytes total.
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

}
