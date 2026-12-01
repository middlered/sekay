// Sekai.Live2D.ScenarioModelView
namespace Sekai.Live2D;

class ScenarioModelView
{
    public ScenarioModelView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.Live2D.Live2DModelView<object>..ctor);
    }

    public void AttachEffect(string resourceName, ScenarioEffector effector)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (x0 == 0) goto B7;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add);

    B7:
        UnresolvedCall();
    }

    Il2CppObject* Sekai_Live2D_ScenarioModelView__AttachEffect_object_ (Sekai_Live2D_ScenarioModelView_o* __this, int32_t effectType, const MethodInfo_4600C58* method) // Native signature
    {
        if (x8 != 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B40;
        UnresolvedCall();

    B40:
        Live2D.ScenarioModelView.DetachEffect(/* … */);
        // cmp w21, #3
        if (ArmCondition.GT) goto B47;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B11;
        // cmp w21, #2
        if (ArmCondition.EQ) goto B25;
        // cmp w21, #3
        if (ArmCondition.NE) goto B35;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        goto B28;

    B47:
        // cmp w8, #2
        if (ArmCondition.LO) goto B8;
        // cmp w21, #4
        if (ArmCondition.EQ) goto B50;
        // cmp w21, #7
        if (ArmCondition.NE) goto B35;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        goto B28;

    B8:
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        goto B28;

    B11:
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        goto B28;

    B25:
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;

    B28:
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B37;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x20 == 0) goto B36;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B35:
        return Result();

    B36:
        return Result();

    B50:
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B37;
        CallIndirect(x9);
        if (x0 == 0) goto B37;
        // cmp w10, w9
        if (ArmCondition.LO) goto B39;
        // cmp x8, x1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B37:
        UnresolvedCall();

    B38:

    B39:
        UnresolvedCall();
    }

    public void AttachModelScenarioEffect(string assetBundleName, ScenarioSnippet snippet, ScenarioSnippetSpecialEffect specialEff)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        AssetManager.LoadAssetBundle(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.IO.Path.GetFileNameWithoutExtension(/* … */);
        if (x24 == 0) goto B16;
        UnresolvedCall();
        CallIndirect(x8);
        UnresolvedCall();
        System.String.Format(/* … */);
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B16;
        ScenarioEffector.Setup(/* … */);
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B13:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B15;
        Live2D.ScenarioModelView.VisibleScenarioEffect(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void BackupPosition()
    {
        return;
    }

    public override void Destroy(bool isUnloadAB, bool immediate = false, bool isDestroyGameObject = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Live2D.Live2DModelView<object>.Destroy);
    }

    public void DetachEffect()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B11;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B9;
        CallIndirect(x9);

    B8:
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public void DetachEffect(string resourceName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void DetachEffectAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B6:
        Live2D.ScenarioModelView.DetachEffect(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B6;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void MoveToSideHorizontal(float targetX, float duration, Action onFinished)
    {
        // Generated implementations: 3, 108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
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

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        // fcmp s9, #0.0
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B13;
        UnityEngine.RectTransform.set_anchoredPosition3D(/* … */);
        if (x8 == 0) goto B12;
        TailJumpIndirect(x2);

    B15:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void MoveToSideVertical(float targetY, float duration, Action onFinished)
    {
        // Generated implementations: 3, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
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

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        // fcmp s9, #0.0
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B13;
        UnityEngine.RectTransform.set_anchoredPosition3D(/* … */);
        if (x8 == 0) goto B12;
        TailJumpIndirect(x2);

    B15:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void RestorePosition()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition3D);

    B5:
        UnresolvedCall();
    }

    public void SetAmbientColor(ScenarioModelView.AmbientColorType colorType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        // cmp w19, #2
        if (ArmCondition.HI) goto B9;
        TailCall(Sekai.Live2D.Live2DModelView<object>.SetColor);

    B9:
        return;
    }

    public void SetPositionX(float x)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition3D);

    B5:
        UnresolvedCall();
    }

    public void SetPositionY(float y)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition3D);

    B5:
        UnresolvedCall();
    }

    public void SetPositionZ(float z)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition3D);

    B5:
        UnresolvedCall();
    }

    public void SetScale(float scaleX, float scaleY)
    {
        TailCall(Sekai.Live2D.ScenarioModelView.UpdateCurrentScale);
    }

    public void SetSibling(int order)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.SetSiblingIndex);

    B5:
        UnresolvedCall();
    }

    public void SetTransformData(ScenarioCharacterTransformData data)
    {
        if (x0 == 0) goto B3;
        UnityEngine.RectTransform.set_anchoredPosition3D(/* … */);
        if (x0 == 0) goto B3;
        UnityEngine.RectTransform.set_anchoredPosition3D(/* … */);
        TailCall(Sekai.Live2D.ScenarioModelView.UpdateCurrentScale);

    B3:
        UnresolvedCall();
    }

    public void SetUp(ScenarioCharacterResourceSet resourceSet, ScenarioModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Live2D.Live2DModelView<object>.BindModel(/* … */);
        if (x20 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        Live2D.ScenarioModel.SetLipSyncPowKValue(/* … */);
        TailCall(Sekai.Live2D.ScenarioModelView.DetachEffectAll);

    B4:
        UnresolvedCall();
    }

    public void SetUp(int character2dId, string costumeType, ScenarioModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Live2D.Live2DModelView<object>.BindModel(/* … */);
        if (x20 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        Live2D.ScenarioModel.SetLipSyncPowKValue(/* … */);
        TailCall(Sekai.Live2D.ScenarioModelView.DetachEffectAll);

    B4:
        UnresolvedCall();
    }

    protected override void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Live2D.Live2DModelView<object>.Start);
    }

    private void UpdateCurrentScale()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.Live2D.Live2DModelView<object>.UpdateScaleWithScreenSize);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void UpdateLocalPosition()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition3D);

    B5:
        UnresolvedCall();
    }

    private void UpdatePositionX(float positionX)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition3D);

    B5:
        UnresolvedCall();
    }

    private void UpdatePositionY(float positionY)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition3D);

    B5:
        UnresolvedCall();
    }

    public void VisibleScenarioEffect(bool visible)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B5;

    B14:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
        goto B18;

    B17:
        UnresolvedCall();

    B18:

    B19:
        UnresolvedCall();
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public Dictionary<string, ScenarioEffector> get_AttachEffects()
    {
        return Result();
    }

    public int get_Character2dId()
    {
        return Result();
    }

    public string get_CostumeType()
    {
        return Result();
    }

    public ScenarioModelView.DisplayStatus get_CurrentDisplayStatus()
    {
        return Result();
    }

    public ScenarioModelView.ModelEffectType get_CurrentEffectType()
    {
        return Result();
    }

    public Vector3 get_CurrentPosition()
    {
        return Result();
    }

    public Texture get_ModelTexture()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public ScenarioSnippet get_RefSnippet()
    {
        return Result();
    }

    public Vector3 get_ShakePosition()
    {
        return Result();
    }

    public GameObject get_ShakeTargetObject()
    {
        return Result();
    }

    public void set_CurrentDisplayStatus(ScenarioModelView.DisplayStatus value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B6:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B19;
        // cmp w8, #2
        if (ArmCondition.NE) goto B10;
        if (x19 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        goto B24;

    B10:
        return;

    B19:
        if (x19 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;

    B24:
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B13:
        UnresolvedCall();
    }

    private void set_CurrentEffectType(ScenarioModelView.ModelEffectType value)
    {
        return;
    }

    public void set_RefSnippet(ScenarioSnippet value)
    {
        TailCall(Unresolved);
    }

    public void set_ShakePosition(Vector3 value)
    {
        if (x8 == 0) goto B5;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition3D);

    B5:
        UnresolvedCall();
    }

}
