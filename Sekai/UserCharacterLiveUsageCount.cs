// Sekai.UserCharacterLiveUsageCount
namespace Sekai;

class UserCharacterLiveUsageCount
{
    public UserCharacterLiveUsageCount()
    {
        TailCall(System.Object..ctor);
    }

    public UserCharacterLiveUsageCount(int characterId, CharacterLiveUsageType characterLiveUsageType)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public CharacterLiveUsageType get_CharacterLiveUsageType()
    {
        return Result();
    }

    private void set_CharacterLiveUsageType(CharacterLiveUsageType value)
    {
        return;
    }

}
