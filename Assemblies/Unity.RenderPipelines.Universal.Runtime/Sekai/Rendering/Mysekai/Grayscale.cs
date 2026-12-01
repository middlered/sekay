// Sekai.Rendering.Mysekai.Grayscale
namespace Sekai.Rendering.Mysekai;

class Grayscale
{
    public Grayscale(Material uberMaterial)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void Render(CommandBuffer cmd)
    {
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B64:
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 == 0) goto B10;
        if (w8 != 0) goto B11;

    B7:
        if (w8 != 0) goto B67;
        goto B13;

    B10:
        UnresolvedCall();
        if (w8 == 0) goto B7;

    B11:
        if (x0 == 0) goto B40;
        UnityEngine.Material.EnableKeyword(/* … */);
        if (w8 != 0) goto B67;

    B13:
        UnresolvedCall();

    B67:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        if (x20 == 0) goto B41;
        if (x20 == 0) goto B42;
        if ((w8 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();

    B72:
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B78;
        goto B81;

    B75:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x19 == 0) goto B43;
        UnityEngine.Material.SetVector(/* … */);
        goto B37;

    B78:
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();

    B80:

    B81:
        if (w8 != 0) goto B83;
        UnresolvedCall();

    B83:
        if (x19 == 0) goto B44;
        UnityEngine.Material.SetVector(/* … */);

    B37:
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x0 != 0) goto B39;
        return;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        goto B45;

    B41:
        UnresolvedCall();
        goto B45;

    B42:
        UnresolvedCall();
        goto B45;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        goto B37;

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
