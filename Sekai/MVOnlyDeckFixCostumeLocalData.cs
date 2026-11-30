// Sekai.MVOnlyDeckFixCostumeLocalData
namespace Sekai;

class MVOnlyDeckFixCostumeLocalData
{
    public MVOnlyDeckFixCostumeLocalData()
    {
        TailCall(System.Object..ctor);
    }

    public MVOnlyDeckFixCostumeLocalData(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public bool get_IsValid()
    {
        // cmp w8, #1
        if (ArmCondition.LT) goto B2;
        // cmp w8, #0
        return Result();

    B2:
        return Result();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

    public void set_UnitType(UnitType value)
    {
        return;
    }

}
