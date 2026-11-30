// Sekai.UserGachaCeilExchange
namespace Sekai;

class UserGachaCeilExchange
{
    public UserGachaCeilExchange()
    {
        TailCall(System.Object..ctor);
    }

    public ExchangeStatus get_ExchangeStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
