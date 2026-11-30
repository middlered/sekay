// Sekai.UI.CustomScrollbar
namespace Sekai.UI;

class CustomScrollbar
{
    public CustomScrollbar()
    {
        TailCall(UnityEngine.UI.Scrollbar..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        UnityEngine.UI.Selectable.Awake(/* … */);
        if (w8 == 0) goto B6;

    B5:
        TailCall(Sekai.UI.CustomSelectableDefine.SetDefalutValue);

    B3:
        UnresolvedCall();
        UnityEngine.UI.Selectable.Awake(/* … */);
        if (w8 != 0) goto B5;

    B6:
        UnresolvedCall();
        TailCall(Sekai.UI.CustomSelectableDefine.SetDefalutValue);
    }

}
