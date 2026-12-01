// Sekai.Live2D.TitleModelView
namespace Sekai.Live2D;

class TitleModelView
{
    public TitleModelView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Live2D.Live2DModelView<object>..ctor);
    }

    protected override void Start()
    {
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B18;

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B15:
        if (w8 == 0) goto B20;

    B16:
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B20:
        UnresolvedCall();
        goto B16;

    B7:
        UnresolvedCall();
    }

    protected override void UpdateRenderOrientation()
    {
        return;
    }

}
