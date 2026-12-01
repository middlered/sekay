// Sekai.BondsCharacterSelectCell
namespace Sekai;

class BondsCharacterSelectCell
{
    public BondsCharacterSelectCell()
    {
        TailCall(Sekai.CharacterSelectCellBase..ctor);
    }

    public override void Setup(MasterGameCharacter master, int index)
    {
        CharacterSelectCellBase.SetupCharacterInfo(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    public void ShowMainCharacterCell()
    {
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    public void ShowPartnerCharacterCell(int partnerCharacterId)
    {
        if (x8 == 0) goto B27;
        // cmp w0, w1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B23;
        goto B27;

    B8:
        BondsUtility.FindMasterBondPair(/* … */);
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        BondsUtility.GetUserBond(/* … */);
        if (x8 == 0) goto B25;
        if (x0 != 0) goto B26;
        goto B27;

    B18:
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;

    B23:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        TailCall(UnityEngine.GameObject.SetActive);

    B25:
        if (x0 == 0) goto B27;

    B26:
        TailCall(Sekai.BondsExpGauge.Setup);

    B27:
        UnresolvedCall();
    }

    public bool get_IsClickable()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B5:
        UnresolvedCall();
    }

    public bool get_IsEnable()
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.GameObject.activeSelf;
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IsSelected()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public bool get_IsShowStatus()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public void set_IsClickable(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void set_IsEnable(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void set_IsSelected(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void set_IsShowStatus(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

}
