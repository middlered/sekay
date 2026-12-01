// Sekai.VirtualBoothShop.State.FortuneState
namespace Sekai.VirtualBoothShop.State;

class FortuneState
{
    public FortuneState(VirtualBoothShopPageBase targetPage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B6;
        // cmp w11, w9
        if (ArmCondition.HS) goto B7;
        // cmp w11, w9
        if (ArmCondition.LO) goto B8;

    B5:
        // cmp x9, x8
        TailCall(Unresolved);

    B6:
        TailCall(Unresolved);

    B7:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B5;

    B8:
        TailCall(Unresolved);
    }

    private void CallGameAsync(MasterOmikujiGroup omikujiGroup, MasterOmikujiCost cost)
    {
        // Async MoveNext: 792 bytes, 44 blocks, 18 conditional branches.
        // Async call: Sekai.LotteryGame.LotteryGameUtility.RunGameAsync x1
        // Generated implementations: 2, 804 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void CheckExecute(int dataIndex)
    {
        // Generated implementations: 2, 416 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B54;
        UnresolvedCall();
        VirtualShopUtility.CanExecuteBoothShopAction(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B54;
        _ = LotteryGame.MasterOmikujiCost.ResourceType;
        Utility.UseResourceUtility.GetCostResourceName(/* … */);
        if (x22 == 0) goto B54;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B56;

    B11:
        if (w8 == 0) goto B55;
        UnresolvedCall();
        if (x0 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B56;

    B16:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B56;

    B19:
        // cmp w8, #2
        if (ArmCondition.LS) goto B55;
        UnresolvedCall();
        if (x8 == 0) goto B54;
        if (x23 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B56;

    B23:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B55;
        UnresolvedCall();
        System.String.Format(/* … */);
        WordingManager.Get(/* … */);
        VirtualShopUtility.GetBoothShopInCurrentVirtualLive(/* … */);
        VirtualShopUtility.GetValidateDateRangeTableOf(/* … */);
        if (x23 == 0) goto B54;
        if (x0 == 0) goto B54;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        _ = MasterVirtualBoothShop.BoothShopType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B50;
        if ((w8 & (1UL << 0)) == 0) goto B51;

    B29:
        if (w8 == 0) goto B52;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CP.LogUtility.LogError(/* … */);

    B35:
        if (x0 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B54;
        _ = LotteryGame.MasterOmikujiCost.ResourceType;
        if (x0 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B54;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Utility.UseResourceUtility.ShowDialog(/* … */);
        return;

    B42:
        if (w8 == 0) goto B45;
        if (x19 != 0) goto B49;
        goto B46;

    B45:
        UnresolvedCall();
        if (x19 != 0) goto B49;

    B46:
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B49:
        TailCall(Sekai.VirtualShopUtility.OpenTimeOverDialog);

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B51:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void OnEnter()
    {
        // Generated implementations: 2, 52 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B56;
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.SetActive(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B56;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B56;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        VirtualShopUtility.GetBoothShopInCurrentVirtualLive(/* … */);
        VirtualShopUtility.GetValidateDateRangeTableOf(/* … */);
        if (x21 == 0) goto B56;
        if (x0 == 0) goto B56;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        _ = MasterVirtualBoothShop.BoothShopType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B52;
        if ((w8 & (1UL << 0)) == 0) goto B53;

    B14:
        if (w8 == 0) goto B54;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        CP.LogUtility.LogError(/* … */);

    B20:
        LotteryGame.LotteryGameUtility.GetMasterOmikujiGroupOf(/* … */);
        UnresolvedCall();
        LotteryGame.LotteryGameUtility.GetMasterCostsOf(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        WordingManager.Get(/* … */);
        if (w8 == 0) goto B28;
        if (x24 == 0) goto B29;

    B26:
        if (x23 != 0) goto B32;
        goto B56;

    B28:
        UnresolvedCall();
        if (x24 != 0) goto B26;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B56;

    B32:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        _ = System.DateTime.Year;
        UnresolvedCall();
        if (x23 == 0) goto B56;
        if (x0 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B58;

    B37:
        if (w8 == 0) goto B57;
        UnresolvedCall();
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B58;

    B40:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B57;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B58;

    B43:
        // cmp w8, #2
        if (ArmCondition.LS) goto B57;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B46;
        UnresolvedCall();
        if (x0 == 0) goto B58;

    B46:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B57;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B49;
        UnresolvedCall();
        if (x0 == 0) goto B58;

    B49:
        // cmp w8, #4
        if (ArmCondition.LS) goto B57;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B56;
        VirtualBoothShop.FortunePage.Setup(/* … */);
        return;

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B53:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void OnExit()
    {
        if (x20 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        VirtualBoothShop.FortunePage.Teardown(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B9:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        return;
    }

}
