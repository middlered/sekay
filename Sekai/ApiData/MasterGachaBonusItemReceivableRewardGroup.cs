// Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup
namespace Sekai.ApiData;

class MasterGachaBonusItemReceivableRewardGroup
{
    public MasterGachaBonusItemReceivableRewardGroup()
    {
        TailCall(System.Object..ctor);
    }

    public GachaBonusRewardType get_GachaBonusRewardType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Enum.Parse(/* … */);
        if (x0 == 0) goto B9;
        // cmp x8, x9
        if (ArmCondition.NE) goto B10;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

}
