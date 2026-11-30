// Sekai.UserCharacterCostume3D
namespace Sekai;

class UserCharacterCostume3D
{
    public UserCharacterCostume3D()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public UserCharacterCostume3D(int characterId, string unit, int headCostume3dId, int hairCostume3dId, int bodyCostume3dId)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public UnitType get_UnitType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
