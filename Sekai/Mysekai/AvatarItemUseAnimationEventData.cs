// Sekai.Mysekai.AvatarItemUseAnimationEventData
namespace Sekai.Mysekai;

class AvatarItemUseAnimationEventData
{
    public AvatarItemUseAnimationEventData(AvatarItem item, string handsDirection)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public string get_HandsDirection()
    {
        return Result();
    }

    public AvatarItem get_Item()
    {
        return Result();
    }

    private void set_HandsDirection(string value)
    {
        TailCall(Unresolved);
    }

    private void set_Item(AvatarItem value)
    {
        return;
    }

}
