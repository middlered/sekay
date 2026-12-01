// Sekai.UnitUtility
namespace Sekai;

class UnitUtility
{
    static UnitUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public static string GetImageRuleName(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w9, #6
        return Result();
    }

    public static string GetName(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B5;
        MasterDataManager.GetMasterUnitProfile(/* … */);
        if (x0 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public static int GetSeq(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B5;
        MasterDataManager.GetMasterUnitProfile(/* … */);
        if (x0 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public static Color GetUnitColor(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B7;
        MasterDataManager.GetMasterUnitProfile(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.ColorUtility.TryParseHtmlString(/* … */);
        if (w0 == 0) goto B6;

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static string GetUnitNameForProfile(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B5;
        MasterDataManager.GetMasterUnitProfile(/* … */);
        if (x0 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public static string GetUnitNonLineIconSpriteName(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnitUtility.GetImageRuleName(/* … */);
        TailCall(System.String.Concat);
    }

    public static string GetUnitNonLineLargeIconSpriteName(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnitUtility.GetImageRuleName(/* … */);
        TailCall(System.String.Concat);
    }

}
