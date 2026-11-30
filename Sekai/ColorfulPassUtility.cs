// Sekai.ColorfulPassUtility
namespace Sekai;

class ColorfulPassUtility
{
    public static MasterColorfulPassV2 GetColorfulPassByTier(ColorfulPassTier tier)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterColorfulPassV2);

    B4:
        UnresolvedCall();
    }

    public static MasterColorfulPassV2 GetCurrentColorfulPass()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;

    B6:
        if (x0 == 0) goto B13;
        _ = UserColorfulPassV2.HasColorfulPass;
        if (w8 == 0) goto B12;
        ColorfulPassUtility.GetCurrentTier(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterColorfulPassV2(/* … */);

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public static Nullable<ColorfulPassTier> GetCurrentTier()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UserColorfulPassV2.HasColorfulPass;
        if (w8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static ValueTuple<int, int> GetVirtualLiveCheerMessageCost(MasterVirtualLiveCheerMessage master)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x20 == 0) goto B15;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterColorfulPassV2(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetVirtualLiveCheerMessageRelationByGroupId(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B12;
        goto B14;

    B12:
        if (x8 == 0) goto B15;

    B14:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    public static bool HasColorfulPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UserColorfulPassV2.get_HasColorfulPass);

    B5:
        UnresolvedCall();
    }

}
