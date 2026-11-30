// Sekai.UI.CustomSelectable
namespace Sekai.UI;

class CustomSelectable
{
    public CustomSelectable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.UI.Selectable..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.UI.Selectable..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        UnityEngine.UI.Selectable.Awake(/* … */);
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.UI.CustomSelectableDefine.SetDefalutValue);

    B3:
        UnresolvedCall();
        UnityEngine.UI.Selectable.Awake(/* … */);
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.UI.CustomSelectableDefine.SetDefalutValue);
    }

}
