// Sekai.MasterCardRarity
namespace Sekai;

class MasterCardRarity
{
    public MasterCardRarity()
    {
        TailCall(System.Object..ctor);
    }

    public CardRarityType get_Type()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public bool get_ValidSpecialTraining()
    {
        // cmp w8, #0
        return Result();
    }

}
