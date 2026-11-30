// Sekai.Core.VirtualLive.ViewParts.StampListItemView
namespace Sekai.Core.VirtualLive.ViewParts;

class StampListItemView
{
    public StampListItemView()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup()
    {
        // Generated implementations: 1, 108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B5:
        UnresolvedCall();
    }

    public void UpdateCell(MasterStamp stamp)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

    public Action<int> get_OnClick()
    {
        return Result();
    }

    public void set_OnClick(Action<int> value)
    {
        TailCall(Unresolved);
    }

}
