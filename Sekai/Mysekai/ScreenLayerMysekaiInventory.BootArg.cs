// Sekai.Mysekai.ScreenLayerMysekaiInventory.BootArg
namespace Sekai.Mysekai;

class ScreenLayerMysekaiInventory.BootArg
{
    public BootArg()
    {
        TailCall(Sekai.ScreenLayer.BootArgBase..ctor);
    }

    public MasterMysekaiFixture get_Fixture()
    {
        return Result();
    }

    public void set_Fixture(MasterMysekaiFixture value)
    {
        TailCall(Unresolved);
    }

}
