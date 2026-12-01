// Sekai.CustomProfile.PointerHandle
namespace Sekai.CustomProfile;

class PointerHandle
{
    public PointerHandle()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnDisable()
    {
        return;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x1 == 0) goto B6;
        // cmp w9, #1
        if (ArmCondition.HI) goto B5;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (x1 == 0) goto B8;
        // cmp w9, #1
        if (ArmCondition.HI) goto B7;
        // cmp w9, w8
        if (ArmCondition.NE) goto B7;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        // cmp w9, #1
        if (ArmCondition.HI) goto B8;
        // cmp w9, w8
        if (ArmCondition.NE) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B7:

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public bool get_IsDown()
    {
        return Result();
    }

    public Action<PointerEventData, EditCommandType> get_OnDown()
    {
        return Result();
    }

    public Action<PointerEventData, EditCommandType> get_OnUp()
    {
        return Result();
    }

    public RectTransform get_RectTransform()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        // cmp x9, x8

    B4:
        return Result();
    }

    public EditCommandType get_Type()
    {
        return Result();
    }

    private void set_IsDown(bool value)
    {
        return;
    }

    public void set_OnDown(Action<PointerEventData, EditCommandType> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUp(Action<PointerEventData, EditCommandType> value)
    {
        TailCall(Unresolved);
    }

}
