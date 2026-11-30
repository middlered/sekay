// Sekai.TutorialSlideCell
namespace Sekai;

class TutorialSlideCell
{
    public TutorialSlideCell()
    {
        TailCall(Sekai.UI.PageChangerCell..ctor);
    }

    public void Setup(TutorialSlideCell.SlideData data)
    {
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B4;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

}
