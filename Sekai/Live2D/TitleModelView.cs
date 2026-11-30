// Sekai.Live2D.TitleModelView
namespace Sekai.Live2D;

class TitleModelView
{
    public TitleModelView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Live2D.Live2DModelView<object>..ctor);
    }

    protected override void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B7:
        UnresolvedCall();
    }

    protected override void UpdateRenderOrientation()
    {
        return;
    }

}
