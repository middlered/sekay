// Sekai.CharacterIntroduction
namespace Sekai;

class CharacterIntroduction
{
    static CharacterIntroduction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public CharacterIntroduction()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Next()
    {
        // Generated implementations: 4, 588 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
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
        UnresolvedCall();
        UnresolvedCall();

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B12;
        return;

    B12:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnStart<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        if (x0 == 0) goto B14;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B14:
        TailCall(Sekai.CharacterIntroduction.StartAutoChange);
    }

    public void OnFlick(PointerGestureData gestureData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        _ = PointerGestureData.IsFlickRight;
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        SoundManager.PlaySEOneShot(/* … */);
        TailCall(Sekai.CharacterIntroduction.Prev);

    B6:
        _ = PointerGestureData.IsFlickLeft;
        if (w0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        SoundManager.PlaySEOneShot(/* … */);
        TailCall(Sekai.CharacterIntroduction.Next);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Prev()
    {
        // Generated implementations: 4, 564 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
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
        UnresolvedCall();
        UnresolvedCall();

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B12;
        return;

    B12:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnStart<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        if (x0 == 0) goto B14;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B14:
        TailCall(Sekai.CharacterIntroduction.StartAutoChange);
    }

    private void ResetAutoChange()
    {
        if (x8 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B5:
        TailCall(Sekai.CharacterIntroduction.StartAutoChange);
    }

    private void SetSwapValue(float val)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        CallIndirect(x9);
        CallIndirect(x9);
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Material.SetFloat);

    B4:
        UnresolvedCall();
    }

    public void Setup()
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

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        if (x21 == 0) goto B27;
        if (w8 == 0) goto B28;
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        if (x21 == 0) goto B27;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B28;
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        if (x21 == 0) goto B27;
        // cmp w8, #2
        if (ArmCondition.LS) goto B28;
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        if (x21 == 0) goto B27;
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B28;
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        if (x21 == 0) goto B27;
        // cmp w8, #4
        if (ArmCondition.LS) goto B28;
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        if (x21 == 0) goto B27;
        // cmp w8, #5
        if (ArmCondition.LS) goto B28;
        UnresolvedCall();
        if (x21 == 0) goto B27;
        CallIndirect(x9);
        CallIndirect(x9);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B27;
        // cmp w9, w10
        if (ArmCondition.HS) goto B28;
        if (x8 == 0) goto B27;
        _ = UnityEngine.Sprite.texture;
        if (x21 == 0) goto B27;
        UnityEngine.Material.SetTexture(/* … */);
        if (x8 == 0) goto B27;
        // cmp w9, w10
        if (ArmCondition.HS) goto B28;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Sprite.texture;
        UnityEngine.Material.SetTexture(/* … */);
        CharacterIntroduction.UpdateProgressGauge(/* … */);
        if (x0 == 0) goto B26;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B26:
        TailCall(Sekai.CharacterIntroduction.StartAutoChange);

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    private void StartAutoChange()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DG.Tweening.TweenExtensions.Kill(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        TailCall(Unresolved);
    }

    public void StopAutoChange()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        TailCall(Unresolved);

    B2:
        return;
    }

    public void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B19;
        CallIndirect(x9);
        CallIndirect(x9);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B19;
        UnityEngine.Material.SetTexture(/* … */);
        UnityEngine.Material.SetTexture(/* … */);
        if (x8 == 0) goto B19;
        goto B20;

    B9:
        if (x8 == 0) goto B19;

    B20:
        // cmp x21, x9
        if (ArmCondition.GE) goto B18;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        goto B15;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B15:
        if (x8 == 0) goto B19;
        // cmp x21, x9
        if (ArmCondition.HS) goto B24;
        UnresolvedCall();
        UnityEngine.Resources.UnloadAsset(/* … */);
        goto B9;

    B18:
        return;

    B19:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    public void UpdateProgressGauge(float currentVal, float maxVal)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        System.Single.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x19 == 0) goto B5;
        CallIndirect(x9);
        return;

    B5:
        UnresolvedCall();
    }

    public Material get_BgMaterial()
    {
        if (x19 == 0) goto B2;
        CallIndirect(x9);
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

}
