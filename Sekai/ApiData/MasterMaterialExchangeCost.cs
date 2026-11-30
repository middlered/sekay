// Sekai.ApiData.MasterMaterialExchangeCost
namespace Sekai.ApiData;

class MasterMaterialExchangeCost
{
    public MasterMaterialExchangeCost()
    {
        TailCall(System.Object..ctor);
    }

    public bool Equals(MasterMaterialExchangeCost other)
    {
        if (x1 == 0) goto B5;
        // cmp w8, w9
        if (ArmCondition.NE) goto B4;
        // cmp w8, w9
        if (ArmCondition.NE) goto B4;
        // cmp w8, w9
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public ResourceType get_ResourceType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
