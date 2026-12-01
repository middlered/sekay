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
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public MysekaiGateType get_GateType()
    {
        return Result();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

    private void set_GateType(MysekaiGateType value)
    {
        return;
    }

    private void set_UnitType(UnitType value)
    {
        return;
    }

}
