// Sekai.UserFixCostume
namespace Sekai;

class UserFixCostume
{
    public UserFixCostume()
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

    public UnitType get_UnitType()
    {
        return Result();
    }

    private void set_UnitType(UnitType value)
    {
        return;
    }

}
