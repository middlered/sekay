// Sekai.TextureScaler
namespace Sekai;

class TextureScaler
{
    public TextureScaler()
    {
        TailCall(System.Object..ctor);
    }

    public Texture2D Execute(Texture2D sourceTex, int newWidth, int newHeight, bool destroySource = true)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B5:
        if (w8 == 0) goto B38;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogError(/* … */);
        goto B35;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B13:
        if (x19 == 0) goto B39;
        UnityEngine.Texture2D.GetRawTextureData<__Il2CppFullySharedGenericStructType>(/* … */);
        CallConstructor<Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        // cmp w20, #1
        if (ArmCondition.LT) goto B30;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        goto B44;

    B43:
        // cmp w10, w8
        if (ArmCondition.EQ) goto B30;

    B44:
        // fcmp s1, s10
        goto B47;

    B45:
        if (w8 == 0) goto B27;

    B46:
        CallIndirect(x9);
        if (ArmCondition.EQ) goto B43;

    B47:
        if ((w8 & (1UL << 0)) == 0) goto B50;
        if (w9 == 0) goto B51;

    B49:
        // fcmp s0, s10
        if ((w8 & (1UL << 0)) != 0) goto B45;
        goto B52;

    B50:
        UnresolvedCall();
        if (w9 != 0) goto B49;

    B51:
        UnresolvedCall();
        // fcmp s0, s10
        if ((w8 & (1UL << 0)) != 0) goto B45;

    B52:
        UnresolvedCall();
        goto B45;

    B27:
        UnresolvedCall();
        goto B46;

    B30:
        _ = UnityEngine.Texture2D.format;
        UnresolvedCall();
        CallConstructor<UnityEngine.Texture2D>(/* … */);
        if (x23 == 0) goto B39;
        UnityEngine.Texture2D.SetPixelData<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Texture2D.Apply(/* … */);
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);
        if (w8 == 0) goto B35;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnityEngine.Object.Destroy(/* … */);

    B35:
        return Result();

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B38:
        UnresolvedCall();
        goto B6;

    B39:
        UnresolvedCall();
    }

    public Texture2D ExecuteByRenderTexture(Texture2D source, int width, int height, bool destroySource = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.RenderTexture.GetTemporary(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Graphics.Blit(/* … */);
        _ = UnityEngine.RenderTexture.active;
        UnityEngine.RenderTexture.set_active(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Texture2D>(/* … */);
        if (x24 == 0) goto B10;
        UnityEngine.Texture2D.ReadPixels(/* … */);
        UnityEngine.Texture2D.Apply(/* … */);
        UnityEngine.RenderTexture.set_active(/* … */);
        UnityEngine.RenderTexture.ReleaseTemporary(/* … */);
        if (w20 == 0) goto B9;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Destroy(/* … */);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

}
