// Sekai.ScreenLayerInventory.BootArg
namespace Sekai;

class ScreenLayerInventory.BootArg
{
    public BootArg()
    {
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        return Result();
    }

    public BootArg(ScreenLayerInventory.BootArg.InitialBehaviour initialBehaviour)
    {
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        return Result();
    }

    public ScreenLayerInventory.BootArg.InitialBehaviour get_InitialBehaviourType()
    {
        return Result();
    }

}
