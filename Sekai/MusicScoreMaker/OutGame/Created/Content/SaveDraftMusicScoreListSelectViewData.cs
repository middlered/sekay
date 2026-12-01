// Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectViewData
namespace Sekai.MusicScoreMaker.OutGame.Created.Content;

class SaveDraftMusicScoreListSelectViewData
{
    public SaveDraftMusicScoreListSelectViewData()
    {
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewDataBase..ctor);
    }

    public int get_SavedCount()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B11;
        goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        TailCall(ImprovedLinq.Count<__Il2CppFullySharedGenericType>);
    }

}
