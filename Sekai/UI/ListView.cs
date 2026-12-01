// Sekai.UI.ListView
namespace Sekai.UI;

class ListView
{
    public ListView()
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

    public void AddViewItem(int addDataNum)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.ListView.SetContentSize(/* … */);
        UI.ListView.SetListViewData(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B22;
        // cmp w9, #1
        if (ArmCondition.LT) goto B21;
        goto B6;

    B23:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallIndirect(x9);

    B5:
        // cmp w20, w8
        if (ArmCondition.GE) goto B21;

    B6:
        // cmp w20, w25
        if (ArmCondition.GE) goto B15;
        if (x21 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B5;

    B15:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B22;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B22;
        UnresolvedCall();
        if (x0 != 0) goto B23;

    B22:
        UnresolvedCall();

    B21:
        UI.ListView.RefreshListViewItemAll(/* … */);
        UI.ListView.StartSnap(/* … */);
        return;
    }

    protected virtual void CheckData()
    {
        return;
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        UnityEngine.Object.Destroy(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x19 == 0) goto B22;
        UnresolvedCall();
        if (w0 == 0) goto B19;
        // cmp w2, #1
        if (ArmCondition.LT) goto B20;
        System.Array.Clear(/* … */);
        goto B20;

    B19:

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void CreateViewItem(int dataNum, bool isSnap = true, bool isFastMode = false, bool isSetFirstIndex = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B70;
        CallIndirect(x9);
        UI.ListView.SetContentSize(/* … */);
        UI.ListView.SetListViewData(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B70;
        if (w24 == 0) goto B18;
        // cmp w24, w22
        if (ArmCondition.NE) goto B27;
        // cmp w24, #1
        if (ArmCondition.LT) goto B71;
        goto B10;

    B9:
        // cmp w22, w8
        if (ArmCondition.GE) goto B71;

    B10:
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B70;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B70;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B9;

    B18:
        // cmp w22, #1
        if (ArmCondition.LT) goto B71;

    B20:
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B70;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B70;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B70;
        UnresolvedCall();
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallIndirect(x9);
        // cmp w22, w8
        if (ArmCondition.LT) goto B20;
        goto B71;

    B27:
        if (ArmCondition.GE) goto B47;
        // cmp w22, #1
        if (ArmCondition.LT) goto B71;
        goto B32;

    B30:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallIndirect(x9);

    B31:
        // cmp w22, w8
        if (ArmCondition.GE) goto B71;

    B32:
        // cmp w22, w24
        if (ArmCondition.GE) goto B41;
        if (x23 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B70;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B31;
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B70;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B31;

    B41:
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B70;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B70;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B70;
        UnresolvedCall();
        if (x0 != 0) goto B30;

    B70:
        UnresolvedCall();

    B47:
        // cmp w22, #1
        if (ArmCondition.LT) goto B59;
        goto B51;

    B50:
        // cmp w23, w22
        if (ArmCondition.GE) goto B59;

    B51:
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B70;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B50;
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B70;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B50;

    B59:
        // cmp w22, w24
        if (ArmCondition.GE) goto B71;
        goto B63;

    B62:
        // cmp w24, w22
        if (ArmCondition.EQ) goto B71;

    B63:
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B70;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B62;
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B70;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B62;

    B71:
        UI.ListView.RefreshListViewItemAll(/* … */);
        if (w20 == 0) goto B73;
        UI.ListView.StartSnap(/* … */);

    B73:
        return;
    }

    public UniTask CreateViewItemAsync(int dataCount, int frameCount, CancellationToken ctx, bool isSnap = false)
    {
        // Async MoveNext: 1796 bytes, 125 blocks, 44 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate<object> x1
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.UI.ListView.GetOneViewItemSizeX x1
        // Async call: Sekai.UI.ListView.GetOneViewItemSizeY x1
        // Async call: Sekai.UI.ListView.SetContentSize x1
        // Async call: Sekai.UI.ListView.SetListViewData x1
        // Async call: Sekai.UI.ListView.StartSnap x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x4
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 2, 1808 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool EnableScroll()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B5:
        UnresolvedCall();
    }

    protected virtual void ExecuteSnapEndAction()
    {
        return;
    }

    protected virtual void ExecuteSnapStartAction()
    {
        return;
    }

    public virtual int GetContentCenterIndex(float offsetPos = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B22;
        // cmp w10, #1
        if (ArmCondition.NE) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        if (x0 == 0) goto B22;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B22;
        _ = UnityEngine.RectOffset.left;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B22;
        // cmp x9, x8
        if (ArmCondition.NE) goto B22;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B22;
        _ = UnityEngine.RectOffset.left;
        goto B27;

    B12:
        if (w9 == 0) goto B21;
        if (x0 == 0) goto B22;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B22;
        _ = UnityEngine.RectOffset.top;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B22;
        // cmp x9, x8
        if (ArmCondition.NE) goto B22;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B22;
        _ = UnityEngine.RectOffset.top;

    B27:
        // fcmp s8, s2
        // fcmp s1, s2
        // cmp w10, w9
        // cmp w10, w8
        return Result();

    B21:
        return Result();

    B22:
        UnresolvedCall();
    }

    public virtual int GetContentFirstIndex()
    {
        if (x8 == 0) goto B14;
        // cmp w10, #1
        if (ArmCondition.NE) goto B7;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectOffset.left;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectOffset.left;
        goto B20;

    B7:
        if (w9 == 0) goto B21;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectOffset.top;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectOffset.top;

    B20:
        // fcmp s8, s2
        // fcmp s1, s2
        // cmp w10, w9
        // cmp w10, w8
        return Result();

    B21:
        return Result();

    B14:
        UnresolvedCall();
    }

    private float GetContentPosMaxVertical()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectOffset.top;
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectOffset.bottom;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectTransform.rect;
        TailCall(CP.MathUtility.ClampMin);

    B5:
        UnresolvedCall();
    }

    private float GetContentPosMinHorizontal()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectOffset.right;
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectOffset.left;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectTransform.rect;
        TailCall(CP.MathUtility.ClampMax);

    B5:
        UnresolvedCall();
    }

    public Vector2 GetContentPosition()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.RectTransform.get_anchoredPosition);

    B3:
        UnresolvedCall();
    }

    public virtual Vector2 GetContentPosition(int firstIndex, float offsetPos = 0)
    {
        if (x8 == 0) goto B21;
        // cmp w10, #1
        if (ArmCondition.NE) goto B10;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        if (w20 != 0) goto B6;
        if (x0 == 0) goto B21;
        _ = UnityEngine.RectOffset.left;

    B6:
        if (x0 == 0) goto B21;
        _ = UnityEngine.RectOffset.left;
        UI.ListView.GetContentPosMinHorizontal(/* … */);
        // fcmp s1, #0.0
        // fcmp s1, s0
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = UnityEngine.RectTransform.anchoredPosition;
        return Result();

    B10:
        if (w9 == 0) goto B24;
        if (w20 != 0) goto B15;
        if (x0 == 0) goto B21;
        _ = UnityEngine.RectOffset.top;
        if (x8 == 0) goto B21;

    B15:
        if (x0 == 0) goto B21;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B21;
        _ = UnityEngine.RectOffset.top;
        UI.ListView.GetContentPosMaxVertical(/* … */);
        // fcmp s1, s0
        // fcmp s1, #0.0
        return Result();

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        return Result();

    B21:
        UnresolvedCall();
    }

    public Vector2 GetContentSizeDelta()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.RectTransform.get_sizeDelta);

    B3:
        UnresolvedCall();
    }

    protected virtual int GetFirstIndex()
    {
        if (x8 == 0) goto B12;
        // cmp w10, #1
        if (ArmCondition.NE) goto B4;
        if ((w9 & (1UL << 0)) != 0) goto B3;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectOffset.left;
        goto B19;

    B4:
        if (w9 == 0) goto B3;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectOffset.top;

    B19:
        // fcmp s0, s1
        // cmp w8, w9
        // cmp w8, #0

    B3:
        return Result();

    B12:
        UnresolvedCall();
    }

    public ListViewItem GetFirstItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B4:
        return Result();
    }

    protected virtual int GetListViewIndex(int dataIndex)
    {
        // cmp w8, #1
        if (ArmCondition.LT) goto B2;
        return Result();

    B2:
        return Result();
    }

    protected int GetMaxViewItemNumHorizontal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s0, s1
        return Result();

    B6:
        UnresolvedCall();
    }

    protected int GetMaxViewItemNumVertical()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s0, s1
        return Result();

    B6:
        UnresolvedCall();
    }

    protected virtual int GetNeedViewItemNumHorizontal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s0, s1
        // cmp w9, w8
        return Result();

    B6:
        UnresolvedCall();
    }

    protected virtual int GetNeedViewItemNumVertical()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s0, s1
        // cmp w9, w8
        return Result();

    B6:
        UnresolvedCall();
    }

    private float GetOneViewItemSizeX()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private float GetOneViewItemSizeY()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    protected virtual float GetSnapTargetPosX(float checkPosX)
    {
        UI.ListView.GetContentPosMinHorizontal(/* … */);
        // fcmp s8, #0.0
        // fcmp s0, s8
        return Result();
    }

    protected virtual float GetSnapTargetPosY(float checkPosY)
    {
        UI.ListView.GetContentPosMaxVertical(/* … */);
        // fcmp s0, s8
        // fcmp s8, #0.0
        return Result();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    protected virtual void Initialize()
    {
        return;
    }

    protected bool IsHorizontal()
    {
        if (x8 == 0) goto B9;
        // cmp w9, #1
        if (ArmCondition.NE) goto B8;
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    protected bool IsVertical()
    {
        if (x8 == 0) goto B8;
        if ((w9 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        return Result();

    B8:
        UnresolvedCall();
    }

    public virtual void OnBeginDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        InputManager.EnableControledTouchCount(/* … */);
        if (w0 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        InputManager.RegisterTouchControl(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        InputManager.FinishControlSelectable(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        InputManager.CancelLongPressCheck(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (x20 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w9 == 0) goto B23;

    B21:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        TailCall(CP.SystemUtility.StopCoroutine);

    B14:
        return;

    B22:
        UnresolvedCall();
        if (w9 != 0) goto B21;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;
        goto B13;

    B18:
        UnresolvedCall();
    }

    protected virtual void OnCreateCellCallback(ListViewItem listViewItem, int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public virtual void OnEndDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        InputManager.EnableTouchControl(/* … */);
        if (w0 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        InputManager.ReleaseTouchControl(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        if (x20 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<UI.ListView.<SnapListView>d__118>(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if (w9 == 0) goto B29;

    B25:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B18;

    B13:
        if (x0 == 0) goto B19;

    B26:
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B27:
        return;

    B28:
        UnresolvedCall();
        if (w9 != 0) goto B25;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B18:
        UnresolvedCall();
        if (x0 != 0) goto B26;

    B19:
        UnresolvedCall();
    }

    public void OnExcuteAllCell(Action<ListViewItem, int> onExcuteAllCell, bool isSetFirstIndex = true)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w21 != 0) goto B5;

    B2:
        // cmp w8, #1
        if (ArmCondition.GE) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w21 == 0) goto B2;

    B5:
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B6:
        goto B13;

    B7:
        // cmp w22, w8
        if (ArmCondition.GE) goto B11;

    B13:
        CallIndirect(x10);
        if (x0 == 0) goto B12;
        // cmp w21, w8
        if (ArmCondition.GE) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B7;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void OnExcutePickCell(int index, Action<ListViewItem, int> onExcutePickCell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        // cmp w21, w8
        if (ArmCondition.GE) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected virtual void OnInstantiateCallback(ListViewItem listViewItem)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public virtual void OnValueChangedListView(Vector2 d)
    {
        TailCall(Sekai.UI.ListView.SetLoopListView);
    }

    protected void RefreshListViewItemAll(bool isSetFirstIndex = true)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w20 != 0) goto B5;

    B2:
        // cmp w8, #1
        if (ArmCondition.GE) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w20 == 0) goto B2;

    B5:
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B6:

    B12:
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B11;
        CallIndirect(x8);
        // cmp w20, w8
        if (ArmCondition.LT) goto B12;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    protected void ResetScrollRectVelocity()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
    }

    public void SetClampPosition(bool snapSkip = false)
    {
        if (x8 == 0) goto B17;
        // cmp w10, #1
        if (ArmCondition.NE) goto B7;
        if ((w9 & (1UL << 0)) != 0) goto B20;
        if (x21 == 0) goto B17;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UI.ListView.GetContentPosMinHorizontal(/* … */);
        // fcmp s8, #0.0
        // fcmp s8, s0
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = UnityEngine.RectTransform.anchoredPosition;
        goto B12;

    B7:
        if (w9 == 0) goto B20;
        if (x21 == 0) goto B17;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UI.ListView.GetContentPosMaxVertical(/* … */);
        // fcmp s9, s0
        // fcmp s9, #0.0

    B12:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x21 == 0) goto B17;
        UI.ListView.SetLoopListView(/* … */);
        TailCall(Sekai.UI.ListView.StartSnap);

    B17:
        UnresolvedCall();
    }

    public void SetContentFirstIndex(int firstIndex, bool snapSkip = false)
    {
        UI.ListView.SetContentPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B4;
        UI.ListView.SetLoopListView(/* … */);
        TailCall(Sekai.UI.ListView.StartSnap);

    B4:
        UnresolvedCall();
    }

    private void SetContentPosition(int firstIndex)
    {
        if (x21 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B30;
        if (w8 == 0) goto B31;

    B27:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;

    B28:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = UI.ScrollMask.MaskSoftness;
        goto B12;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:

    B12:
        if (x8 == 0) goto B19;
        // cmp w9, #1
        if (ArmCondition.NE) goto B15;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;

    B15:

    B16:
        // fcmp s0, #0.0
        CallIndirect(x9);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B19:
        UnresolvedCall();
    }

    public void SetContentPosition(Vector2 pos, bool snapSkip = false)
    {
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x21 == 0) goto B6;
        UI.ListView.SetLoopListView(/* … */);
        TailCall(Sekai.UI.ListView.StartSnap);

    B6:
        UnresolvedCall();
    }

    private void SetContentSize()
    {
        if (x8 == 0) goto B22;
        // cmp w9, #1
        if (ArmCondition.NE) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        if (x0 == 0) goto B22;
        _ = UnityEngine.RectOffset.left;
        if (x0 == 0) goto B22;
        _ = UnityEngine.RectOffset.right;
        // fcmp s9, #0.0
        if (ArmCondition.LE) goto B7;

    B7:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        goto B18;

    B10:
        if (w8 == 0) goto B19;
        if (x0 == 0) goto B22;
        _ = UnityEngine.RectOffset.top;
        if (x0 == 0) goto B22;
        _ = UnityEngine.RectOffset.bottom;
        // fcmp s9, #0.0
        if (ArmCondition.LE) goto B15;

    B15:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;

    B18:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        TailCall(Sekai.UIUtility.UpdateEnalbeScroll);

    B22:
        UnresolvedCall();
    }

    private void SetListViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        // cmp w9, #1
        if (ArmCondition.NE) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<UI.ListView.SetListViewItem>(/* … */);
        UnresolvedCall();
        // cmp w8, #0
        if (ArmCondition.LE) goto B10;

    B5:
        return;

    B6:
        if (w8 == 0) goto B5;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<UI.ListView.SetListViewItem>(/* … */);
        UnresolvedCall();
        // cmp w8, #0
        if (ArmCondition.GT) goto B5;
        return;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    protected virtual void SetListViewItemHorizontal(ListViewItem listViewItem, int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        if (x0 != 0) goto B7;
        goto B10;

    B6:
        if (x0 == 0) goto B10;

    B7:
        _ = UnityEngine.RectOffset.left;
        if (x0 == 0) goto B10;
        _ = UnityEngine.RectOffset.top;
        if (x22 == 0) goto B10;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        _ = UnityEngine.RectTransform.anchoredPosition;
        CallIndirect(x9);
        TailJumpIndirect(x4);

    B10:
        UnresolvedCall();
    }

    protected virtual void SetListViewItemVertical(ListViewItem listViewItem, int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        if (x0 != 0) goto B7;
        goto B10;

    B6:
        if (x0 == 0) goto B10;

    B7:
        _ = UnityEngine.RectOffset.left;
        if (x0 == 0) goto B10;
        _ = UnityEngine.RectOffset.top;
        if (x22 == 0) goto B10;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        _ = UnityEngine.RectTransform.anchoredPosition;
        CallIndirect(x9);
        TailJumpIndirect(x4);

    B10:
        UnresolvedCall();
    }

    private void SetLoopListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (x8 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        // cmp w0, w21
        if (ArmCondition.EQ) goto B22;
        // cmp w21, w20
        if (ArmCondition.GE) goto B13;
        goto B23;

    B8:
        // cmp w20, w21
        if (ArmCondition.EQ) goto B21;

    B23:
        // cmp w8, #1
        // ccmp w21, w9, #0, eq
        if (ArmCondition.LT) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B12;
        CallIndirect(x8);
        goto B8;

    B13:
        // cmp w20, w21
        if (ArmCondition.GE) goto B21;
        goto B27;

    B15:
        // cmp w20, w21
        if (ArmCondition.GE) goto B21;

    B27:
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        // cmp w8, w21
        if (ArmCondition.LT) goto B15;

    B18:
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B12;
        CallIndirect(x8);
        // cmp w20, w21
        if (ArmCondition.LT) goto B27;

    B21:

    B22:
        return;

    B12:
        UnresolvedCall();
    }

    public void SetPaddingTargetFittingHeight(RectTransform targetRect)
    {
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = UnityEngine.RectTransform.rect;
        if (x20 == 0) goto B6;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B6;
        // fcmp s0, s1
        UnityEngine.RectOffset.set_top(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.RectOffset.set_bottom);

    B6:
        UnresolvedCall();
    }

    public void SetPaddingTargetFittingWidth(RectTransform targetRect)
    {
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = UnityEngine.RectTransform.rect;
        if (x20 == 0) goto B6;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B6;
        // fcmp s0, s1
        UnityEngine.RectOffset.set_left(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.RectOffset.set_right);

    B6:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private IEnumerator SnapListView(Vector2 dragDelta, bool skip = false)
    {
        // Generated implementations: 6, 2164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<UI.ListView.<SnapListView>d__118>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    public void StartSnap(bool skip = false)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B19;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        CP.SystemUtility.StopCoroutine(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if (w0 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<UI.ListView.<SnapListView>d__118>(/* … */);
        if (x23 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (w8 == 0) goto B22;

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B23;

    B15:
        if (x0 == 0) goto B24;

    B16:
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B17:
        return;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;
        goto B5;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B23:
        UnresolvedCall();
        if (x0 != 0) goto B16;

    B24:
        UnresolvedCall();
    }

    public void StopSnap()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        TailCall(CP.SystemUtility.StopCoroutine);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;
        goto B4;
    }

    protected void UpdateEnabledScroll()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.UIUtility.UpdateEnalbeScroll);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.UIUtility.UpdateEnalbeScroll);
    }

    public int get_ColumnCount()
    {
        return Result();
    }

    public MonoBehaviour get_CoroutineExecutor()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        UnresolvedCall();
        return Result();
    }

    public int get_DataNum()
    {
        return Result();
    }

    public float get_HorizontalSpacing()
    {
        return Result();
    }

    public ListViewItem get_ListViewItemPrefab()
    {
        return Result();
    }

    public Action<ListViewItem, int> get_OnCreateCell()
    {
        return Result();
    }

    public Action get_OnExecuteSnapEnd()
    {
        return Result();
    }

    public Action get_OnExecuteSnapStart()
    {
        return Result();
    }

    public Action<ListViewItem> get_OnInstantiate()
    {
        return Result();
    }

    public RectOffset get_Padding()
    {
        return Result();
    }

    public int get_RowCount()
    {
        return Result();
    }

    public CustomScrollRect get_ScrollRect()
    {
        return Result();
    }

    public float get_SnapTargetPosOffset()
    {
        return Result();
    }

    public float get_VerticalSpacing()
    {
        return Result();
    }

    protected int get_needViewItemNum()
    {
        return Result();
    }

    public void set_ColumnCount(int value)
    {
        return;
    }

    public void set_CoroutineExecutor(MonoBehaviour value)
    {
        TailCall(Unresolved);
    }

    public void set_HorizontalSpacing(float value)
    {
        return;
    }

    public void set_ListViewItemPrefab(ListViewItem value)
    {
        TailCall(Unresolved);
    }

    public void set_OnCreateCell(Action<ListViewItem, int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnExecuteSnapEnd(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnExecuteSnapStart(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnInstantiate(Action<ListViewItem> value)
    {
        TailCall(Unresolved);
    }

    public void set_Padding(RectOffset value)
    {
        TailCall(Unresolved);
    }

    public void set_RowCount(int value)
    {
        return;
    }

    public void set_ScrollRect(CustomScrollRect value)
    {
        TailCall(Unresolved);
    }

    public void set_SnapTargetPosOffset(float value)
    {
        return;
    }

    public void set_VerticalSpacing(float value)
    {
        return;
    }

    protected void set_needViewItemNum(int value)
    {
        return;
    }

}
