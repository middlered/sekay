// Sekai.Mysekai.FixtureDescriptionDialog
namespace Sekai.Mysekai;

class FixtureDescriptionDialog
{
    public FixtureDescriptionDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void OnSelectedTab(int index)
    {
        if (x8 == 0) goto B10;
        goto B3;

    B2:
        if (x8 == 0) goto B10;

    B3:
        // cmp x20, x9
        if (ArmCondition.GE) goto B9;
        // cmp x21, x20
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B10;
        Mysekai.FixtureDescriptionPage.Show(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B2;

    B7:
        if (x0 == 0) goto B10;
        Mysekai.FixtureDescriptionPage.Hide(/* … */);
        goto B2;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void SetHashTagSE(SeType seType)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureDescription.SetHashTagSE);

    B5:
        UnresolvedCall();
    }

    public UniTask Setup(int fixtureId, int cardId, bool isSpecialTraining, MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel masterFixtureBonus, CancellationToken token, SeType seType = (SeType)5)
    {
        // Async MoveNext: 1392 bytes, 82 blocks, 32 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Mysekai.FixtureDescription.SetHashTagSE x1
        // Async call: Sekai.Mysekai.FixtureDescription.Setup x1
        // Async call: Sekai.Mysekai.FixtureReactionDescription.Setup x1
        // Async call: Sekai.UI.CustomIndexToggleGroup.InitializeSelectIndex x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask Setup(int fixtureId, int textureId, MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel masterFixtureBonus, bool isSelectCharacterTab = false, CancellationToken token, SeType seType = (SeType)5)
    {
        // Async MoveNext: 1380 bytes, 81 blocks, 32 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Mysekai.FixtureDescription.SetHashTagSE x1
        // Async call: Sekai.Mysekai.FixtureDescription.Setup x1
        // Async call: Sekai.Mysekai.FixtureReactionDescription.Setup x1
        // Async call: Sekai.UI.CustomIndexToggleGroup.InitializeSelectIndex x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask SetupCanvas(int fixtureId, int textureId, int cardId, string characterName, bool isSpecialTraining, int canvasBonusValue, string cardName, CancellationToken token, SeType seType = (SeType)5)
    {
        // Async MoveNext: 1452 bytes, 82 blocks, 32 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Mysekai.FixtureDescription.SetHashTagSE x1
        // Async call: Sekai.Mysekai.FixtureDescription.SetupCanvas x1
        // Async call: Sekai.Mysekai.FixtureReactionDescription.Setup x1
        // Async call: Sekai.UI.CustomIndexToggleGroup.InitializeSelectIndex x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1464 bytes total.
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
        return Result();
    }

    public static void Show(MasterMysekaiFixture masterFixture, int cardId = 0, bool isSpecialTraining = false, int textureId = 1, SeType seType = (SeType)5)
    {
        // Generated implementations: 1, 156 bytes total.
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
        if (x22 == 0) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel>(/* … */);
        if (w8 != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B31;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (w21 == 0) goto B20;
        // cmp w8, #7
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterCard(/* … */);
        if (x25 == 0) goto B31;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterCardMysekaiCanvasBonus(/* … */);
        if (x0 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 != 0) goto B25;
        goto B31;

    B18:
        if (w8 != 0) goto B7;
        goto B6;

    B20:
        if (x23 == 0) goto B31;
        Mysekai.FixtureDescriptionDialog.Setup(/* … */);
        goto B29;

    B22:
        if (x23 == 0) goto B31;
        Mysekai.FixtureDescriptionDialog.Setup(/* … */);
        goto B29;

    B24:
        if (x26 == 0) goto B31;

    B25:
        _ = MasterGameCharacter.FullName;
        if (x25 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x23 == 0) goto B31;
        Mysekai.FixtureDescriptionDialog.SetupCanvas(/* … */);

    B29:
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B31;
        Mysekai.FixtureDescription.SetHashTagSE(/* … */);
        return;

    B31:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 4.
}
