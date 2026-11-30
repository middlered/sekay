// Sekai.CharacterArchive.CharacterArchiveAreaTalkCell
namespace Sekai.CharacterArchive;

class CharacterArchiveAreaTalkCell
{
    public CharacterArchiveAreaTalkCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClick()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void Setup(CharacterArchiveAreaTalkCell.ViewData viewData)
    {
        // Generated implementations: 2, 1588 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B39;
        CallIndirect(x9);
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B39;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetActionSetName(/* … */);
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        AssetBundleNames.GetCharacterArchiveBGAreaSmallAssetBundleName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B39;
        AssetManager.LoadAssetBundleAsync(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B39;
        AssetManager.LoadAssetBundleAsync(/* … */);
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        // cmp w21, #5
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w22, w0
        if (ArmCondition.EQ) goto B20;
        if (x0 == 0) goto B39;
        // cmp w21, #5
        UnityEngine.GameObject.SetActive(/* … */);

    B20:
        if (x8 == 0) goto B39;

    B22:
        if (x8 == 0) goto B39;
        // cmp x27, x9
        if (ArmCondition.GE) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B39;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x24 == 0) goto B39;
        _ = MasterGameCharacter.SupportUnitType;
        _ = MasterCharacter2D.UnitType;
        if (x22 == 0) goto B39;
        UIPartsCharacterIcon.Setup(/* … */);
        // cmp x27, #6
        if (ArmCondition.EQ) goto B31;
        if (x8 != 0) goto B22;
        goto B39;

    B31:
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B39;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B39;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        // cmp w8, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B38:
        return;

    B39:
        UnresolvedCall();
    }

    public CustomBookButton get_Button()
    {
        return Result();
    }

    public bool get_LoadFinished()
    {
        return Result();
    }

    private void set_LoadFinished(bool value)
    {
        return;
    }

}
