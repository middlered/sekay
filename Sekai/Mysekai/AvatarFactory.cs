// Sekai.Mysekai.AvatarFactory
namespace Sekai.Mysekai;

class AvatarFactory
{
    public static NPCAvatarPresenter CreateNPCAvatarForMulti(int characterId, NPCAvatarView npcAvatarView, int visitCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarPresenter>(/* … */);
        if (x22 == 0) goto B4;
        Mysekai.NPCAvatarPresenter.SetUpForMulti(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static UniTask CreatePlayerAvatar(bool isSolo, MysekaiAudienceAvatarInfo audienceAvatarInfo, Transform parent, PlayerAvatarView playerView, CancellationToken ct)
    {
        // Async MoveNext: 1032 bytes, 61 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter..ctor x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.SetUp x1
        // Generated implementations: 2, 1044 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
