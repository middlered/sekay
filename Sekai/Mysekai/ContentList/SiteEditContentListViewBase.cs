// Sekai.Mysekai.ContentList.SiteEditContentListViewBase
namespace Sekai.Mysekai.ContentList;

class SiteEditContentListViewBase
{
    protected SiteEditContentListViewBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public float GetCellWidth()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public float GetHorizontalSpacing()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool GetScrollable()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomScrollRect.get_Scrollable);

    B3:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    protected virtual void InitializeListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        UI.ListView.SetContentPosition(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B6;
        // fcmp s1, #0.0
        if (ArmCondition.NE) goto B6;
        return;

    B6:
        if (x0 == 0) goto B10;
        UI.ListView.SetContentPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public virtual void OnCreateCell(ListViewItem item, int listIndex)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void OnExecuteAllCell(Action<ListViewItem, int> onExecuteAllCell, bool isSetFirstIndex)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);

    B5:
        UnresolvedCall();
    }

    public void OnExecutePickCell(int index, Action<ListViewItem, int> onExecutePickCell)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.OnExcutePickCell);

    B5:
        UnresolvedCall();
    }

    public void ReCreateViewItem(int columCount)
    {
        if (x0 == 0) goto B8;
        // cmp w8, w1
        if (ArmCondition.NE) goto B7;
        return;

    B7:
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B8:
        UnresolvedCall();
    }

    protected void ResetBackupScrollPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    public void ResetListViewContentPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B4:
        UnresolvedCall();
    }

    public void SetColumnCount(int columCount)
    {
        if (x8 == 0) goto B7;
        // cmp w9, w1
        if (ArmCondition.EQ) goto B6;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    protected void SetNothingMessage()
    {
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B4:
        UnresolvedCall();
    }

    public void SetOnCreateCell(Action<int> onCreateCell)
    {
        TailCall(Unresolved);
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public ListView get_ListView()
    {
        return Result();
    }

}
