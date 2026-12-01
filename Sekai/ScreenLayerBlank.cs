// Sekai.ScreenLayerBlank
namespace Sekai;

class ScreenLayerBlank
{
    public ScreenLayerBlank()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        return;
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        return;
    }

}
