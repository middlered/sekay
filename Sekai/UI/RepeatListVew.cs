// Sekai.UI.RepeatListVew
namespace Sekai.UI;

class RepeatListVew
{
    public RepeatListVew()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(Sekai.UI.ListView..ctor);
    }

    protected override void CheckData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B50:
        UI.ListView.IsHorizontal(/* … */);
        if (w0 == 0) goto B51;
        if (w8 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B28;
        if (x0 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B43:
        if (w8 == 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B46;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B46:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B36;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        goto B49;

    B51:
        UI.ListView.IsVertical(/* … */);
        if (w0 == 0) goto B27;
        if (w8 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B28;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B7:
        if (w8 == 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B10:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B36;
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:

    B49:
        CP.LogUtility.LogError(/* … */);

    B27:
        return;

    B36:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    public virtual UniTask ExecuteShuffleAsync(float power = 100000, CancellationToken ct)
    {
        // Async MoveNext: 1532 bytes, 112 blocks, 38 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x4
        // Async call: Sekai.UI.ListView.IsHorizontal x1
        // Async call: Sekai.UI.ListView.IsVertical x1
        // Async call: Sekai.UI.ListView.StartSnap x2
        // Generated implementations: 5, 2576 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    Cysharp_Threading_Tasks_UniTask_o Sekai_UI_RepeatListVew__ExecuteShuffleAsync___Il2CppFullySharedGenericType_ (Sekai_UI_RepeatListVew_o* __this, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o listViewItem, float power, System_Threading_CancellationToken_o ct, const MethodInfo_462E5E4* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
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
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UI.ListView.IsHorizontal(/* … */);
        if (w0 == 0) goto B27;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        // cmp x9, x8
        if (ArmCondition.NE) goto B18;
        _ = UnityEngine.RectTransform.rect;
        goto B29;

    B27:
        UI.ListView.IsVertical(/* … */);
        if (w0 == 0) goto B30;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        // cmp x9, x8
        if (ArmCondition.NE) goto B18;
        _ = UnityEngine.RectTransform.rect;

    B29:
        // fcmp s1, s0

    B30:
        return Result();

    B18:
        UnresolvedCall();
    }

    public override int GetContentFirstIndex()
    {
        UI.ListView.IsHorizontal(/* … */);
        if (w0 == 0) goto B25;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectOffset.left;
        goto B22;

    B25:
        UI.ListView.IsVertical(/* … */);
        if (w0 == 0) goto B27;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectOffset.top;

    B22:
        // fcmp s1, s0
        TailCall(CP.MathUtility.Wrap);

    B27:
        return Result();

    B12:
        UnresolvedCall();
    }

    public override Vector2 GetContentPosition(int firstIndex, float offsetPos = 0)
    {
        UI.ListView.IsHorizontal(/* … */);
        if (w0 == 0) goto B31;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectOffset.left;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.anchoredPosition;
        return Result();

    B31:
        UI.ListView.IsVertical(/* … */);
        if (w0 == 0) goto B26;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectOffset.top;
        return Result();

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        return Result();

    B14:
        UnresolvedCall();
    }

    protected override int GetFirstIndex()
    {
        UI.ListView.IsHorizontal(/* … */);
        if (w0 == 0) goto B27;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.RectTransform.anchoredPosition;
        goto B24;

    B27:
        UI.ListView.IsVertical(/* … */);
        if (w0 == 0) goto B29;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.RectTransform.anchoredPosition;

    B24:
        // fcmp s1, s0

    B29:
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
        if (w0 == 0) goto B47;
        if (w8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B50;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        // cmp x9, x8
        if (ArmCondition.NE) goto B27;
        _ = UnityEngine.RectTransform.rect;

    B11:
        return;

    B47:
        UI.ListView.IsVertical(/* … */);
        if (w0 == 0) goto B11;
        if (w8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B51;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        // cmp x9, x8
        if (ArmCondition.NE) goto B27;
        _ = UnityEngine.RectTransform.rect;
        return;

    B50:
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

    B51:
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
        if (w0 == 0) goto B59;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s0, #0.0
        if (ArmCondition.MI) goto B50;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B29;

    B50:
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.anchoredPosition;
        CP.MathUtility.Wrap(/* … */);
        if (x8 == 0) goto B30;
        if (x0 != 0) goto B61;
        goto B30;

    B59:
        UI.ListView.IsVertical(/* … */);
        if (w0 == 0) goto B29;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s1, #0.0
        if (ArmCondition.MI) goto B39;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s8, s1
        if (ArmCondition.LE) goto B29;

    B39:
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.anchoredPosition;
        CP.MathUtility.Wrap(/* … */);
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;

    B61:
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
