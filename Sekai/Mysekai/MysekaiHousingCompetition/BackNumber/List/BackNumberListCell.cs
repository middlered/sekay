// Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListCell
namespace Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List;

class BackNumberListCell
{
    public BackNumberListCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Dispose()
    {
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        Mysekai.MysekaiHousingCompetition.SubmissionThumbnailView.Dispose(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.MysekaiHousingCompetition.BackNumber.List.CellSubmittedInfoView.Dispose(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.CellFadeAnimation.Dispose);

    B7:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListCell.Dispose);
    }

    public UniTask PlayInAnimationAsync(float delay)
    {
        // Async MoveNext: 1004 bytes, 63 blocks, 28 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.CellFadeAnimation.PlayInAsync x1
        // Generated implementations: 2, 1016 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayOutAnimationAsync(float delay)
    {
        // Async MoveNext: 1004 bytes, 63 blocks, 28 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.CellFadeAnimation.PlayOutAsync x1
        // Generated implementations: 2, 1016 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(CellViewData viewData, Action<long> onProfileButtonClicked, Action<SubmitId> onEntryButtonClicked)
    {
        UnresolvedCall();
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x22 == 0) goto B15;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (x0 == 0) goto B15;
        Mysekai.MysekaiHousingCompetition.BackNumber.List.CellTopView.Setup(/* … */);
        if (x0 != 0) goto B12;
        goto B15;

    B10:
        if (x0 == 0) goto B15;
        Mysekai.MysekaiHousingCompetition.BackNumber.List.CellSubmittedInfoView.Setup(/* … */);
        if (x0 == 0) goto B15;

    B12:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.CellFadeAnimation.Initialize);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

}
