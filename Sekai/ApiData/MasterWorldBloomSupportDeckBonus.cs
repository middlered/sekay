// Sekai.ApiData.MasterWorldBloomSupportDeckBonus
namespace Sekai.ApiData;

class MasterWorldBloomSupportDeckBonus
{
    public MasterWorldBloomSupportDeckBonus()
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

    public CardRarityType get_CardRarityType()
    {
        return Result();
    }

    private void set_CardRarityType(CardRarityType value)
    {
        return;
    }

}
