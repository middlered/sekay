// Sekai.Mysekai.NPCAvatarMoveExecutor
namespace Sekai.Mysekai;

class NPCAvatarMoveExecutor
{
    public static UniTask<AvatarMoveStatus> NoUseNavmeshMoveAsync(NPCAvatarPresenter npc, Vector3 targetPosition, Quaternion targetRotation, float speed, CancellationToken ct, bool alignRotationInstantly = false)
    {
        // Async MoveNext: 2696 bytes, 155 blocks, 59 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x2
        // Async call: Sekai.Mysekai.MoveUtility.NoUseNavmeshMoveLerpAsync x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetRotateTime x1
        // Async call: Sekai.Mysekai.NPCAvatarModel.GetCurrentMoveTypeMotionName x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DOLocalRotateAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetNavMesh x2
        // Async call: Sekai.Mysekai.NPCAvatarView.SetLocalRotation x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: UnityEngine.Behaviour.get_enabled x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Async call: UnityEngine.Quaternion.Internal_MakePositive x1
        // Async call: UnityEngine.Quaternion.Internal_ToEulerRad x1
        // Generated implementations: 2, 2788 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
