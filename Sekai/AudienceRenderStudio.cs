// Sekai.AudienceRenderStudio
namespace Sekai;

class AudienceRenderStudio
{
    public AudienceRenderStudio()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeModel(AvatarData data, int layer, Action onFinished, CancellationToken token)
    {
        // Async MoveNext: 1024 bytes, 66 blocks, 27 conditional branches.
        // Async call: CP.SystemUtility.SafeCallback x1
        // Async call: Sekai.Avatar.RenderAudienceAvatar.UpdateAvatarAsync x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1036 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void CreateModel(AvatarData data, int layer, Action onFinished, CancellationToken token)
    {
        // Async MoveNext: 1584 bytes, 94 blocks, 35 conditional branches.
        // Async call: CP.SystemUtility.SafeCallback x1
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Utility.AvatarUtility.CreateRenderAudienceAvatarAsync x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x2
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Transform.set_localPosition x1
        // Generated implementations: 2, 1596 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void PlayIdle()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void PlayMotion(MasterAvatarMotion motion, float fadeTime, PlayableAnimatorLoopType loopType)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Avatar.AvatarBase.ChangeMotion);

    B2:
        return;
    }

}
