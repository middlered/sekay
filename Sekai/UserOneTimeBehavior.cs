// Sekai.UserOneTimeBehavior
namespace Sekai;

class UserOneTimeBehavior
{
    public UserOneTimeBehavior()
    {
        TailCall(System.Object..ctor);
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

    public OneTimeBehaviorType get_OneTimeBehaviorType()
    {
        return Result();
    }

    private void set_OneTimeBehaviorType(OneTimeBehaviorType value)
    {
        return;
    }

}
