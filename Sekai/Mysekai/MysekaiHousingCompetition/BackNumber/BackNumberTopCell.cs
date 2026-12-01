// Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopCell
namespace Sekai.Mysekai.MysekaiHousingCompetition.BackNumber;

class BackNumberTopCell
{
    public BackNumberTopCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        UnresolvedCall();
        if (x0 == 0) goto B3;
        Mysekai.MysekaiHousingCompetition.SubmissionThumbnailView.Dispose(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.CellFadeAnimation.Dispose);

    B3:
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

    private void OnDestroy()
    {
        UnresolvedCall();
        if (x0 == 0) goto B3;
        Mysekai.MysekaiHousingCompetition.SubmissionThumbnailView.Dispose(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.CellFadeAnimation.Dispose);

    B3:
        UnresolvedCall();
    }

    public UniTask PlayInAnimationAsync(float delay)
    {
        // Async MoveNext: 960 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.CellFadeAnimation.PlayInAsync x1
        // Generated implementations: 2, 972 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayOutAnimationAsync(float delay)
    {
        // Async MoveNext: 960 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.CellFadeAnimation.PlayOutAsync x1
        // Generated implementations: 2, 972 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(BackNumberTopCellData cellData, Action<int> onShowListButtonClicked)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x21 == 0) goto B25;
        if (x0 == 0) goto B25;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B25;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B25;
        UI.CustomTextMesh.SetText(/* … */);
        Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopCell.SetupNewArrival(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        if (w8 != 0) goto B10;
        Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopCell.SetupInAggregate(/* … */);
        goto B19;

    B9:
        Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopCell.SetupInResult(/* … */);
        goto B19;

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B12:
        if (w8 == 0) goto B23;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);

    B19:
        if (x0 == 0) goto B25;
        Mysekai.MysekaiHousingCompetition.CellFadeAnimation.Initialize(/* … */);
        return;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B25:
        UnresolvedCall();
    }

    private void SetupInAggregate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopCellData.LoadResource<object>(/* … */);
        if (x20 == 0) goto B11;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.SubmissionThumbnailView.Hide);

    B11:
        UnresolvedCall();
    }

    private void SetupInResult(Action<int> onShowListButtonClicked)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B11;
        Mysekai.MysekaiHousingCompetition.SubmissionThumbnailView.Show(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void SetupNewArrival()
    {
        if (x8 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B7:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    private UniTask SetupThumbnailAsync()
    {
        // Async MoveNext: 980 bytes, 63 blocks, 26 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmissionThumbnailView.SetupAsync x1
        // Generated implementations: 2, 992 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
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
