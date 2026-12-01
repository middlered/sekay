// Sekai.Mysekai.MysekaiHousingCompetition.SubmissionEmptyIcon
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class SubmissionEmptyIcon
{
    static SubmissionEmptyIcon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    public SubmissionEmptyIcon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B5:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B5:
        UnresolvedCall();
    }

    public void Setup(string assetBundleName)
    {
        if (x0 == 0) goto B2;
        UI.UITextureLoader.Unload(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.SubmissionEmptyIcon.SetupIcon);

    B2:
        UnresolvedCall();
    }

    private void SetupIcon(string assetBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        System.String.Equals(/* … */);
        if (w0 == 0) goto B9;
        if (x8 == 0) goto B13;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.String.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        return;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B13;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B13:
        UnresolvedCall();
    }

    private void UnloadIcon()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B5:
        UnresolvedCall();
    }

}
