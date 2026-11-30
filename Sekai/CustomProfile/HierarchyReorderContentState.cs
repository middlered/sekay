// Sekai.CustomProfile.HierarchyReorderContentState
namespace Sekai.CustomProfile;

class HierarchyReorderContentState
{
    public HierarchyReorderContentState(ContentHierarchyView owner, ReorderableList reorderableList)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void OnEnter()
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;

    B4:
        _ = UI.ReorderableList.ElementCount;
        // cmp w20, w0
        if (ArmCondition.GE) goto B10;
        if (x0 == 0) goto B20;
        UI.ReorderableList.GetElementOf(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B20;
        if (x0 != 0) goto B4;
        goto B20;

    B10:
        if (x8 == 0) goto B20;

    B12:
        if (x0 == 0) goto B20;
        // cmp w20, w8
        if (ArmCondition.GE) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        CustomProfile.ContentHierarchyElementView.Deselect(/* … */);
        if (x8 != 0) goto B12;
        goto B20;

    B17:
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B3:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

}
