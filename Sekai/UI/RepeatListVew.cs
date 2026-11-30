// Sekai.UI.RepeatListVew
namespace Sekai.UI;

class RepeatListVew
{
    public RepeatListVew()
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.UI.ListView..ctor);
    }

    protected override void CheckData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.ListView.IsHorizontal(/* … */);
        if (w0 == 0) goto B14;
        if (w8 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B30;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B7:
        if (w8 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B10:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B28;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        goto B26;

    B14:
        UI.ListView.IsVertical(/* … */);
        if (w0 == 0) goto B27;
        if (w8 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B30;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B19:
        if (w8 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B22:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B28;
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:

    B26:
        CP.LogUtility.LogError(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

    public virtual UniTask ExecuteShuffleAsync(float power = 100000, CancellationToken ct)
    {
        // Async MoveNext: 1532 bytes, 110 blocks, 34 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x4
        // Async call: Sekai.UI.ListView.IsHorizontal x1
        // Async call: Sekai.UI.ListView.IsVertical x1
        // Async call: Sekai.UI.ListView.StartSnap x2
        // Generated implementations: 5, 2588 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    Cysharp_Threading_Tasks_UniTask_o Sekai_UI_RepeatListVew__ExecuteShuffleAsync___Il2CppFullySharedGenericType_ (Sekai_UI_RepeatListVew_o* __this, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o listViewItem, float power, System_Threading_CancellationToken_o ct, const MethodInfo_1C9BF0C* method) // Native signature
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void ExecuteSnapStartAction()
    {
        TailCall(Sekai.UI.RepeatListVew.RepeatPosition);
    }

    public override int GetContentCenterIndex(float offsetPos = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UI.ListView.IsHorizontal(/* … */);
        if (w0 == 0) goto B9;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        // cmp x9, x8
        if (ArmCondition.NE) goto B18;
        _ = UnityEngine.RectTransform.rect;
        goto B16;

    B9:
        UI.ListView.IsVertical(/* … */);
        if (w0 == 0) goto B17;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        // cmp x9, x8
        if (ArmCondition.NE) goto B18;
        _ = UnityEngine.RectTransform.rect;

    B16:
        // fcmp s1, s0

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    public override int GetContentFirstIndex()
    {
        UI.ListView.IsHorizontal(/* … */);
        if (w0 == 0) goto B5;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectOffset.left;
        goto B10;

    B5:
        UI.ListView.IsVertical(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectOffset.top;

    B10:
        // fcmp s0, s1
        TailCall(CP.MathUtility.Wrap);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public override Vector2 GetContentPosition(int firstIndex, float offsetPos = 0)
    {
        UI.ListView.IsHorizontal(/* … */);
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectOffset.left;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.anchoredPosition;
        goto B13;

    B5:
        UI.ListView.IsVertical(/* … */);
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectOffset.top;
        goto B13;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    protected override int GetFirstIndex()
    {
        UI.ListView.IsHorizontal(/* … */);
        if (w0 == 0) goto B4;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.RectTransform.anchoredPosition;
        goto B8;

    B4:
        UI.ListView.IsVertical(/* … */);
        if (w0 == 0) goto B9;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.RectTransform.anchoredPosition;

    B8:
        // fcmp s1, s0

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    protected override int GetListViewIndex(int dataIndex)
    {
        TailCall(CP.MathUtility.Wrap);
    }

    protected override int GetNeedViewItemNumHorizontal()
    {
        TailCall(Sekai.UI.ListView.GetMaxViewItemNumHorizontal);
    }

    protected override int GetNeedViewItemNumVertical()
    {
        TailCall(Sekai.UI.ListView.GetMaxViewItemNumVertical);
    }

    protected override float GetSnapTargetPosX(float checkPosX)
    {
        return Result();
    }

    protected override float GetSnapTargetPosY(float checkPosY)
    {
        return Result();
    }

    protected override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        _ = UnityEngine.RectOffset.left;
        if (x0 == 0) goto B27;
        _ = UnityEngine.RectOffset.top;
        UI.ListView.IsHorizontal(/* … */);
        if (w0 == 0) goto B12;
        if (w8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        // cmp x9, x8
        if (ArmCondition.NE) goto B27;
        _ = UnityEngine.RectTransform.rect;

    B11:
        return;

    B12:
        UI.ListView.IsVertical(/* … */);
        if (w0 == 0) goto B11;
        if (w8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        // cmp x9, x8
        if (ArmCondition.NE) goto B27;
        _ = UnityEngine.RectTransform.rect;
        return;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B27;

    B20:
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B22:
        if (w8 == 0) goto B28;
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogError(/* … */);
        return;

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B20;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual void OnPointerDown(PointerEventData pointerEventData)
    {
        TailCall(Sekai.UI.RepeatListVew.RepeatPosition);
    }

    protected void RepeatPosition()
    {
        UI.ListView.IsHorizontal(/* … */);
        if (w0 == 0) goto B14;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s0, #0.0
        if (ArmCondition.MI) goto B9;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B29;

    B9:
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.anchoredPosition;
        CP.MathUtility.Wrap(/* … */);
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        goto B28;

    B14:
        UI.ListView.IsVertical(/* … */);
        if (w0 == 0) goto B29;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s1, #0.0
        if (ArmCondition.MI) goto B23;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s8, s1
        if (ArmCondition.LE) goto B29;

    B23:
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.anchoredPosition;
        CP.MathUtility.Wrap(/* … */);
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;

    B28:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        UI.ListView.RefreshListViewItemAll(/* … */);

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    public void SetActiveDragCellGuideLine(bool isActive)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    protected override void SetListViewItemHorizontal(ListViewItem listViewItem, int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x9, x8
        goto B6;

    B5:

    B6:
        CP.MathUtility.Wrap(/* … */);
        if (x22 == 0) goto B8;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        _ = UnityEngine.RectTransform.anchoredPosition;
        CP.MathUtility.Wrap(/* … */);
        CallIndirect(x9);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    protected override void SetListViewItemVertical(ListViewItem listViewItem, int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        CP.MathUtility.Wrap(/* … */);
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        _ = UnityEngine.RectTransform.anchoredPosition;
        CP.MathUtility.Wrap(/* … */);
        CallIndirect(x9);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B6:
        CP.MathUtility.Wrap(/* … */);

    B7:
        UnresolvedCall();
    }

}
