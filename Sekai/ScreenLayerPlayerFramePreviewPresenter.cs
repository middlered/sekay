// Sekai.ScreenLayerPlayerFramePreviewPresenter
namespace Sekai;

class ScreenLayerPlayerFramePreviewPresenter
{
    public ScreenLayerPlayerFramePreviewPresenter()
    {
        TailCall(System.Object..ctor);
    }

    private void Close()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x19 == 0) goto B3;
        if (x0 == 0) goto B3;
        FriendListItem.Dispose(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);

    B3:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerPlayerFramePreviewView view, int playerFrameId, PlayerFrameModel.PlayerFrameCellType type, List<PlayerFramePartsLayoutItem> partsLayout, bool useMainUnitColorLayout = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<ScreenLayerPlayerFramePreviewModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.ScreenLayerPlayerFramePreviewView.Setup);

    B4:
        UnresolvedCall();
    }

}
