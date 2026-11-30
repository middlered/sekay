// Sekai.MaterialExchangeFreebieGroupJson
namespace Sekai;

class MaterialExchangeFreebieGroupJson
{
    public MaterialExchangeFreebieGroupJson()
    {
        TailCall(System.Object..ctor);
    }

    public ExchangeFreebieType get_MaterialExchangeFreebieType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
