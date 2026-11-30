// Sekai.ApiData.MasterMysekaiGateUnitSkin
namespace Sekai.ApiData;

class MasterMysekaiGateUnitSkin
{
    public MasterMysekaiGateUnitSkin()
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

    public string get_AssetBundleName()
    {
        return Result();
    }

    public int get_Id()
    {
        return Result();
    }

    public string get_Name()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public UnitType get_Unit()
    {
        return Result();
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
