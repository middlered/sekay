// Sekai.LotteryGame.ControlObject
namespace Sekai.LotteryGame;

class ControlObject
{
    public ControlObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x19 == 0) goto B8;
        // cmp w8, w9
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B8;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x19 == 0) goto B8;
        // cmp w8, w9
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B8;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x19 == 0) goto B8;
        // cmp w8, w9
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B8;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        if (x19 == 0) goto B10;
        // cmp w9, #1
        if (ArmCondition.HI) goto B4;
        if (x0 == 0) goto B10;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke(/* … */);

    B4:
        return;

    B10:
        UnresolvedCall();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x19 == 0) goto B8;
        // cmp w8, w9
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B8;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public ControlObject.ControlEvent get_OnUpdateControl()
    {
        return Result();
    }

}
