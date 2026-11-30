// Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.CellTopView
namespace Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List;

class CellTopView
{
    public CellTopView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B4;
        Mysekai.MysekaiHousingCompetition.SubmissionThumbnailView.Dispose(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.UI.Image.set_sprite);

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

    public void Setup(CellTopViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B18;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B18;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B18;
        UI.CustomTextMesh.SetText(/* … */);
        if (x21 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B9:
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        // cmp w22, w8
        if (ArmCondition.LT) goto B9;

    B11:
        if (x0 == 0) goto B18;
        Mysekai.MysekaiHousingCompetition.BackNumber.List.CellTopViewData.LoadResource<object>(/* … */);
        if (x20 == 0) goto B18;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B18;
        Mysekai.MysekaiHousingCompetition.BackNumber.List.CellTopViewData.LoadResource<object>(/* … */);
        if (x20 == 0) goto B18;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        Mysekai.MysekaiHousingCompetition.SubmissionThumbnailView.SetupAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B18:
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
