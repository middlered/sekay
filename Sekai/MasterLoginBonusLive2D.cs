// Sekai.MasterLoginBonusLive2D
namespace Sekai;

class MasterLoginBonusLive2D
{
    public MasterLoginBonusLive2D()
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
