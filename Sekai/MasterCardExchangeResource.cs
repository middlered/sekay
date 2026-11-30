// Sekai.MasterCardExchangeResource
namespace Sekai;

class MasterCardExchangeResource
{
    public MasterCardExchangeResource()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public CardRarityType get_CardRarityType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
