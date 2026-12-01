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

    public static string GetDisplayUserName(long userId, string userName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (w0 == 0) goto B5;
        if (w8 == 0) goto B6;
        TailCall(Sekai.WordingManager.Get);

    B5:
        return Result();

    B6:
        UnresolvedCall();
        TailCall(Sekai.WordingManager.Get);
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
        if (ArmCondition.LE) goto B154;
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

    B154:
        // cmp w20, #9
        if (ArmCondition.GT) goto B159;
        // cmp w20, #1
        if (ArmCondition.LE) goto B167;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B45;
        // cmp w20, #6
        if (ArmCondition.EQ) goto B50;
        // cmp w20, #7
        if (ArmCondition.NE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B76;
        if (x8 == 0) goto B82;
        if (x8 == 0) goto B85;
        return Result();

    B159:
        // cmp w20, #0xc
        if (ArmCondition.LE) goto B170;
        // cmp w20, #0xd
        if (ArmCondition.EQ) goto B174;
        // cmp w20, #0xf
        if (ArmCondition.EQ) goto B62;
        // cmp w20, #0x29
        if (ArmCondition.NE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        if (x20 == 0) goto B69;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B69;
        return Result();

    B167:
        if (w20 == 0) goto B12;
        // cmp w20, #1
        if (ArmCondition.NE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        if (x8 == 0) goto B83;
        if (x8 == 0) goto B86;
        return Result();

    B170:
        // cmp w20, #0xa
        if (ArmCondition.EQ) goto B36;
        // cmp w20, #0xb
        if (ArmCondition.NE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;
        if (x8 == 0) goto B69;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B88;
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

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B72;
        if (x8 == 0) goto B72;
        if (x8 == 0) goto B72;
        return Result();

    B36:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B69;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B89;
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

    B45:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B78;
        if (x8 == 0) goto B69;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B90;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B69;
        return Result();

    B174:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B79;
        if (x8 == 0) goto B69;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B69;
        return Result();

    B50:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B80;
        if (x8 == 0) goto B84;
        if (x8 == 0) goto B87;
        return Result();

    B62:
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

    public static string GetResolvedDisplayUserName(long userId, string userName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x8 == 0) goto B5;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B6;

    B5:

    B6:
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        // cmp x21, x20
        if (ArmCondition.NE) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UserInformationModel.UserName;

    B18:
        // cmp x0, #0

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B22;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (w0 != 0) goto B23;

    B21:
        return Result();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (w0 == 0) goto B21;

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        WordingManager.Get(/* … */);
        return Result();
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
