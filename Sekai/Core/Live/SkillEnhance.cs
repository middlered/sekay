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
        if (x22 == 0) goto B37;
        if (x0 == 0) goto B20;
        if (x20 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;
        goto B11;

    B9:

    B10:
        // cmp w24, w8
        if (ArmCondition.GE) goto B22;

    B11:
        if (x26 == 0) goto B37;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B10;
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
        goto B10;

    B20:
        // cmp w8, #1
        if (ArmCondition.GE) goto B38;

    B22:
        // cmp w23, #3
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

    B28:
        if (x10 == 0) goto B37;
        // cmp w11, w12
        if (ArmCondition.NE) goto B36;
        if (ArmCondition.NE) goto B28;
        // cmp w23, #3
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
