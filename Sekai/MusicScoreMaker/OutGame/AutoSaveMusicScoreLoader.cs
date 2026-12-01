// Sekai.MusicScoreMaker.OutGame.AutoSaveMusicScoreLoader
namespace Sekai.MusicScoreMaker.OutGame;

class AutoSaveMusicScoreLoader
{
    public AutoSaveMusicScoreLoader()
    {
        TailCall(System.Object..ctor);
    }

    public ValueTuple<string, DateTime>[] GetAutoSaveFileInfos()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.MusicScoreMaker.Common.MusicScoreMakerRepository.GetFileInfos);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.Common.MusicScoreMakerRepository.GetFileInfos);
    }

    public UniTask<AutoSaveMusicScoreLoadResult[]> LoadAllAsync(int maxCount, CancellationToken ct)
    {
        // Async MoveNext: 1148 bytes, 66 blocks, 25 conditional branches.
        // Async call: Sekai.MusicScoreMaker.Common.MusicScoreMakerRepository.GetFileInfos x1
        // Async call: Sekai.MusicScoreMaker.Common.MusicScoreMakerRepository.LoadFromStorage x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.InitializeIdCount x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.MigrateToCurrentVersion x1
        // Async call: System.Array.Resize<__Il2CppFullySharedGenericType> x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 2, 1240 bytes total.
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

}
