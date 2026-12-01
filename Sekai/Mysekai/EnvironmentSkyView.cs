// Sekai.Mysekai.EnvironmentSkyView
namespace Sekai.Mysekai;

class EnvironmentSkyView
{
    public EnvironmentSkyView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (x8 == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B6:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B19;
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B19;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (x22 == 0) goto B19;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B26;
        UnityEngine.Transform.set_position(/* … */);

    B19:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.Mathf.LinearToGammaSpace(/* … */);
        UnityEngine.Mathf.LinearToGammaSpace(/* … */);
        UnityEngine.Mathf.LinearToGammaSpace(/* … */);
        if (x21 == 0) goto B26;
        UnityEngine.MaterialPropertyBlock.SetColor(/* … */);
        if (x0 == 0) goto B26;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B26:
        UnresolvedCall();
    }

    public void PrepareCrossFade(Texture2D rampTexture1, Texture2D rampTexture2)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.EnvironmentSkyView.SetMaterialTexture(/* … */);
        TailCall(Sekai.Mysekai.EnvironmentSkyView.SetMaterialTexture);
    }

    private void SetMaterialTexture(int id, Texture2D texture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B13;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B10:
        if (x0 == 0) goto B13;
        UnityEngine.MaterialPropertyBlock.SetTexture(/* … */);
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void SetRampTexture(Texture2D rampTexture1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.Mysekai.EnvironmentSkyView.SetMaterialTexture);
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B4:
        UnityEngine.MaterialPropertyBlock.Clear(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B6:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B8:
        if (w8 == 0) goto B19;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogError);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B15:
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B21:
        UnresolvedCall();
    }

    public Transform get_EffectRoot()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        TailCall(UnityEngine.Component.get_transform);
    }

    public SiteEnvironmentEffector get_EnvironmentSkyEffect()
    {
        return Result();
    }

    public float get_FadeProgress()
    {
        return Result();
    }

    public void set_EnvironmentSkyEffect(SiteEnvironmentEffector value)
    {
        TailCall(Unresolved);
    }

    public void set_FadeProgress(float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x20 == 0) goto B12;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B12:
        UnresolvedCall();
    }

}
