// Sekai.ScreenLayerMysekaiOtherProfile
namespace Sekai;

class ScreenLayerMysekaiOtherProfile
{
    public ScreenLayerMysekaiOtherProfile()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnWillExitProcess()
    {
        return;
    }

}
