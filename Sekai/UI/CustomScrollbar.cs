// Sekai.UI.CustomScrollbar
namespace Sekai.UI;

class CustomScrollbar
{
    public CustomScrollbar()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.UI.Scrollbar..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        UnityEngine.UI.Selectable.Awake(/* … */);
        if (w8 == 0) goto B10;

    B9:
        TailCall(Sekai.UI.CustomSelectableDefine.SetDefalutValue);

    B3:
        UnresolvedCall();
        UnityEngine.UI.Selectable.Awake(/* … */);
        if (w8 != 0) goto B9;

    B10:
        UnresolvedCall();
        TailCall(Sekai.UI.CustomSelectableDefine.SetDefalutValue);
    }

    protected override void OnDestroy()
    {
        if (x0 == 0) goto B3;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B3:
        UnresolvedCall();
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.UI.Scrollbar.OnPointerDown(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke);

    B4:
        UnresolvedCall();
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.UI.Scrollbar.OnPointerUp(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke);

    B4:
        UnresolvedCall();
    }

}
