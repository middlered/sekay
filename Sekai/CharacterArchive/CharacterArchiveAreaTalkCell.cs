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
        if (x21 == 0) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B95;
        CallIndirect(x9);
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B95;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B95;
        if (x8 == 0) goto B95;
        if (w8 != 0) goto B87;
        UnresolvedCall();

    B87:
        AssetBundleNames.GetActionSetName(/* … */);
        if (x8 == 0) goto B95;
        if (x8 == 0) goto B95;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        AssetBundleNames.GetCharacterArchiveBGAreaSmallAssetBundleName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B95;
        AssetManager.LoadAssetBundleAsync(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B95;
        AssetManager.LoadAssetBundleAsync(/* … */);
        if (x8 == 0) goto B95;
        if (x8 == 0) goto B95;
        if (x0 == 0) goto B95;
        // cmp w21, #6
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w22, w0
        if (ArmCondition.EQ) goto B20;
        if (x0 == 0) goto B95;
        // cmp w21, #6
        UnityEngine.GameObject.SetActive(/* … */);

    B20:
        if (x8 == 0) goto B95;

    B22:
        if (x8 == 0) goto B95;
        // cmp x27, #5
        if (ArmCondition.HI) goto B31;
        // cmp x27, x9
        if (ArmCondition.GE) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B95;
        if (x0 == 0) goto B95;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x23 == 0) goto B95;
        _ = MasterGameCharacter.SupportUnitType;
        _ = MasterCharacter2D.UnitType;
        if (x22 == 0) goto B95;
        UIPartsCharacterIcon.Setup(/* … */);
        if (x8 != 0) goto B22;

    B95:
        UnresolvedCall();

    B31:
        if (x8 == 0) goto B95;
        if (x0 == 0) goto B95;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B95;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B95;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B95;
        if (x0 == 0) goto B95;
        // cmp w8, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B38:
        return;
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
