// Sekai.PreviewNormalNote
namespace Sekai;

class PreviewNormalNote
{
    public PreviewNormalNote()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

    public float get_Alpha()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.get_alpha);

    B2:
        UnresolvedCall();
    }

    public CustomImage get_PreviewImage()
    {
        return Result();
    }

    public void set_Alpha(float value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

}
