// Sekai.Live.LifeSkillEffect
namespace Sekai.Live;

class LifeSkillEffect
{
    public LifeSkillEffect(MasterSkillEffect skillEffect, int level)
    {
        CallConstructor<Core.Live.BaseSkillEffect>(/* … */);
        if (x21 == 0) goto B9;
        if (x9 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B4:
        if (x10 == 0) goto B9;
        // cmp w11, w20
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B4;

    B7:
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public override bool get_IsInstant()
    {
        return Result();
    }

    public int get_LifeRecovery()
    {
        return Result();
    }

    public override SkillType get_Type()
    {
        return Result();
    }

    private void set_LifeRecovery(int value)
    {
        return;
    }

}
