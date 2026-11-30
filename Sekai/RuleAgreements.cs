// Sekai.RuleAgreements
namespace Sekai;

class RuleAgreements
{
    public RuleAgreements()
    {
        TailCall(System.Object..ctor);
    }

    public AgreementRuleType get_RuleType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
