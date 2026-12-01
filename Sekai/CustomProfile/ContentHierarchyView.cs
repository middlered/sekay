// Sekai.CustomProfile.ContentHierarchyView
namespace Sekai.CustomProfile;

class ContentHierarchyView
{
    public ContentHierarchyView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Activate(List<ProfileContentViewBase> contents)
    {
        // Generated implementations: 2, 892 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B42;
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B38:
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B36;
        // cmp w21, #1
        if (ArmCondition.MI) goto B27;

    B14:
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Object.name;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B36;
        CallIndirect(x9);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        // fcmp s8, s9
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CustomProfile.ContentHierarchyView.AddContent(/* … */);
        if (x8 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CustomProfile.ContentHierarchyView.UpdateElementPreviewAt(/* … */);
        // cmp w21, #0
        if (ArmCondition.GT) goto B14;

    B27:
        UnresolvedCall();
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CustomProfile.HierarchyReorderContentState>(/* … */);
        if (x22 == 0) goto B36;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.HierarchyDeleteContentState>(/* … */);
        if (x22 == 0) goto B36;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B36;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x8 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B36;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B36;
        UnityEngine.Behaviour.set_enabled(/* … */);
        CustomProfile.ContentHierarchyView.UpdateContentCountText(/* … */);
        CustomProfile.ContentHierarchyView.UpdateHideCount(/* … */);
        return;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B38;
        goto B5;

    B36:
        UnresolvedCall();
    }

    public void AddContent(ContentHierarchyElementView view)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x19 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B6;
        TailCall(Sekai.UI.ReorderableList.AddElement);

    B6:
        UnresolvedCall();
    }

    public void AddContentToFront(ProfileContentViewBase content)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CustomProfile.ContentHierarchyView.AddContent(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.SetSiblingIndex(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B18;
        _ = UnityEngine.Object.name;
        CallIndirect(x9);
        if (x22 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        // fcmp s8, s0
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        CustomProfile.ContentHierarchyView.UpdateElementPreviewAt(/* … */);
        if (x8 == 0) goto B18;
        CustomProfile.ContentHierarchyView.UpdateContentCountText(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private IEnumerator ApplyPreviewInstanceCoroutine(int elementIndex, ProfileContentViewBase content)
    {
        // Generated implementations: 6, 1376 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void Awake()
    {
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CustomProfile.ContentHierarchyView.ParentRectTransform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.RectTransform.rect;
        _ = CustomProfile.ContentHierarchyView.RectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B9;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        _ = CustomProfile.ContentHierarchyView.RectTransform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.RectTransform.sizeDelta;
        _ = CustomProfile.ContentHierarchyView.RectTransform;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B9:
        UnresolvedCall();
    }

    public void ChangeStateTo(ContentHierarchyView.StateType to)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void DeselectAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B14;
        goto B7;

    B22:
        UI.CustomTextMesh.SetText(/* … */);

    B6:
        if (x0 == 0) goto B14;

    B7:
        // cmp w20, w8
        if (ArmCondition.GE) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B14;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        CP.TextUtility.ConvertBreakLineToSpace(/* … */);
        if (x21 != 0) goto B22;

    B14:
        UnresolvedCall();

    B26:
        return;
    }

    public void Inactivate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.MonoBehaviour.StopAllCoroutines(/* … */);
        if (x0 == 0) goto B42;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        UnityEngine.Object.Destroy(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B52:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if ((w9 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B54:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B27:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B42;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Exit(/* … */);
        if (x0 == 0) goto B42;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x20 == 0) goto B42;
        UnresolvedCall();
        if (w0 == 0) goto B36;
        // cmp w2, #1
        if (ArmCondition.LT) goto B37;
        System.Array.Clear(/* … */);
        goto B37;

    B36:

    B37:
        if (x0 == 0) goto B42;
        UI.ReorderableList.ClearElement(/* … */);
        if (x0 == 0) goto B42;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnChangeSize(bool maximum)
    {
        _ = CustomProfile.ContentHierarchyView.RectTransform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.RectTransform.sizeDelta;
        // cmp w19, #0
        _ = CustomProfile.ContentHierarchyView.RectTransform;
        if (x0 == 0) goto B19;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (w19 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B19;
        goto B8;

    B7:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x21 == 0) goto B19;

    B8:
        UnityEngine.Transform.set_rotation(/* … */);
        _ = CustomProfile.ContentHierarchyView.RectTransform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.RectTransform.rect;
        _ = CustomProfile.ContentHierarchyView.ParentRectTransform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.RectTransform.rect;
        _ = CustomProfile.ContentHierarchyView.RectTransform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s12, s8
        if (ArmCondition.LE) goto B16;
        _ = CustomProfile.ContentHierarchyView.RectTransform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        goto B17;

    B16:

    B17:
        _ = CustomProfile.ContentHierarchyView.RectTransform;
        if (x0 == 0) goto B19;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B4:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B20;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (w8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B7:
        if (w8 == 0) goto B12;

    B8:
        if (x20 != 0) goto B23;
        goto B20;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B12:
        UnresolvedCall();
        if (x20 == 0) goto B20;

    B23:
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x19 == 0) goto B20;
        TailCall(UnityEngine.Transform.set_rotation);

    B18:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x19 == 0) goto B20;
        TailCall(UnityEngine.Transform.set_rotation);

    B20:
        UnresolvedCall();
    }

    private void OnSelectedLockButton(int index, bool isLock)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        CustomProfile.ContentHierarchyView.UpdateHideCount(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void OnSelectedVisibleButton(int index, bool visible)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        CustomProfile.ContentHierarchyView.UpdateHideCount(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void RefreshParams()
    {
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x19 == 0) goto B6;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B6:
        UnresolvedCall();
    }

    public void RemoveContentAt(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        UI.ReorderableList.RemoveElementAt(/* … */);
        if (x8 == 0) goto B13;

    B5:
        if (ArmCondition.MI) goto B12;
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        // cmp w0, w20
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void RenameTo(int targetIndex, string newName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B36;
        if (w8 == 0) goto B36;
        goto B7;

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);

    B6:
        if (x0 == 0) goto B16;

    B7:
        // cmp w22, w8
        if (ArmCondition.GE) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        // cmp w0, w20
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        goto B30;

    B36:
        return;

    B16:
        UnresolvedCall();
    }

    private void ScreenPointToLocalPointInContent(Vector2 inputScreenPoint, out Vector2 localPoint)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B9:
        _ = ScreenManager.RenderCamera;
        _ = CustomProfile.ContentHierarchyView.ParentRectTransform;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B9;

    B8:
        UnresolvedCall();
    }

    public void SelectTo(int targetIndex, bool autoScrollSelectContent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B29;
        if (w24 == 0) goto B48;
        goto B7;

    B41:
        UI.CustomTextMesh.SetText(/* … */);

    B6:
        if (x0 == 0) goto B29;

    B7:
        // cmp w22, w8
        if (ArmCondition.GE) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        // cmp w8, w20
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B29;
        CustomProfile.ContentHierarchyElementView.Select(/* … */);
        goto B6;

    B14:
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B29;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        CP.TextUtility.ConvertBreakLineToSpace(/* … */);
        if (x23 != 0) goto B41;

    B29:
        UnresolvedCall();

    B22:
        if (w21 == 0) goto B26;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        // fcmp s0, s1
        // fcmp s0, #0.0
        UnityEngine.UI.ScrollRect.set_verticalNormalizedPosition(/* … */);

    B26:
        if (x0 == 0) goto B29;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B48:
        return;
    }

    private void UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
    {
        if (x1 == 0) goto B2;
        CustomProfile.ContentHierarchyView.ScreenPointToLocalPointInContent(/* … */);
        TailCall(CP.SystemUtility.SafeCallback);

    B2:
        UnresolvedCall();
    }

    private void UnityEngine.EventSystems.IDragHandler.OnDrag(PointerEventData eventData)
    {
        _ = CustomProfile.ContentHierarchyView.RectTransform;
        if (x0 == 0) goto B6;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x20 == 0) goto B6;
        CustomProfile.ContentHierarchyView.ScreenPointToLocalPointInContent(/* … */);
        _ = CustomProfile.ContentHierarchyView.ParentRectTransform;
        if (x0 == 0) goto B6;
        _ = UnityEngine.RectTransform.rect;
        _ = CustomProfile.ContentHierarchyView.RectTransform;
        if (x0 == 0) goto B6;
        _ = UnityEngine.RectTransform.rect;
        _ = CustomProfile.ContentHierarchyView.RectTransform;
        if (x0 == 0) goto B6;
        // fcmp s1, s2
        // fcmp s1, #0.0
        // fcmp s3, #0.0
        // fcmp s3, s10
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void UnityEngine.EventSystems.IEndDragHandler.OnEndDrag(PointerEventData eventData)
    {
        TailCall(CP.SystemUtility.SafeCallback);
    }

    public void UpdateContentCountText(int count)
    {
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B29;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B27:
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B23;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B8:
        if (w8 == 0) goto B24;
        UnresolvedCall();
        if (w8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B11:
        if (w8 == 0) goto B22;

    B12:
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B14:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B24;
        UnresolvedCall();
        if (x20 == 0) goto B23;
        // cmp w24, w19
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B27;
        goto B3;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B22:
        UnresolvedCall();
        goto B12;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateElementPreviewAt(int index, ProfileContentViewBase content)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B11;
        CallIndirect(x9);
        // cmp w0, #7
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B11:
        UnresolvedCall();
    }

    private void UpdateHideCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        goto B5;

    B4:
        if (x0 == 0) goto B12;

    B5:
        // cmp w20, w8
        if (ArmCondition.GE) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B4;

    B10:
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B12;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateSizeHandlIconRotation(bool maximum)
    {
        if (w1 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x19 == 0) goto B7;
        TailCall(UnityEngine.Transform.set_rotation);

    B5:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x19 == 0) goto B7;
        TailCall(UnityEngine.Transform.set_rotation);

    B7:
        UnresolvedCall();
    }

    public void UpdateView(List<ProfileContentViewBase> contents)
    {
        if ((w8 & (1UL << 0)) != 0) goto B121;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B121:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B76;
        // cmp w22, #1
        if (ArmCondition.MI) goto B26;

    B5:
        if (x0 == 0) goto B76;
        // cmp w8, w24
        if (ArmCondition.GT) goto B14;
        if (x8 == 0) goto B76;
        if (x8 == 0) goto B76;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B76;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B76;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CustomProfile.ContentHierarchyView.AddContent(/* … */);
        if (x0 == 0) goto B76;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B76;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B76;
        UnityEngine.Transform.SetSiblingIndex(/* … */);
        if (x0 == 0) goto B76;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B76;
        _ = UnityEngine.Object.name;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B76;
        CallIndirect(x9);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B76;
        if (x25 == 0) goto B76;
        if ((w8 & (1UL << 0)) != 0) goto B128;
        UnresolvedCall();

    B128:
        // fcmp s8, s9
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CustomProfile.ContentHierarchyView.UpdateElementPreviewAt(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B76;
        UnityEngine.Object.GetInstanceID(/* … */);
        if (x8 == 0) goto B76;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w22, #0
        if (ArmCondition.GT) goto B5;

    B26:
        if (x8 == 0) goto B76;
        // cmp w22, w8
        if (ArmCondition.LT) goto B29;

    B28:
        CustomProfile.ContentHierarchyView.RemoveContentAt(/* … */);
        // cmp w22, w8
        if (ArmCondition.GE) goto B28;

    B29:
        if (x0 == 0) goto B76;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B76;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B32:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B69;
        if ((w9 & (1UL << 0)) != 0) goto B99;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B37;
        goto B38;

    B99:
        if ((w9 & (1UL << 0)) != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B100;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B100:
        if ((w9 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B77;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B101;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B49;
        goto B50;

    B101:
        if ((w9 & (1UL << 0)) != 0) goto B50;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B62;
        if ((w9 & (1UL << 0)) != 0) goto B102;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B57;
        goto B58;

    B102:
        if ((w9 & (1UL << 0)) != 0) goto B58;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnityEngine.Object.Destroy(/* … */);

    B62:
        if ((w9 & (1UL << 0)) != 0) goto B103;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B66;
        goto B67;

    B103:
        if ((w9 & (1UL << 0)) != 0) goto B67;

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B78;
        UnresolvedCall();
        goto B32;

    B69:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B70:
        if (x22 == 0) goto B76;
        // cmp w8, #1
        if (ArmCondition.LT) goto B132;

    B73:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B76;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B73;

    B132:
        CustomProfile.ContentHierarchyView.UpdateContentCountText(/* … */);
        CustomProfile.ContentHierarchyView.UpdateHideCount(/* … */);
        return;

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        goto B80;

    B78:
        UnresolvedCall();
        goto B80;

    B79:
        UnresolvedCall();

    B80:
        goto B133;
        goto B134;
        goto B134;
        goto B133;
        goto B134;

    B133:
        goto B135;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;

    B134:

    B135:
        // cmp w1, #1
        if (ArmCondition.NE) goto B108;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B70;
        UnresolvedCall();

    B108:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public int get_ElementCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        return Result();
    }

    public List<ContentHierarchyElementView> get_Elements()
    {
        return Result();
    }

    public bool get_IsActivate()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

    public bool get_IsMaximumSize()
    {
        return Result();
    }

    public Action get_OnBeginDragWindow()
    {
        return Result();
    }

    public ReorderableList.OnReorderCallback get_OnBeginOrder()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Action<ContentHierarchyView.StateType> get_OnChangeState()
    {
        return Result();
    }

    public ContentHierarchyView.OnDestroyElementsCallback get_OnDestroyElements()
    {
        return Result();
    }

    public Action get_OnEndDragWindow()
    {
        return Result();
    }

    public ReorderableList.OnReorderCallback get_OnEndOrder()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public ContentHierarchyView.OnSelectElementCallback get_OnSelectedContent()
    {
        return Result();
    }

    public Action<ContentHierarchyView.StateType, int, bool> get_OnSelectedContentLock()
    {
        return Result();
    }

    public Action<ContentHierarchyView.StateType, int, bool> get_OnSelectedContentVisible()
    {
        return Result();
    }

    public ReorderableList.OnReorderCallback get_OnUpdateOrder()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public RectTransform get_ParentRectTransform()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B9;
        // cmp x9, x8
        // cmp x9, x8
        goto B10;

    B9:

    B10:
        UnresolvedCall();
        return Result();

    B11:
        UnresolvedCall();
    }

    public HashSet<int> get_PlanToDeleteSet()
    {
        return Result();
    }

    public RectTransform get_RectTransform()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        // cmp x9, x8
        // cmp x9, x8
        goto B9;

    B8:

    B9:
        UnresolvedCall();
        return Result();
    }

    private void set_Elements(List<ContentHierarchyElementView> value)
    {
        TailCall(Unresolved);
    }

    public void set_IsMaximumSize(bool value)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        TailCall(Sekai.CustomProfile.ContentHierarchyView.OnChangeSize);
    }

    public void set_OnBeginDragWindow(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnChangeState(Action<ContentHierarchyView.StateType> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnEndDragWindow(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnSelectedContentLock(Action<ContentHierarchyView.StateType, int, bool> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnSelectedContentVisible(Action<ContentHierarchyView.StateType, int, bool> value)
    {
        TailCall(Unresolved);
    }

    private void set_PlanToDeleteSet(HashSet<int> value)
    {
        TailCall(Unresolved);
    }

}
