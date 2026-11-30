// Sekai.Mysekai.OnCollisionDeliveryObjectEventData
namespace Sekai.Mysekai;

class OnCollisionDeliveryObjectEventData
{
    private OnCollisionDeliveryObjectEventData(OnCollisionDeliveryObjectEventData.CollisionType collisionType, DeliveryObjectType deliveryObjectType)
    {
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        return Result();
    }

    public static OnCollisionDeliveryObjectEventData CreateEnterEvent(DeliveryObjectType deliveryObjectType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        return Result();
    }

    public static OnCollisionDeliveryObjectEventData CreateExitEvent(DeliveryObjectType deliveryObjectType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        return Result();
    }

}
