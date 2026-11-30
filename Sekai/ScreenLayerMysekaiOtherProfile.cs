// Sekai.ScreenLayerMysekaiOtherProfile
namespace Sekai;

class ScreenLayerMysekaiOtherProfile
{
    public ScreenLayerMysekaiOtherProfile()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnWillExitProcess()
    {
        return;
    }

}
