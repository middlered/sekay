// Sekai.Live.JudgmentSkillEffect
namespace Sekai.Live;

class JudgmentSkillEffect
{
    public JudgmentSkillEffect(MasterSkillEffect skillEffect, int level)
    {
        CallConstructor<Core.Live.BaseSkillEffect>(/* … */);
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B10;
        goto B4;

    B3:
        if (x8 == 0) goto B10;

    B4:
        // cmp w22, w9
        if (ArmCondition.GE) goto B9;
        if (x8 == 0) goto B10;
        // cmp w9, w19
        if (ArmCondition.NE) goto B3;
        _ = MasterSkillEffect.ActivateNotesJudgmentType;
        // cmp w0, #4
        if (ArmCondition.HI) goto B3;
        goto B3;

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public override ValueTuple<NoteResult, NoteResultDescription> CalculateJudgementResult(ValueTuple<NoteResult, NoteResultDescription> result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, w19
        if (ArmCondition.GT) goto B5;
        // cmp w8, w19
        if (ArmCondition.LE) goto B5;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B5:
        return Result();
    }

    public NoteResult get_AfterResult()
    {
        return Result();
    }

    public NoteResult get_BeforeResult()
    {
        return Result();
    }

    public override SkillType get_Type()
    {
        return Result();
    }

    private void set_AfterResult(NoteResult value)
    {
        return;
    }

    private void set_BeforeResult(NoteResult value)
    {
        return;
    }

}
