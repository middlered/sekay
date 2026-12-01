// Sekai.EventExchangeCell
namespace Sekai;

class EventExchangeCell
{
    public EventExchangeCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void Setup(EventExchangeCell.ViewData data)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B172;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;
        goto B30;

    B7:
        if (x0 == 0) goto B172;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B150;
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B172;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsIconInfoView.ViewData>(/* … */);
        if (x21 == 0) goto B172;
        UnresolvedCall();
        if (x0 == 0) goto B172;
        UI.UIPartsIconInfoView.Setup(/* … */);

    B150:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B172;
        if (x0 == 0) goto B172;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B114;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B114;
        if (x8 == 0) goto B172;
        if (w9 == 0) goto B131;
        if (w9 == 0) goto B162;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B65;
        goto B69;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B26:
        if (x0 == 0) goto B172;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B155;
        UnresolvedCall();

    B155:
        UnityEngine.Object.Destroy(/* … */);

    B30:
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B172;
        if (x0 == 0) goto B172;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x8 == 0) goto B172;
        EventUtility.GetEventIconAssetPath(/* … */);
        if (x0 == 0) goto B172;
        _ = UnityEngine.Component.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B172;
        UIPartsThumbnail.Stretch(/* … */);
        if (w8 != 0) goto B157;
        UnresolvedCall();

    B157:
        WordingManager.Get(/* … */);
        if (x0 == 0) goto B172;
        CallIndirect(x9);
        if (w8 == 0) goto B49;
        if (x0 == 0) goto B172;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B172;
        UI.UIPartsIconInfoView.Hide(/* … */);
        // cmn w8, #1
        if (ArmCondition.EQ) goto B61;
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B172;
        CallIndirect(x9);
        if (w8 != 0) goto B160;
        goto B55;

    B49:
        if (x0 == 0) goto B172;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B172;
        UI.UIPartsIconInfoView.Show(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsIconInfoView.ViewData>(/* … */);
        if (x20 == 0) goto B172;
        UnresolvedCall();
        if (x0 == 0) goto B172;
        UI.UIPartsIconInfoView.Setup(/* … */);
        if (w8 != 0) goto B160;

    B55:
        UnresolvedCall();

    B160:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B172;
        CallIndirect(x9);
        if (x0 == 0) goto B172;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B171;

    B61:
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B160;
        goto B55;

    B162:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B69;

    B65:
        if (x0 == 0) goto B172;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B165;
        UnresolvedCall();

    B165:
        UnityEngine.Object.Destroy(/* … */);

    B69:
        if (x27 == 0) goto B172;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B172;
        _ = UnityEngine.Component.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B172;
        UIPartsThumbnail.Stretch(/* … */);
        if (x21 == 0) goto B172;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B82;
        if (x0 == 0) goto B172;
        // cmp w11, w10
        if (ArmCondition.LO) goto B172;
        // cmp x9, x8
        if (ArmCondition.NE) goto B172;
        UIPartsCardThumbnail.set_Interactable(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B172;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B92;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B172;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B92;
        _ = MasterGameCharacter.FullName;
        goto B91;

    B82:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B169;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B172;
        MasterDataManager.GetMasterMaterial(/* … */);
        if (x0 == 0) goto B172;
        goto B92;

    B169:
        if (x0 == 0) goto B172;
        // cmp w11, w10
        if (ArmCondition.LO) goto B172;
        // cmp x9, x8
        if (ArmCondition.NE) goto B172;
        UIPartsItemThumbnail.set_Interactable(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);

    B91:

    B92:
        if (x0 == 0) goto B172;
        CallIndirect(x9);
        if (x8 == 0) goto B172;
        if (w8 == 0) goto B104;
        if (w8 == 0) goto B109;
        if (x0 == 0) goto B172;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B172;
        UI.UIPartsIconInfoView.Hide(/* … */);
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B172;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B172;
        CallIndirect(x9);
        goto B113;

    B104:
        if (x0 == 0) goto B172;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B172;
        UI.UIPartsIconInfoView.Hide(/* … */);
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B113;

    B109:
        if (x0 == 0) goto B172;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B172;
        UI.UIPartsIconInfoView.Show(/* … */);

    B113:
        UnresolvedCall();

    B114:
        if (x8 == 0) goto B171;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B125;
        if (x0 == 0) goto B126;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x8 == 0) goto B127;
        EventUtility.GetIconTextureLoader(/* … */);
        if (x8 == 0) goto B128;
        if (x8 == 0) goto B129;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B130;
        CallIndirect(x9);

    B171:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B125:
        UnresolvedCall();
        goto B146;

    B126:
        UnresolvedCall();
        goto B146;

    B127:
        UnresolvedCall();
        goto B146;

    B128:
        UnresolvedCall();
        goto B146;

    B129:
        UnresolvedCall();
        goto B146;

    B130:
        UnresolvedCall();
        goto B146;

    B131:
        UnresolvedCall();
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;

    B139:
        // cmp w1, #1
        if (ArmCondition.NE) goto B147;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B145;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B143;
        UnresolvedCall();

    B143:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B172;
        CallIndirect(x9);
        goto B171;

    B172:
        UnresolvedCall();

    B145:
        UnresolvedCall();
        UnresolvedCall();

    B146:
        UnresolvedCall();

    B147:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SoldOut(bool isSoldOut)
    {
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w19 == 0) goto B5;
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.UIPartsIconInfoView.Show);

    B5:
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.UIPartsIconInfoView.Hide);

    B7:
        UnresolvedCall();
    }

    public string get_CachedResourceType()
    {
        return Result();
    }

    public EventExchangeCell.ViewData get_Data()
    {
        return Result();
    }

    public Action<EventExchangeCell> get_OnClick()
    {
        return Result();
    }

    private void set_CachedResourceType(string value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClick(Action<EventExchangeCell> value)
    {
        TailCall(Unresolved);
    }

}
