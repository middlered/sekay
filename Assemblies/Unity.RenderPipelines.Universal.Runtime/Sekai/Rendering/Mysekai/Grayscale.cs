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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B9;
        if (w8 == 0) goto B10;

    B6:
        if (w8 != 0) goto B11;

    B7:
        if (w8 != 0) goto B14;
        goto B13;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B10:
        UnresolvedCall();
        if (w8 == 0) goto B7;

    B11:
        if (x0 == 0) goto B40;
        UnityEngine.Material.EnableKeyword(/* … */);
        if (w8 != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 == 0) goto B17;
        if (w8 != 0) goto B19;
        goto B18;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if (x20 == 0) goto B41;
        if (x0 == 0) goto B42;
        Rendering.Mysekai.MysekaCameraCaptureFilterData.ColorBalanceData.ToVector(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x19 == 0) goto B44;
        UnityEngine.Material.SetVector(/* … */);
        goto B37;

    B28:
        if (w8 == 0) goto B31;
        if (w8 != 0) goto B33;
        goto B32;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x19 == 0) goto B43;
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
