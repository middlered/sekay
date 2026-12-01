// Sekai.UserProfileHonor
namespace Sekai;

class UserProfileHonor
{
    public UserProfileHonor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        return Result();
    }

    public UserProfileHonor(RoomUserHonorInfo info) // void Sekai_UserProfileHonor___ctor (Sekai_UserProfileHonor_o* __this, Sekai_MultiLive_RoomUserHonorInfo_o* info, const MethodInfo* method);
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B13;

    B11:
        // cmp w8, #1
        if (ArmCondition.GE) goto B10;

    B12:

    B13:
        return;

    B4:
        UnresolvedCall();
    }

    public UserProfileHonor(RoomUserHonorInfo info) // void Sekai_UserProfileHonor___ctor (Sekai_UserProfileHonor_o* __this, Sekai_Mysekai_Multi_RoomUserHonorInfo_o* info, const MethodInfo* method);
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B13;

    B11:
        // cmp w8, #1
        if (ArmCondition.GE) goto B10;

    B12:

    B13:
        return;

    B4:
        UnresolvedCall();
    }

    public UserProfileHonor(RoomUserHonorInfo info) // void Sekai_UserProfileHonor___ctor (Sekai_UserProfileHonor_o* __this, Sekai_SuperVirtualLive_RoomUserHonorInfo_o* info, const MethodInfo* method);
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B13;

    B11:
        // cmp w8, #1
        if (ArmCondition.GE) goto B10;

    B12:

    B13:
        return;

    B4:
        UnresolvedCall();
    }

    public UserProfileHonor(UserBondsHonor profileDataUserHonor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public UserProfileHonor(int seq)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        return Result();
    }

    public UserProfileHonor(int seq, int honorId, int honorLevel, Nullable<int> honorBackgroundId, Nullable<int> honorWordId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        return Result();
    }

    public UserProfileHonor(int seq, int honorId, int honorLevel, int wordId, bool reverse, bool useUnitVirtualSinger)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        if (w23 == 0) goto B5;
        if ((w22 & (1UL << 0)) == 0) goto B7;
        goto B9;

    B5:
        if ((w22 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B7:
        goto B9;

    B8:

    B9:
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        return Result();
    }

    public HonorViewType get_BondsViewType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public bool get_IsEmpty()
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        // cmp w8, #0
        return Result();
    }

    public HonorType get_Type()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public bool get_useUnitVirtualSinger()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #2
        return Result();
    }

}
