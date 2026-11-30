// Sekai.MasterAvatarCoordinate
namespace Sekai;

class MasterAvatarCoordinate
{
    public MasterAvatarCoordinate()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        ColorUtility.Create(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public Color get_SkinColor()
    {
        return Result();
    }

    private void set_SkinColor(Color value)
    {
        return;
    }

}
