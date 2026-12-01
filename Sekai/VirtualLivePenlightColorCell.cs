// Sekai.VirtualLivePenlightColorCell
namespace Sekai;

class VirtualLivePenlightColorCell
{
    public VirtualLivePenlightColorCell()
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
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

    public virtual void UpdateCell(PenlightColorData colorData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.transform;
        if (w8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        goto B32;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:

    B32:
        if (x21 == 0) goto B25;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B25;
        if (x21 == 0) goto B25;
        CallIndirect(x9);
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        TailCall(UnityEngine.GameObject.SetActive);

    B21:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B25:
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
