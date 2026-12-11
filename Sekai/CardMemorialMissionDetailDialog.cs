// Sekai.CardMemorialMissionDetailDialog
namespace Sekai;

class CardMemorialMissionDetailDialog
{
    public CardMemorialMissionDetailDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup(CardDetailMemorialViewData.MissionInfo missionInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B19;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B10:
        if (w8 == 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B14:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B20;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        WordingManager.GetFormat(/* … */);
        if (x20 == 0) goto B19;
        CallIndirect(x9);
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

}
