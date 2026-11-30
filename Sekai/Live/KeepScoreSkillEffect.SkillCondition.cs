// Sekai.Live.KeepScoreSkillEffect.SkillCondition
namespace Sekai.Live;

class KeepScoreSkillEffect.SkillCondition
{
    public SkillCondition(MasterSkillEffect skillEffect, int level)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B20;
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B20;
        _ = MasterSkillEffect.ActivateNotesJudgmentType;
        // cmp w0, #4
        if (ArmCondition.HI) goto B6;

    B6:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        _ = MasterSkillEffectDetail.ActivateEffectValueType;
        return Result();

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B20:
        UnresolvedCall();
    }

    public NoteResult get_TargetResult()
    {
        return Result();
    }

    public float get_Value()
    {
        return Result();
    }

    public ActivateEffectValueType get_ValueType()
    {
        return Result();
    }

    private void set_TargetResult(NoteResult value)
    {
        return;
    }

    private void set_Value(float value)
    {
        return;
    }

    private void set_ValueType(ActivateEffectValueType value)
    {
        return;
    }

}
