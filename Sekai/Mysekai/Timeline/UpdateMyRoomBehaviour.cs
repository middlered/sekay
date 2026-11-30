// Sekai.Mysekai.Timeline.UpdateMyRoomBehaviour
namespace Sekai.Mysekai.Timeline;

class UpdateMyRoomBehaviour
{
    public UpdateMyRoomBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnGraphStart(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask UpdateRoomView()
    {
        // Async MoveNext: 4180 bytes, 253 blocks, 106 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.Mysekai.MyRoomSiteController.UpdateRoomView x2
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.ScreenManager.FadeIn x1
        // Async call: Sekai.ScreenManager.FadeOut x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Action..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Async call: UnityEngine.Playables.PlayableExtensions.GetGraph<__Il2CppFullySharedGenericStructType> x2
        // Async call: UnityEngine.Playables.PlayableExtensions.SetSpeed<__Il2CppFullySharedGenericStructType> x2
        // Async call: UnityEngine.Playables.PlayableGraph.GetRootPlayable x2
        // Generated implementations: 6, 4232 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
