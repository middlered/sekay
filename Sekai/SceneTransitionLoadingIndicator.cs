// Sekai.SceneTransitionLoadingIndicator
namespace Sekai;

class SceneTransitionLoadingIndicator
{
    public SceneTransitionLoadingIndicator()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B4;
        TailCall(UnityEngine.Object.DontDestroyOnLoad);

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Object.DontDestroyOnLoad);
    }

}
