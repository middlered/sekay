// Sekai.MasterSkill
namespace Sekai;

class MasterSkill
{
    public MasterSkill()
    {
        TailCall(System.Object..ctor);
    }

    public SkillFilterType get_SkillFilterType()
    {
        return Result();
    }

    public SkillSpriteType get_SkillSpriteType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
