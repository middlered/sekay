// Sekai.Core.MainCamera
namespace Sekai.Core;

class MainCamera
{
    public MainCamera()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Reset()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.Graphics.PostEffectV2.Reset);

    B2:
        UnresolvedCall();
    }

    public void Setup(int rendererIndex, RenderingQuality quality)
    {
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B18;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B19;

    B3:
        if (w8 == 0) goto B20;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;
        if (x0 == 0) goto B26;
        UnityEngine.Component.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B9;
        if (x8 == 0) goto B26;
        goto B15;

    B9:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B11:
        if (w8 == 0) goto B23;

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B13:
        if (w8 == 0) goto B25;

    B14:
        CP.LogUtility.LogError(/* … */);

    B15:
        Core.Setup3DUtility.SetupCameraUtility.SetupMainCameraRenderTexture(/* … */);
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B26;
        Core.Graphics.PostEffectV2.Setup(/* … */);
        return;

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B19:
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B20:
        UnresolvedCall();
        goto B4;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B25:
        UnresolvedCall();
        goto B14;

    B26:
        UnresolvedCall();
    }

    public PostEffectV2 get_PostEffect()
    {
        return Result();
    }

}
