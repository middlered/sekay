// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicScoreTagFilterView
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail;

class MusicScoreTagFilterView
{
    public MusicScoreTagFilterView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);
    }

    public void Refresh()
    {
        // Generated implementations: 4, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B38;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (x0 == 0) goto B38;
        MusicScoreMaker.OutGame.MusicScoreTagCell.Hide(/* … */);
        if (w8 == 0) goto B14;
        if (x21 != 0) goto B18;
        goto B15;

    B8:
        if (x0 == 0) goto B38;
        MusicScoreMaker.OutGame.MusicScoreTagCell.Show(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        MusicScoreMaker.OutGame.MusicScoreTagCell.Setup(/* … */);
        if (w8 == 0) goto B26;
        if (x1 != 0) goto B30;
        goto B27;

    B14:
        UnresolvedCall();
        if (x21 != 0) goto B18;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B21;
        if (x20 != 0) goto B25;
        goto B22;

    B21:
        UnresolvedCall();
        if (x20 != 0) goto B25;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B26:
        UnresolvedCall();
        if (x1 != 0) goto B30;

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B33;
        if (x1 != 0) goto B37;
        goto B34;

    B33:
        UnresolvedCall();
        if (x1 != 0) goto B37;

    B34:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B38:
        UnresolvedCall();
    }

    public void Setup(MusicScoreTagFilterViewData viewData, Action onFilter, Action onClear)
    {
        UnresolvedCall();
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

}
