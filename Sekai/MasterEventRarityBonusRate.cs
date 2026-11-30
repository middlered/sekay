// Sekai.MasterEventRarityBonusRate
namespace Sekai;

class MasterEventRarityBonusRate
{
    public MasterEventRarityBonusRate()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        goto B5;

    B4:
        System.String.Intern(/* … */);

    B5:
        UnresolvedCall();
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public CardRarityType get_CardRarity()
    {
        return Result();
    }

    private void set_CardRarity(CardRarityType value)
    {
        return;
    }

}
