// Sekai.CheerfulCarnival.MasterCheerfulCarnivalResultReward
namespace Sekai.CheerfulCarnival;

class MasterCheerfulCarnivalResultReward
{
    public MasterCheerfulCarnivalResultReward()
    {
        TailCall(System.Object..ctor);
    }

    public CheerfulCarnivalResultType get_ResultType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public CheerfulCarnivalTeamPointTermType get_TermType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
