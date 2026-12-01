// Sekai.ScreenLayerPlayerFramePreview.PlayerFramePreviewBootArg
namespace Sekai;

class ScreenLayerPlayerFramePreview.PlayerFramePreviewBootArg
{
    public PlayerFramePreviewBootArg(int playerFrameId, PlayerFrameModel.PlayerFrameCellType type, List<PlayerFramePartsLayoutItem> partsLayout, bool useMainUnitColorLayout = false)
    {
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public List<PlayerFramePartsLayoutItem> get_PartsLayout()
    {
        return Result();
    }

    public PlayerFrameModel.PlayerFrameCellType get_PlayerFrameCellType()
    {
        return Result();
    }

    public int get_PlayerFrameId()
    {
        return Result();
    }

    public bool get_UseMainUnitColorLayout()
    {
        return Result();
    }

}
