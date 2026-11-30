// Sekai.MasterGachaCeilExchangeSubstituteCost
namespace Sekai;

class MasterGachaCeilExchangeSubstituteCost
{
    public MasterGachaCeilExchangeSubstituteCost()
    {
        TailCall(System.Object..ctor);
    }

    public ResourceType get_ResourceType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
