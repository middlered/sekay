// Sekai.MasterSpecialSeasonArea
namespace Sekai;

class MasterSpecialSeasonArea
{
    public MasterSpecialSeasonArea()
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

    public SpecialSeasonAreaUseType get_Type()
    {
        return Result();
    }

    private void set_Type(SpecialSeasonAreaUseType value)
    {
        return;
    }

}
