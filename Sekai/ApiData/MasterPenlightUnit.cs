// Sekai.ApiData.MasterPenlightUnit
namespace Sekai.ApiData;

class MasterPenlightUnit
{
    public MasterPenlightUnit()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

    private void set_UnitType(UnitType value)
    {
        return;
    }

}
