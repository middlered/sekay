// Sekai.MasterSkillEnhance
namespace Sekai;

class MasterSkillEnhance
{
    public MasterSkillEnhance()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public ActivateEffectValueType get_ActivateEffectValueType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public SkillEnhanceType get_SkillEnhanceType()
    {
        return Result();
    }

    private void set_SkillEnhanceType(SkillEnhanceType value)
    {
        return;
    }

}
