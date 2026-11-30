// Sekai.RankLive.Matching.AnnounceMusicView
namespace Sekai.RankLive.Matching;

class AnnounceMusicView
{
    public AnnounceMusicView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask SetupViewAsync(AnnounceMusicView.ViewData viewData, CancellationToken ctx)
    {
        // Async MoveNext: 1772 bytes, 91 blocks, 32 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ColorUtility.GetDifficultyColor x1
        // Async call: Sekai.UI.CustomImage.SetActive x1
        // Async call: Sekai.UI.CustomTextMesh.SetText x2
        // Async call: Sekai.UI.UITextureLoader.LoadAsync x2
        // Async call: Sekai.UIPartsMusicDifficulty.Hide x2
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Canvas.set_sortingOrder x1
        // Async call: UnityEngine.ParticleSystem.get_main x1
        // Async call: UnityEngine.ParticleSystem.MainModule.set_startColor x1
        // Async call: UnityEngine.ParticleSystem.MinMaxGradient.op_Implicit x1
        // Generated implementations: 3, 2108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool get_AnimationFinished()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        UnityEngine.AnimatorStateInfo.IsName(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

}
