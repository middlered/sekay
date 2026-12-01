// Sekai.MusicScoreMaker.OutGame.Publish.CustomMusicScoreDerivationWorkNotUpdatedException
namespace Sekai.MusicScoreMaker.OutGame.Publish;

class CustomMusicScoreDerivationWorkNotUpdatedException
{
    public CustomMusicScoreDerivationWorkNotUpdatedException()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(System.Exception..ctor);
    }

    public string GetLocalizedMessage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.WordingManager.Get);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.WordingManager.Get);
    }

}
