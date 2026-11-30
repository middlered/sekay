// Sekai.SkillPracticeResultSubWindowDialog
namespace Sekai;

class SkillPracticeResultSubWindowDialog
{
    public SkillPracticeResultSubWindowDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.PracticeResultDialogBase<object>..ctor);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.PracticeResultDialogBase<object>..ctor);
    }

    protected override void InitializeView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        DeckCardViewBase.set_EnableToutch(/* … */);
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B20;
        if (x9 == 0) goto B20;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CardUtility.GetSkillLvFromExp(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = CardViewDataBase.CurrentMasterSkill;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = CardViewDataBase.CurrentMasterSkill;
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        CardUtility.GetDisplaySkillDescriptionFromTo(/* … */);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x20 == 0) goto B20;
        TailJumpIndirect(x3);

    B20:
        UnresolvedCall();
    }

}
