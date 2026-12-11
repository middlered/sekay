// Sekai.CharacterArchive.State.CharacterArchiveVoicePageCardMemorialCell
namespace Sekai.CharacterArchive.State;

class CharacterArchiveVoicePageCardMemorialCell
{
    public CharacterArchiveVoicePageCardMemorialCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ClearViewData()
    {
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

    public void Initialize()
    {
        return;
    }

    public void SetViewData(CardMemorialVoicePageCellViewData viewData)
    {
        UnresolvedCall();
        TailCall(Sekai.CharacterArchive.State.CharacterArchiveVoicePageCardMemorialCell.SetupView);
    }

    private void SetupView()
    {
        // Generated implementations: 2, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B38;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CardUtility.CreateCardThumbnailUserResource(/* … */);
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B38;
        CallIndirect(x9);
        if (x0 == 0) goto B38;
        UIPartsCardThumbnail.SetMemorialEffect(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        UIPartsCardInfoView.SetActiveAttribute(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        UIPartsCardInfoView.SetActiveCostume(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        UIPartsCardInfoView.SetActiveFrame(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        UIPartsCardInfoView.SetActiveRarity(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        UIPartsCardInfoView.SetActiveMasterLv(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        UIPartsCardInfoView.SetActiveParamText(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 == 0) goto B31;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;

    B26:
        if (w8 == 0) goto B36;

    B27:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B37;

    B28:
        if (x0 == 0) goto B38;
        _ = CharacterArchive.Voice.CardMemorial.CardMemorialVoicePageCellViewData.IsMemorialized;
        if (x19 == 0) goto B38;
        TailCall(UnityEngine.GameObject.SetActive);

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B32:
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        _ = CharacterArchive.Voice.CardMemorial.CardMemorialVoicePageCellViewData.IsLocked;
        if (x20 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B27;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B28;

    B37:
        return;

    B38:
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

    public CustomBookButton get_Button()
    {
        return Result();
    }

    public bool get_IsFinishedLoad()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public CardMemorialVoicePageCellViewData get_ViewData()
    {
        return Result();
    }

}
