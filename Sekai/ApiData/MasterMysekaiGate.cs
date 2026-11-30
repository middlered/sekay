// Sekai.ApiData.MasterMysekaiGate
namespace Sekai.ApiData;

class MasterMysekaiGate
{
    public MasterMysekaiGate()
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
