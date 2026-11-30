// Sekai.Mysekai.HUD.ColorProfileExtension
namespace Sekai.Mysekai.HUD;

class ColorProfileExtension
{
    public static void CopyFrom(GridColorProfile profile, MaterialLibrary materialLibrary)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        Mysekai.HUD.ColorProfileExtension.GetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.GetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.GetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.GetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.GetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.GetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.GetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.GetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.GetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.GetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.GetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.GetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.GetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.GetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.GetMaterialColor(/* … */);
        TailCall(Sekai.Mysekai.HUD.ColorProfileExtension.GetMaterialColor);

    B3:
        UnresolvedCall();
    }

    private static void GetMaterialColor(Material material, SingleColorData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B19;

    B6:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Material.GetColor(/* … */);
        if (x19 == 0) goto B19;

    B11:
        if (w8 == 0) goto B14;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 != 0) goto B15;

    B13:
        return;

    B14:
        UnresolvedCall();
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B13;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Material.GetColor(/* … */);
        if (x19 == 0) goto B19;
        return;

    B19:
        UnresolvedCall();
    }

    private static void GetMaterialColor(Material material, TwoColorData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B23;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B23;

    B6:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Material.GetColor(/* … */);
        if (x19 == 0) goto B23;

    B11:
        if (w8 == 0) goto B16;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 != 0) goto B17;

    B13:
        if (w8 == 0) goto B21;

    B14:
        UnityEngine.Material.GetColor(/* … */);
        if (x19 != 0) goto B22;
        goto B23;

    B16:
        UnresolvedCall();
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B13;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Material.GetColor(/* … */);
        if (x19 == 0) goto B23;
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();
        UnityEngine.Material.GetColor(/* … */);
        if (x19 == 0) goto B23;

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public static void SetColor(MaterialLibrary materialLibrary, GridColorProfile profile)
    {
        if (x0 == 0) goto B3;
        if (x1 == 0) goto B3;
        Mysekai.HUD.ColorProfileExtension.SetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.SetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.SetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.SetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.SetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.SetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.SetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.SetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.SetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.SetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.SetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.SetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.SetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.SetMaterialColor(/* … */);
        Mysekai.HUD.ColorProfileExtension.SetMaterialColor(/* … */);
        TailCall(Sekai.Mysekai.HUD.ColorProfileExtension.SetMaterialColor);

    B3:
        UnresolvedCall();
    }

    private static void SetMaterialColor(Material material, SingleColorData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B21;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B22;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B14;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B22;
        UnityEngine.Material.SetColor(/* … */);

    B14:
        if (w8 == 0) goto B20;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B21;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x20 == 0) goto B22;
        TailCall(UnityEngine.Material.SetColor);

    B20:
        UnresolvedCall();
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 != 0) goto B16;

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    private static void SetMaterialColor(Material material, TwoColorData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B26;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B14;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B26;
        UnityEngine.Material.SetColor(/* … */);

    B14:
        if (w8 == 0) goto B19;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 != 0) goto B20;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if (x20 != 0) goto B25;
        goto B26;

    B19:
        UnresolvedCall();
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B16;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x20 == 0) goto B26;
        UnityEngine.Material.SetColor(/* … */);
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        if (x20 == 0) goto B26;

    B25:
        TailCall(UnityEngine.Material.SetColor);

    B26:
        UnresolvedCall();
    }

}
