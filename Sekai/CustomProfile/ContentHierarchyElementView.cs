// Sekai.CustomProfile.ContentHierarchyElementView
namespace Sekai.CustomProfile;

class ContentHierarchyElementView
{
    public ContentHierarchyElementView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ActivatePreviewText()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Deselect()
    {
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        CP.TextUtility.ConvertBreakLineToSpace(/* … */);
        if (x20 == 0) goto B3;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B3:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        _ = CustomProfile.SwitchButton.OnSelected;
        if (x0 == 0) goto B5;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B5;
        _ = CustomProfile.SwitchButton.OnSelected;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B5:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        // Generated implementations: 2, 408 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = CustomProfile.SwitchButton.OnSelected;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B7;
        _ = CustomProfile.SwitchButton.OnSelected;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

    public UniTaskVoid Refresh(string contentName, bool visible, bool isLock)
    {
        // Async MoveNext: 1096 bytes, 72 blocks, 29 conditional branches.
        // Async call: CP.TextUtility.ConvertBreakLineToSpace x1
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.CustomProfile.SwitchButton.Refresh x2
        // Async call: Sekai.UI.CustomTextMesh.SetText x1
        // Async call: Sekai.UI.UIPartsMarquee.Init x1
        // Async call: Sekai.UI.UIPartsMarquee.set_EnableMarquee x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void Select()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CP.TextUtility.ConvertBreakLineToSpace(/* … */);
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B6:
        if (w8 == 0) goto B10;
        UnresolvedCall();
        if (x19 == 0) goto B9;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetActiveLoadPreviewIcon(bool active)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetLockStatus(bool isLock)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CustomProfile.SwitchButton.Refresh);

    B2:
        UnresolvedCall();
    }

    public void SetPreviewInstance(ProfileContentViewBase instance)
    {
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B22;
        _ = UnityEngine.RectTransform.rect;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        // fcmp s8, s9
        if (x0 == 0) goto B22;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B22;
        UnityEngine.Transform.set_parent(/* … */);
        if (x0 == 0) goto B22;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B22;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B22;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x20 == 0) goto B22;
        UnityEngine.Transform.set_rotation(/* … */);
        if (x0 == 0) goto B22;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x19 == 0) goto B22;
        // fcmp s1, s2
        TailCall(UnityEngine.Transform.set_localScale);

    B22:
        UnresolvedCall();
    }

    public UniTaskVoid SetText(string text)
    {
        // Async MoveNext: 1240 bytes, 79 blocks, 32 conditional branches.
        // Async call: CP.TextUtility.ConvertBreakLineToSpace x2
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.UI.CustomTextMesh.SetText x1
        // Async call: Sekai.UI.UIPartsMarquee.Init x1
        // Async call: Sekai.UI.UIPartsMarquee.set_EnableMarquee x1
        // Async call: Sekai.WordingManager.GetFormat x1
        // Generated implementations: 2, 1252 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void SetVisibleStatus(bool visible)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CustomProfile.SwitchButton.Refresh);

    B2:
        UnresolvedCall();
    }

    public int get_AccessIndex()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.GetSiblingIndex);

    B2:
        UnresolvedCall();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

    public bool get_Lock()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CustomProfile.SwitchButton.get_IsShowEnableImage);

    B2:
        UnresolvedCall();
    }

    public Action<int, bool> get_OnSelectedLock()
    {
        return Result();
    }

    public Action<int, bool> get_OnSelectedVisible()
    {
        return Result();
    }

    public bool get_Visible()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CustomProfile.SwitchButton.get_IsShowEnableImage);

    B2:
        UnresolvedCall();
    }

    private void set_IsSelected(bool value)
    {
        return;
    }

    public void set_OnSelectedLock(Action<int, bool> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnSelectedVisible(Action<int, bool> value)
    {
        TailCall(Unresolved);
    }

}
