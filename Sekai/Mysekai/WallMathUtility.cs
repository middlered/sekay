// Sekai.Mysekai.WallMathUtility
namespace Sekai.Mysekai;

class WallMathUtility
{
    public static ValueTuple<Vector3, Vector3, Vector3> GetWallAxisXYZ(GridType gridType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.WallMathUtility.GetWallNormal(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public static Vector3 GetWallNormal(GridType gridType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B1:
        // cmp w8, #4
        if (ArmCondition.HS) goto B4;
        return Result();

    B4:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        goto B7;
    }

    public static Vector3 GetWallNormal(MysekaiLayoutType layoutType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.SiteLayoutUtility.GetGridType(/* … */);
        TailCall(Sekai.Mysekai.WallMathUtility.GetWallNormal);
    }

}
