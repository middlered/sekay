// Sekai.Streaming.StageObjectActiveController
namespace Sekai.Streaming;

class StageObjectActiveController
{
    public StageObjectActiveController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnPlayMcTimeline()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void OnPlayMusicTimeline()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
