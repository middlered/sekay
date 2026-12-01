// Sekai.Extensions.MusicDifficultyExtensions
namespace Sekai.Extensions;

class MusicDifficultyExtensions
{
    public static bool IsAppend(MusicDifficulty self)
    {
        // cmp w0, #6
        return Result();
    }

    public static bool IsValid(MusicDifficulty self)
    {
        // cmp w0, #0
        return Result();
    }

    public static string ToDifficultyString(MusicDifficulty self, bool isUpper = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #6
        if (ArmCondition.HS) goto B8;
        if ((w19 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B9;
        TailCall(System.String.ToUpperInvariant);

    B6:
        if (x0 == 0) goto B9;
        TailCall(System.String.ToLowerInvariant);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

}
