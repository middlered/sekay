// Sekai.Rendering.Mysekai.UberMaterialLibrary
namespace Sekai.Rendering.Mysekai;

class UberMaterialLibrary
{
    public UberMaterialLibrary()
    {
        TailCall(System.Object..ctor);
    }

    private Material Load(Material material, string shaderPath)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.op_Equality(/* … */);
        return Result();
    }

    public void Load()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Rendering.Mysekai.UberMaterialLibrary.Load(/* … */);
        UnresolvedCall();
        Rendering.Mysekai.UberMaterialLibrary.Load(/* … */);
        UnresolvedCall();
        Rendering.Mysekai.UberMaterialLibrary.Load(/* … */);
        UnresolvedCall();
        Rendering.Mysekai.UberMaterialLibrary.LoadFromResource(/* … */);
        UnresolvedCall();
        Rendering.Mysekai.UberMaterialLibrary.Load(/* … */);
        UnresolvedCall();
        Rendering.Mysekai.UberMaterialLibrary.Load(/* … */);
        TailCall(Unresolved);
    }

    private Material LoadFromResource(Material material, string resourcePath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        return Result();
    }

    public void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        TailCall(Unresolved);
    }

    public Material get_blit()
    {
        return Result();
    }

    public Material get_bloom()
    {
        return Result();
    }

    public Material get_diffusion()
    {
        return Result();
    }

    public Material get_finalPost()
    {
        return Result();
    }

    public Material get_sample()
    {
        return Result();
    }

    public Material get_uber()
    {
        return Result();
    }

    private void set_blit(Material value)
    {
        TailCall(Unresolved);
    }

    private void set_bloom(Material value)
    {
        TailCall(Unresolved);
    }

    private void set_diffusion(Material value)
    {
        TailCall(Unresolved);
    }

    private void set_finalPost(Material value)
    {
        TailCall(Unresolved);
    }

    private void set_sample(Material value)
    {
        TailCall(Unresolved);
    }

    private void set_uber(Material value)
    {
        TailCall(Unresolved);
    }

}
