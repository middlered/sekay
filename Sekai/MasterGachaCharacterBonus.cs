// Sekai.MasterGachaCharacterBonus
namespace Sekai;

class MasterGachaCharacterBonus
{
    public MasterGachaCharacterBonus()
    {
        TailCall(System.Object..ctor);
    }

    public GachaCharacterBonusEmissionType get_EmissionType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public bool get_IsAllEmission()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #0
        return Result();
    }

    public bool get_IsRepeatedEmission()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #1
        return Result();
    }

}
