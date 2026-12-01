// Sekai.Mysekai.SequentialFixtureMarker
namespace Sekai.Mysekai;

class SequentialFixtureMarker
{
    public SequentialFixtureMarker()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize()
    {
        Mysekai.HeadUpDisplayBase.Setup(/* … */);
        TailJumpIndirect(x2);
    }

}
