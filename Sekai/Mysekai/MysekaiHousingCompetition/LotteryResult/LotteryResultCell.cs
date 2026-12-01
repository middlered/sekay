// Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultCell
namespace Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult;

class LotteryResultCell
{
    static LotteryResultCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public LotteryResultCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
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
        if (x0 == 0) goto B5;
        Mysekai.MysekaiHousingCompetition.CellFadeAnimation.Dispose(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultCell.UnloadThumbnail(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.MysekaiHousingCompetition.EnteredStampView.Dispose(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.MysekaiHousingCompetition.ReviewIconView.Dispose(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.SubmissionEmptyIcon.Dispose);

    B5:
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
        if (x0 == 0) goto B3;
        _ = Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultCellData.OwnerUserId;
        if (x19 == 0) goto B3;
        CallIndirect(x8);
        return;

    B3:
        UnresolvedCall();
    }

    private UniTask<Texture2D> LoadThumbnailAsync()
    {
        // Async MoveNext: 1424 bytes, 82 blocks, 25 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitThumbnailTextureLoader..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitThumbnailTextureLoader.ExecuteAsync x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ThumbnailOnMemoryCache.Add x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ThumbnailOnMemoryCache.Get x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ThumbnailOnMemoryCache.get_Instance x2
        // Async call: Sekai.TextureScaler..ctor x1
        // Async call: Sekai.TextureScaler.ExecuteByRenderTexture x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1516 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultCell.Dispose);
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

    public UniTask PlayStampAnimationIfNeededAsync()
    {
        // Async MoveNext: 996 bytes, 64 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.EnteredStampView.PlayAnimationAsync x1
        // Generated implementations: 2, 1008 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(LotteryResultCellData cellData, Action<long> onProfileButtonClicked, Action<SubmitId> onEntryButtonClicked)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultCell.SetupContents(/* … */);
        goto B9;

    B8:
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultCell.SetupEmpty(/* … */);

    B9:
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.CellFadeAnimation.Initialize);

    B5:
        UnresolvedCall();
    }

    private void SetupContents()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UI.CustomTextMesh.SetText(/* … */);
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultCell.SetupEnteredStampView(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        Mysekai.MysekaiHousingCompetition.ReviewIconView.Setup(/* … */);
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultCell.ConfigureProfileButton(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultCell.SetupReviewedCountText(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private void SetupEmpty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        Mysekai.MysekaiHousingCompetition.SubmissionEmptyIcon.Setup(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    private void SetupEnteredStampView()
    {
        if (x8 == 0) goto B11;
        // cmp w9, #1
        if (ArmCondition.NE) goto B5;
        System.Int64.GetHashCode(/* … */);
        if (x0 == 0) goto B11;
        Mysekai.MysekaiHousingCompetition.EnteredStampView.Setup(/* … */);
        goto B15;

    B5:
        if (x0 == 0) goto B11;
        Mysekai.MysekaiHousingCompetition.EnteredStampView.SetupEmpty(/* … */);

    B15:
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B11;
        Mysekai.MysekaiHousingCompetition.EnteredStampView.InitializeAnimation(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void SetupReviewedCountText()
    {
        if (x8 == 0) goto B6;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B6;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B6;
        // cmp w8, #0
        PaletteUtility.GetColor(/* … */);
        if (x0 == 0) goto B6;
        TMPro.TMP_Text.set_overrideColorTags(/* … */);
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        return;

    B6:
        UnresolvedCall();
    }

    private UniTask SetupThumbnailAsync()
    {
        // Async MoveNext: 1004 bytes, 54 blocks, 19 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultCell.LoadThumbnailAsync x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultCell.UnloadThumbnail x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.UI.RawImage.set_texture x1
        // Generated implementations: 2, 1016 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void UnloadThumbnail()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;
    }

}
