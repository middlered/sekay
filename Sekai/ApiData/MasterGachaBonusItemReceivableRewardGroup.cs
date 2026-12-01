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
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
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
