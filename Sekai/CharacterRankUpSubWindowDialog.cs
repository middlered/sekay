// Sekai.CharacterRankUpSubWindowDialog
namespace Sekai;

class CharacterRankUpSubWindowDialog
{
    public CharacterRankUpSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void Close()
    {
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B3;
        TailCall(Sekai.SubWindowDialog.Close);

    B3:
        if (x0 == 0) goto B5;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B5:
        UnresolvedCall();
    }

    public void Setup(int characterId, int beforeRank, int afterRank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CardUtility.GetCharacterRankRate(/* … */);
        if (x23 == 0) goto B9;
        RankUp.RankUpCharacter.Setup(/* … */);
        if (x0 == 0) goto B9;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x19 == 0) goto B9;
        RankUp.RankUpCharacter.Play(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B9:
        UnresolvedCall();
    }

    public static UniTask ShowRankUpDialog(int characterId, int beforeRank, int currentRank)
    {
        // Async MoveNext: 1212 bytes, 68 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.CharacterRankUpSubWindowDialog.Setup x1
        // Async call: Sekai.ScreenManager.ShowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1332 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
