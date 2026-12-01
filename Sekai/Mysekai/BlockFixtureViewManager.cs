// Sekai.Mysekai.BlockFixtureViewManager
namespace Sekai.Mysekai;

class BlockFixtureViewManager
{
    public BlockFixtureViewManager()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetLayoutMode(bool isLayoutMode)
    {
        return;
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (w8 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;

    B8:

    B4:
        TailCall(UnityEngine.Shader.SetGlobalFloat);

    B9:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        goto B4;
    }

    public float get_AnimationOpacity()
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        return Result();
    }

}
