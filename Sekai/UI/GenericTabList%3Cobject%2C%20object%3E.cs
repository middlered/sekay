// Sekai.UI.GenericTabList<object, object>
namespace Sekai.UI;

class GenericTabList<object, object>
{
    protected GenericTabList()
    {
        if (x8 == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B2:
        if (w8 == 0) goto B8;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B4;
        goto B5;
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B5:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B6:
        if (x22 == 0) goto B12;

    B7:
        if (x20 != 0) goto B21;
        goto B26;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B11:
        UnresolvedCall();
        if (x22 != 0) goto B7;

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B23;
        if (w8 == 0) goto B24;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if (x20 == 0) goto B26;

    B21:
        UI.ListView.OnExcuteAllCell(/* … */);
        if (x0 == 0) goto B26;
        TailCall(Sekai.UI.ListView.Clear);

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B26:
        UnresolvedCall();
    }

    public void Hide()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private bool IsSelectedProvider(int index)
    {
        // cmp w8, w1
        return Result();
    }

    private void OnCreateCell(ListViewItem cell, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        if ((w21 & (1UL << 31)) != 0) goto B17;
        if (x8 == 0) goto B30;
        // cmp w8, w21
        if (ArmCondition.LE) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x23 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B30;
        // cmp w9, w21
        if (ArmCondition.LS) goto B32;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UI.GenericTabItem<object>.Setup(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailJumpIndirect(x2);

    B17:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B19:
        if (w8 == 0) goto B28;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

    private void OnSelectedTab(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<UI.GenericTabList.<>c__DisplayClass13_0<object, object>>(/* … */);
        if (x21 == 0) goto B29;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if ((w8 & (1UL << 31)) != 0) goto B12;
        if (x9 == 0) goto B29;
        // cmp w8, w9
        if (ArmCondition.GE) goto B12;
        // cmp w10, #1
        if (ArmCondition.NE) goto B24;
        // cmp w8, w9
        if (ArmCondition.NE) goto B24;

    B11:
        return;

    B12:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B14:
        if (w8 == 0) goto B22;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        return;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B24:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B29;
        UI.ListView.OnExcuteAllCell(/* … */);
        // cmp w8, w9
        if (ArmCondition.EQ) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);

    B27:
        if (x8 == 0) goto B11;
        CallIndirect(x9);
        return;

    B29:
        UnresolvedCall();
    }

    private UniTaskVoid OnSelectedTabAsync(TTabItem previousTab, TTabItem newTab)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void Refresh()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B3:
        UnresolvedCall();
    }

    public void Setup(TTabData[] dataArray, Action<int> onSelected, int defaultSelectedIndex = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        goto B6;

    B4:
        if (x8 == 0) goto B8;
        // cmp w21, w8
        // cmp w21, #0

    B6:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void Show()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public int get_CurrentSelectedIndex()
    {
        return Result();
    }

    private void set_CurrentSelectedIndex(int value)
    {
        return;
    }

}
