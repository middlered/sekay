// Sekai.MasterGachaTicket
namespace Sekai;

class MasterGachaTicket
{
    public MasterGachaTicket()
    {
        TailCall(System.Object..ctor);
    }

    public DisplayType get_GachaDisplayType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public bool get_IsAllowedConsumedInsteadOfFreeCrystal()
    {
        // cmp w8, #1
        return Result();
    }

}
