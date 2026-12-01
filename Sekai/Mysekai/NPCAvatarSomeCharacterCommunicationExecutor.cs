// Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationExecutor
namespace Sekai.Mysekai;

class NPCAvatarSomeCharacterCommunicationExecutor
{
    static NPCAvatarSomeCharacterCommunicationExecutor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    private static void DissolveCharacters(ICollection<NPCAvatarPresenter> characters)
    {
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B58:
        if (x19 == 0) goto B43;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B72;
        goto B12;

    B11:
        if (x19 == 0) goto B72;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x19 == 0) goto B75;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B74;
        if (x8 == 0) goto B39;
        // cmp w8, #0x14
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B63;
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.Dispose(/* … */);

    B63:
        UnresolvedCall();
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B67;
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        Mysekai.NPCAvatarAIModel.ForceUpdateRandomWalkBackTalkData(/* … */);

    B67:
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        Mysekai.NPCAvatarAIModel.SetImmediatelyExecuteNextObjective(/* … */);
        if (x8 == 0) goto B73;
        if (x0 == 0) goto B73;
        Mysekai.NPCAvatarAIModel.SetCanInterruptTalkData(/* … */);
        goto B11;

    B29:
        if (x20 == 0) goto B37;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);

    B37:
        if (x19 != 0) goto B44;
        return;

    B72:
        UnresolvedCall();
        goto B42;

    B73:
        UnresolvedCall();
        goto B42;

    B74:
        UnresolvedCall();
        goto B42;

    B75:
        UnresolvedCall();
        goto B42;

    B39:
        UnresolvedCall();
        goto B42;

    B40:
        UnresolvedCall();
        goto B42;

    B41:
        UnresolvedCall();

    B42:

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;

    B78:
        // cmp w1, #1
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B30;
        goto B37;

    B81:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static UniTask<bool> DoSomeCommunicationAsync(NPCAvatarPresenter mainCharacter, List<NPCAvatarPresenter> subCharacters, CancellationToken ct)
    {
        // Async MoveNext: 4592 bytes, 253 blocks, 93 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetCanInterruptTalkData x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetImmediatelyExecuteNextObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationExecutor.DissolveCharacters x1
        // Async call: Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationExecutor.RotateCenter x1
        // Async call: Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationExecutor.<>c__DisplayClass6_0..ctor x1
        // Async call: Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationGroup..ctor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 7, 5784 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<bool> ExecuteAsync(CancellationToken objectiveCancellationToken, NPCAvatarPresenter mainCharacter, IReadOnlyList<NPCAvatarPresenter> nearNpcs)
    {
        // Async MoveNext: 2936 bytes, 156 blocks, 55 conditional branches.
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationExecutor.DoSomeCommunicationAsync x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Linq.Enumerable.All<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.Intersect<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 5, 3160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static bool HasNearCharacter(List<NPCAvatarPresenter> nearNPCs, int characterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B32;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B32;
        _ = Mysekai.NPCAvatarPresenter.Position;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B31;
        // cmp w8, w20
        if (ArmCondition.EQ) goto B12;
        Mysekai.NPCAvatarPresenter.CanExecuteSomeCharacterCommunicationSub(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = ClientConfig.Mysekai.CharacterOverlapDistance;
        // fcmp s0, s11
        if (ArmCondition.PL) goto B12;
        _ = ClientConfig.Mysekai.CharacterCommunicationDistance;
        // fcmp s11, s0
        if (ArmCondition.HI) goto B12;
        UnresolvedCall();
        goto B12;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void Initialize(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public static bool IsAnyCharacterExecuting(NPCAvatarPresenter[] nearNPCs)
    {
        // Generated implementations: 2, 152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarSomeCharacterCommunicationExecutor.<>c__DisplayClass9_0>(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();
        if (w8 == 0) goto B10;
        if (w8 == 0) goto B11;

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B11:
        UnresolvedCall();
        goto B5;

    B12:
        UnresolvedCall();
    }

    private static UniTask RotateCenter(ICollection<NPCAvatarPresenter> characters, CancellationToken ct)
    {
        // Async MoveNext: 2132 bytes, 129 blocks, 52 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Mysekai.MysekaiTalkUtility.GetCenterPosition x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DoLookAtAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.GetViewTransform x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_Position x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Transform.get_forward x1
        // Generated implementations: 2, 2144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
