// Sekai.CustomProfile.ContentHierarchySizeHandle
namespace Sekai.CustomProfile;

class ContentHierarchySizeHandle
{
    public ContentHierarchySizeHandle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(PointerEventData data)
    {
        if (x1 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private void UnityEngine.EventSystems.IDragHandler.OnDrag(PointerEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
    }

    public Button.ButtonClickedEvent get_OnChangeSize()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
