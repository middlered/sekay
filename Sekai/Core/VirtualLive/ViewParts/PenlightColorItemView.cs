// Sekai.Core.VirtualLive.ViewParts.PenlightColorItemView
namespace Sekai.Core.VirtualLive.ViewParts;

class PenlightColorItemView
{
    public PenlightColorItemView()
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

    public void UpdateCell(PenlightColorData colorData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (w8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        goto B25;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:

    B25:
        if (x21 == 0) goto B18;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B18;
        if (x20 == 0) goto B18;
        TailJumpIndirect(x2);

    B18:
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
