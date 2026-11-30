// Sekai.Rendering.Mysekai.MysekaiFinalPostProcessingPass.ShaderKeywords
namespace Sekai.Rendering.Mysekai;

class MysekaiFinalPostProcessingPass.ShaderKeywords
{
    static ShaderKeywords()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B8;
        if (w8 == 0) goto B7;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B7;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B7;
        UnresolvedCall();
        TailCall(Unresolved);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

}
