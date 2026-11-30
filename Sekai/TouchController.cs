// Sekai.TouchController
namespace Sekai;

class TouchController
{
    public TouchController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CheckHit(Vector2 touchPoint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.EventSystems.EventSystem.current;
        UnresolvedCall();
        CallConstructor<UnityEngine.EventSystems.PointerEventData>(/* … */);
        if (x21 == 0) goto B9;
        _ = UnityEngine.EventSystems.EventSystem.current;
        if (x0 == 0) goto B9;
        UnityEngine.EventSystems.EventSystem.RaycastAll(/* … */);
        if (x21 == 0) goto B8;
        TouchController.IsHit(/* … */);
        CallIndirect(x8);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void CheckTouch()
    {
        _ = UnityEngine.Input.touchCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B2;
        UnityEngine.Input.GetTouch(/* … */);
        _ = UnityEngine.Touch.phase;
        if (w0 == 0) goto B3;

    B2:
        return;

    B3:
        if (x20 == 0) goto B5;
        _ = UnityEngine.Touch.position;
        CallIndirect(x8);

    B5:
        _ = UnityEngine.Touch.position;
        TouchController.CheckHit(/* … */);
        return;
    }

    private bool IsHit(List<RaycastResult> raycastResults)
    {
        // Generated implementations: 2, 200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        // cmp w25, #0
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);
    }

    public void SetHitTarget(GameObject target, bool isCheckChild = false)
    {
        UnresolvedCall();
        return;
    }

    private void Update()
    {
        TailCall(Sekai.TouchController.CheckTouch);
    }

}
