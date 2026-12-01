// Sekai.UIPartsSubTabList
namespace Sekai;

class UIPartsSubTabList
{
    public UIPartsSubTabList()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.RectOffset>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = UnityEngine.RectOffset.top;
        if (x20 == 0) goto B15;
        UnityEngine.RectOffset.set_top(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = UnityEngine.RectOffset.left;
        if (x20 == 0) goto B15;
        UnityEngine.RectOffset.set_left(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = UnityEngine.RectOffset.right;
        if (x20 == 0) goto B15;
        UnityEngine.RectOffset.set_right(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = UnityEngine.RectOffset.bottom;
        if (x19 == 0) goto B15;
        TailCall(UnityEngine.RectOffset.set_bottom);

    B15:
        UnresolvedCall();
    }

    public void DefaultPadding()
    {
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectOffset.top;
        if (x20 == 0) goto B13;
        UnityEngine.RectOffset.set_top(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectOffset.left;
        if (x20 == 0) goto B13;
        UnityEngine.RectOffset.set_left(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectOffset.right;
        if (x20 == 0) goto B13;
        UnityEngine.RectOffset.set_right(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectOffset.bottom;
        if (x19 == 0) goto B13;
        TailCall(UnityEngine.RectOffset.set_bottom);

    B13:
        UnresolvedCall();
    }

    public void Initialize(UIPartsTabListCellBase.ViewData[] data, UIPartsTabListCellBase.ViewData parentCellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B10;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B10:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmp w10, w9
        if (ArmCondition.LO) goto B8;
        // cmp x8, x1
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B9;
        // cmp w9, w10
        if (ArmCondition.HS) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);
        UIPartsSubTabList.OnUpdateSelectedDisplay(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public void OnExcuteAllCell(Action<ListViewItem, int> onExcuteAllCell)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);

    B5:
        UnresolvedCall();
    }

    public void OnSelect(UIPartsTabListCellBase.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        UI.ListView.OnExcuteAllCell(/* … */);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private void OnUpdateSelectedDisplay(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmp w10, w9
        if (ArmCondition.LO) goto B8;
        // cmp x9, x1
        if (ArmCondition.NE) goto B8;
        if (x9 == 0) goto B9;
        // cmp w10, w11
        if (ArmCondition.HS) goto B10;
        // cmp x9, x10
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public void SetupMiddleAlign(int cellCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        if (x20 == 0) goto B8;
        // fcmp s0, s1
        TailCall(UnityEngine.RectOffset.set_top);

    B8:
        UnresolvedCall();
    }

    public void UpdateAllTabCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);

    B4:
        UnresolvedCall();
    }

    public ListView get_ListView()
    {
        return Result();
    }

    public void set_ListView(ListView value)
    {
        TailCall(Unresolved);
    }

}
