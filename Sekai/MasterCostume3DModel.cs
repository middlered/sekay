// Sekai.MasterCostume3DModel
namespace Sekai;

class MasterCostume3DModel
{
    public MasterCostume3DModel()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.TextUtility.Intern(/* … */);
        CP.TextUtility.Intern(/* … */);
        CP.TextUtility.Intern(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public HeadCostume3dAssetbundleType get_HeadCostume3dAssetbundleType()
    {
        return Result();
    }

    public UnitType get_Unit()
    {
        return Result();
    }

    private void set_HeadCostume3dAssetbundleType(HeadCostume3dAssetbundleType value)
    {
        return;
    }

    private void set_Unit(UnitType value)
    {
        return;
    }

}
