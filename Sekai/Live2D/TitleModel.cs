// Sekai.Live2D.TitleModel
namespace Sekai.Live2D;

class TitleModel
{
    public TitleModel()
    {
        TailCall(Sekai.Live2D.Live2DModel..ctor);
    }

    public override void BuildModelComponent()
    {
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
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B39;
        Live2D.Cubism.Rendering.CubismRenderController.set_SortingMode(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        _ = Live2D.Cubism.Core.CubismModel.Parameters;
        Live2D.Cubism.Core.ArrayExtensionMethods.FindById(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B18;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B11:
        if (x20 == 0) goto B39;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B43;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;
        goto B18;

    B43:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B18;

    B16:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B18:
        if (x0 == 0) goto B39;
        _ = Live2D.Cubism.Core.CubismModel.Parameters;
        Live2D.Cubism.Core.ArrayExtensionMethods.FindById(/* … */);
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;
        goto B30;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B23:
        if (x20 == 0) goto B39;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B46;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B28;
        goto B30;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B30;

    B28:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B30:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B39;
        // cmp w9, #3
        if (ArmCondition.NE) goto B50;

    B50:
        if (x0 == 0) goto B39;
        _ = Live2D.Cubism.Core.CubismModel.Parameters;
        Live2D.Cubism.Core.ArrayExtensionMethods.FindById(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B37;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B36;

    B40:
        UnityEngine.Random.Range(/* … */);

    B36:
        UnresolvedCall();
        return;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B40;
        goto B36;

    B39:
        UnresolvedCall();
    }

    public override void Initialize(CubismModel model)
    {
        TailCall(Sekai.Live2D.Live2DModel.Initialize);
    }

    protected override void LateUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        // fcmp s0, s2
        UnresolvedCall();
        if (x8 == 0) goto B16;
        return;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B17;

    B13:
        if (x9 == 0) goto B16;
        if (x8 == 0) goto B16;
        return;

    B16:
        UnresolvedCall();
    }

    public void SetBreathReference(TitleModel targetModel)
    {
        if (x1 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public override void SetRenderStudioReference(Live2DRenderStudio renderStudio)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B4:
        if (x20 == 0) goto B10;
        Live2D.Live2DRenderStudio.ResizeTexture(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_localPosition(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B23:
        return;

    B10:
        UnresolvedCall();
    }

    public void SetRenderStudioReference(Live2DRenderStudio renderStudio, Vector2Int textureSize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        if (x20 == 0) goto B8;
        Live2D.Live2DRenderStudio.ResizeTexture(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        UnityEngine.Transform.set_localPosition(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetRenderTextureSize(Vector2Int size)
    {
        return;
    }

    public CubismParameter get_BreathParam()
    {
        return Result();
    }

    public Vector2Int get_TextureSize()
    {
        return Result();
    }

}
