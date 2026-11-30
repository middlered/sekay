// Sekai.Rendering.PostPrcessV2.MaterialLibrary
namespace Sekai.Rendering.PostPrcessV2;

class MaterialLibrary
{
    public MaterialLibrary()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        Rendering.PostPrcessV2.MaterialLibrary.Load(/* … */);
        UnresolvedCall();
        Rendering.PostPrcessV2.MaterialLibrary.Load(/* … */);
        UnresolvedCall();
        Rendering.PostPrcessV2.MaterialLibrary.Load(/* … */);
        UnresolvedCall();
        Rendering.PostPrcessV2.MaterialLibrary.Load(/* … */);
        UnresolvedCall();
        Rendering.PostPrcessV2.MaterialLibrary.Load(/* … */);
        TailCall(Unresolved);
    }

    internal void Cleanup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        TailCall(UnityEngine.Rendering.CoreUtils.Destroy);
    }

    private Material Load(string shaderName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.Find(/* … */);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B32;
        if (w8 == 0) goto B31;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B31;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B31;
        UnresolvedCall();
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B31;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B31;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B14:
        if (w8 == 0) goto B28;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Debug.LogErrorFormat(/* … */);
        goto B25;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;

    B21:
        if (x21 == 0) goto B32;
        _ = UnityEngine.Shader.isSupported;
        if (w0 == 0) goto B25;
        if (w8 == 0) goto B30;
        TailCall(UnityEngine.Rendering.CoreUtils.CreateEngineMaterial);

    B25:
        return Result();

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B30:
        UnresolvedCall();
        TailCall(UnityEngine.Rendering.CoreUtils.CreateEngineMaterial);

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

}
