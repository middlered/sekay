// Sekai.CustomProfile.TotalPowerContentView
namespace Sekai.CustomProfile;

class TotalPowerContentView
{
    public TotalPowerContentView()
    {
        TailCall(Sekai.CustomProfile.GeneralContentViewBase..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 1, 264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B5:
        UnresolvedCall();
    }

    private TotalPowerDataModel CreateDetailDialogTotalPowerDataModel()
    {
        TailCall(Sekai.EventUtility.CreateCurrentEventTotalPowerDataModel);
    }

    private TotalPowerDataModel CreateTotalPowerDataModel()
    {
        TailCall(Sekai.EventUtility.CreateCurrentEventTotalPowerDataModel);
    }

    public void Initialize(TotalPowerDataModel totalPowerData)
    {
        TailCall(Unresolved);
    }

    public override void Release()
    {
        return;
    }

    public override void Setup(GetAnotherProfileResponse source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x0 != 0) goto B9;
        EventUtility.CreateCurrentEventTotalPowerDataModel(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;

    B9:
        TotalPowerDataModel.UpdateTotalPower(/* … */);
        if (x0 == 0) goto B6;
        TotalPowerDataModel.CreateTotalPowerViewData(/* … */);
        if (x27 == 0) goto B6;
        DeckTotalPowerView.Setup(/* … */);
        EventUtility.CreateCurrentEventTotalPowerDataModel(/* … */);
        if (x0 == 0) goto B6;
        TotalPowerDataModel.UpdateTotalPower(/* … */);
        UnresolvedCall();
        CallConstructor<TotalPowerDetailDialog.ViewData>(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public override void Setup(GetUserProfileResponse source)
    {
        if ((w8 & (1UL << 0)) == 0) goto B100;
        if (w8 == 0) goto B101;

    B96:
        CustomProfile.CustomProfileUtility.TryTakeOutDeckDataFrom(/* … */);
        if (w0 == 0) goto B102;

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        if (w9 == 0) goto B90;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B90;
        // cmp w9, #2
        if (ArmCondition.LS) goto B90;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B90;
        // cmp w9, #4
        if (ArmCondition.LS) goto B90;
        if (x19 == 0) goto B46;
        UnresolvedCall();
        if (x8 == 0) goto B46;
        if (x27 == 0) goto B23;
        if (x24 == 0) goto B84;
        goto B18;

    B17:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B46;

    B18:
        // cmp w9, w8
        if (ArmCondition.GE) goto B107;
        if (x21 != 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B17;

    B100:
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
        if (w8 != 0) goto B96;

    B101:
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.TryTakeOutDeckDataFrom(/* … */);
        if (w0 != 0) goto B5;

    B102:
        if (x0 != 0) goto B104;
        EventUtility.CreateCurrentEventTotalPowerDataModel(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B46;

    B104:
        TotalPowerDataModel.UpdateTotalPower(/* … */);
        EventUtility.CreateCurrentEventTotalPowerDataModel(/* … */);
        if (x0 == 0) goto B46;
        TotalPowerDataModel.UpdateTotalPower(/* … */);
        UnresolvedCall();
        CallConstructor<TotalPowerDetailDialog.ViewData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B46;
        DeckTotalPowerView.SetEmpty(/* … */);
        goto B133;

    B23:
        // cmp w8, #0
        if (ArmCondition.GT) goto B46;

    B107:
        if (x24 == 0) goto B46;
        UnresolvedCall();
        if (x0 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LT) goto B113;

    B109:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w9 == 0) goto B111;
        CardUtility.GetMasterCard(/* … */);
        if (x0 != 0) goto B32;
        goto B33;

    B111:
        UnresolvedCall();
        CardUtility.GetMasterCard(/* … */);
        if (x0 == 0) goto B33;

    B32:
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B33:
        // cmp x19, x8
        if (ArmCondition.HS) goto B90;
        UnresolvedCall();
        // cmp x19, x8
        if (ArmCondition.LT) goto B109;

    B113:
        if (x27 == 0) goto B46;
        if (x19 == 0) goto B46;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B46;
        if (x23 == 0) goto B47;

    B40:
        // cmp w19, w8
        if (ArmCondition.GE) goto B48;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B46;
        // cmp w19, w9
        if (ArmCondition.HS) goto B90;
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterAreaItemLevels(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 != 0) goto B40;

    B46:
        UnresolvedCall();

    B47:
        // cmp w8, #1
        if (ArmCondition.GE) goto B88;

    B48:
        // cmp w8, #1
        if (ArmCondition.LT) goto B77;

    B117:
        // cmp w19, w8
        if (ArmCondition.HS) goto B90;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B120;
        UnresolvedCall();

    B120:
        CardUtility.GetTotalPower(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w19, w8
        if (ArmCondition.HS) goto B90;
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        // cmp w19, w8
        if (ArmCondition.HS) goto B90;
        CardUtility.GetAreaItemBuffList(/* … */);
        // cmp w19, w8
        if (ArmCondition.HS) goto B90;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CardUtility.GetAreaItemPower(/* … */);
        if (x10 == 0) goto B46;
        // cmp w9, #1
        if (ArmCondition.LT) goto B66;
        // cmp w19, w8
        if (ArmCondition.HS) goto B90;
        if (x11 == 0) goto B46;

    B63:
        if (x21 == 0) goto B46;
        // cmp w11, w12
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B63;

    B66:

    B67:
        // cmp w19, w8
        if (ArmCondition.HS) goto B90;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        CardUtility.GetCharacterRankBonusPower(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w19, w8
        if (ArmCondition.HS) goto B90;
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        UserDataManager.GetCard(/* … */);
        // cmp w19, w8
        if (ArmCondition.HS) goto B90;
        CardUtility.GetGateBonus(/* … */);
        // cmp w19, w8
        if (ArmCondition.HS) goto B90;
        CardUtility.GetFixtureBonus(/* … */);
        // cmp w19, w8
        if (ArmCondition.LT) goto B117;
        goto B78;

    B77:

    B78:
        if (w8 != 0) goto B127;
        UnresolvedCall();

    B127:
        HonorUtility.GetTotalPowerBuff(/* … */);
        if (x0 != 0) goto B129;
        EventUtility.CreateCurrentEventTotalPowerDataModel(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B46;

    B129:
        TotalPowerDataModel.UpdateTotalPower(/* … */);
        if (x0 == 0) goto B46;
        TotalPowerDataModel.CreateTotalPowerViewData(/* … */);
        if (x20 == 0) goto B46;
        DeckTotalPowerView.Setup(/* … */);
        EventUtility.CreateCurrentEventTotalPowerDataModel(/* … */);
        if (x0 == 0) goto B46;
        TotalPowerDataModel.UpdateTotalPower(/* … */);
        UnresolvedCall();
        CallConstructor<TotalPowerDetailDialog.ViewData>(/* … */);
        UnresolvedCall();

    B133:
        return;

    B83:
        UnresolvedCall();
        UnresolvedCall();

    B84:
        // cmp w8, #1
        if (ArmCondition.LT) goto B46;
        if (x21 != 0) goto B87;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B87:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B88:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B46;
        if (w9 != 0) goto B91;

    B90:
        UnresolvedCall();

    B91:
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterAreaItemLevels(/* … */);
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
