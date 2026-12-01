// Sekai.UI.RepeatListVew
namespace Sekai.UI;

class RepeatListVew
{
    public RepeatListVew()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void CheckData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B52:
        if (x8 == 0) goto B36;
        // cmp w9, #1
        if (ArmCondition.NE) goto B55;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        if (w8 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B36;
        if (x0 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B43:
        if (w8 == 0) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B46;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B46:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B56;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        goto B49;

    B55:
        if (w8 == 0) goto B27;
        if (w8 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B36;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B7:
        if (w8 == 0) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B10:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B56;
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

    B56:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual UniTask ExecuteShuffleAsync(float power = 100000, CancellationToken ct)
    {
        // Async MoveNext: 1484 bytes, 108 blocks, 38 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x4
        // Async call: Sekai.UI.ListView.StartSnap x2
        // Generated implementations: 5, 2528 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    Cysharp_Threading_Tasks_UniTask_o Sekai_UI_RepeatListVew__ExecuteShuffleAsync___Il2CppFullySharedGenericType_ (Sekai_UI_RepeatListVew_o* __this, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o listViewItem, float power, System_Threading_CancellationToken_o ct, const MethodInfo_46D3E3C* method) // Native signature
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
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B18;
        // cmp w10, #1
        if (ArmCondition.NE) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        if (x0 == 0) goto B18;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        // cmp x9, x8
        if (ArmCondition.NE) goto B18;
        _ = UnityEngine.RectTransform.rect;
        goto B34;

    B33:
        if (w9 == 0) goto B35;
        if (x0 == 0) goto B18;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        // cmp x9, x8
        if (ArmCondition.NE) goto B18;
        _ = UnityEngine.RectTransform.rect;

    B34:
        // fcmp s1, s0
        return Result();

    B35:
        return Result();

    B18:
        UnresolvedCall();
    }

    public override int GetContentFirstIndex()
    {
        if (x8 == 0) goto B12;
        // cmp w10, #1
        if (ArmCondition.NE) goto B31;
        if ((w9 & (1UL << 0)) != 0) goto B32;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectOffset.left;
        goto B22;

    B31:
        if (w9 == 0) goto B32;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectOffset.top;

    B22:
        // fcmp s1, s0
        TailCall(CP.MathUtility.Wrap);

    B32:
        return Result();

    B12:
        UnresolvedCall();
    }

    public override Vector2 GetContentPosition(int firstIndex, float offsetPos = 0)
    {
        if (x8 == 0) goto B14;
        // cmp w10, #1
        if (ArmCondition.NE) goto B37;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        if (x8 == 0) goto B14;
        _ = UnityEngine.RectOffset.left;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.anchoredPosition;
        return Result();

    B37:
        if (w9 == 0) goto B26;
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
        if (x8 == 0) goto B10;
        // cmp w10, #1
        if (ArmCondition.NE) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        if (x0 == 0) goto B10;
        _ = UnityEngine.RectTransform.anchoredPosition;
        goto B24;

    B33:
        if (w9 == 0) goto B34;
        if (x0 == 0) goto B10;
        _ = UnityEngine.RectTransform.anchoredPosition;

    B24:
        // fcmp s1, s0

    B34:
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
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        // cmp x9, x8
        if (ArmCondition.NE) goto B15;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s0, s1
        return Result();

    B15:
        UnresolvedCall();
    }

    protected override int GetNeedViewItemNumVertical()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        // cmp x9, x8
        if (ArmCondition.NE) goto B15;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s0, s1
        return Result();

    B15:
        UnresolvedCall();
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
        if (x0 == 0) goto B27;
        // cmp w9, #1
        if (ArmCondition.NE) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        if (w8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B58;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        // cmp x9, x8
        if (ArmCondition.NE) goto B27;
        _ = UnityEngine.RectTransform.rect;

    B11:
        return;

    B56:
        if (w8 == 0) goto B11;
        if (w8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B59;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        // cmp x9, x8
        if (ArmCondition.NE) goto B27;
        _ = UnityEngine.RectTransform.rect;
        return;

    B58:
        UnresolvedCall();
        goto B60;

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        if (x20 == 0) goto B27;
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
        if (x8 == 0) goto B30;
        // cmp w10, #1
        if (ArmCondition.NE) goto B67;
        if ((w9 & (1UL << 0)) != 0) goto B29;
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
        if (x0 == 0) goto B30;
        goto B68;

    B67:
        if (w9 == 0) goto B29;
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

    B68:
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
