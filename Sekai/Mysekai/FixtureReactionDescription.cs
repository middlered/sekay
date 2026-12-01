// Sekai.Mysekai.FixtureReactionDescription
namespace Sekai.Mysekai;

class FixtureReactionDescription
{
    public FixtureReactionDescription()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnDestroy()
    {
        return;
    }

    private void SetLayoutEnabled(bool enable)
    {
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w20 == 0) goto B10;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        TailJumpIndirect(x2);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public UniTask Setup(int fixtureId, CancellationToken token)
    {
        // Async MoveNext: 1352 bytes, 77 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.FixtureReactionDescription.SetupReactionListAsync x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.GetFixtureReactionDataAsync x1
        // Async call: UnityEngine.GameObject.SetActive x3
        // Generated implementations: 2, 1364 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<bool> SetupReactionListAsync(FixtureReactionData fixtureReactionData, CancellationToken token)
    {
        // Async MoveNext: 3344 bytes, 247 blocks, 122 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x2
        // Async call: Sekai.MasterDataManager.GetMasterGameCharacterUnit x1
        // Async call: Sekai.MasterGameCharacterUnit.get_UnitType x3
        // Async call: Sekai.Mysekai.CharacterBand.Setup x1
        // Async call: Sekai.Mysekai.FixtureReactionDescription.SetLayoutEnabled x1
        // Async call: Sekai.Mysekai.FixtureReactionDescription.TryAddLine x1
        // Async call: Sekai.Mysekai.UnitCharacterList.Setup x1
        // Async call: Sekai.WordingManager.GetFormat x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: UnityEngine.Behaviour.set_enabled x4
        // Async call: UnityEngine.Component.get_transform x2
        // Async call: UnityEngine.Object.Instantiate<object> x3
        // Async call: UnityEngine.UI.ScrollRect.set_verticalNormalizedPosition x1
        // Generated implementations: 2, 3436 bytes total.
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

    private void TryAddLine(int index, FixtureReactionData fixtureReactionData, ReactionCharacter reactionCharacter, MasterGameCharacterUnit unit, TitleUnitList titleUnitList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x24 == 0) goto B27;
        if (x23 == 0) goto B24;
        if (x0 == 0) goto B27;
        goto B7;

    B6:
        if (x0 == 0) goto B27;

    B7:
        // cmp w20, w8
        if (ArmCondition.GE) goto B26;
        if (x25 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        // cmp w9, w8
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (w9 == 0) goto B28;
        if (x25 == 0) goto B27;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B27;
        _ = MasterGameCharacterUnit.UnitType;
        if (x22 == 0) goto B27;
        _ = MasterGameCharacterUnit.UnitType;
        // cmp w25, w0
        if (ArmCondition.EQ) goto B6;
        if (x19 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Object.Instantiate<object>(/* … */);
        goto B26;

    B24:
        if (x0 == 0) goto B27;
        // cmp w8, w20
        if (ArmCondition.GT) goto B27;

    B26:
        return;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

}
