// Sekai.Mysekai.MysekaiHousingCompetitionContext
namespace Sekai.Mysekai;

class MysekaiHousingCompetitionContext
{
    public MysekaiHousingCompetitionContext(MysekaiHousingCompetitionContext.MysekaiHousingCompetitionParam param)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public override void OnEnter()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Mysekai.MysekaiUtility.HideMysekaiMultiplayUI);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.HideMysekaiMultiplayUI);
    }

    public override void OnExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI);
    }

    public override MysekaiContextType get_MysekaiContextType()
    {
        return Result();
    }

}
