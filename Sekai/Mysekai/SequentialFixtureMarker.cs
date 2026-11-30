// Sekai.Mysekai.SequentialFixtureMarker
namespace Sekai.Mysekai;

class SequentialFixtureMarker
{
    public SequentialFixtureMarker()
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize()
    {
        Mysekai.HeadUpDisplayBase.Setup(/* … */);
        TailJumpIndirect(x2);
    }

}
