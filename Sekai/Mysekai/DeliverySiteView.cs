// Sekai.Mysekai.DeliverySiteView
namespace Sekai.Mysekai;

class DeliverySiteView
{
    public DeliverySiteView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddDropItemView(MysekaiAreaDropItemView itemView)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public MysekaiAreaDropItemView GetDropItemView(MysekaiUniqueID uniqueId)
    {
        // Generated implementations: 1, 124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Initialize()
    {
        // Generated implementations: 2, 64 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x21 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B11;
        // cmp w12, w11
        if (ArmCondition.HS) goto B12;

    B11:
        goto B13;

    B12:
        // cmp x10, x9

    B13:
        UnresolvedCall();
        if (w8 == 0) goto B16;
        if (x21 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x21 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B22;
        // cmp w12, w11
        if (ArmCondition.HS) goto B23;

    B22:
        goto B24;

    B23:
        // cmp x10, x9

    B24:
        UnresolvedCall();
        return;
    }

    public void RemoveDropItemView(MysekaiUniqueID uniqueId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B16;
        Mysekai.DeliverySiteView.GetDropItemView(/* … */);
        if (w8 == 0) goto B8;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B4:
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x20 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B17;
        TailCall(UnityEngine.Object.Destroy);

    B16:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.DeliverySiteView.GetDropItemView(/* … */);
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B9:
        return;

    B17:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B11:
        UnresolvedCall();
    }

    public SignalReceiver get_DeliveryAnimationSignalReceiver()
    {
        return Result();
    }

    public DeliveryCollisionObjectView[] get_DeliveryCollisionObjects()
    {
        return Result();
    }

    public DeliveryInformationObjectView get_DeliveryInformationView()
    {
        return Result();
    }

    public DeliveryPlaceObjectView get_DeliveryPlaceView()
    {
        return Result();
    }

    public Transform get_ItemDropStartPosition()
    {
        return Result();
    }

    public Vector3 get_PlayerJumpOffsetPosition()
    {
        return Result();
    }

    private void set_DeliveryInformationView(DeliveryInformationObjectView value)
    {
        TailCall(Unresolved);
    }

    private void set_DeliveryPlaceView(DeliveryPlaceObjectView value)
    {
        TailCall(Unresolved);
    }

}
