// Sekai.LiveTutorialCell
namespace Sekai;

class LiveTutorialCell
{
    public LiveTutorialCell()
    {
        TailCall(Sekai.UI.PageChangerCell..ctor);
    }

    public void Setup(LiveTutorialCell.LiveTutorialData data)
    {
        if (x1 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

}
