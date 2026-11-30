// Sekai.Utility.UserDataUtility
namespace Sekai.Utility;

class UserDataUtility
{
    public static int CurrentPaidJewels()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public static int CurrentTotalJewel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.UserDataManager.get_CurrentTotalJewel);

    B4:
        UnresolvedCall();
    }

    public static int GetBoostCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B10;
        _ = ApplicationLocalSettings.EventBoostConsumeCount;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(CP.MathUtility.ClampMax);

    B5:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CP.LogUtility.LogException(/* … */);

    B10:
        return Result();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UserGacha GetGacha(int gachaId, int gachaBehaviorId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.UserDataManager.GetGacha);

    B4:
        UnresolvedCall();
    }

    public static int GetHaveCoinQuantity()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
    }

    public static int GetHaveQuantity(UserResource resource)
    {
        if (x0 == 0) goto B2;
        _ = UserResource.ResourceType;
        TailCall(Sekai.Utility.UserDataUtility.GetHaveQuantity);

    B2:
        UnresolvedCall();
    }

    public static int GetHaveQuantity(int resourceId, ResourceType resourceType)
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
        if (x19 == 0) goto B70;
        // cmp w20, #0x29
        if (ArmCondition.LE) goto B10;
        // cmp w20, #0x2a
        if (ArmCondition.NE) goto B69;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        if (x20 == 0) goto B69;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B69;

    B9:
        return Result();

    B10:
        // cmp w20, #0x29
        if (ArmCondition.HI) goto B9;
        TailJumpIndirect(x10);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B72;
        if (x8 == 0) goto B72;
        if (x8 == 0) goto B72;
        return Result();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        if (x8 == 0) goto B69;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B88;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B69;
        return Result();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;
        if (x8 == 0) goto B69;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B89;
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B69;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B96;
        if (x8 == 0) goto B98;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B69;
        return Result();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B82;
        if (x8 == 0) goto B85;
        return Result();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B76;
        if (x8 == 0) goto B69;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B90;
        if (x8 == 0) goto B94;
        if (x8 == 0) goto B69;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B97;
        if (x8 == 0) goto B99;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B69;
        return Result();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        if (x8 == 0) goto B69;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B69;
        return Result();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B78;
        if (x8 == 0) goto B83;
        if (x8 == 0) goto B86;
        return Result();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B79;
        if (x8 == 0) goto B84;
        if (x8 == 0) goto B87;
        return Result();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B80;
        if (x20 == 0) goto B69;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B69;
        return Result();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B81;
        if (x8 == 0) goto B69;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B92;
        if (x8 == 0) goto B69;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B95;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B69;
        return Result();

    B69:
        return Result();

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        goto B152;

    B72:
        UnresolvedCall();
        goto B152;

    B73:
        UnresolvedCall();
        goto B152;

    B74:
        UnresolvedCall();
        goto B152;

    B75:
        UnresolvedCall();
        goto B152;

    B76:
        UnresolvedCall();
        goto B152;

    B77:
        UnresolvedCall();
        goto B152;

    B78:
        UnresolvedCall();
        goto B152;

    B79:
        UnresolvedCall();
        goto B152;

    B80:
        UnresolvedCall();
        goto B152;

    B81:
        UnresolvedCall();
        goto B152;

    B82:
        UnresolvedCall();
        goto B152;

    B83:
        UnresolvedCall();
        goto B152;

    B84:
        UnresolvedCall();
        goto B152;

    B85:
        UnresolvedCall();
        goto B152;

    B86:
        UnresolvedCall();
        goto B152;

    B87:
        UnresolvedCall();
        goto B152;

    B88:
        UnresolvedCall();
        goto B152;

    B89:
        UnresolvedCall();
        goto B152;

    B90:
        UnresolvedCall();
        goto B152;

    B91:
        UnresolvedCall();
        goto B152;

    B92:
        UnresolvedCall();
        goto B152;

    B93:
        UnresolvedCall();
        goto B152;

    B94:
        UnresolvedCall();
        goto B152;

    B95:
        UnresolvedCall();
        goto B152;

    B96:
        UnresolvedCall();
        goto B152;

    B97:
        UnresolvedCall();
        goto B152;

    B98:
        UnresolvedCall();
        goto B152;

    B99:
        UnresolvedCall();
        goto B152;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B146;

    B146:
        // cmp w1, #1
        if (ArmCondition.NE) goto B153;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B151;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B150;
        UnresolvedCall();

    B150:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B151:
        UnresolvedCall();
        UnresolvedCall();

    B152:
        UnresolvedCall();

    B153:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsOwnBlockedUser(long userId)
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
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B8:
        UnresolvedCall();
    }

    public static bool IsOwnBlockedUser(string userId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WebSocketSharp.Ext.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WebSocketSharp.Ext.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        CP.TextUtility.StringToLong(/* … */);
        TailCall(Sekai.Utility.UserDataUtility.IsOwnBlockedUser);
    }

    // Generated implementations without a unique parent method: 8.
}
