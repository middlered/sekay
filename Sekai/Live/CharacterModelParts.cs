// Sekai.Live.CharacterModelParts
namespace Sekai.Live;

class CharacterModelParts
{
    public CharacterModelParts()
    {
        TailCall(System.Object..ctor);
    }

    public Texture2D get_ColorTexture()
    {
        return Result();
    }

    public bool get_HasColorTexture()
    {
        return Result();
    }

    public GameObject get_Prefab()
    {
        return Result();
    }

    public Texture2D get_ShadowTexture()
    {
        return Result();
    }

    public Texture2D get_ValueTexture()
    {
        return Result();
    }

    public void set_ColorTexture(Texture2D value)
    {
        TailCall(Unresolved);
    }

    public void set_HasColorTexture(bool value)
    {
        return;
    }

    public void set_Prefab(GameObject value)
    {
        TailCall(Unresolved);
    }

    public void set_ShadowTexture(Texture2D value)
    {
        TailCall(Unresolved);
    }

    public void set_ValueTexture(Texture2D value)
    {
        TailCall(Unresolved);
    }

}
