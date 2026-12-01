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
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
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
