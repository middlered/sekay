// Sekai.Multiplay.VirtualLiveLobbyHUD
namespace Sekai.Multiplay;

class VirtualLiveLobbyHUD
{
    public VirtualLiveLobbyHUD()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected Vector3 LobbyToUIPosition(Vector3 worldPosition)
    {
        if (x0 == 0) goto B3;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Camera.ScreenToWorldPoint);

    B3:
        UnresolvedCall();
    }

    protected void Setup(Camera lobbyCamera, Camera uiCamera)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected Vector3 UIToLobbyPosition(Vector3 worldPosition)
    {
        if (x0 == 0) goto B3;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Camera.ScreenToWorldPoint);

    B3:
        UnresolvedCall();
    }

}
