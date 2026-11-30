// Sekai.MasterAreaItemLevel
namespace Sekai;

class MasterAreaItemLevel
{
    public MasterAreaItemLevel()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public CardAttributeType get_AttributeType()
    {
        return Result();
    }

    public UnitType get_Type()
    {
        return Result();
    }

    private void set_AttributeType(CardAttributeType value)
    {
        return;
    }

    private void set_Type(UnitType value)
    {
        return;
    }

}
