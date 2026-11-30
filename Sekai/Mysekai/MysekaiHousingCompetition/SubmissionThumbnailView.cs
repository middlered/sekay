// Sekai.Mysekai.MysekaiHousingCompetition.SubmissionThumbnailView
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class SubmissionThumbnailView
{
    public SubmissionThumbnailView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.SubmissionThumbnailView.UnloadThumbnail);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private UniTask<Texture2D> LoadThumbnailAsync(string path)
    {
        // Async MoveNext: 1076 bytes, 51 blocks, 16 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitThumbnailTextureLoader..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitThumbnailTextureLoader.ExecuteAsync x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask SetupAsync(string path)
    {
        // Async MoveNext: 1000 bytes, 54 blocks, 19 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmissionThumbnailView.LoadThumbnailAsync x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmissionThumbnailView.UnloadThumbnail x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.UI.RawImage.set_texture x1
        // Generated implementations: 2, 1012 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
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
