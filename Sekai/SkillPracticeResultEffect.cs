// Sekai.SkillPracticeResultEffect
namespace Sekai;

class SkillPracticeResultEffect
{
    public SkillPracticeResultEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.PracticeResultEffectBase..ctor);
    }

    protected override int GetCardLvTarget(int exp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = DataShipBase.MasterCard;
        if (x0 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.CardUtility.GetSkillLvFromExp);

    B7:
        UnresolvedCall();
    }

    protected override void SetCardInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        _ = DataShipBase.MasterCard;
        if (x0 == 0) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CardUtility.GetSkillLvMax(/* … */);
        if (x0 == 0) goto B10;
        _ = DataShipBase.MasterCard;
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B10;
        CardUtility.GetSkillLvFromExp(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    protected override void SetNeedCountLv(int cardLvTarget)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        _ = DataShipBase.MasterCard;
        if (x0 == 0) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CardUtility.GetNeedsSkillLvUpExp(/* … */);
        if (x0 == 0) goto B9;
        _ = DataShipBase.MasterCard;
        if (x0 == 0) goto B9;
        // cmp w9, w8
        // cmp w20, w9
        CardUtility.GetNeedsSkillLvUpExp(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    protected override void UpdateDisplay(int exp)
    {
        PracticeResultCountUpEffectBase.UpdateDisplay(/* … */);
        CallIndirect(x9);
        TailCall(Sekai.SkillPracticeResultEffect.UpdateSkillEffectText);
    }

    private void UpdateSkillEffectText(int targetSkillLv)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B22;
        if (x22 == 0) goto B22;
        if (x0 == 0) goto B22;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (w0 == 0) goto B7;
        if (w8 == 0) goto B19;

    B7:
        if (x9 == 0) goto B22;

    B8:
        if (x23 == 0) goto B22;
        if (x0 == 0) goto B22;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (w0 == 0) goto B12;
        if (w8 == 0) goto B21;

    B12:
        if (x8 == 0) goto B22;

    B13:
        if (x0 == 0) goto B22;
        _ = DataShipBase.MasterCard;
        if (x0 == 0) goto B22;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CardUtility.GetDisplaySkillDescriptionFromTo(/* … */);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x20 == 0) goto B22;
        TailJumpIndirect(x3);

    B19:
        if (x9 != 0) goto B8;
        goto B22;

    B21:
        if (x8 != 0) goto B13;

    B22:
        UnresolvedCall();
    }

}
