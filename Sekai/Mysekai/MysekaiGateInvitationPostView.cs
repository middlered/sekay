// Sekai.Mysekai.MysekaiGateInvitationPostView
namespace Sekai.Mysekai;

class MysekaiGateInvitationPostView
{
    public MysekaiGateInvitationPostView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.AssetManager.DisposeImmediate);

    B5:
        UnresolvedCall();
    }

    private ParticleSystem.MinMaxGradient GetIdleParticleStartColor(UnitType unitType, MysekaiGateViewType viewType)
    {
        // cmp w2, #1
        if (ArmCondition.NE) goto B2;
        Mysekai.MysekaiGateInvitationPostView.GetShuffleIdleParticleGradient(/* … */);
        CallConstructor<UnityEngine.ParticleSystem.MinMaxGradient>(/* … */);
        UnityEngine.ParticleSystem.MinMaxGradient.set_mode(/* … */);
        return Result();

    B2:
        Mysekai.MysekaiGateInvitationPostView.GetUnitIdleParticleColor(/* … */);
        TailCall(UnityEngine.ParticleSystem.MinMaxGradient..ctor);
    }

    private Gradient GetShuffleIdleParticleGradient()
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

    B2:
        if (x0 != 0) goto B44;
        UnresolvedCall();
        CallConstructor<UnityEngine.Gradient>(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B7:
        if (w8 == 0) goto B34;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CallConstructor<UnityEngine.GradientColorKey>(/* … */);
        if (x21 == 0) goto B31;
        if (w8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<UnityEngine.GradientAlphaKey>(/* … */);
        if (x22 == 0) goto B31;
        if (w8 == 0) goto B47;
        if (x20 == 0) goto B31;
        UnityEngine.Gradient.SetKeys(/* … */);
        goto B43;

    B20:
        if (x8 == 0) goto B31;
        UnresolvedCall();
        if (x8 == 0) goto B31;
        UnresolvedCall();
        if (x8 == 0) goto B31;
        if (x21 == 0) goto B36;
        if (x22 == 0) goto B39;

    B26:
        // cmp x10, w9, sxtw
        if (ArmCondition.GE) goto B40;
        if (x8 == 0) goto B31;
        CallConstructor<UnityEngine.GradientColorKey>(/* … */);
        // cmp x25, x8
        if (ArmCondition.HS) goto B47;
        CallConstructor<UnityEngine.GradientAlphaKey>(/* … */);
        // cmp x25, x8
        if (ArmCondition.HS) goto B47;
        if (x8 != 0) goto B26;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B36:
        // cmp w9, #1
        if (ArmCondition.LT) goto B40;
        if (x8 == 0) goto B31;
        CallConstructor<UnityEngine.GradientColorKey>(/* … */);
        UnresolvedCall();

    B39:
        // cmp w9, #1
        if (ArmCondition.GE) goto B45;

    B40:
        if (x0 == 0) goto B31;
        UnityEngine.Gradient.SetKeys(/* … */);
        if (x0 == 0) goto B31;
        UnityEngine.Gradient.set_mode(/* … */);

    B43:

    B44:
        return Result();

    B45:
        if (x8 == 0) goto B31;
        CallConstructor<UnityEngine.GradientColorKey>(/* … */);
        if (w8 != 0) goto B48;

    B47:
        UnresolvedCall();

    B48:
        CallConstructor<UnityEngine.GradientAlphaKey>(/* … */);
        UnresolvedCall();
    }

    private Color GetUnitIdleParticleColor(UnitType unitType)
    {
        // Generated implementations: 1, 36 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B33;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B8:
        if (w8 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B11:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B14:
        // cmp w8, #2
        if (ArmCondition.LS) goto B34;
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B18:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B34;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B21:
        if (w8 == 0) goto B31;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        return Result();

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void PlayIdleAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Animator.CrossFade);

    B4:
        UnresolvedCall();
    }

    private void PlayPostAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Animator.CrossFade);

    B4:
        UnresolvedCall();
    }

    private void PlaySekaiParticle()
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Coffee.UIExtensions.UIParticle.Play);

    B4:
        UnresolvedCall();
    }

    public void Refresh(bool inInvitation)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        TailCall(Sekai.Mysekai.MysekaiGateInvitationPostView.RefreshAnimation);
    }

    public void RefreshAnimation()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B15;
        UnityEngine.Animator.CrossFade(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        TailCall(Coffee.UIExtensions.UIParticle.Play);

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B15;
        UnityEngine.Animator.CrossFade(/* … */);
        if (x0 == 0) goto B15;
        Coffee.UIExtensions.UIParticle.Stop(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        UnresolvedCall();
    }

    public void RefreshAppearance(UnitType unitType, MysekaiGateViewType viewType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        Mysekai.MysekaiGateInvitationPostView.SetupPostImage(/* … */);
        TailCall(Sekai.Mysekai.MysekaiGateInvitationPostView.SetupIdleParticleColor);
    }

    private void Setup()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B36;
        UnresolvedCall();
        CallIndirect(x8);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B14;
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B7:
        if (w8 == 0) goto B34;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        CP.LogUtility.LogError(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B36;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;

    B42:
        if (x21 == 0) goto B36;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        goto B29;

    B44:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        goto B29;

    B23:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        goto B29;

    B25:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);

    B29:
        UnresolvedCall();

    B46:
        // cmp w23, w8
        if (ArmCondition.LT) goto B42;

    B31:
        return;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B36:
        UnresolvedCall();
    }

    public void Setup(UnitType unitType, MysekaiGateViewType viewType, bool inInvitation)
    {
        Mysekai.MysekaiGateInvitationPostView.Setup(/* … */);
        Mysekai.MysekaiGateInvitationPostView.SetupPostImage(/* … */);
        TailCall(Sekai.Mysekai.MysekaiGateInvitationPostView.SetupIdleParticleColor);
    }

    public void SetupAnimation()
    {
        TailCall(Sekai.Mysekai.MysekaiGateInvitationPostView.RefreshAnimation);
    }

    private void SetupIdleParticleColor(UnitType unitType, MysekaiGateViewType viewType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B32:
        // cmp w20, #1
        if (ArmCondition.NE) goto B34;
        Mysekai.MysekaiGateInvitationPostView.GetShuffleIdleParticleGradient(/* … */);
        CallConstructor<UnityEngine.ParticleSystem.MinMaxGradient>(/* … */);
        UnityEngine.ParticleSystem.MinMaxGradient.set_mode(/* … */);
        goto B35;

    B34:
        Mysekai.MysekaiGateInvitationPostView.GetUnitIdleParticleColor(/* … */);
        CallConstructor<UnityEngine.ParticleSystem.MinMaxGradient>(/* … */);

    B35:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        _ = UnityEngine.ParticleSystem.main;
        UnityEngine.ParticleSystem.MainModule.set_startColor(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B27;
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupPostImage(UnitType unitType, MysekaiGateViewType viewType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        Mysekai.MysekaiGateUtility.GetPostImageName(/* … */);
        if (x20 == 0) goto B3;
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B3;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B3:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void StopSekaiParticle()
    {
        if (x0 == 0) goto B4;
        Coffee.UIExtensions.UIParticle.Stop(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

}
