// Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.CellSubmittedInfoView
namespace Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List;

class CellSubmittedInfoView
{
    public CellSubmittedInfoView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ConfigureProfileButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B7;
        return;

    B7:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B8:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B4;
        Mysekai.MysekaiHousingCompetition.SubmissionThumbnailView.Dispose(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B4;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B4:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void InvokeOnEntryButtonClicked()
    {
        if (x8 == 0) goto B3;
        if (x9 == 0) goto B4;
        CallIndirect(x9);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void InvokeOnProfileButtonClicked()
    {
        if (x8 == 0) goto B3;
        if (x9 == 0) goto B4;
        CallIndirect(x9);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void Setup(CellSubmittedInfoViewData viewData, Action<long> onProfileButtonClicked, Action<SubmitId> onEntryButtonClicked)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        Mysekai.MysekaiHousingCompetition.SubmissionThumbnailView.SetupAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        Mysekai.MysekaiHousingCompetition.BackNumber.List.CellSubmittedInfoView.ConfigureProfileButton(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B20;
        Mysekai.MysekaiHousingCompetition.BackNumber.List.CellSubmittedInfoViewData.LoadResource<object>(/* … */);
        if (x20 == 0) goto B20;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B20;
        Mysekai.MysekaiHousingCompetition.BackNumber.List.CellSubmittedInfoViewData.LoadResource<object>(/* … */);
        if (x20 == 0) goto B20;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B20;
        Mysekai.MysekaiHousingCompetition.BackNumber.List.CellSubmittedInfoViewData.LoadResource<object>(/* … */);
        if (x19 == 0) goto B20;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B20:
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
