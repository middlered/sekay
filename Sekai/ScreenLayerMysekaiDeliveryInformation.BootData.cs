// Sekai.ScreenLayerMysekaiDeliveryInformation.BootData
namespace Sekai;

class ScreenLayerMysekaiDeliveryInformation.BootData
{
    public BootData()
    {
        TailCall(Sekai.ScreenLayer.BootArgBase..ctor);
    }

    public int[] get_BirthdayPartyIds()
    {
        return Result();
    }

    public void set_BirthdayPartyIds(int[] value)
    {
        TailCall(Unresolved);
    }

}
