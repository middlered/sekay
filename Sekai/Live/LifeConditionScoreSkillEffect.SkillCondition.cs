// Sekai.Live.LifeConditionScoreSkillEffect.SkillCondition
namespace Sekai.Live;

class LifeConditionScoreSkillEffect.SkillCondition
{
    public SkillCondition(MasterSkillEffect skillEffect, int level)
    {
        // Generated implementations: 1, 36 bytes total.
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
        if (x22 == 0) goto B18;
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B18;
        _ = MasterSkillEffect.ConditionType;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B6;
        _ = MasterSkillEffectDetail.ActivateEffectValueType;
        return Result();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B18:
        UnresolvedCall();
    }

    public int get_Life()
    {
        return Result();
    }

    public ConditionType get_Type()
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

    private void set_Life(int value)
    {
        return;
    }

    private void set_Type(ConditionType value)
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
