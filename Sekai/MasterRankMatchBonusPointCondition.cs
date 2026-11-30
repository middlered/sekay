// Sekai.MasterRankMatchBonusPointCondition
namespace Sekai;

class MasterRankMatchBonusPointCondition
{
    public MasterRankMatchBonusPointCondition()
    {
        TailCall(System.Object..ctor);
    }

    public MasterRankMatchBonusPointCondition.RankMatchBonusPointConditionType get_BonusPointConditionType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public MasterRankMatchBonusPointCondition.RankMatchCalcType get_CalcType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
