// Sekai.SpineModel
namespace Sekai;

class SpineModel
{
    static SpineModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public SpineModel()
    {
        TailCall(Spine.Unity.SkeletonAnimation..ctor);
    }

    public void AddAnimationData(TextAsset animationAsset)
    {
        if (x0 == 0) goto B2;
        Spine.Unity.SkeletonDataAsset.AddAnimatoinSkelA(/* … */);
        return;

    B2:
        UnresolvedCall();
        goto B10;
        // cmp w1, #1
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B9;
        UnresolvedCall();
        if (x19 == 0) goto B11;
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        System.String.Concat(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(UnityEngine.Debug.LogError);

    B9:
        UnresolvedCall();
        UnresolvedCall();

    B10:

    B11:
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void AttachAnimationAsset(TextAsset animAsset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnresolvedCall();
        TailCall(Spine.Unity.SkeletonAnimation.set_AnimationName);

    B4:
        UnresolvedCall();
    }

    public void AttachTexture(int index, SpineAtlasAsset atlasAsset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B20;
        if (x24 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        goto B7;

    B6:
        // cmp w25, w8
        if (ArmCondition.GE) goto B14;

    B7:
        if (x22 == 0) goto B20;
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Object.name;
        UnityEngine.Shader.Find(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B6;
        goto B13;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B6;

    B13:
        UnityEngine.Material.set_shader(/* … */);
        goto B6;

    B14:
        if (x8 == 0) goto B20;
        if (x22 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        // cmp w8, w21
        if (ArmCondition.LS) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        TailCall(Spine.Unity.SkeletonDataAsset.Clear);

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    public override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Spine.Unity.SkeletonRenderer.Awake(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    public void BuildFinalize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        Spine.Unity.SkeletonExtensions.SetColor(/* … */);

    B4:
        SpineModel.set_SortingOrder(/* … */);
        SpineModel.set_SortingLayerName(/* … */);
        UnresolvedCall();
        CallConstructor<Spine.AnimationState.TrackEntryDelegate>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Spine.AnimationState.add_Complete);

    B6:
        UnresolvedCall();
    }

    public TrackEntry ChangeAnimation(int trackIndex, string animationName, bool loop, AnimationState.TrackEntryDelegate onComplete, float blendDuration = 0.2)
    {
        if (x0 == 0) goto B3;
        Spine.AnimationState.SetAnimation(/* … */);
        if (x0 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B3:
        UnresolvedCall();
        goto B13;

    B4:
        UnresolvedCall();
        goto B13;
        goto B9;
        goto B8;
        goto B8;

    B8:

    B9:
        // cmp w1, #1
        if (ArmCondition.NE) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B12;
        UnresolvedCall();
        return Result();

    B12:
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    public TrackEntry ChangeAnimation(string animationName, bool loop, AnimationState.TrackEntryDelegate onComplete, float blendDuration = 0.2)
    {
        if (x0 == 0) goto B3;
        Spine.AnimationState.SetAnimation(/* … */);
        if (x0 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B3:
        UnresolvedCall();
        goto B13;

    B4:
        UnresolvedCall();
        goto B13;
        goto B9;
        goto B8;
        goto B8;

    B8:

    B9:
        // cmp w1, #1
        if (ArmCondition.NE) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B12;
        UnresolvedCall();
        return Result();

    B12:
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ChangeSkin(string skinName)
    {
        if (x0 == 0) goto B3;
        Spine.Skeleton.SetSkin(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Spine.Skeleton.SetSlotsToSetupPose);

    B3:
        UnresolvedCall();
    }

    public void ClearAnimation(int trackIndex)
    {
        if (x0 == 0) goto B2;
        TailCall(Spine.AnimationState.ClearTrack);

    B2:
        return;
    }

    public Animation FindAnimation(string animationName)
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Spine.SkeletonData.FindAnimation);

    B4:
        UnresolvedCall();
    }

    public Animation GetCurrentAnimation(int trackIndex = 0)
    {
        if (x0 == 0) goto B4;
        Spine.AnimationState.GetCurrent(/* … */);
        if (x0 == 0) goto B3;

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    protected void OnAnimationCompleted(TrackEntry entry)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    private void OnValidate()
    {
        if (x0 == 0) goto B2;
        Spine.Unity.SkeletonExtensions.SetColor(/* … */);

    B2:
        SpineModel.set_SortingOrder(/* … */);
        TailCall(Sekai.SpineModel.set_SortingLayerName);
    }

    public void PauseAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;

    B1:
        return;
    }

    public void ReplaceTexture(int index, SpineAtlasAsset atlasAsset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B21;
        if (x24 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B7;

    B6:
        // cmp w25, w8
        if (ArmCondition.GE) goto B13;

    B7:
        if (x22 == 0) goto B19;
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Object.name;
        UnityEngine.Shader.Find(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.op_Implicit(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        UnityEngine.Material.set_shader(/* … */);
        goto B6;

    B13:
        if (x8 == 0) goto B22;
        if (x22 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        // cmp w8, w21
        if (ArmCondition.LS) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        Spine.Unity.SkeletonDataAsset.ReplaceAtlas(/* … */);
        return;

    B19:
        UnresolvedCall();
        goto B44;

    B20:
        UnresolvedCall();
        goto B44;

    B21:
        UnresolvedCall();
        goto B44;

    B22:
        UnresolvedCall();
        goto B44;

    B23:
        UnresolvedCall();
        goto B44;

    B24:
        UnresolvedCall();
        UnresolvedCall();
        goto B44;

    B25:
        UnresolvedCall();
        goto B44;

    B26:
        UnresolvedCall();
        goto B44;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;

    B38:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        TailCall(CP.LogUtility.LogException);

    B43:
        UnresolvedCall();
        UnresolvedCall();

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ResumeAnimation()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B2:
        return;
    }

    public void SetOrderInLayerOfGroup(int orderInLayer)
    {
        return;
    }

    public void SetSortingLayerNameOfGroup(string sortingLayerName)
    {
        return;
    }

    public void Setup()
    {
        TailCall(Sekai.SpineModel.BuildFinalize);
    }

    protected virtual void Start()
    {
        return;
    }

    public void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B32;
        goto B6;

    B5:
        if (x0 == 0) goto B32;

    B6:
        if (x8 == 0) goto B32;
        // cmp w21, w9
        if (ArmCondition.GE) goto B31;
        if (x20 == 0) goto B32;
        // cmp w11, w10
        if (ArmCondition.LO) goto B32;
        // cmp x9, x8
        if (ArmCondition.NE) goto B32;
        if (x8 == 0) goto B24;
        if (x9 == 0) goto B24;
        goto B34;

    B14:
        if (x8 == 0) goto B32;

    B34:
        // cmp x25, x9
        if (ArmCondition.GE) goto B24;
        if (w9 == 0) goto B37;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        goto B20;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B20:
        if (x8 == 0) goto B32;
        // cmp x25, x9
        if (ArmCondition.HS) goto B41;
        if (x0 == 0) goto B32;
        _ = UnityEngine.Material.mainTexture;
        UnityEngine.Resources.UnloadAsset(/* … */);
        goto B14;

    B24:
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;
        goto B28;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B28:
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B32;
        Spine.Atlas.Dispose(/* … */);
        goto B5;

    B31:
        Spine.Unity.SkeletonDataAsset.Clear(/* … */);
        TailCall(Unresolved);

    B32:
        UnresolvedCall();

    B41:
        UnresolvedCall();
    }

    public void UpdateColor()
    {
        if (x0 == 0) goto B2;
        TailCall(Spine.Unity.SkeletonExtensions.SetColor);

    B2:
        return;
    }

    protected void UpdatePixcelSize()
    {
        return;
    }

    public void UpdateProperty()
    {
        if (x0 == 0) goto B2;
        Spine.Unity.SkeletonExtensions.SetColor(/* … */);

    B2:
        SpineModel.set_SortingOrder(/* … */);
        TailCall(Sekai.SpineModel.set_SortingLayerName);
    }

    public float get_AnimationTimeScale()
    {
        return Result();
    }

    public Color get_BaseColor()
    {
        return Result();
    }

    public bool get_FlipX()
    {
        if (x0 == 0) goto B5;
        TailCall(Spine.Skeleton.get_FlipX);

    B5:
        UnresolvedCall();
    }

    public bool get_FlipY()
    {
        if (x0 == 0) goto B5;
        TailCall(Spine.Skeleton.get_FlipY);

    B5:
        UnresolvedCall();
    }

    public float get_Height()
    {
        return Result();
    }

    public bool get_IsPause()
    {
        return Result();
    }

    public Color get_MultiplicationColor()
    {
        return Result();
    }

    public int get_OrderInLayerOffset()
    {
        return Result();
    }

    public Vector2 get_Pivot()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public Vector2 get_PixcelSize()
    {
        return Result();
    }

    public string get_SortingLayerName()
    {
        return Result();
    }

    public int get_SortingOrder()
    {
        return Result();
    }

    public float get_Width()
    {
        return Result();
    }

    public void set_AnimationTimeScale(float value)
    {
        return;
    }

    public void set_BaseColor(Color value)
    {
        if (x0 == 0) goto B2;
        TailCall(Spine.Unity.SkeletonExtensions.SetColor);

    B2:
        return;
    }

    public void set_FlipX(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(Spine.Skeleton.set_FlipX);

    B5:
        UnresolvedCall();
    }

    public void set_FlipY(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(Spine.Skeleton.set_FlipY);

    B5:
        UnresolvedCall();
    }

    public void set_Height(float value)
    {
        return;
    }

    public void set_MultiplicationColor(Color value)
    {
        if (x0 == 0) goto B2;
        TailCall(Spine.Unity.SkeletonExtensions.SetColor);

    B2:
        return;
    }

    public void set_OrderInLayerOffset(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B10;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x0 == 0) goto B8;

    B4:
        UnityEngine.Renderer.set_sortingOrder(/* … */);
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();
    }

    public void set_PixcelSize(Vector2 value)
    {
        return;
    }

    public void set_SortingLayerName(string value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;

    B13:
        UnityEngine.SortingLayer.NameToID(/* … */);
        if (x20 == 0) goto B8;

    B14:
        UnityEngine.Renderer.set_sortingLayerID(/* … */);
        return;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B16:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.SortingLayer.NameToID(/* … */);
        if (x20 != 0) goto B14;

    B8:
        UnresolvedCall();
    }

    public void set_SortingOrder(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B10;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x0 == 0) goto B8;

    B4:
        UnityEngine.Renderer.set_sortingOrder(/* … */);
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();
    }

    public void set_Width(float value)
    {
        return;
    }

}
