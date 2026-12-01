// Sekai.Mysekai.HarvestObjectPresenter
namespace Sekai.Mysekai;

class HarvestObjectPresenter
{
    public HarvestObjectPresenter()
    {
        TailCall(System.Object..ctor);
    }

    private UniTask CreateDropItem(IReadOnlyList<UserMysekaiSiteHarvestResourceDrop> dropItemList)
    {
        // Async MoveNext: 2900 bytes, 193 blocks, 79 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.ClientConfig.Mysekai.get_HarvestDropDelayItemCount x1
        // Async call: Sekai.Mysekai.HarvestObjectModel.RemoveTargetBeforeDropItem x1
        // Async call: Sekai.Mysekai.HarvestObjectPresenter.PlayDropItemSE x1
        // Async call: Sekai.Mysekai.HarvestUtility.CreateDropItem x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 2912 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private HarvestBaseView CreateItem(UserMysekaiSiteHarvestFixture fixtureInfo, Vector3 position, Transform parentTransform)
    {
        // Generated implementations: 1, 48 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterMysekaiSiteHarvestFixtures(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B24;
        System.String.Concat(/* … */);
        System.String.Concat(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B18;

    B9:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B11:
        if (w8 == 0) goto B22;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogError(/* … */);
        goto B19;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B18:
        CP.GameObjectUtility.Instantiate<object>(/* … */);

    B19:
        return Result();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B24:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B13;
        TailCall(UnityEngine.Object.Destroy);

    B13:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B10:
        UnresolvedCall();
    }

    private Vector3 GetCreateHarvestObjectPosition(int siteId, Vector3 fixturePosition, Vector3 sitePosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B37:
        // fcmp s1, s2
        // fcmp s1, s2
        // fcmp s0, s2
        if (ArmCondition.EQ) goto B3;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (w9 != 0) goto B3;
        Mysekai.HarvestUtility.GetNavMeshPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B36;
        if (x0 == 0) goto B46;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B46:
        if (w8 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B21:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B24:
        // cmp w8, #2
        if (ArmCondition.LS) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B27:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B34;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B60;
        if ((w8 & (1UL << 0)) == 0) goto B61;

    B54:
        if (w8 == 0) goto B62;

    B55:
        if ((w8 & (1UL << 0)) == 0) goto B63;

    B56:
        if (w8 == 0) goto B64;

    B57:
        goto B59;

    B3:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B5:
        if (w8 == 0) goto B31;

    B6:
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B7:
        if (w8 == 0) goto B33;

    B58:

    B59:
        CP.LogUtility.LogError(/* … */);

    B9:
        return Result();

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B58;

    B33:
        UnresolvedCall();
        goto B58;

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B54;

    B61:
        UnresolvedCall();
        if (w8 != 0) goto B55;

    B62:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B56;

    B63:
        UnresolvedCall();
        if (w8 != 0) goto B57;

    B64:
        UnresolvedCall();
        goto B57;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

    private void HandleResourceDrop()
    {
        if (x0 == 0) goto B5;
        // cmp w8, #9
        if (ArmCondition.HI) goto B6;
        Mysekai.HarvestObjectModel.GetDroppingTargetItems(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B5:
        UnresolvedCall();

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

    public void Hide()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    private bool IsRareHarvestFixture(UserMysekaiSiteHarvestFixture fixtureInfo)
    {
        // Generated implementations: 1, 48 bytes total.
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
        if (x21 == 0) goto B21;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterMysekaiSiteHarvestFixtures(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        // cmp w8, #0
        return Result();

    B6:
        if (x8 == 0) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B21;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();
    }

    public int OnDamage(int damage, int toolLevel, bool isUseBoostStaminaOrEnhanceStamina)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B43;
        // cmp w19, #1
        if (ArmCondition.LT) goto B7;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w9, #0
        if (ArmCondition.LE) goto B32;
        goto B10;

    B7:
        if (w19 != 0) goto B9;
        // cmp w9, #2
        if (ArmCondition.NE) goto B42;

    B9:

    B10:
        UnresolvedCall();
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B28;
        Mysekai.HarvestObjectPresenter.PlayMultiActionDamageEffect(/* … */);
        if (x8 == 0) goto B47;
        if ((w8 & (1UL << 0)) == 0) goto B35;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B34;

    B20:
        UnresolvedCall();
        if (x0 == 0) goto B29;
        Mysekai.HarvestObjectPresenter.PlaySingleActionDamageEffect(/* … */);
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOPunchPosition(/* … */);
        Mysekai.HarvestObjectPresenter.HandleResourceDrop(/* … */);
        if (x0 == 0) goto B50;
        CallIndirect(x9);
        if (x20 == 0) goto B46;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        Mysekai.ObjectCollisionManager.AddRemoveTarget(/* … */);
        goto B41;

    B28:
        Mysekai.HarvestObjectPresenter.PlayMultiActionDamageEffect(/* … */);
        Mysekai.HarvestObjectPresenter.HandleResourceDrop(/* … */);
        goto B41;

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Debug.LogError(/* … */);
        goto B41;

    B32:
        goto B10;

    B42:
        goto B10;

    B33:

    B34:
        CallIndirect(x8);

    B35:
        Mysekai.HarvestObjectPresenter.HandleResourceDrop(/* … */);
        if (x0 == 0) goto B48;
        CallIndirect(x9);
        if (x20 == 0) goto B45;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        Mysekai.ObjectCollisionManager.AddRemoveTarget(/* … */);

    B41:
        return Result();

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        goto B72;

    B45:
        UnresolvedCall();
        goto B72;

    B46:
        UnresolvedCall();
        goto B72;

    B47:
        UnresolvedCall();
        goto B72;

    B48:
        UnresolvedCall();
        goto B72;

    B49:
        UnresolvedCall();
        goto B72;

    B50:
        UnresolvedCall();
        goto B72;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;

    B66:
        // cmp w1, #1
        if (ArmCondition.NE) goto B73;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B71:
        UnresolvedCall();
        UnresolvedCall();

    B72:
        UnresolvedCall();

    B73:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnPlayerActionStart(float animationSpeed = 1)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void PlayDamageEffectForIndefinite(int effectId, bool isUseBoostStaminaOrEnhanceStamina, bool isLastAttack = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.HarvestObjectPresenter.PlaySingleActionDamageEffect);

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.HarvestObjectPresenter.PlayMultiActionDamageEffect);

    B6:
        return;
    }

    private void PlayDropItemSE(IReadOnlyList<UserMysekaiSiteHarvestResourceDrop> dropItemList)
    {
        // Generated implementations: 1, 32 bytes total.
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
        if (x8 == 0) goto B19;
        // cmp w8, #9
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B6:
        if (w8 == 0) goto B9;
        if (x20 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x20 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w9, #2
        if (ArmCondition.LO) goto B17;
        if (w8 == 0) goto B16;
        // cmp w8, #3
        if (ArmCondition.NE) goto B20;

    B16:
        return;

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        SoundManager.PlaySEOneShot(/* … */);
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void PlayMultiActionDamageEffect(int effectId, bool isUseBoostStaminaOrEnhanceStamina, bool isLastAttack = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B28;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (w23 != 0) goto B11;

    B8:
        if (x9 != 0) goto B18;
        goto B21;

    B10:
        CallIndirect(x8);
        if (w23 == 0) goto B8;

    B11:
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if (x9 == 0) goto B21;

    B18:

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B30;

    B22:
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOPunchPosition(/* … */);
        if (w20 == 0) goto B28;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B32;

    B28:
        return;

    B29:
        CallIndirect(x8);
        if (x0 != 0) goto B22;

    B30:
        UnresolvedCall();

    B31:

    B32:
        TailJumpIndirect(x2);
    }

    private void PlaySingleActionDamageEffect(bool isUseBoostStaminaOrEnhanceStamina)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (w20 != 0) goto B12;

    B8:
        if (x9 != 0) goto B19;
        goto B22;

    B10:
        return;

    B11:
        CallIndirect(x8);
        if (w20 == 0) goto B8;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if (x9 == 0) goto B22;

    B19:

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B23:
        TailJumpIndirect(x2);
    }

    public void PostStartAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B8;
        if (x9 == 0) goto B19;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B5;

    B19:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
        if (x0 == 0) goto B15;
        if (x9 == 0) goto B21;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B11;

    B21:
        UnresolvedCall();
        goto B23;

    B22:
        TailJumpIndirect(x2);

    B15:
        return;

    B16:

    B23:
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    public void SetPosition(Vector3 position)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.set_position);

    B3:
        UnresolvedCall();
    }

    public void SetRotation(Quaternion rotation)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.set_rotation);

    B3:
        UnresolvedCall();
    }

    public void Setup(UserMysekaiSiteHarvestFixture mysekaiSiteHarvestFixture, MasterMysekaiSiteHarvestFixture masterMysekaiSiteHarvestFixture, int siteId, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B22;
        if (x21 == 0) goto B22;
        _ = UnityEngine.Transform.position;
        Mysekai.HarvestObjectPresenter.GetCreateHarvestObjectPosition(/* … */);
        Mysekai.HarvestObjectPresenter.CreateItem(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B19;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B8:
        Mysekai.HarvestObjectPresenter.IsRareHarvestFixture(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUniqueID>(/* … */);
        if (x23 == 0) goto B22;
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        // cmp w26, #0
        // ccmp w28, #2, #4, eq
        UnresolvedCall();
        Mysekai.HarvestObjectModel.SynchronizedTargetBeforeDropItems(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B22;
        // cmp w8, #2
        if (ArmCondition.LO) goto B20;
        if (ArmCondition.NE) goto B19;
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x19 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        TailCall(Sekai.Mysekai.ObjectCollisionManager.AddRemoveTarget);

    B19:
        return;

    B20:
        if (x0 == 0) goto B22;
        TailJumpIndirect(x6);

    B22:
        UnresolvedCall();
    }

    public void Show()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    public void SynchronizedTargetBeforeDropItems()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.HarvestObjectModel.SynchronizedTargetBeforeDropItems);

    B5:
        UnresolvedCall();
    }

    public HarvestObjectModel get_HarvestObjectModel()
    {
        return Result();
    }

    public bool get_IsViewDestroyed()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.op_Equality);
    }

    public MysekaiSiteHarvestFixtureType get_MysekaiSiteHarvestFixtureType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Vector3 get_Position()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.get_position);

    B3:
        UnresolvedCall();
    }

    public Quaternion get_Rotation()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.get_rotation);

    B3:
        UnresolvedCall();
    }

    private void set_HarvestObjectModel(HarvestObjectModel value)
    {
        TailCall(Unresolved);
    }

}
