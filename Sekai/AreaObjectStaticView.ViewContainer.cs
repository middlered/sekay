// Sekai.AreaObjectStaticView.ViewContainer
namespace Sekai;

class AreaObjectStaticView.ViewContainer
{
    public ViewContainer()
    {
        TailCall(System.Object..ctor);
    }

    public GameObject get_ContainerObj()
    {
        return Result();
    }

    public ColorFader get_Fader()
    {
        return Result();
    }

    public ICustomSpriteRenderer[] get_MainSprites()
    {
        return Result();
    }

    public void set_ContainerObj(GameObject value)
    {
        TailCall(Unresolved);
    }

    public void set_Fader(ColorFader value)
    {
        TailCall(Unresolved);
    }

    public void set_MainSprites(ICustomSpriteRenderer[] value)
    {
        TailCall(Unresolved);
    }

}
