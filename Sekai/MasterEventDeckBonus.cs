// Sekai.MasterEventDeckBonus
namespace Sekai;

class MasterEventDeckBonus
{
    public MasterEventDeckBonus()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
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

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public CardAttributeType get_AttributeType()
    {
        return Result();
    }

    public int get_CharacterId()
    {
        CharacterUtility.ParseGameCharacterUnitIdOf(/* … */);
        return Result();
    }

    public UnitType get_Unit()
    {
        CharacterUtility.ParseGameCharacterUnitIdOf(/* … */);
        return Result();
    }

    private void set_AttributeType(CardAttributeType value)
    {
        return;
    }

}
