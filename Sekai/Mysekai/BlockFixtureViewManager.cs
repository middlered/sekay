// Sekai.Mysekai.BlockFixtureViewManager
namespace Sekai.Mysekai;

class BlockFixtureViewManager
{
    public BlockFixtureViewManager()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Shader.SetGlobalFloat);
    }

}
