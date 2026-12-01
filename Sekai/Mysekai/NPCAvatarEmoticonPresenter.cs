// Sekai.Mysekai.NPCAvatarEmoticonPresenter
namespace Sekai.Mysekai;

class NPCAvatarEmoticonPresenter
{
    public NPCAvatarEmoticonPresenter()
    {
        TailCall(System.Object..ctor);
    }

    public UniTask HideEmoticon()
    {
        // Async MoveNext: 960 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarView.DeleteEmoticonAsync x1
        // Generated implementations: 2, 972 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ShowEmoticonAsync(string label, NPCAvatarView view, CancellationToken ct, Camera targetCamera, bool isPlaySE = true, bool useRootTransform = false)
    {
        // Async MoveNext: 1480 bytes, 79 blocks, 34 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Mysekai.EmoticonFactory.CreateEmoticonAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarView.ShowEmoticon x2
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 1492 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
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
