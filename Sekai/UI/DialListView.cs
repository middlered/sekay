// Sekai.UI.DialListView
namespace Sekai.UI;

class DialListView
{
    public DialListView()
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

    public float CalcAngle(int index)
    {
        // cmp w8, #0
        return Result();
    }

    public void CreateViewItem(int dataNum)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B56;
        if (w24 == 0) goto B16;
        // cmp w24, w20
        if (ArmCondition.NE) goto B25;
        // cmp w20, #1
        if (ArmCondition.LT) goto B68;
        goto B8;

    B69:
        UnityEngine.GameObject.SetActive(/* … */);

    B7:
        // cmp w20, w21
        if (ArmCondition.EQ) goto B68;

    B8:
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B56;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B69;
        goto B56;

    B16:
        // cmp w20, #1
        if (ArmCondition.LT) goto B68;
        goto B19;

    B18:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w20, w21
        if (ArmCondition.EQ) goto B68;

    B19:
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B56;
        UnresolvedCall();
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        goto B18;

    B25:
        if (ArmCondition.GE) goto B45;
        // cmp w20, #1
        if (ArmCondition.LT) goto B68;
        goto B30;

    B28:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);

    B29:
        // cmp w20, w21
        if (ArmCondition.EQ) goto B68;

    B30:
        // cmp w21, w24
        if (ArmCondition.GE) goto B39;
        if (x23 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B56;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B29;

    B39:
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B56;
        UnresolvedCall();
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        goto B28;

    B45:
        // cmp w20, #1
        if (ArmCondition.LT) goto B57;
        goto B49;

    B47:
        UnityEngine.GameObject.SetActive(/* … */);

    B48:
        // cmp w20, w21
        if (ArmCondition.EQ) goto B57;

    B49:
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B56;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B48;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B47;

    B56:
        UnresolvedCall();

    B57:
        // cmp w24, w20
        if (ArmCondition.LE) goto B68;
        goto B60;

    B59:
        // cmp w24, w20
        if (ArmCondition.EQ) goto B68;

    B60:
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B56;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B59;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B59;

    B68:
        UI.DialListView.RefreshListViewItemAll(/* … */);
        return;
    }

    private Vector2 GetItemPosition(int index, float rate = 1)
    {
        // cmp w8, #0
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        return Result();
    }

    private void OnCreateCellCallback(ListViewItem listViewItem, int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnInstantiateCallback(ListViewItem listViewItem)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    private void OnValidate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B7;
        UI.DialListView.SetItemPosition(/* … */);
        if (x8 != 0) goto B4;

    B6:
        UnresolvedCall();

    B7:
        return;
    }

    private void RefreshListViewItemAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        goto B6;

    B5:
        if (x0 == 0) goto B11;

    B6:
        // cmp w20, w8
        if (ArmCondition.GE) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UI.DialListView.SetListViewItem(/* … */);
        goto B5;

    B12:
        return;

    B11:
        UnresolvedCall();
    }

    private void SetItemPosition(int index, float rate = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if ((w19 & (1UL << 31)) != 0) goto B12;
        // cmp w8, w19
        if (ArmCondition.LE) goto B12;
        // cmp w8, #0
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        UI.DialListView.SetItemPositionForced(/* … */);
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        UnityEngine.Transform.set_localScale(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void SetItemPositionAll(float rate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B7;
        UI.DialListView.SetItemPosition(/* … */);
        if (x8 != 0) goto B4;

    B6:
        UnresolvedCall();

    B7:
        return;
    }

    public void SetItemPositionForced(int index, Vector2 anchoredPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        if ((w1 & (1UL << 31)) != 0) goto B9;
        // cmp w8, w1
        if (ArmCondition.LE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        _ = UnityEngine.RectTransform.anchoredPosition;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void SetListViewItem(ListViewItem listViewItem, int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x9, x8
        goto B13;

    B5:

    B13:
        // cmp w8, #0
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x22 == 0) goto B12;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        _ = UnityEngine.RectTransform.anchoredPosition;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public float get_Interval()
    {
        return Result();
    }

    public bool get_IsClockwise()
    {
        return Result();
    }

    public List<ListViewItem> get_Items()
    {
        return Result();
    }

    public Action<ListViewItem, int> get_OnCreateCell()
    {
        return Result();
    }

    public Action<ListViewItem> get_OnInstantiate()
    {
        return Result();
    }

    public float get_Radius()
    {
        return Result();
    }

    public void set_OnCreateCell(Action<ListViewItem, int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnInstantiate(Action<ListViewItem> value)
    {
        TailCall(Unresolved);
    }

}
