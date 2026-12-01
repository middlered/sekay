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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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

    private Color GetIdleParticleColor(UnitType unitType)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B7:
        if (w8 == 0) goto B17;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B19:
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

    public void Setup(UnitType unitType, bool inInvitation)
    {
        Mysekai.MysekaiGateInvitationPostView.Setup(/* … */);
        Mysekai.MysekaiGateInvitationPostView.SetupPostImage(/* … */);
        TailCall(Sekai.Mysekai.MysekaiGateInvitationPostView.SetupIdleParticleColor);
    }

    public void SetupAnimation()
    {
        TailCall(Sekai.Mysekai.MysekaiGateInvitationPostView.RefreshAnimation);
    }

    private void SetupIdleParticleColor(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        Mysekai.MysekaiGateInvitationPostView.GetIdleParticleColor(/* … */);
        UnityEngine.ParticleSystem.MinMaxGradient.op_Implicit(/* … */);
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

    private void SetupPostImage(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnitUtility.GetImageRuleName(/* … */);
        System.String.Format(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B7;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B7:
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
