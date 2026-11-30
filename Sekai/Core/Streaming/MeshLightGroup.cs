// Sekai.Core.Streaming.MeshLightGroup
namespace Sekai.Core.Streaming;

class MeshLightGroup
{
    public MeshLightGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetColor(Color[] color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B43;
        Core.ShaderPropertyMetaControlGroup.GetControlGroupCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B42;
        if (x21 == 0) goto B31;
        goto B7;

    B6:
        // cmp w22, w20
        if (ArmCondition.EQ) goto B42;

    B7:
        if (x0 == 0) goto B43;
        Core.ShaderPropertyMetaControlGroup.GetControlGroup(/* … */);
        if (x0 == 0) goto B43;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.GE) goto B16;
        goto B6;

    B15:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.LT) goto B6;

    B16:
        goto B19;

    B17:

    B18:
        // cmp x24, x27
        if (ArmCondition.EQ) goto B6;

    B19:
        // cmp x24, x8
        if (ArmCondition.GE) goto B6;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B27;
        goto B18;

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B18;

    B27:
        // cmp w11, w10
        if (ArmCondition.LO) goto B18;
        // cmp x9, x8
        if (ArmCondition.NE) goto B18;
        // cmp x24, x8
        if (ArmCondition.LO) goto B17;
        UnresolvedCall();

    B31:

    B32:
        if (x0 == 0) goto B43;
        Core.ShaderPropertyMetaControlGroup.GetControlGroup(/* … */);
        if (x0 == 0) goto B43;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #0
        if (ArmCondition.LE) goto B41;
        goto B43;

    B40:
        CallIndirect(x8);
        // cmp w0, #0
        if (ArmCondition.GT) goto B43;

    B41:
        // cmp w21, w20
        if (ArmCondition.NE) goto B32;

    B42:
        return;

    B43:
        UnresolvedCall();
    }

    public void SetIntensity(float[] intensityArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B43;
        Core.ShaderPropertyMetaControlGroup.GetControlGroupCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B42;
        if (x21 == 0) goto B31;
        goto B7;

    B6:
        // cmp w22, w20
        if (ArmCondition.EQ) goto B42;

    B7:
        if (x0 == 0) goto B43;
        Core.ShaderPropertyMetaControlGroup.GetControlGroup(/* … */);
        if (x0 == 0) goto B43;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.GE) goto B16;
        goto B6;

    B15:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.LT) goto B6;

    B16:
        goto B19;

    B17:

    B18:
        // cmp x24, x27
        if (ArmCondition.EQ) goto B6;

    B19:
        // cmp x24, x8
        if (ArmCondition.GE) goto B6;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B27;
        goto B18;

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B18;

    B27:
        // cmp w11, w10
        if (ArmCondition.LO) goto B18;
        // cmp x9, x8
        if (ArmCondition.NE) goto B18;
        // cmp x24, x8
        if (ArmCondition.LO) goto B17;
        UnresolvedCall();

    B31:

    B32:
        if (x0 == 0) goto B43;
        Core.ShaderPropertyMetaControlGroup.GetControlGroup(/* … */);
        if (x0 == 0) goto B43;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #0
        if (ArmCondition.LE) goto B41;
        goto B43;

    B40:
        CallIndirect(x8);
        // cmp w0, #0
        if (ArmCondition.GT) goto B43;

    B41:
        // cmp w21, w20
        if (ArmCondition.NE) goto B32;

    B42:
        return;

    B43:
        UnresolvedCall();
    }

    public void SetNormalizedPan(float[] panArray)
    {
        if (x20 == 0) goto B2;
        if (x1 == 0) goto B11;
        if (x8 == 0) goto B11;

    B7:
        // cmp x21, x9
        if (ArmCondition.GE) goto B11;
        // cmp x21, x9
        if (ArmCondition.GE) goto B11;
        if (x0 == 0) goto B2;
        Core.Streaming.LightRotationController.SetPanAngle(/* … */);
        if (x8 != 0) goto B7;

    B2:
        UnresolvedCall();

    B11:
        return;
    }

    public void SetNormalizedTilt(float[] tiltArray)
    {
        if (x20 == 0) goto B2;
        if (x1 == 0) goto B11;
        if (x8 == 0) goto B11;

    B7:
        // cmp x21, x9
        if (ArmCondition.GE) goto B11;
        // cmp x21, x9
        if (ArmCondition.GE) goto B11;
        if (x0 == 0) goto B2;
        Core.Streaming.LightRotationController.SetTiltAngle(/* … */);
        if (x8 != 0) goto B7;

    B2:
        UnresolvedCall();

    B11:
        return;
    }

    public void SetNormalizedZoom(float[] zoomArray)
    {
        if (x20 == 0) goto B2;
        if (x1 == 0) goto B11;
        if (x8 == 0) goto B11;

    B7:
        // cmp x21, x9
        if (ArmCondition.GE) goto B11;
        // cmp x21, x9
        if (ArmCondition.GE) goto B11;
        if (x0 == 0) goto B2;
        Core.Streaming.LightRotationController.SetNormalizedZoom(/* … */);
        if (x8 != 0) goto B7;

    B2:
        UnresolvedCall();

    B11:
        return;
    }

    public int get_LightCount()
    {
        return Result();
    }

    public LightGroupRotationController get_LightGroupRotationController()
    {
        return Result();
    }

    public ShaderPropertyMetaControlGroup get_ShaderPropertyMetaControlGroup()
    {
        return Result();
    }

}
