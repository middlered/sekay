// Sekai.Mysekai.ScreenLayerMysekaiCanvas.BootArg
namespace Sekai.Mysekai;

class ScreenLayerMysekaiCanvas.BootArg
{
    public BootArg(MasterMysekaiBlueprint blueprint, int craftCount)
    {
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public MasterMysekaiBlueprint get_blueprint()
    {
        return Result();
    }

    public int get_craftCount()
    {
        return Result();
    }

    private void set_blueprint(MasterMysekaiBlueprint value)
    {
        TailCall(Unresolved);
    }

    private void set_craftCount(int value)
    {
        return;
    }

}
