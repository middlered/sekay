// Sekai.ApiData.MasterWorldBloomSupportDeckCharacterBonus
namespace Sekai.ApiData;

class MasterWorldBloomSupportDeckCharacterBonus
{
    public MasterWorldBloomSupportDeckCharacterBonus()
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

    public WorldBloomSupportDeckCharacterType get_SupportDeckCharacterType()
    {
        return Result();
    }

    private void set_SupportDeckCharacterType(WorldBloomSupportDeckCharacterType value)
    {
        return;
    }

}
