// Sekai.ScreenLayerPlayerFramePreviewView
namespace Sekai;

class ScreenLayerPlayerFramePreviewView
{
    public ScreenLayerPlayerFramePreviewView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        FriendListItem.Dispose(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);

    B2:
        UnresolvedCall();
    }

    public void Setup(Action onClose, ScreenLayerPlayerFramePreviewModel model, PlayerFrameModel.PlayerFrameCellType type)
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        if (w22 == 0) goto B13;
        if (x0 == 0) goto B22;
        MultiLiveMatchingRoomPlayerCell.Empty(/* … */);
        if (x0 == 0) goto B22;
        MultiLiveMatchingRoomPlayerCell.Show(/* … */);
        if (x21 == 0) goto B22;
        if (x0 == 0) goto B22;
        MultiLiveMatchingRoomPlayerCell.Setup(/* … */);
        if (x0 == 0) goto B22;
        MultiLivePlayerCellBase.HideSelectDifficulty(/* … */);
        if (x0 == 0) goto B22;
        MultiLivePlayerCellBase.HideReady(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        goto B21;

    B13:
        if (x0 == 0) goto B22;
        MultiLiveMatchingRoomPlayerCell.Hide(/* … */);
        if (x21 == 0) goto B22;
        if (x0 == 0) goto B22;
        FriendListItem.Refresh(/* … */);
        if (x0 == 0) goto B22;
        FriendListItem.SetInteractableContent(/* … */);
        if (x0 == 0) goto B22;
        FriendListItem.SetFavoriteToggle(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;

    B21:
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

}
