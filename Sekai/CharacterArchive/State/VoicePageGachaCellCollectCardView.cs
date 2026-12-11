// Sekai.CharacterArchive.State.VoicePageGachaCellCollectCardView
namespace Sekai.CharacterArchive.State;

class VoicePageGachaCellCollectCardView
{
    public VoicePageGachaCellCollectCardView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Sekai.CharacterArchive.State.IVoicePageGachaCellView.Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.State.IVoicePageGachaCellView.SetViewData(VoicePageGachaCellViewData viewData)
    {
        // Generated implementations: 2, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CardUtility.CreateCardThumbnailUserResource(/* … */);
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        if (x0 == 0) goto B25;
        _ = MasterCard.IsOnlyAfterTraining;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B25;
        CallIndirect(x9);
        if (x0 == 0) goto B25;
        UIPartsCardThumbnail.SetMemorialEffect(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UIPartsCardInfoView.SetActiveAttribute(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UIPartsCardInfoView.SetActiveCostume(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UIPartsCardInfoView.SetActiveFrame(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UIPartsCardInfoView.SetActiveRarity(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UIPartsCardInfoView.SetActiveMasterLv(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UIPartsCardInfoView.SetActiveParamText(/* … */);
        if (x0 == 0) goto B25;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B25;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        // cmp w8, #1
        TailCall(UnityEngine.GameObject.SetActive);

    B25:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.State.IVoicePageGachaCellView.Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private bool Sekai.CharacterArchive.State.IVoicePageGachaCellView.get_IsFinishedLoad()
    {
        return Result();
    }

}
