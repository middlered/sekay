// Sekai.MasterSkillEffectDetail
namespace Sekai;

class MasterSkillEffectDetail
{
    public MasterSkillEffectDetail()
    {
        TailCall(System.Object..ctor);
    }

    public ActivateEffectValueType get_ActivateEffectValueType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
