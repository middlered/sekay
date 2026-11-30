// Sekai.TutorialSlideCell.SlideData
namespace Sekai;

class TutorialSlideCell.SlideData
{
    public SlideData(Texture2D tex)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public Texture2D get_Texture()
    {
        return Result();
    }

    public void set_Texture(Texture2D value)
    {
        TailCall(Unresolved);
    }

}
