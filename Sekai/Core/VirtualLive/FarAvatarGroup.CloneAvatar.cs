// Sekai.Core.VirtualLive.FarAvatarGroup.CloneAvatar
namespace Sekai.Core.VirtualLive;

class FarAvatarGroup.CloneAvatar
{
    public CloneAvatar()
    {
        TailCall(System.Object..ctor);
    }

    public void ChangeColor(PenlightColorData colorData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B9;
        if (x21 == 0) goto B9;
        UnityEngine.MaterialPropertyBlock.SetColor(/* … */);
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B9:
        UnresolvedCall();
    }

    public void ChangeRandomColor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Core.VirtualLive.PenlightColorData.GetRandom(/* … */);
        Core.VirtualLive.FarAvatarGroup.CloneAvatar.ChangeColor(/* … */);
        return;
    }

    public void Setup(GameObject avatar)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B9;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Shader.PropertyToID(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        Core.VirtualLive.PenlightColorData.GetRandom(/* … */);
        Core.VirtualLive.FarAvatarGroup.CloneAvatar.ChangeColor(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public MeshFilter get_MeshFilter()
    {
        return Result();
    }

    public MeshRenderer get_Renderer()
    {
        return Result();
    }

    private void set_MeshFilter(MeshFilter value)
    {
        TailCall(Unresolved);
    }

    private void set_Renderer(MeshRenderer value)
    {
        TailCall(Unresolved);
    }

}
