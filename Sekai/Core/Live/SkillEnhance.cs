// Sekai.Core.Live.SkillEnhance
namespace Sekai.Core.Live;

class SkillEnhance
{
    public SkillEnhance(MasterSkillEnhance masterSkillEnhance, int cardId, LiveDeckData deck)
    {
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        TailCall(Sekai.Core.Live.SkillEnhance.SetupSubUnitScoreUp);

    B3:
        return Result();
    }

    public static int GetMaxEnhanceValue(MasterSkillEnhance masterSkillEnhance)
    {
        if (x0 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;

    B3:
        return Result();

    B4:
        return Result();
    }

    private void SetupSubUnitScoreUp(MasterSkillEnhance masterSkillEnhance, int cardId, LiveDeckData deck)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterCard(/* … */);
        if (x22 == 0) goto B37;
        if (x23 == 0) goto B37;
        if (x0 == 0) goto B20;
        if (x20 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;
        goto B11;

    B9:

    B42:
        // cmp w25, w8
        if (ArmCondition.GE) goto B43;

    B11:
        if (x26 == 0) goto B37;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B42;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        _ = MasterSkillEnhanceCondition.UnitType;
        // cmp w27, w0
        if (ArmCondition.EQ) goto B9;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        _ = MasterSkillEnhanceCondition.UnitType;
        // cmp w26, w0
        if (ArmCondition.EQ) goto B9;
        goto B42;

    B20:
        // cmp w8, #1
        if (ArmCondition.GE) goto B38;

    B43:
        // cmp w24, #3
        if (x20 == 0) goto B37;

    B23:
        _ = MasterSkillEnhance.ActivateEffectValueType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B34;

    B24:
        if (w0 != 0) goto B35;
        goto B35;

    B26:
        // cmp w8, #1
        if (ArmCondition.LT) goto B37;

    B44:
        if (x9 == 0) goto B37;
        // cmp w10, w11
        if (ArmCondition.NE) goto B36;
        if (ArmCondition.NE) goto B44;
        // cmp w24, #3
        if (x20 != 0) goto B23;
        goto B37;

    B33:
        _ = MasterSkillEnhance.ActivateEffectValueType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B24;

    B34:

    B35:
        return;

    B36:

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

    public float get_FactorValue()
    {
        return Result();
    }

    public float get_FixedValue()
    {
        return Result();
    }

    private void set_FactorValue(float value)
    {
        return;
    }

    private void set_FixedValue(float value)
    {
        return;
    }

}
