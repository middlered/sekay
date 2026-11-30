// Sekai.Mysekai.NPCAvatarAfterEditLayoutReactionObjective
namespace Sekai.Mysekai;

class NPCAvatarAfterEditLayoutReactionObjective
{
    static NPCAvatarAfterEditLayoutReactionObjective()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public NPCAvatarAfterEditLayoutReactionObjective(NPCBehaviourReferences reference)
    {
        TailCall(Sekai.Mysekai.NPCObjectiveBase..ctor);
    }

    public override UniTask ExecuteAsync()
    {
        // Async MoveNext: 3176 bytes, 216 blocks, 81 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetAfterEditLayoutTalks x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiCharacterTalkTweets x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetRotateTime x1
        // Async call: Sekai.Mysekai.NPCAvatarAIModel.SetTweetId x1
        // Async call: Sekai.Mysekai.NPCAvatarAIModel.SetTweetType x1
        // Async call: Sekai.Mysekai.NPCAvatarModel.ForceUpdateObjective x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DoLookAtAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarStateMachine.ChangeStatus x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.GetViewTransform x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Transform.get_position x2
        // Generated implementations: 5, 3376 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnCancel()
    {
        return;
    }

    protected override void OnDispose()
    {
        return;
    }

    protected override bool get_CanCancel()
    {
        return Result();
    }

    public override string get_ObjectiveName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

}
