// Sekai.Mysekai.HUD.MysekaiGridSettings
namespace Sekai.Mysekai.HUD;

class MysekaiGridSettings
{
    public MysekaiGridSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.HUD.MaterialLibrary>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.HUD.MysekaiGridSettings.LayoutDefineData>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public void CreateMaterialClone()
    {
        if (w8 == 0) goto B2;
        return;

    B2:
        Mysekai.HUD.GridMaterialFactory.CreateMaterialLibrary(/* … */);
        UnresolvedCall();
        Mysekai.HUD.GridMaterialFactory.CreateMaterialLibrary(/* … */);
        TailCall(Unresolved);
    }

    public void DisposeMaterialClone()
    {
        if (w8 == 0) goto B6;
        if (x0 == 0) goto B3;
        Mysekai.HUD.MaterialLibrary.DestroyMaterials(/* … */);

    B3:
        if (x0 == 0) goto B5;
        Mysekai.HUD.MaterialLibrary.DestroyMaterials(/* … */);

    B5:
        UnresolvedCall();
        TailCall(Unresolved);

    B6:
        return;
    }

    public float GetLineSize(GridLineType lineType)
    {
        // cmp w1, #3
        if (ArmCondition.HI) goto B6;
        TailJumpIndirect(x10);
        return Result();
        return Result();
        return Result();
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnValidate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B9;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B10;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void SetColor(GridColorProfile profile)
    {
        if (x0 == 0) goto B2;
        Mysekai.HUD.ColorProfileExtension.SetColor(/* … */);

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.HUD.ColorProfileExtension.SetColor);

    B4:
        return;
    }

    public float get_FloatingGridOffsetY()
    {
        return Result();
    }

    public MaterialLibrary get_FloorMaterialLibrary()
    {
        return Result();
    }

    public float get_HorizontalInnerLineSize()
    {
        return Result();
    }

    public float get_HorizontalLineSize()
    {
        return Result();
    }

    public bool get_IsShowCenterQuad()
    {
        return Result();
    }

    public bool get_IsShowCheckerboard()
    {
        return Result();
    }

    public bool get_IsShowInnerLine()
    {
        return Result();
    }

    public bool get_IsShowLine()
    {
        return Result();
    }

    public MysekaiGridSettings.LayoutDefineData get_LayoutDefine()
    {
        return Result();
    }

    private MaterialLibrary get_MaterialLibrary()
    {
        return Result();
    }

    public float get_PositionY()
    {
        return Result();
    }

    public float get_VerticleInnerLineSize()
    {
        return Result();
    }

    public float get_VerticleLineSize()
    {
        return Result();
    }

    public float get_WallGridOffsetZ()
    {
        return Result();
    }

    public MaterialLibrary get_WallMaterialLibrary()
    {
        return Result();
    }

    public void set_FloatingGridOffsetY(float value)
    {
        return;
    }

    private void set_FloorMaterialLibrary(MaterialLibrary value)
    {
        TailCall(Unresolved);
    }

    private void set_HorizontalInnerLineSize(float value)
    {
        return;
    }

    private void set_HorizontalLineSize(float value)
    {
        return;
    }

    public void set_IsShowCenterQuad(bool value)
    {
        return;
    }

    public void set_IsShowCheckerboard(bool value)
    {
        return;
    }

    public void set_IsShowInnerLine(bool value)
    {
        return;
    }

    public void set_IsShowLine(bool value)
    {
        return;
    }

    private void set_LayoutDefine(MysekaiGridSettings.LayoutDefineData value)
    {
        TailCall(Unresolved);
    }

    private void set_MaterialLibrary(MaterialLibrary value)
    {
        TailCall(Unresolved);
    }

    public void set_PositionY(float value)
    {
        return;
    }

    private void set_VerticleInnerLineSize(float value)
    {
        return;
    }

    private void set_VerticleLineSize(float value)
    {
        return;
    }

    public void set_WallGridOffsetZ(float value)
    {
        return;
    }

    private void set_WallMaterialLibrary(MaterialLibrary value)
    {
        TailCall(Unresolved);
    }

}
