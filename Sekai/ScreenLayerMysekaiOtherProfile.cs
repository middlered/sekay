// Sekai.ScreenLayerMysekaiOtherProfile
namespace Sekai;

class ScreenLayerMysekaiOtherProfile
{
    public ScreenLayerMysekaiOtherProfile()
    {
        TailCall(Sekai.ScreenLayerOtherProfileBase..ctor);
    }

    protected override void OnWillExitProcess()
    {
        return;
    }

}
