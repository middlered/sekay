// Sekai.UI.CustomChangeableImage
namespace Sekai.UI;

class CustomChangeableImage
{
    public CustomChangeableImage()
    {
        TailCall(Sekai.AtlasImage..ctor);
    }

    public void ChangeSpriteIndex(int index)
    {
        if (x8 == 0) goto B3;
        // cmp w9, w1
        if (ArmCondition.LS) goto B4;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

}
