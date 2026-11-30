// Sekai.CollaborationModeToggleResourceLoadResult
namespace Sekai;

class CollaborationModeToggleResourceLoadResult
{
    public CollaborationModeToggleResourceLoadResult(bool isSucceeded, Texture textureBackground, Texture textureOn, Texture textureOff)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Clear()
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public static CollaborationModeToggleResourceLoadResult CreateFailedResult()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool get_IsSucceeded()
    {
        return Result();
    }

    public Texture get_TextureBackground()
    {
        return Result();
    }

    public Texture get_TextureOff()
    {
        return Result();
    }

    public Texture get_TextureOn()
    {
        return Result();
    }

    private void set_TextureBackground(Texture value)
    {
        TailCall(Unresolved);
    }

    private void set_TextureOff(Texture value)
    {
        TailCall(Unresolved);
    }

    private void set_TextureOn(Texture value)
    {
        TailCall(Unresolved);
    }

}
