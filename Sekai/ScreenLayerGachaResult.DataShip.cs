// Sekai.ScreenLayerGachaResult.DataShip
namespace Sekai;

class ScreenLayerGachaResult.DataShip
{
    public MasterGacha get_MasterGacha()
    {
        return Result();
    }

    public MasterGachaBehavior get_MasterGachaBehavior()
    {
        return Result();
    }

    public UserGachaResponse get_UserGachaResponse()
    {
        return Result();
    }

    public void set_MasterGacha(MasterGacha value)
    {
        TailCall(Unresolved);
    }

    public void set_MasterGachaBehavior(MasterGachaBehavior value)
    {
        TailCall(Unresolved);
    }

    public void set_UserGachaResponse(UserGachaResponse value)
    {
        TailCall(Unresolved);
    }

}
