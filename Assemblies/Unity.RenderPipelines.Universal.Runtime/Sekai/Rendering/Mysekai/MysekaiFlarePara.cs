// Sekai.Rendering.Mysekai.MysekaiFlarePara
namespace Sekai.Rendering.Mysekai;

class MysekaiFlarePara
{
    public MysekaiFlarePara()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private static ValueTuple<Vector2, float> GetSunFlareParameter(ref RenderingData renderingData, MysekaiFlareParaVolume flareParaVolume)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B10;

    B6:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.localToWorldMatrix;
        _ = UnityEngine.Matrix4x4.inverse;
        UnityEngine.Matrix4x4.op_Multiply(/* … */);
        if (x19 == 0) goto B10;
        if (x0 == 0) goto B10;
        // fcmp s2, s0
        // fcmp s2, #0.0
        CallIndirect(x9);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    public void Render(CommandBuffer cmd, Material uberMaterial, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Rendering.VolumeManager.instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Rendering.VolumeManager.instance;
        if (x0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B8;
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        UnresolvedCall();
        Rendering.Mysekai.MysekaiFlarePara.RenderScreenFlare(/* … */);
        TailCall(Sekai.Rendering.Mysekai.MysekaiFlarePara.RenderSunFlare);

    B8:
        UnresolvedCall();
    }

    private void RenderScreenFlare(CommandBuffer cmd, Material uberMaterial, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Rendering.Mysekai.MysekaiFlarePara.IsScreenFlareActive;
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if (x21 == 0) goto B19;
        UnityEngine.Material.EnableKeyword(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        UnresolvedCall();
        if (x25 == 0) goto B22;
        CallIndirect(x9);
        if (x24 == 0) goto B23;
        CallIndirect(x9);
        if (x23 == 0) goto B24;
        CallIndirect(x9);
        if (x22 == 0) goto B25;
        CallIndirect(x9);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x21 == 0) goto B26;
        CallIndirect(x9);
        if (x19 == 0) goto B27;
        UnityEngine.Rendering.CommandBuffer.SetGlobalColor(/* … */);
        if (x20 == 0) goto B28;
        CallIndirect(x9);
        UnityEngine.Rendering.CommandBuffer.SetGlobalColor(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B16:
        return;

    B17:
        if (x21 == 0) goto B19;
        TailCall(UnityEngine.Material.DisableKeyword);

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B29;

    B21:
        UnresolvedCall();
        goto B29;

    B22:
        UnresolvedCall();
        goto B29;

    B23:
        UnresolvedCall();
        goto B29;

    B24:
        UnresolvedCall();
        goto B29;

    B25:
        UnresolvedCall();
        goto B29;

    B26:
        UnresolvedCall();
        goto B29;

    B27:
        UnresolvedCall();
        goto B29;

    B28:
        UnresolvedCall();

    B29:
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RenderSunFlare(CommandBuffer cmd, Material uberMaterial, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Rendering.Mysekai.MysekaiFlarePara.IsSunFlareActive;
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (x21 == 0) goto B17;
        UnityEngine.Material.EnableKeyword(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        if (x1 == 0) goto B18;
        Rendering.Mysekai.MysekaiFlarePara.GetSunFlareParameter(/* … */);
        if (x25 == 0) goto B19;
        CallIndirect(x9);
        if (x24 == 0) goto B20;
        CallIndirect(x9);
        if (x23 == 0) goto B21;
        CallIndirect(x9);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x21 == 0) goto B22;
        CallIndirect(x9);
        if (x19 == 0) goto B23;
        UnityEngine.Rendering.CommandBuffer.SetGlobalColor(/* … */);
        if (x20 == 0) goto B24;
        CallIndirect(x9);
        UnityEngine.Rendering.CommandBuffer.SetGlobalColor(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B14:
        return;

    B15:
        if (x21 == 0) goto B17;
        TailCall(UnityEngine.Material.DisableKeyword);

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B25;

    B19:
        UnresolvedCall();
        goto B25;

    B20:
        UnresolvedCall();
        goto B25;

    B21:
        UnresolvedCall();
        goto B25;

    B22:
        UnresolvedCall();
        goto B25;

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();

    B25:
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool get_IsScreenFlareActive()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (w0 == 0) goto B3;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        // fcmp s0, s1
        return Result();

    B11:
        UnresolvedCall();
    }

    private bool get_IsSunFlareActive()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (w0 == 0) goto B3;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        // fcmp s0, s1
        return Result();

    B11:
        UnresolvedCall();
    }

}
