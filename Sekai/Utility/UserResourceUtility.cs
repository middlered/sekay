// Sekai.Utility.UserResourceUtility
namespace Sekai.Utility;

class UserResourceUtility
{
    public static UserResource CreateSideStoryReleaseTicketUserResource()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public static UserResource[] DistinctBySameCostume(UserResource[] userResources)
    {
        // Generated implementations: 1, 296 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B8;

    B5:

    B6:
        UnresolvedCall();

    B7:
        // cmp w26, w8
        if (ArmCondition.GE) goto B22;

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B24;
        _ = UserResource.ResourceType;
        // cmp w0, #9
        if (ArmCondition.NE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterCostume3D(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, #3
        if (ArmCondition.NE) goto B15;

    B13:
        if (x20 == 0) goto B24;
        goto B6;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B24;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x20 == 0) goto B24;
        UnresolvedCall();
        if (x0 != 0) goto B5;
        goto B24;

    B22:
        if (x20 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B24:
        UnresolvedCall();
    }

    public static string GetResourceName(UserResource userResource)
    {
        if (x0 == 0) goto B2;
        _ = UserResource.ResourceType;
        TailCall(Sekai.Utility.ResourceBoxUtility.GetResourceName);

    B2:
        UnresolvedCall();
    }

    public static bool IsCountNumResource(ResourceType resourceType)
    {
        // cmp w0, #0x2a
        return Result();
    }

    public static bool IsJewel(ResourceType resourceType)
    {
        // cmp w8, #6
        return Result();
    }

    public static bool IsMysekaiResource(ResourceType resourceType)
    {
        // cmp w8, #6
        return Result();
    }

}
