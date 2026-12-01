// Sekai.CustomProfile.HierarchyDeleteContentState
namespace Sekai.CustomProfile;

class HierarchyDeleteContentState
{
    public HierarchyDeleteContentState(ContentHierarchyView owner, ReorderableList reorderableList)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void BackToReorderState()
    {
        if (x0 == 0) goto B3;
        CustomProfile.SwitchButton.Refresh(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.CustomProfile.ContentHierarchyView.ChangeStateTo);

    B3:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        // Generated implementations: 3, 868 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        _ = CustomProfile.SwitchButton.OnSelected;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B22;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B22;

    B6:
        _ = UI.ReorderableList.ElementCount;
        // cmp w20, w0
        if (ArmCondition.GE) goto B12;
        if (x0 == 0) goto B22;
        UI.ReorderableList.GetElementOf(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B22;
        if (x0 != 0) goto B6;
        goto B22;

    B12:
        if (x8 == 0) goto B22;

    B14:
        if (x0 == 0) goto B22;
        // cmp w20, w8
        if (ArmCondition.GE) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B22;
        CustomProfile.ContentHierarchyElementView.Deselect(/* … */);
        if (x8 != 0) goto B14;

    B22:
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B22;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        return;
    }

    public void OnExit()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B5;
        _ = CustomProfile.SwitchButton.OnSelected;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B5:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

    private bool TryGetPlanToDeleteIndexes(out List<int> result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        goto B7;

    B6:
        if (x8 == 0) goto B15;

    B7:
        if (x0 == 0) goto B15;
        // cmp w21, w8
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        goto B6;

    B13:
        if (x8 == 0) goto B15;
        // cmp w8, #0
        return Result();

    B15:
        UnresolvedCall();
    }

}
