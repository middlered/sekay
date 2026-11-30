// Sekai.Mysekai.HUD.MaterialLibrary
namespace Sekai.Mysekai.HUD;

class MaterialLibrary
{
    public MaterialLibrary()
    {
        TailCall(System.Object..ctor);
    }

    private void DestroyMaterial(ref Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;
    }

    public void DestroyMaterials()
    {
        Mysekai.HUD.MaterialLibrary.DestroyMaterial(/* … */);
        Mysekai.HUD.MaterialLibrary.DestroyMaterial(/* … */);
        Mysekai.HUD.MaterialLibrary.DestroyMaterial(/* … */);
        Mysekai.HUD.MaterialLibrary.DestroyMaterial(/* … */);
        Mysekai.HUD.MaterialLibrary.DestroyMaterial(/* … */);
        Mysekai.HUD.MaterialLibrary.DestroyMaterial(/* … */);
        Mysekai.HUD.MaterialLibrary.DestroyMaterial(/* … */);
        Mysekai.HUD.MaterialLibrary.DestroyMaterial(/* … */);
        Mysekai.HUD.MaterialLibrary.DestroyMaterial(/* … */);
        Mysekai.HUD.MaterialLibrary.DestroyMaterial(/* … */);
        Mysekai.HUD.MaterialLibrary.DestroyMaterial(/* … */);
        Mysekai.HUD.MaterialLibrary.DestroyMaterial(/* … */);
        Mysekai.HUD.MaterialLibrary.DestroyMaterial(/* … */);
        Mysekai.HUD.MaterialLibrary.DestroyMaterial(/* … */);
        Mysekai.HUD.MaterialLibrary.DestroyMaterial(/* … */);
        Mysekai.HUD.MaterialLibrary.DestroyMaterial(/* … */);
        TailCall(Sekai.Mysekai.HUD.MaterialLibrary.DestroyMaterial);
    }

}
