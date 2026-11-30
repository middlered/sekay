// Sekai.Mysekai.MysekaiHousingCompetition.ReviewIconView
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class ReviewIconView
{
    static ReviewIconView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public ReviewIconView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x8 == 0) goto B5;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B5:
        UnresolvedCall();
    }

    public void Setup(bool isReviewed)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w20 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.ReviewIconView.SetupIcon);

    B5:
        UnresolvedCall();
        if ((w20 & (1UL << 0)) != 0) goto B2;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.ReviewIconView.SetupIcon);
    }

    private void SetupIcon(string iconFileName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B6;
        System.String.Equals(/* … */);
        if (w0 != 0) goto B7;
        goto B10;

    B6:
        UnresolvedCall();
        System.String.Equals(/* … */);
        if (w0 == 0) goto B10;

    B7:
        if (x8 == 0) goto B18;
        System.String.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return;

    B10:
        if (x8 == 0) goto B18;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x0 == 0) goto B18;
        UI.UITextureLoader.Unload(/* … */);

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x20 == 0) goto B18;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B18:
        UnresolvedCall();
    }

    private void UnloadIcon()
    {
        if (x8 == 0) goto B5;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B5:
        UnresolvedCall();
    }

}
