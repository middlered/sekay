// Sekai.UnitUpdateExpResult
namespace Sekai;

class UnitUpdateExpResult
{
    public UnitUpdateExpResult()
    {
        TailCall(System.Object..ctor);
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
