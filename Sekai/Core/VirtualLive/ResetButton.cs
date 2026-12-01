// Sekai.Core.VirtualLive.ResetButton
namespace Sekai.Core.VirtualLive;

class ResetButton
{
    public ResetButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeLockOnMode(ResetButton.LockOnMode mode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B15;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B9;
        if (w20 != 0) goto B21;
        if (x0 == 0) goto B22;
        UI.CustomImage.set_Alpha(/* … */);
        if (x19 == 0) goto B22;
        UI.CustomImage.set_Alpha(/* … */);
        if (x20 == 0) goto B22;
        TailCall(Sekai.UI.CustomImage.set_Alpha);

    B9:
        if (x0 == 0) goto B22;
        UI.CustomImage.set_Alpha(/* … */);
        if (x20 == 0) goto B22;
        UI.CustomImage.set_Alpha(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x19 == 0) goto B22;
        TailCall(Sekai.UI.CustomImage.set_Alpha);

    B15:
        if (x0 == 0) goto B22;
        UI.CustomImage.set_Alpha(/* … */);
        if (x20 == 0) goto B22;
        UI.CustomImage.set_Alpha(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x19 == 0) goto B22;
        TailCall(Sekai.UI.CustomImage.set_Alpha);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    private void OnChangeLockOnTarget(LockOnModule.ChangeTargetType changeType, int characterId, UnitType unitType)
    {
        Core.VirtualLive.ResetButton.UpdateCharacterIcon(/* … */);
        TailCall(Sekai.Core.VirtualLive.ResetButton.ChangeLockOnMode);
    }

    private void OnClickLockOnCancel()
    {
        CP.SystemUtility.SafeCallback(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.VirtualLive.LockOnModule.ClearTarget);

    B2:
        UnresolvedCall();
    }

    private void OnClickReset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback(/* … */);
        if (x8 == 0) goto B10;
        if (x19 == 0) goto B10;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B9:
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
    }

    private void OnEndLockOn()
    {
        TailCall(Sekai.Core.VirtualLive.ResetButton.SwitchDefaultMode);
    }

    private void OnForceLockOnCenter()
    {
        TailCall(Sekai.Core.VirtualLive.ResetButton.ChangeLockOnMode);
    }

    private void OnLockOnTargetCameraIn()
    {
        TailCall(Sekai.Core.VirtualLive.ResetButton.ChangeLockOnMode);
    }

    private void OnLockOnTargetCameraOut()
    {
        TailCall(Sekai.Core.VirtualLive.ResetButton.ChangeLockOnMode);
    }

    private void OnLockOnTargetReSpawn(int characterId, UnitType unitType)
    {
        Core.VirtualLive.ResetButton.UpdateCharacterIcon(/* … */);
        TailCall(Sekai.Core.VirtualLive.ResetButton.ChangeLockOnMode);
    }

    private void OnLockOnTargetUnSpawn()
    {
        TailCall(Sekai.Core.VirtualLive.ResetButton.ChangeLockOnMode);
    }

    private void OnStartLockOn()
    {
        TailCall(Sekai.Core.VirtualLive.ResetButton.SwitchLockOnMode);
    }

    public void Setup(ResetButton.SetupDescription desc)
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

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B52;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B52;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B52;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B52;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x21 == 0) goto B52;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B12;
        // cmp x9, x1
        if (ArmCondition.NE) goto B50;
        // cmp x9, x1
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        if (x21 != 0) goto B13;
        goto B52;

    B12:
        UnresolvedCall();
        if (x21 == 0) goto B52;

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B18;
        // cmp x9, x1
        if (ArmCondition.NE) goto B50;
        // cmp x9, x1
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        if (x21 != 0) goto B19;
        goto B52;

    B18:
        UnresolvedCall();
        if (x21 == 0) goto B52;

    B19:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B24;
        // cmp x9, x1
        if (ArmCondition.NE) goto B50;
        // cmp x9, x1
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        if (x21 != 0) goto B25;
        goto B52;

    B24:
        UnresolvedCall();
        if (x21 == 0) goto B52;

    B25:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B55;
        UnresolvedCall();
        if (x0 == 0) goto B55;
        UnresolvedCall();
        if (x21 != 0) goto B31;
        goto B52;

    B30:
        UnresolvedCall();
        if (x21 == 0) goto B52;

    B31:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B36;
        UnresolvedCall();
        if (x0 == 0) goto B55;
        UnresolvedCall();
        if (x0 == 0) goto B55;
        UnresolvedCall();
        if (x21 != 0) goto B37;
        goto B52;

    B36:
        UnresolvedCall();
        if (x21 == 0) goto B52;

    B37:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B42;
        // cmp x9, x1
        if (ArmCondition.NE) goto B50;
        // cmp x9, x1
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        if (x21 != 0) goto B43;
        goto B52;

    B42:
        UnresolvedCall();
        if (x21 == 0) goto B52;

    B43:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B51;
        // cmp x9, x1
        if (ArmCondition.NE) goto B50;
        // cmp x9, x1
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        if (x20 == 0) goto B52;

    B47:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B53;
        // cmp x9, x1
        if (ArmCondition.NE) goto B50;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B54;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        if (x20 != 0) goto B47;

    B52:
        UnresolvedCall();

    B53:

    B54:
        TailCall(Unresolved);

    B55:
        UnresolvedCall();
    }

    public void SwitchDefaultMode()
    {
        Core.VirtualLive.ResetButton.ChangeLockOnMode(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void SwitchLockOnMode(ResetButton.LockOnMode mode = (ResetButton.LockOnMode)0)
    {
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.Core.VirtualLive.ResetButton.ChangeLockOnMode);

    B6:
        UnresolvedCall();
    }

    public void UpdateCharacterIcon(ResetButton.LockOnInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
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

    B28:
        // cmp x21, #7
        if (ArmCondition.NE) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x21 == 0) goto B21;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        if (x0 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        if (x22 == 0) goto B21;
        _ = Character2DModel.CharacterIconAssetBundleName;
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        AssetBundleNames.GetUIPartsCharacterIconAssetBundleName(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B14:
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B33;
        if (x8 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        goto B23;

    B18:
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CharacterUtility.IsMiku(/* … */);
        if (w0 == 0) goto B22;
        UnresolvedCall();
        System.String.Format(/* … */);
        CharacterUtility.GetMikuCharacterIconSuffix(/* … */);
        System.String.Concat(/* … */);
        if (x20 != 0) goto B24;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        System.String.Format(/* … */);
        if (x20 == 0) goto B21;

    B24:
        AtlasImage.set_SpriteName(/* … */);
        return;

    B33:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnityEngine.Debug.LogError(/* … */);
        return;
    }

}
