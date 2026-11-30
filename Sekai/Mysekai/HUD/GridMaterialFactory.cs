// Sekai.Mysekai.HUD.GridMaterialFactory
namespace Sekai.Mysekai.HUD;

class GridMaterialFactory
{
    private static Material CloneMaterial(Material material, ShaderAttribute shaderAttribute)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x20 == 0) goto B10;
        _ = UnityEngine.Material.shader;
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        if (x21 == 0) goto B10;
        UnityEngine.Object.set_hideFlags(/* … */);
        UnityEngine.Material.CopyPropertiesFromMaterial(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.MysekaiMaterialBuilder.BuildMaterialWithAttribte(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    public static MaterialLibrary CreateMaterialLibrary(MaterialLibrary original, bool isWall)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMaterialBuilder>(/* … */);
        UnresolvedCall();

    B4:
        // cmp w22, #0
        UnresolvedCall();
        CallConstructor<Mysekai.HUD.MaterialLibrary>(/* … */);
        if (x19 == 0) goto B7;
        Mysekai.HUD.GridMaterialFactory.CloneMaterial(/* … */);
        if (x20 == 0) goto B7;
        // cmp w22, #0
        UnresolvedCall();
        Mysekai.HUD.GridMaterialFactory.CloneMaterial(/* … */);
        UnresolvedCall();
        Mysekai.HUD.GridMaterialFactory.CloneMaterial(/* … */);
        UnresolvedCall();
        Mysekai.HUD.GridMaterialFactory.CloneMaterial(/* … */);
        UnresolvedCall();
        Mysekai.HUD.GridMaterialFactory.CloneMaterial(/* … */);
        UnresolvedCall();
        Mysekai.HUD.GridMaterialFactory.CloneMaterial(/* … */);
        UnresolvedCall();
        Mysekai.HUD.GridMaterialFactory.CloneMaterial(/* … */);
        UnresolvedCall();
        Mysekai.HUD.GridMaterialFactory.CloneMaterial(/* … */);
        UnresolvedCall();
        Mysekai.HUD.GridMaterialFactory.CloneMaterial(/* … */);
        UnresolvedCall();
        Mysekai.HUD.GridMaterialFactory.CloneMaterial(/* … */);
        UnresolvedCall();
        Mysekai.HUD.GridMaterialFactory.CloneMaterial(/* … */);
        UnresolvedCall();
        Mysekai.HUD.GridMaterialFactory.CloneMaterial(/* … */);
        UnresolvedCall();
        Mysekai.HUD.GridMaterialFactory.CloneMaterial(/* … */);
        UnresolvedCall();
        Mysekai.HUD.GridMaterialFactory.CloneMaterial(/* … */);
        UnresolvedCall();
        Mysekai.HUD.GridMaterialFactory.CloneMaterial(/* … */);
        UnresolvedCall();
        Mysekai.HUD.GridMaterialFactory.CloneMaterial(/* … */);
        UnresolvedCall();
        Mysekai.HUD.GridMaterialFactory.CloneMaterial(/* … */);
        UnresolvedCall();
        return Result();

    B7:
        UnresolvedCall();
    }

}
