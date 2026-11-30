// Sekai.DanceFormationCharacterIcon
namespace Sekai;

class DanceFormationCharacterIcon
{
    public DanceFormationCharacterIcon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClickIcon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    private void OnValidate()
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public void Setup(int characterId, int formationNumber, Action<DanceFormationCharacterIcon> onClick)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x23 == 0) goto B11;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        UIPartsCharacterIcon.set_CharacterId(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B11:
        UnresolvedCall();
    }

    public int get_CardId()
    {
        return Result();
    }

    public UIPartsCharacterIcon get_CharacterIcon()
    {
        return Result();
    }

    public int get_FormationNumber()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

    public Action<DanceFormationCharacterIcon> get_OnClick()
    {
        return Result();
    }

    public bool get_VisibleFormationNumber()
    {
        return Result();
    }

    public bool get_VisibleFrame()
    {
        return Result();
    }

    public void set_CardId(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B19;
        UIPartsCharacterIcon.set_CharacterId(/* … */);
        goto B15;

    B9:
        if (x0 == 0) goto B18;
        TailCall(Sekai.UIPartsCharacterIcon.set_CharacterId);

    B11:
        if (x0 == 0) goto B20;
        UIPartsCharacterIcon.set_CharacterId(/* … */);
        goto B15;

    B13:
        if (x0 == 0) goto B21;
        UIPartsCharacterIcon.set_CharacterId(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
        goto B36;

    B17:
        UnresolvedCall();
        goto B36;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        goto B36;

    B20:
        UnresolvedCall();
        goto B36;

    B21:
        UnresolvedCall();
        goto B36;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        TailCall(CP.LogUtility.LogException);

    B35:
        UnresolvedCall();
        UnresolvedCall();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void set_FormationNumber(int value)
    {
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

    public void set_IsSelected(bool value)
    {
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    public void set_OnClick(Action<DanceFormationCharacterIcon> value)
    {
        TailCall(Unresolved);
    }

    public void set_VisibleFormationNumber(bool value)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void set_VisibleFrame(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

}
