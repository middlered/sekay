// Sekai.Streaming.MotionStreamingCharacterBase
namespace Sekai.Streaming;

class MotionStreamingCharacterBase
{
    protected MotionStreamingCharacterBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected void ApplyMaterialProperty(int id, Color value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B20;

    B5:
        // cmp x22, x8
        if (ArmCondition.GE) goto B17;

    B20:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B10:
        if (x20 == 0) goto B18;
        _ = UnityEngine.Renderer.materials;
        if (x0 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B14:
        if (x0 == 0) goto B18;
        UnityEngine.Material.SetColor(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B14;
        goto B5;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    protected void ApplyMaterialProperty(int id, float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        if (x22 == 0) goto B22;
        // cmp w8, #1
        if (x19 == 0) goto B13;
        if (ArmCondition.LT) goto B20;
        goto B7;

    B26:
        // cmp x24, x8
        if (ArmCondition.GE) goto B19;

    B7:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;

    B11:
        if (x21 == 0) goto B22;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        UnityEngine.Renderer.SetPropertyBlock(/* … */);
        goto B26;

    B13:
        if (ArmCondition.LT) goto B22;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        // cmp x21, x8
        if (ArmCondition.LT) goto B15;

    B19:
        if (x19 == 0) goto B22;

    B20:
        TailCall(UnityEngine.MaterialPropertyBlock.Clear);

    B21:
        if (x20 != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        UnresolvedCall();
    }

    protected float BlendShapeValidation(float value)
    {
        // fcmp s0, s1
        // cmp w8, w9
        return Result();
    }

    public UniTask<Tween> PlaySpawnTweenAsync()
    {
        // Async MoveNext: 1836 bytes, 92 blocks, 29 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: DG.Tweening.DOTween.Sequence x1
        // Async call: DG.Tweening.DOVirtual.Float x2
        // Async call: DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: DG.Tweening.TweenExtensions.Kill x2
        // Async call: DG.Tweening.TweenExtensions.Play<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.Append x2
        // Async call: Sekai.Streaming.MotionStreamingCharacterBase.ApplyMaterialProperty x1
        // Async call: Sekai.Streaming.MotionStreamingCharacterBase.SetVisible x3
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Transform.get_position x1
        // Async call: UnityEngine.Transform.get_rotation x1
        // Generated implementations: 5, 2280 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public Tween PlayUnSpawnTween()
    {
        // Generated implementations: 2, 248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Streaming.MotionStreamingCharacterBase.SetVisible(/* … */);
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.rotation;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    public void ResetTween()
    {
        Streaming.MotionStreamingCharacterBase.SetVisible(/* … */);
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        TailCall(Unresolved);
    }

    protected void SetVisible(bool isVisible)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B6;

    B5:
        // cmp x22, x8
        if (ArmCondition.GE) goto B13;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B10:
        if (x20 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B5;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public virtual void Setup(bool combined, int id = 0, UnitType unitType = (UnitType)0, StreamingLiveData.CharacterHairSpringBoneGravityData characterHairSpringBoneGravityData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public Transform[] get_Bones()
    {
        return Result();
    }

    public CharacterModel get_CharacterModel()
    {
        return Result();
    }

    public Transform get_Chest()
    {
        return Result();
    }

    public Transform get_EffectRoot()
    {
        return Result();
    }

    public Transform get_Head()
    {
        return Result();
    }

    public int get_Id()
    {
        return Result();
    }

    public bool get_IsBlendShapeMute()
    {
        return Result();
    }

    public bool get_IsEyeLookAt()
    {
        return Result();
    }

    public bool get_IsMotionMute()
    {
        return Result();
    }

    public Transform get_RootBone()
    {
        return Result();
    }

    public float get_Scale()
    {
        return Result();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

    public int[] get_ValidBlendShapeIndexies()
    {
        return Result();
    }

    public int[] get_ValidBoneIndexies()
    {
        return Result();
    }

    protected void set_Bones(Transform[] value)
    {
        TailCall(Unresolved);
    }

    protected void set_CharacterModel(CharacterModel value)
    {
        TailCall(Unresolved);
    }

    protected void set_Chest(Transform value)
    {
        TailCall(Unresolved);
    }

    protected void set_EffectRoot(Transform value)
    {
        TailCall(Unresolved);
    }

    protected void set_Head(Transform value)
    {
        TailCall(Unresolved);
    }

    protected void set_Id(int value)
    {
        return;
    }

    public void set_IsBlendShapeMute(bool value)
    {
        return;
    }

    public void set_IsEyeLookAt(bool value)
    {
        return;
    }

    public void set_IsMotionMute(bool value)
    {
        return;
    }

    protected void set_RootBone(Transform value)
    {
        TailCall(Unresolved);
    }

    protected void set_Scale(float value)
    {
        return;
    }

    protected void set_UnitType(UnitType value)
    {
        return;
    }

    protected void set_ValidBlendShapeIndexies(int[] value)
    {
        TailCall(Unresolved);
    }

    protected void set_ValidBoneIndexies(int[] value)
    {
        TailCall(Unresolved);
    }

}
