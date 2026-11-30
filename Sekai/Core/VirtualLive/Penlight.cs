// Sekai.Core.VirtualLive.Penlight
namespace Sekai.Core.VirtualLive;

class Penlight
{
    public Penlight()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeAlpha(float alpha)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        goto B5;

    B4:
        if (x8 == 0) goto B15;

    B5:
        // cmp x22, x9
        if (ArmCondition.GE) goto B14;
        if (x0 == 0) goto B8;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);

    B8:
        if (x8 == 0) goto B10;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);

    B10:
        if (x8 == 0) goto B15;
        // cmp x22, x9
        if (ArmCondition.HS) goto B16;
        if (x0 == 0) goto B4;
        UnityEngine.Renderer.SetPropertyBlock(/* … */);
        goto B4;

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public void ChangeColor(PenlightColorData colorData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x22 == 0) goto B44;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B44;
        goto B8;

    B7:
        if (x8 == 0) goto B44;

    B8:
        // cmp x27, x9
        if (ArmCondition.GE) goto B36;
        if (x0 == 0) goto B11;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);

    B11:
        if (x22 == 0) goto B32;
        if (w8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B14:
        if (w8 == 0) goto B19;

    B15:
        if (x8 != 0) goto B20;
        goto B27;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B19:
        UnresolvedCall();
        if (x8 == 0) goto B27;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B44;

    B22:
        _ = MasterPenlightColorModel.IsExist;
        if ((w8 & (1UL << 0)) == 0) goto B27;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x11 == 0) goto B44;
        goto B31;

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x11 == 0) goto B44;

    B31:
        UnityEngine.MaterialPropertyBlock.SetColor(/* … */);

    B32:
        if (x8 == 0) goto B44;
        // cmp x27, x9
        if (ArmCondition.HS) goto B45;
        if (x0 == 0) goto B7;
        UnityEngine.Renderer.SetPropertyBlock(/* … */);
        goto B7;

    B36:
        if (x22 == 0) goto B44;
        // cmp w8, #1
        if (ArmCondition.LT) goto B43;

    B39:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x21 == 0) goto B44;
        // cmp w8, #0
        UnityEngine.Renderer.set_enabled(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B39;

    B43:
        return;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
    }

    public void ChangeRandomColor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Core.VirtualLive.PenlightColorData.GetRandom(/* … */);
        Core.VirtualLive.Penlight.ChangeColor(/* … */);
        return;
    }

    public void SetDitherTexture(Texture2D ditherTex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        goto B6;

    B4:
        UnityEngine.Material.SetTexture(/* … */);

    B5:
        if (x8 == 0) goto B9;

    B6:
        // cmp x21, x9
        if (ArmCondition.GE) goto B10;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (x0 != 0) goto B4;

    B9:
        UnresolvedCall();

    B10:
        return;
    }

    public void Setup(GameObject penlightModelPrefab)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        if (x20 == 0) goto B8;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Core.VirtualLive.Penlight.ChangeColor(/* … */);
        TailCall(Sekai.Core.VirtualLive.Penlight.ChangeAlpha);

    B8:
        UnresolvedCall();
    }

}
