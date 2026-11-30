// Sekai.Mysekai.MysekaiGateInvitationSelectionCell
namespace Sekai.Mysekai;

class MysekaiGateInvitationSelectionCell
{
    public MysekaiGateInvitationSelectionCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void RefreshButton()
    {
        if (x8 == 0) goto B10;
        if (w9 == 0) goto B4;
        if (x0 != 0) goto B5;
        goto B10;

    B4:
        // cmp w8, #0
        if (x0 == 0) goto B10;

    B5:
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x8 == 0) goto B10;
        if (w9 == 0) goto B9;
        if (x0 == 0) goto B10;

    B8:
        TailCall(UnityEngine.Behaviour.set_enabled);

    B9:
        // cmp w8, #0
        if (x0 != 0) goto B8;

    B10:
        UnresolvedCall();
    }

    private void RefreshSelected()
    {
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UI.CustomImage.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void RefreshSelected(int selectedGameCharacterUnitId)
    {
        if (x8 == 0) goto B8;
        // cmp w9, w1
        if (x20 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B4:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UI.CustomImage.SetActive(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B4;

    B7:
        Mysekai.MysekaiGateInvitationSelectionCell.SetupHighlight(/* … */);
        TailCall(Sekai.Mysekai.MysekaiGateInvitationSelectionCell.RefreshButton);

    B8:
        UnresolvedCall();
    }

    public void Setup(MysekaiGateInvitationSelectionCell.ViewData viewData)
    {
        UnresolvedCall();
        if (x22 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UI.CustomImage.SetActive(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B3;

    B6:
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        UIPartsBalloon.set_Enable(/* … */);
        Mysekai.MysekaiGateInvitationSelectionCell.SetupCharacterInfo(/* … */);
        Mysekai.MysekaiGateInvitationSelectionCell.SetupHighlight(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        Mysekai.MysekaiGateInvitationSelectionCell.RefreshButton(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B11:
        UnresolvedCall();
    }

    private void SetupButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiGateInvitationSelectionCell.RefreshButton(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private void SetupCharacterInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B5;
        UI.UITextureLoader.Load(/* … */);
        Mysekai.MysekaiGateInvitationSelectionCell.SetupCharacterNameImage(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void SetupCharacterNameImage(int gameCharacterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CharacterUtility.GetMasterCharacterId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetCharacterLabelHorizontalAssetBundleName(/* … */);
        AssetBundleNames.GetCharacterHorizontalLabelFileNameByCharacterId(/* … */);
        if (x20 == 0) goto B11;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x21 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B8:
        if (x19 == 0) goto B11;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        CallIndirect(x9);
        // cmp w22, w8
        if (ArmCondition.LT) goto B8;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void SetupHighlight()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        CharacterUtility.GetCharacterUnitColor(/* … */);
        if (x0 == 0) goto B14;
        UI.GraphicButtonTapEffect.SetEffectColor(/* … */);
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x8 == 0) goto B14;
        if (w9 != 0) goto B11;
        if (w8 != 0) goto B11;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:

    B11:
        if (x0 == 0) goto B13;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B13:
        DG.Tweening.ShortcutExtensions46.DOColor(/* … */);
        TailCall(Unresolved);

    B14:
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

}
