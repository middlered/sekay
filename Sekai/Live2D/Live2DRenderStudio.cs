// Sekai.Live2D.Live2DRenderStudio
namespace Sekai.Live2D;

class Live2DRenderStudio
{
    public Live2DRenderStudio()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AttachModel(Live2DModel attachModel, RenderOrientation renderOrientation = (RenderOrientation)0)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        UnresolvedCall();
        if (x0 != 0) goto B8;
        goto B14;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        Live2D.Live2DRenderStudio.DetachModel(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B8:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        UnityEngine.Transform.set_parent(/* … */);
        Live2D.Live2DRenderStudio.UpdateRenderOrientation(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        UnresolvedCall();
    }

    private void Awake()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void ChangeRenderOrientation(RenderOrientation renderOrientation)
    {
        TailCall(Sekai.Live2D.Live2DRenderStudio.UpdateRenderOrientation);
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B10;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B18:
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B21;

    B19:
        TailCall(UnityEngine.Object.Destroy);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        if (x0 == 0) goto B17;
        UnityEngine.RenderTexture.Release(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B11:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        UnityEngine.Transform.set_parent(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B19;

    B21:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B17:
        UnresolvedCall();
    }

    public void DetachModel()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B6:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        UnityEngine.Transform.set_parent(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        UnityEngine.Transform.set_parent(/* … */);
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        UnresolvedCall();

    B12:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        UnresolvedCall();
    }

    public void Initialize(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w9 == 0) goto B13;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        goto B14;

    B13:

    B14:
        goto B8;

    B7:

    B8:
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnityEngine.Camera.set_targetTexture(/* … */);
        TailCall(Sekai.Live2D.Live2DRenderStudio.UpdateIndex);

    B10:
        UnresolvedCall();
    }

    public void ResizeTexture(int width, int height)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, w21
        if (ArmCondition.NE) goto B5;
        // cmp w8, w20
        if (ArmCondition.NE) goto B5;
        return;

    B5:
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B11;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B9:
        if (x0 == 0) goto B13;
        UnityEngine.RenderTexture.Release(/* … */);
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.Camera.set_targetTexture);

    B13:
        UnresolvedCall();
    }

    public void SetStandPosition(Vector3 position)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.set_localPosition);

    B3:
        UnresolvedCall();
    }

    public void SetStandScale(Vector3 scale)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.set_localScale);

    B3:
        UnresolvedCall();
    }

    public void UpdateIndex(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B5;
        UnityEngine.Object.set_name(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void UpdateRenderOrientation()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        if (w8 != 0) goto B12;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.Camera.set_orthographicSize(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Camera.orthographicSize;
        if (x20 == 0) goto B13;
        TailCall(UnityEngine.Transform.set_localPosition);

    B8:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.Camera.set_orthographicSize);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public Live2DRenderStudio.Status get_CurrentStatus()
    {
        return Result();
    }

    public int get_Index()
    {
        return Result();
    }

    public Live2DModel get_Model()
    {
        return Result();
    }

    public Camera get_RenderCamera()
    {
        return Result();
    }

    public RenderOrientation get_RenderOrientation()
    {
        return Result();
    }

    public RenderTexture get_Texture()
    {
        return Result();
    }

    public void set_CurrentStatus(Live2DRenderStudio.Status value)
    {
        // cmp w1, #1
        if (ArmCondition.EQ) goto B4;
        if (w1 != 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void set_Index(int value)
    {
        return;
    }

}
