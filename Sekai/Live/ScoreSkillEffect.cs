// Sekai.Live.ScoreSkillEffect
namespace Sekai.Live;

class ScoreSkillEffect
{
    public ScoreSkillEffect(MasterSkillEffect skillEffect, int level, SkillEnhance enhance, float factor = 1)
    {
        CallConstructor<Core.Live.BaseSkillEffect>(/* … */);
        if (x20 == 0) goto B34;
        if (x21 == 0) goto B19;
        if (x8 == 0) goto B34;
        goto B6;

    B39:

    B4:

    B5:
        if (x8 == 0) goto B34;

    B6:
        // cmp w22, w9
        if (ArmCondition.GE) goto B28;
        if (x0 == 0) goto B34;
        // cmp w8, w9
        if (ArmCondition.NE) goto B5;
        _ = MasterSkillEffectDetail.ActivateEffectValueType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B15;
        if (w0 != 0) goto B5;
        if (x8 == 0) goto B34;
        // cmp w22, w9
        if (ArmCondition.HS) goto B35;
        if (x8 != 0) goto B39;
        goto B34;

    B15:
        if (x8 == 0) goto B34;
        // cmp w22, w9
        if (ArmCondition.HS) goto B35;
        if (x8 == 0) goto B34;
        goto B4;

    B19:
        if (x8 == 0) goto B34;
        goto B22;

    B21:
        if (x8 == 0) goto B34;

    B22:
        // cmp w9, w10
        if (ArmCondition.GE) goto B28;
        if (x0 == 0) goto B34;
        // cmp w9, w10
        if (ArmCondition.NE) goto B21;
        _ = MasterSkillEffectDetail.ActivateEffectValueType;
        if (w0 == 0) goto B34;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B31;
        goto B21;

    B28:
        _ = MasterSkillEffect.ActivateNotesJudgmentType;
        // cmp w0, #4
        if (ArmCondition.HI) goto B30;

    B30:
        return Result();

    B31:
        if (x8 == 0) goto B34;
        // cmp w9, w10
        if (ArmCondition.HS) goto B35;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    public override float CalculateAdditiveScore(INote note, LiveScore score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.GT) goto B10;
        goto B15;

    B9:
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.LE) goto B15;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.NE) goto B16;

    B15:

    B16:
        return Result();

    B17:
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.EQ) goto B15;
        goto B16;

    B19:
        UnresolvedCall();
    }

    public override float CalculateRawScoreFactor(INote note, LiveScore score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.GT) goto B10;
        goto B15;

    B9:
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.LE) goto B15;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.NE) goto B16;

    B15:

    B16:
        return Result();

    B17:
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.EQ) goto B15;
        goto B16;

    B19:
        UnresolvedCall();
    }

    public override float CalculateScoreFactor(INote note, LiveScore score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.GT) goto B10;
        goto B15;

    B9:
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.LE) goto B15;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.NE) goto B16;

    B15:

    B16:
        return Result();

    B17:
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.EQ) goto B15;
        goto B16;

    B19:
        UnresolvedCall();
    }

    public override float GetRawScoreFactor(LiveScore score)
    {
        return Result();
    }

    public override float GetScoreFactor(LiveScore score)
    {
        return Result();
    }

    public override SkillType get_Type()
    {
        return Result();
    }

}
