// Sekai.ScreenLayerMultiLiveMusicShuffle.DataShip
namespace Sekai;

class ScreenLayerMultiLiveMusicShuffle.DataShip
{
    public OutGameBGMController get_BgmController()
    {
        return Result();
    }

    public CategoryTabType get_CategoryTabType()
    {
        return Result();
    }

    public void set_BgmController(OutGameBGMController value)
    {
        TailCall(Unresolved);
    }

    public void set_CategoryTabType(CategoryTabType value)
    {
        return;
    }

}
