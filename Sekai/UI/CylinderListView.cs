// Sekai.UI.CylinderListView
namespace Sekai.UI;

class CylinderListView
{
    public CylinderListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CreateViewItem(int dataNum, int defaultIndex = 0)
    {
        // Generated implementations: 5, 328 bytes total.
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

    B2:
        if (x0 == 0) goto B42;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B42;
        if (w8 == 0) goto B36;
        if (w8 == 0) goto B37;

    B6:
        // fcmp s0, s1
        // ccmp w23, w8, #2, ne
        if (ArmCondition.HI) goto B24;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B42;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B42;
        UnresolvedCall();
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B42;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B42;
        // cmp x9, x8
        if (ArmCondition.NE) goto B42;
        // cmp w8, #0
        UnityEngine.RectTransform.set_pivot(/* … */);
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        UI.CylinderListView.SetListViewItem(/* … */);
        // cmp w28, #2
        if (ArmCondition.LO) goto B24;

    B16:
        if (x0 == 0) goto B42;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B42;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B42;
        UnresolvedCall();
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B42;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B42;
        // cmp x9, x8
        if (ArmCondition.NE) goto B42;
        // cmp w8, #0
        UnityEngine.RectTransform.set_pivot(/* … */);
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        UI.CylinderListView.SetListViewItem(/* … */);
        // cmp w28, w21
        if (ArmCondition.GT) goto B16;

    B24:
        if (x8 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B42;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B42;
        UnresolvedCall();
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UI.CylinderListView.GetGridPosition(/* … */);
        UI.CylinderListView.MoveScrollPosition(/* … */);
        if (w8 == 0) goto B38;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B39;

    B32:
        if (w8 == 0) goto B40;

    B33:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B34:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B35:
        return;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B37:
        UnresolvedCall();
        goto B6;

    B38:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;

    B39:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w8 != 0) goto B33;

    B40:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B34;
        goto B35;

    B42:
        UnresolvedCall();
    }

    public int GetCenterIndex()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B5;
        // cmp w20, #0
        // fcmp s0, s2
        // fcmp s1, #0.0
        // fcmp s0, #0.0
        return Result();

    B5:
        UnresolvedCall();
    }

    private float GetGridPosition(int index)
    {
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B10;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B10;
        if (w8 == 0) goto B8;
        if (w8 == 0) goto B9;

    B6:
        if (x8 == 0) goto B10;

    B7:
        // cmp w21, #0
        // fcmp s4, s3
        // cmp w8, #0
        // fcmp s3, s0
        return Result();

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        if (x8 != 0) goto B7;

    B10:
        UnresolvedCall();
    }

    public void MoveCenterPosition(float duration, float targetPos)
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B5;
        // cmp w9, #0
        TailCall(Sekai.UI.CylinderListView.MoveScrollPosition);

    B5:
        UnresolvedCall();
    }

    public void MoveGridPosition(float duration, int index)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UI.CylinderListView.GetGridPosition(/* … */);
        TailCall(Sekai.UI.CylinderListView.MoveScrollPosition);

    B3:
        UnresolvedCall();
    }

    private void MoveScrollPosition(float duration, float targetPos)
    {
        // Generated implementations: 2, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);
    }

    private void OnClickLeftArrowButton()
    {
        UI.CylinderListView.GetCenterIndex(/* … */);
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UI.CylinderListView.GetGridPosition(/* … */);
        TailCall(Sekai.UI.CylinderListView.MoveScrollPosition);

    B3:
        UnresolvedCall();
    }

    private void OnClickRightArrowButton()
    {
        UI.CylinderListView.GetCenterIndex(/* … */);
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UI.CylinderListView.GetGridPosition(/* … */);
        TailCall(Sekai.UI.CylinderListView.MoveScrollPosition);

    B3:
        UnresolvedCall();
    }

    private void OnValueChangedScroll(bool withOnScroll)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // cmp w8, #0
        if (x8 == 0) goto B12;

    B6:
        // fcmp s2, s3
        if (ArmCondition.PL) goto B13;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x9 == 0) goto B12;
        UI.CylinderListView.SetListViewItem(/* … */);
        if (x8 != 0) goto B6;

    B12:
        UnresolvedCall();

    B13:
        // fcmp s2, #0.0
        if (ArmCondition.LE) goto B20;

    B15:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        UI.CylinderListView.SetListViewItem(/* … */);
        // fcmp s1, #0.0
        if (ArmCondition.GT) goto B15;

    B20:
        if (w20 == 0) goto B22;
        CP.SystemUtility.SafeCallback(/* … */);

    B22:
        return;
    }

    private void SetListViewItem(ListViewItem listViewItem, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        // cmp x9, x8
        if (x8 == 0) goto B11;
        if (x22 == 0) goto B11;
        // cmp w9, #0
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        _ = UnityEngine.RectTransform.anchoredPosition;

    B7:
        if (ArmCondition.GE) goto B7;

    B8:
        if (ArmCondition.MI) goto B8;
        CallIndirect(x9);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B10:

    B11:
        UnresolvedCall();
    }

    private float get_ItemSize()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public List<ListViewItem> get_Items()
    {
        return Result();
    }

    public CustomScrollRect get_ScrollRect()
    {
        return Result();
    }

}
