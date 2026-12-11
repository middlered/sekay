// Sekai.GachaUtility
namespace Sekai;

class GachaUtility
{
    public static bool CanExecute(MasterGachaBehavior behavior)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B9;
        UserDataManager.GetGacha(/* … */);
        if (w8 == 0) goto B7;
        if (x0 == 0) goto B8;
        // cmp w8, w9
        return Result();

    B7:
        return Result();

    B8:
        // cmp w8, w9
        return Result();

    B9:
        UnresolvedCall();
    }

    public static bool CanExecute(MasterGachaBehavior behavior, MasterColorfulPass colorfulPass)
    {
        if (x0 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        UserDataManager.GetGacha(/* … */);
        if (w8 == 0) goto B8;
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B9;
        goto B10;

    B8:
        return Result();

    B9:

    B10:
        // cmp w8, w9
        return Result();

    B11:
        UnresolvedCall();
    }

    public static bool CanExecute(MasterGachaBehavior behavior, MasterColorfulPassV2 colorfulPassV2)
    {
        if (x0 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        UserDataManager.GetGacha(/* … */);
        if (w8 == 0) goto B8;
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B9;
        goto B10;

    B8:
        return Result();

    B9:

    B10:
        // cmp w8, w9
        return Result();

    B11:
        UnresolvedCall();
    }

    public static bool CanExecuteColorfulPassDailyFreeSpinGacha(MasterGachaBehavior behavior, out int dailySpinLimit)
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        // cmp w8, #3
        if (ArmCondition.NE) goto B23;
        if (w8 == 0) goto B8;

    B7:
        return Result();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B7;
        _ = UserColorfulPassV2.HasColorfulPass;
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterColorfulPassV2(/* … */);
        if (x0 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x1 != 0) goto B31;
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B24;
        goto B32;

    B23:
        return Result();

    B24:

    B32:
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        TimeUtility.IsDateChange(/* … */);
        return Result();

    B26:
        UnresolvedCall();
    }

    public static bool CanExecuteColorfulPassGacha(MasterGachaBehavior behavior, MasterColorfulPassV2 masterColorfulPassV2)
    {
        if (x0 == 0) goto B8;
        if (w8 == 0) goto B7;
        return Result();

    B7:
        TailCall(Sekai.MasterGachaBehavior.IsAvailable);

    B8:
        UnresolvedCall();
    }

    public static bool CanSpinAnyColorfulPassOrDailyFreeGacha()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        GachaUtility.GetOpenedMasterGachaMap(/* … */);
        if (x0 == 0) goto B4;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public static bool CanSpinColorfulPassOrDailyFreeGacha(MasterGacha master)
    {
        // Generated implementations: 2, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        if (x20 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x20 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B17:
        UnresolvedCall();
    }

    public static MasterGachaBehavior CheckReSpinGachaBehavior(MasterGacha masterGacha, MasterGachaBehavior spinMasterGachaBehavior)
    {
        // Generated implementations: 3, 160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B76;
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

    B76:
        UnresolvedCall();
        CallConstructor<GachaUtility.<>c__DisplayClass17_0>(/* … */);
        if (x21 == 0) goto B54;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        if (x9 == 0) goto B54;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B52;
        if (x8 == 0) goto B54;
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B15:
        goto B19;

    B56:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B57:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        // cmp w25, w22
        if (ArmCondition.GE) goto B52;
        if ((w8 & (1UL << 0)) == 0) goto B52;
        if (x20 == 0) goto B54;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B62;
        if (x20 != 0) goto B66;
        goto B63;

    B62:
        UnresolvedCall();
        if (x20 != 0) goto B66;

    B63:
        if (w10 != 0) goto B65;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B66:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B68;
        if (x20 != 0) goto B72;
        goto B69;

    B68:
        UnresolvedCall();
        if (x20 != 0) goto B72;

    B69:
        if (w10 != 0) goto B71;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B72:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B52;
        _ = MasterGachaBehavior.CostResourceType;
        GachaUtility.GetHaveGachaResourceQuantity(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B47;
        goto B48;

    B73:
        if ((w9 & (1UL << 0)) != 0) goto B48;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        // cmp w21, w22
        if (ArmCondition.LT) goto B52;
        if ((w8 & (1UL << 0)) != 0) goto B75;

    B52:

    B75:
        return Result();

    B54:
        UnresolvedCall();
    }

    private static bool EnableGachaBonusReward(MasterGachaBehavior behavior, GachaBonusRewardType targetType, bool isPaidFirstUse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterGacha(/* … */);
        if (x0 == 0) goto B14;
        if (w8 == 0) goto B13;
        GachaUtility.GetNextGachaBonusSelectReward(/* … */);
        if (x0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        UserDataManager.GetGachaBonusPoint(/* … */);
        GachaUtility.GetPredictedGachaBonusPoint(/* … */);
        if (x23 == 0) goto B14;
        // fcmp s0, s1

    B12:
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public static bool EnableGachaBonusRewardSelectCard(MasterGachaBehavior behavior, bool isPaidFirstUse)
    {
        TailCall(Sekai.GachaUtility.EnableGachaBonusReward);
    }

    public static bool EnableGachaBonusRewardSelectItem(MasterGachaBehavior behavior, bool isPaidFirstUse)
    {
        TailCall(Sekai.GachaUtility.EnableGachaBonusReward);
    }

    public static APIErrorHandleActionAssign ErrorHandledGachaSpin(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (x8 == 0) goto B13;
        // cmp w8, #0xc8
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #0x199
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B9:
        return Result();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    public static APICoreParam ExecuteGiftGachaWishAPI(int gachaId, int giftGachaExchangeId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<PutUserGiftGachaWishAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B4;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static APICoreParam ExecuteSpinAPI(int gachaId, MasterGachaBehavior behavior, bool isPaidFirstUse, APICore<A, B>.OnAPIEventHandler onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        GachaUtility.EnableGachaBonusReward(/* … */);
        if (w0 == 0) goto B4;
        TailCall(Sekai.GachaUtility.ExecuteSpinSelectedCardAPI);

    B4:
        GachaUtility.EnableGachaBonusReward(/* … */);
        if (w0 == 0) goto B6;
        TailCall(Sekai.GachaUtility.ExecuteSpinSelectedItemAPI);

    B6:
        UnresolvedCall();
        CallConstructor<UserGachaRequest>(/* … */);
        if (x22 == 0) goto B32;
        if (x21 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterGacha(/* … */);
        if (x0 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;
        GachaUtility.TryGetRemainSpinCount(/* … */);
        // cmp w23, w8
        if (ArmCondition.GE) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterGacha(/* … */);
        if (x0 == 0) goto B32;
        if (x24 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        goto B22;

    B21:
        // cmp w25, w8
        if (ArmCondition.GE) goto B28;

    B22:
        if (x9 == 0) goto B32;
        // cmp w23, w10
        if (ArmCondition.LT) goto B21;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        // cmp w25, w8
        if (ArmCondition.HS) goto B33;
        if (x8 == 0) goto B32;

    B28:
        UnresolvedCall();
        CallConstructor<PutUserGachaSpecifySpinCountAPI>(/* … */);
        goto B30;

    B29:
        UnresolvedCall();
        CallConstructor<PutUserGachaAPI>(/* … */);

    B30:
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B32;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        return Result();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

    public static APICoreParam ExecuteSpinSelectedCardAPI(int gachaId, MasterGachaBehavior behavior, bool isPaidFirstUse, APICore<A, B>.OnAPIEventHandler onFinished)
    {
        // Generated implementations: 2, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B38;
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

    B38:
        UnresolvedCall();
        CallConstructor<GachaUtility.<>c__DisplayClass23_0>(/* … */);
        UnresolvedCall();
        CallConstructor<UserGachaRequest>(/* … */);
        if (x22 == 0) goto B32;
        if (x21 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterGacha(/* … */);
        if (x23 == 0) goto B32;
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B32;
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterGacha(/* … */);
        if (x0 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;
        GachaUtility.TryGetRemainSpinCount(/* … */);
        // cmp w25, w8
        if (ArmCondition.GE) goto B29;
        if (x8 == 0) goto B32;
        if (x26 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;
        goto B21;

    B20:
        // cmp w27, w8
        if (ArmCondition.GE) goto B27;

    B21:
        if (x9 == 0) goto B32;
        // cmp w25, w10
        if (ArmCondition.LT) goto B20;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        // cmp w27, w8
        if (ArmCondition.HS) goto B33;
        if (x8 == 0) goto B32;

    B27:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<PutUserGachaSelectedCardSpecifySpinCountAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B32;
        goto B37;

    B29:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<PutUserGachaSelectedCardAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B32;

    B37:
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        return Result();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

    public static APICoreParam ExecuteSpinSelectedItemAPI(int gachaId, MasterGachaBehavior behavior, bool isPaidFirstUse, APICore<A, B>.OnAPIEventHandler onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserGachaRequest>(/* … */);
        if (x21 == 0) goto B33;
        if (x22 == 0) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterGacha(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B33;
        ApplicationLocalSettings.GetGachaBonusSelectedItemId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterGacha(/* … */);
        if (x0 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        GachaUtility.TryGetRemainSpinCount(/* … */);
        // cmp w25, w8
        if (ArmCondition.GE) goto B28;
        if (x24 == 0) goto B33;
        if (x27 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        goto B19;

    B37:
        // cmp w28, w8
        if (ArmCondition.GE) goto B25;

    B19:
        if (x9 == 0) goto B33;
        // cmp w25, w10
        if (ArmCondition.LT) goto B37;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        // cmp w28, w8
        if (ArmCondition.HS) goto B34;
        if (x8 == 0) goto B33;

    B25:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B33;
        ApplicationLocalSettings.SetGachaBonusSelectedItemId(/* … */);
        Extensions.ApplicationLocalSettingsExtensions.SaveToStorage(/* … */);
        UnresolvedCall();
        CallConstructor<PutUserGachaSelectedItemSpecifySpinCountAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B33;
        goto B44;

    B28:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x24 == 0) goto B33;
        if (x0 == 0) goto B33;
        ApplicationLocalSettings.SetGachaBonusSelectedItemId(/* … */);
        Extensions.ApplicationLocalSettingsExtensions.SaveToStorage(/* … */);
        UnresolvedCall();
        CallConstructor<PutUserGachaSelectedItemAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B33;

    B44:
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        return Result();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
    }

    public static bool ExistExecuteLimit(MasterGachaBehavior behavior)
    {
        if (x0 == 0) goto B5;
        // cmp w8, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    public static bool ExistSpinLimit(MasterGacha gacha)
    {
        if (x0 == 0) goto B2;
        // cmp w8, #0

    B2:
        return Result();
    }

    public static bool ExistSpinLimit(MasterGachaBehavior behavior)
    {
        if (x0 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterGacha(/* … */);
        if (x0 == 0) goto B6;
        // cmp w8, #0

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static long GetBeginnerGachaEndTime(MasterGacha master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.TimestampToDateTime(/* … */);
        if (x19 == 0) goto B10;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        System.DateTime.AddHours(/* … */);
        TimeUtility.DateTimeToTimestamp(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    public static string GetCostResourceTypeName(ResourceType costResourceType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #0xf
        if (ArmCondition.EQ) goto B14;
        // cmp w19, #7
        if (ArmCondition.EQ) goto B13;
        // cmp w19, #6
        if (w8 == 0) goto B15;

    B12:
        TailCall(Sekai.WordingManager.Get);

    B13:
        if (w8 != 0) goto B12;
        goto B15;

    B14:
        if (w8 != 0) goto B12;

    B15:
        UnresolvedCall();
        TailCall(Sekai.WordingManager.Get);
    }

    public static float GetFixedRarityRate(MasterGacha gacha, GachaBehaviourType behaviorType, CardRarityType rarity)
    {
        GachaUtility.TryGetRarityRateOf(/* … */);
        GachaUtility.TryGetRarityRateOf(/* … */);
        GachaUtility.TryGetRarityRateOf(/* … */);
        GachaUtility.TryGetRarityRateOf(/* … */);
        // cmp w21, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w21, #1
        if (ArmCondition.NE) goto B6;
        // cmp w20, #5
        if (ArmCondition.EQ) goto B9;
        // cmp w20, #4
        if (ArmCondition.EQ) goto B8;
        // cmp w20, #3
        if (ArmCondition.NE) goto B6;
        return Result();

    B6:
        GachaUtility.TryGetRarityRateOf(/* … */);
        return Result();

    B7:
        return Result();

    B8:
        return Result();

    B9:
        return Result();
    }

    public static int GetHaveGachaResourceQuantity(ResourceType resourceType, int resourceId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<GachaUtility.<>c__DisplayClass10_0>(/* … */);
        if (x20 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = ChargedCurrency.Total;
        // cmp w19, #0xf
        if (ArmCondition.EQ) goto B16;
        // cmp w19, #7
        if (ArmCondition.EQ) goto B19;
        // cmp w19, #6
        if (ArmCondition.NE) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        TailCall(Sekai.ChargedCurrency.get_Total);

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B20;

    B19:
        return Result();

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    public static MasterGachaBehavior GetLowerCostThen(MasterGachaBehavior behavior)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B35;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterGacha(/* … */);
        if (x0 == 0) goto B34;
        if (x8 == 0) goto B35;
        goto B8;

    B7:
        if (x8 == 0) goto B35;

    B8:
        // cmp w22, w9
        if (ArmCondition.GE) goto B34;
        if (x8 == 0) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        // cmp w25, w21
        if (ArmCondition.LT) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B7;

    B26:
        if (x8 == 0) goto B35;
        // cmp w22, w9
        if (ArmCondition.HS) goto B36;
        if (x9 == 0) goto B35;
        // cmp w10, w11
        if (ArmCondition.NE) goto B7;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        goto B31;

    B41:
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B43:
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B31:
        if (x8 == 0) goto B35;
        // cmp w22, w9
        if (ArmCondition.HS) goto B36;

    B34:
        return Result();

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

    public static MasterGachaCeilExchange GetMasterGachaCeilExchangeByCeilItemId(int masterCeilItemId)
    {
        // Generated implementations: 2, 224 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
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

    B17:
        UnresolvedCall();
        CallConstructor<GachaUtility.<>c__DisplayClass21_0>(/* … */);
        if (x19 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterGachaCeilExchangeSummaryMap(/* … */);
        if (x0 == 0) goto B12;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x20 != 0) goto B11;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public static MasterGacha GetMasterGachaFrom(MasterGachaBehavior behavior)
    {
        if (x0 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MasterDataManager.GetMasterGacha);

    B5:
        UnresolvedCall();
    }

    public static MasterGacha GetMasterGachaOf(int gachaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterGacha);

    B4:
        UnresolvedCall();
    }

    public static MasterGachaBonusItemReceivableRewardGroup GetNextGachaBonusRewardSelectCard(MasterGacha master)
    {
        TailCall(Sekai.GachaUtility.GetNextGachaBonusSelectReward);
    }

    public static MasterGachaBonusItemReceivableRewardGroup GetNextGachaBonusRewardSelectItem(MasterGacha master)
    {
        TailCall(Sekai.GachaUtility.GetNextGachaBonusSelectReward);
    }

    public static MasterGachaBonusItemReceivableRewardGroup GetNextGachaBonusSelectReward(MasterGacha master, GachaBonusRewardType targetType)
    {
        // Generated implementations: 3, 352 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B25;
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

    B25:
        UnresolvedCall();
        CallConstructor<GachaUtility.<>c__DisplayClass62_0>(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        _ = MasterGacha.ExistsItemReceivableGachaBonus;
        if (w8 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UserDataManager.GetGachaBonusPoint(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterGachaBonusItemReceivableRewardGroupMap(/* … */);
        if (w9 == 0) goto B20;
        if (x1 != 0) goto B24;
        goto B21;

    B20:
        UnresolvedCall();
        if (x1 != 0) goto B24;

    B21:
        if (w10 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    public static Dictionary<int, MasterGachaCeilExchangeSummary> GetOpenedMasterCeilExchangeSummaryMap()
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterGachaCeilExchangeSummaryMap(/* … */);
        if (x0 == 0) goto B19;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B7;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x19 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B7;

    B19:
        goto B21;

    B20:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static Dictionary<int, MasterGacha> GetOpenedMasterGachaMap()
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterGachaMap(/* … */);
        if (x0 == 0) goto B29;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B36;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B58:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B7;
        _ = MasterGacha.Type;
        // cmp w0, #2
        if (ArmCondition.NE) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        if (x8 == 0) goto B33;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TimeUtility.IsWithinTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x19 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B7;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.ExistsMasterGachaTabChild(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x19 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B7;

    B29:
        goto B31;

    B30:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        return Result();

    B32:
        UnresolvedCall();
        goto B38;

    B33:
        UnresolvedCall();
        goto B38;

    B34:
        UnresolvedCall();
        goto B38;

    B35:
        UnresolvedCall();
        goto B38;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();

    B38:
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static float GetPredictedGachaBonusPoint(MasterGacha masterGacha, MasterGachaBehavior behavior, bool isPaidFirstUse)
    {
        // Generated implementations: 3, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B72;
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

    B72:
        UnresolvedCall();
        CallConstructor<GachaUtility.<>c__DisplayClass58_0>(/* … */);
        if (x22 == 0) goto B55;
        UnresolvedCall();
        if (x20 == 0) goto B55;
        if (w8 != 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B54;

    B6:
        if (w19 == 0) goto B23;
        if (x21 == 0) goto B55;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B58;
        if (x1 != 0) goto B62;
        goto B59;

    B58:
        UnresolvedCall();
        if (x1 != 0) goto B62;

    B59:
        if (w10 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B62:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B65;
        if (x1 != 0) goto B68;
        goto B66;

    B65:
        UnresolvedCall();
        if (x1 != 0) goto B68;

    B66:
        if (w10 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B68:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        // cmp x8, #0

    B23:
        GachaUtility.TryGetRemainSpinCount(/* … */);
        // cmp w0, #0
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = ClientConfig.Gacha.DefaultGachaBonusPointRate;
        _ = ClientConfig.Gacha.PaidGachaBonusPointRate;
        _ = MasterGachaBehavior.CostResourceType;
        // cmp w0, #6
        if (ArmCondition.EQ) goto B27;
        // cmp w0, #0xf
        if (ArmCondition.EQ) goto B26;
        // cmp w0, #7
        if (ArmCondition.NE) goto B38;
        goto B54;

    B26:
        goto B54;

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        if (x8 == 0) goto B55;
        if (x8 == 0) goto B55;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        if (x8 == 0) goto B55;
        if (x8 == 0) goto B55;
        if (w19 == 0) goto B43;
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        System.Math.Min(/* … */);
        goto B46;

    B38:
        _ = MasterGachaBehavior.CostResourceType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B47;
        if ((w8 & (1UL << 0)) != 0) goto B48;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B49;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B50;
        goto B51;

    B43:
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        System.Math.Min(/* … */);

    B46:
        goto B54;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B48:
        if (w8 == 0) goto B41;

    B49:
        if ((w8 & (1UL << 0)) != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        CP.LogUtility.LogError(/* … */);

    B54:
        return Result();

    B55:
        UnresolvedCall();
    }

    public static int GetRarityTotalWeight(MasterGacha gacha, CardRarityType rarity, bool useFixedBonusWeight)
    {
        // Generated implementations: 2, 172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<GachaUtility.<>c__DisplayClass49_0>(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterGachaBonus(/* … */);
        if ((w9 & (1UL << 0)) == 0) goto B17;
        if (x0 == 0) goto B17;

    B17:
        if (x9 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.Sum);

    B12:

    B13:
        UnresolvedCall();
    }

    public static string GetResourceIconName(ResourceType costResourceType, int costResourceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #0xf
        if (ArmCondition.NE) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetGachaTicket(/* … */);
        // cmp x0, #0
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static Texture2D GetTicketResourceTex(int ticketId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetGachaTicket(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.AssetManager.LoadAssetBundle<object>);

    B6:
        UnresolvedCall();
    }

    public static bool HasBonus(int cardId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CardUtility.GetMasterCard(/* … */);
        if (x0 == 0) goto B6;

    B3:
        // cmp w8, #4
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CardUtility.GetMasterCard(/* … */);
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static bool HasRarity4Behaviour(MasterGacha gacha)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        if (x20 == 0) goto B8;

    B5:
        if (x19 == 0) goto B11;

    B6:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Exists);

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B6;

    B11:
        UnresolvedCall();
    }

    public static bool IsAvailable(MasterGacha master)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public static bool IsBeginnerGachaExecuted(MasterGacha master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        _ = MasterGacha.Type;
        // cmp w0, #2
        if (ArmCondition.NE) goto B14;
        _ = MasterGacha.GachaBehaviorsByGroupFilters;
        if (x0 == 0) goto B13;

    B6:
        // cmp w20, w8
        if (ArmCondition.GE) goto B15;
        _ = MasterGacha.GachaBehaviorsByGroupFilters;
        if (x0 == 0) goto B13;
        // cmp w20, w8
        if (ArmCondition.HS) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B13;
        if (x0 == 0) goto B13;
        UserDataManager.GetGacha(/* … */);
        if (x0 != 0) goto B16;
        _ = MasterGacha.GachaBehaviorsByGroupFilters;
        if (x0 != 0) goto B6;

    B13:
        UnresolvedCall();

    B14:

    B15:
        return Result();

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    public static bool IsColorfulPassGacha(MasterGachaBehavior masterGachaBehavior)
    {
        if (x0 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (w8 == 0) goto B8;

    B7:
        return Result();

    B8:
        // cmp w8, #4
        return Result();

    B9:
        UnresolvedCall();
    }

    public static bool IsDailyFreeSpinGacha(MasterGachaBehavior masterGachaBehavior)
    {
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        // cmp w8, #3
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private static bool IsDisablePrizeGacha(MasterGacha master)
    {
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;
        GachaUtility.TryGetRemainSpinCount(/* … */);
        if (w0 == 0) goto B4;
        // cmp w8, #1

    B4:
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsGachaExecuted(int gachaId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;

    B6:
        MasterDataManager.GetMasterGacha(/* … */);
        if (x0 == 0) goto B17;
        if (x19 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B11;

    B10:
        // cmp w20, w8
        if (ArmCondition.GE) goto B16;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B17;
        if (x0 == 0) goto B17;
        UserDataManager.GetGacha(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, #0
        if (ArmCondition.LE) goto B10;
        return Result();

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    public static bool IsNeedDisplayGacha(MasterGacha master)
    {
        // Generated implementations: 2, 92 bytes total.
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

    B2:
        if (x19 == 0) goto B31;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        goto B17;

    B5:
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        GachaUtility.TryGetRemainSpinCount(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;

    B8:
        if (w8 == 0) goto B34;
        if (x1 == 0) goto B12;

    B33:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        goto B16;

    B34:
        UnresolvedCall();
        if (x1 != 0) goto B33;

    B12:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        UserDataManager.GetGachaTickets(/* … */);
        if (x22 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;
        goto B36;

    B22:
        // cmp w23, w8
        if (ArmCondition.GE) goto B4;

    B36:
        UnresolvedCall();
        CallConstructor<GachaUtility.<>c__DisplayClass19_0>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B31;
        if (x0 == 0) goto B31;
        MasterDataManager.GetGachaTicket(/* … */);
        if (x19 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        _ = MasterGachaTicket.GachaDisplayType;
        if (w0 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B22;
        // cmp w8, #0
        if (ArmCondition.LE) goto B22;

    B16:

    B17:
        return Result();

    B31:
        UnresolvedCall();
    }

    public static bool IsPublishedBeginnerGacha(long currentAt, MasterGacha master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        _ = MasterGacha.Type;
        // cmp w0, #2
        if (ArmCondition.NE) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (w9 == 0) goto B20;
        TimeUtility.IsWithinTime(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B21;

    B19:
        return Result();

    B15:
        return Result();

    B20:
        UnresolvedCall();
        TimeUtility.IsWithinTime(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B21:
        GachaUtility.GetBeginnerGachaEndTime(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        TimeUtility.IsWithinTime(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public static bool IsRequiredColorfulPassV2Gacha(MasterGachaBehavior masterGachaBehavior)
    {
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        // cmp w8, #0
        // ccmp w9, #4, #0, eq
        // ccmp w9, #3, #4, ne
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static void ResetGachaBonusSelectedItem(MasterGacha masterGacha)
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x19 == 0) goto B3;
        if (x0 == 0) goto B3;
        ApplicationLocalSettings.SetGachaBonusSelectedItemId(/* … */);
        TailCall(Sekai.Extensions.ApplicationLocalSettingsExtensions.SaveToStorage);

    B3:
        UnresolvedCall();
    }

    public static void ResetRecollectionGachaSelectedCard(MasterGacha masterGacha)
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x19 == 0) goto B3;
        if (x0 == 0) goto B3;
        ApplicationLocalSettings.SetRecollectionGachaSelectedCardId(/* … */);
        TailCall(Sekai.Extensions.ApplicationLocalSettingsExtensions.SaveToStorage);

    B3:
        UnresolvedCall();
    }

    public static bool ShouldShowRemainSpinCountView(MasterGacha gacha)
    {
        if (x0 == 0) goto B5;
        // cmp w8, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    public static void ShowFreeGachaConfirmDialog(MasterGacha masterGacha, MasterGachaBehavior masterBehavor, Action<bool, MasterGachaBehavior> onClickOK)
    {
        TailCall(Sekai.Utility.UseResourceUtility.ShowFreeGachaConfirmDialog);
    }

    public static void ShowGachaBonusRewardItemSelectDialog(MasterGacha masterGacha, MasterGachaBehavior masterBehavor, Action<bool, bool, MasterGachaBehavior> onClickOK)
    {
        // Generated implementations: 2, 124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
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

    B11:
        UnresolvedCall();
        CallConstructor<GachaUtility.<>c__DisplayClass12_0>(/* … */);
        if (x19 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B8;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        GachaUtility.GetNextGachaBonusSelectReward(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B8;
        TailCall(Sekai.GachaBonusRewardItemSelectDialog.Setup);

    B8:
        UnresolvedCall();
    }

    public static void ShowNotEnoughCurrencyDialog(int useCurrency, int nowCurrency, MasterGacha masterGacha, MasterGachaBehavior master)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B47;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B11;

    B7:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:

    B11:
        WordingManager.Get(/* … */);

    B12:
        if (x22 == 0) goto B47;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        // cmp w8, #0
        if (ArmCondition.GT) goto B19;
        GachaUtility.TryGetRemainSpinCount(/* … */);
        if (w0 == 0) goto B19;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        System.Math.Min(/* … */);

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B47;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B47;
        if (x23 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B25:
        if (w8 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B28:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B31:
        // cmp w8, #2
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        if (x22 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B34:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B48;
        UnresolvedCall();
        if (x24 == 0) goto B47;
        Common2ButtonDialog.SetWordingText(/* … */);
        _ = MasterGachaBehavior.CostResourceType;
        NotEnoughCurrencyDialog.SetUp(/* … */);
        return;

    B37:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        MasterDataManager.GetGachaTicket(/* … */);
        if (x0 == 0) goto B47;
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B43:
        goto B12;

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        goto B12;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UseCurrencyDialog ShowUseCurrencyDialog(MasterGacha masterGacha, MasterGachaBehavior masterBehavor, Action<bool, bool, MasterGachaBehavior> onClickOK)
    {
        // Generated implementations: 2, 304 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<GachaUtility.<>c__DisplayClass11_0>(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        _ = MasterGacha.ExistAnyGachaBonus;
        GachaUtility.EnableGachaBonusReward(/* … */);
        if (w0 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<GachaUtility.<>c__DisplayClass11_1>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        Utility.UseResourceUtility.ShowSelectedCardUseResourceConfirmDialog(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 != 0) goto B14;
        goto B16;

    B9:
        if (x0 == 0) goto B16;
        _ = MasterGacha.ExistAnyGachaBonus;
        GachaUtility.EnableGachaBonusReward(/* … */);
        if (w0 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<GachaUtility.<>c__DisplayClass11_2>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        Utility.UseResourceUtility.ShowSelectedItemUseResourceConfirmDialog(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B16;

    B14:
        SelectedUseResourceConfirmDialogBase.RemoveAllAndAddSelectButtonListener(/* … */);
        return Result();

    B15:
        TailCall(Sekai.Utility.UseResourceUtility.ShowDialog);

    B16:
        UnresolvedCall();
    }

    public static void TransitionSpinAnimation(UserGachaResponse response, MasterGacha masterGacha, MasterGachaBehavior behavior)
    {
        // Generated implementations: 1, 340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<GachaUtility.<>c__DisplayClass15_0>(/* … */);
        if (x19 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        _ = ScreenManager.Instance;
        if (x20 == 0) goto B8;
        ScreenManager.DisableTapScreen(/* … */);
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B8;
        TailCall(Sekai.ScreenManager.WhiteOut);

    B8:
        UnresolvedCall();
    }

    public static UniTask TransitionSpinAnimationAsync(MasterCard card, bool hasCard, ScreenLayerBackground.BackgroundType backgroundType = (ScreenLayerBackground.BackgroundType)1)
    {
        // Async MoveNext: 2476 bytes, 133 blocks, 51 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.OutGameController.PlayBgm x1
        // Async call: Sekai.OutGameController.PlayMenuBGM x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.ShowBackground x1
        // Async call: Sekai.ScreenManager.WhiteOut x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: Sekai.SoundManager.GetCurrentBGMName x1
        // Async call: Sekai.SoundManager.StopVoiceAll x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.WaitUntil..ctor x2
        // Generated implementations: 5, 3164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static bool TryGetExecuteLimitText(MasterGachaBehavior behavior, out string text)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        UserDataManager.GetGacha(/* … */);
        if (x0 == 0) goto B11;
        // cmp w9, #1
        if (ArmCondition.NE) goto B12;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.Get(/* … */);
        goto B17;

    B11:
        // cmp w9, #1
        if (ArmCondition.EQ) goto B8;

    B12:
        // cmp w9, #2
        if (ArmCondition.LT) goto B18;
        // cmp w21, #1
        if (ArmCondition.LT) goto B18;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);

    B17:
        UnresolvedCall();
        return Result();

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public static bool TryGetPriorityPaidJewelGachaBehavior(MasterGacha masterGacha, MasterGachaBehavior gachaBehavior, out MasterGachaBehavior priorityPaidBehavior)
    {
        // Generated implementations: 2, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B64;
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

    B64:
        UnresolvedCall();
        CallConstructor<GachaUtility.<>c__DisplayClass47_0>(/* … */);
        if (x22 == 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x20 == 0) goto B52;
        _ = MasterGacha.ExistAnyGachaBonus;
        if (w0 == 0) goto B51;
        if (x21 == 0) goto B52;
        ApplicationLocalSettings.IsPriorityPaidJewelGacha(/* … */);
        if (w0 == 0) goto B51;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B54;
        if (x1 != 0) goto B56;
        goto B11;

    B54:
        UnresolvedCall();
        if (x1 != 0) goto B56;

    B11:
        if (w9 != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B56:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        if (x8 == 0) goto B52;
        if (x8 == 0) goto B52;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        _ = ChargedCurrency.Total;
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        goto B60;

    B27:
        goto B51;

    B28:
        goto B32;

    B59:

    B60:
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B61:
        if ((w9 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        // cmp w24, w22
        if (ArmCondition.LT) goto B51;
        if ((w8 & (1UL << 0)) == 0) goto B51;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        // cmp w21, w22
        if (ArmCondition.LT) goto B51;
        if ((w8 & (1UL << 0)) == 0) goto B51;
        UnresolvedCall();

    B51:
        return Result();

    B52:
        UnresolvedCall();
    }

    public static bool TryGetRarityRateOf(MasterGacha gacha, CardRarityType rarity, out float rate, LotteryType lotteryType = (LotteryType)4)
    {
        // Generated implementations: 3, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B22;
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

    B22:
        UnresolvedCall();
        CallConstructor<GachaUtility.<>c__DisplayClass48_0>(/* … */);
        if (x23 == 0) goto B20;
        if (x20 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B18;
        // cmp w8, #4
        if (ArmCondition.NE) goto B9;
        if (w8 == 0) goto B12;
        if (x21 != 0) goto B16;
        goto B13;

    B9:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x8 == 0) goto B19;
        goto B17;

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Sum(/* … */);

    B17:

    B18:
        return Result();

    B19:
        goto B18;

    B20:
        UnresolvedCall();
    }

    public static bool TryGetRemainExecuteCount(MasterGachaBehavior behavior, out int remainCount)
    {
        if (x0 == 0) goto B10;
        // cmp w23, #1
        if (ArmCondition.LT) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        UserDataManager.GetGacha(/* … */);
        if (x0 == 0) goto B7;
        goto B8;

    B7:

    B8:

    B14:
        // cmp w23, #0
        return Result();

    B10:
        UnresolvedCall();
    }

    public static bool TryGetRemainSpinCount(MasterGacha gacha, out int remainCount)
    {
        if (x0 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        if (x8 == 0) goto B24;
        goto B5;

    B21:

    B4:
        if (x8 == 0) goto B24;

    B5:
        // cmp w25, w9
        if (ArmCondition.GE) goto B15;
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        UserDataManager.GetGacha(/* … */);
        if (x0 == 0) goto B4;
        if (x8 == 0) goto B24;
        // cmp w25, w9
        if (ArmCondition.HS) goto B19;
        if (x9 != 0) goto B21;

    B24:
        UnresolvedCall();

    B15:
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B18;

    B17:

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public static bool TryGetRemainSpinCount(MasterGachaBehavior behavior, out int remainCount)
    {
        if (x0 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterGacha(/* … */);
        if (x0 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterGacha(/* … */);
        if (x0 == 0) goto B32;
        if (x8 == 0) goto B32;
        goto B13;

    B29:

    B12:
        if (x8 == 0) goto B32;

    B13:
        // cmp w25, w9
        if (ArmCondition.GE) goto B23;
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        UserDataManager.GetGacha(/* … */);
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B32;
        // cmp w25, w9
        if (ArmCondition.HS) goto B27;
        if (x9 != 0) goto B29;

    B32:
        UnresolvedCall();

    B23:
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        goto B26;

    B25:

    B26:
        return Result();

    B27:
        UnresolvedCall();
    }

    public static bool TryGetSpinLimitText(MasterGachaBehavior behavior, out string text, out int remainCountValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x21 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterGacha(/* … */);
        GachaUtility.TryGetRemainSpinCount(/* … */);
        if (x22 == 0) goto B17;
        // cmp w22, #1
        if (ArmCondition.LT) goto B16;
        // cmp w21, #1
        if (ArmCondition.LT) goto B12;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B15;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        WordingManager.Get(/* … */);

    B15:
        UnresolvedCall();

    B16:
        // cmp w22, #0
        return Result();

    B17:
        UnresolvedCall();
    }

}
