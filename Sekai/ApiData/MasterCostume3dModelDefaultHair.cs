// Sekai.ApiData.MasterCostume3dModelDefaultHair
namespace Sekai.ApiData;

class MasterCostume3dModelDefaultHair
{
    public MasterCostume3dModelDefaultHair()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.Intern(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public UnitType get_Unit()
    {
        return Result();
    }

    private void set_Unit(UnitType value)
    {
        return;
    }

}
