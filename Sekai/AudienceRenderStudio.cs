// Sekai.AudienceRenderStudio
namespace Sekai;

class AudienceRenderStudio
{
    public AudienceRenderStudio()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B7:
        TailCall(Sekai.ModelRenderStudioBase..ctor);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B9:
        UnresolvedCall();
        TailCall(Sekai.ModelRenderStudioBase..ctor);
    }

    public void ChangeModel(AvatarData data, int layer, Action onFinished, CancellationToken token)
    {
        // Async MoveNext: 988 bytes, 63 blocks, 24 conditional branches.
        // Async call: CP.SystemUtility.SafeCallback x1
        // Async call: Sekai.Avatar.RenderAudienceAvatar.UpdateAvatarAsync x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1000 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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
        // Async MoveNext: 1540 bytes, 91 blocks, 32 conditional branches.
        // Async call: CP.SystemUtility.SafeCallback x1
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Utility.AvatarUtility.CreateRenderAudienceAvatarAsync x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x2
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Transform.set_localPosition x1
        // Generated implementations: 2, 1552 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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
