// Sekai.StoryFavorite.StoryFavoriteSelectListView
namespace Sekai.StoryFavorite;

class StoryFavoriteSelectListView
{
    public StoryFavoriteSelectListView()
    {
        TailCall(Sekai.UI.ListView..ctor);
    }

    protected override void CheckData()
    {
        UI.ListView.CheckData(/* … */);
        if (x8 == 0) goto B4;
        if (x20 == 0) goto B4;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x8 == 0) goto B4;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        TailCall(Sekai.UI.ListView.UpdateEnabledScroll);

    B4:
        UnresolvedCall();
    }

    public void Finalize()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected override void Initialize()
    {
        UI.ListView.Initialize(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    private void OnCreateAction(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void OnSelectItem(StoryFavoriteListCell cell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B4;
        // cmp w12, w11
        if (ArmCondition.LO) goto B4;
        // cmp x10, x9
        if (ArmCondition.NE) goto B4;
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B19;
        // cmp w8, w9
        UnityEngine.GameObject.SetActive(/* … */);
        goto B4;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        goto B20;

    B19:
        UnresolvedCall();

    B20:

    B21:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RegisterListViewEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

}
