// Sekai.Mysekai.SiteTreasureShadowViewModel
namespace Sekai.Mysekai;

class SiteTreasureShadowViewModel
{
    static SiteTreasureShadowViewModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B14;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B12;
        if (x9 == 0) goto B12;
        // cmp x8, #1
        if (ArmCondition.EQ) goto B12;
        // cmp x9, #2
        if (ArmCondition.LO) goto B12;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Shader.SetGlobalVectorArray(/* … */);
        TailCall(UnityEngine.Shader.SetGlobalFloatArray);

    B11:
        if (x8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:

    B14:
        UnresolvedCall();
    }

    public SiteTreasureShadowViewModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B9;

    B4:
        // cmp x21, x8
        if (ArmCondition.GE) goto B10;
        UnresolvedCall();
        CallConstructor<Mysekai.Data.TreasureShadowData>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B7:
        // cmp x21, x8
        if (ArmCondition.HS) goto B11;
        UnresolvedCall();
        if (x23 != 0) goto B4;

    B9:
        UnresolvedCall();

    B10:
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Blit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B29;
        if (x10 == 0) goto B28;
        if (x13 == 0) goto B29;
        if (x9 == 0) goto B29;
        if (x12 == 0) goto B28;
        if (x11 == 0) goto B29;
        if (x14 == 0) goto B28;
        // cmp x10, #1
        if (ArmCondition.EQ) goto B28;
        if (x8 == 0) goto B29;
        // cmp x12, #2
        if (ArmCondition.LO) goto B28;
        // cmp x14, #2
        if (ArmCondition.LO) goto B28;
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B26;

    B15:
        if (w8 == 0) goto B27;

    B16:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalVectorArraySafe(/* … */);
        TailCall(Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatArraySafe);

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B26:
        Mysekai.MysekaiGraphicsConfigLoader.LoadFromResource(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B27:
        UnresolvedCall();
        goto B16;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
    }

    public int get_ShadowCount()
    {
        return Result();
    }

}
