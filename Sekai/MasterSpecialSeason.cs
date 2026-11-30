// Sekai.MasterSpecialSeason
namespace Sekai;

class MasterSpecialSeason
{
    public MasterSpecialSeason()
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

    public SpecialSeasonType get_Type()
    {
        return Result();
    }

    private void set_Type(SpecialSeasonType value)
    {
        return;
    }

}
