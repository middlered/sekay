// Sekai.Mysekai.MysekaiCharacterReactionCountView
namespace Sekai.Mysekai;

class MysekaiCharacterReactionCountView
{
    public MysekaiCharacterReactionCountView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void OnClickInfoButton()
    {
        if (x0 == 0) goto B5;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B4;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B6;
        if (w0 != 0) goto B7;

    B4:
        TailCall(Sekai.Mysekai.MysekaiCharacterReactionCountView.OpenFixtureDescriptionDialog);

    B5:
        return;

    B6:
        TailCall(Sekai.Mysekai.MysekaiCharacterReactionCountView.OpenToolDescriptionDialog);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void OpenFixtureDescriptionDialog(MasterMysekaiBlueprint blueprint)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B32;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B15;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B32;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B15:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B17:
        if (w8 == 0) goto B35;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        return;

    B23:
        goto B27;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId(/* … */);
        if (x0 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel>(/* … */);
        if (x20 == 0) goto B32;

    B30:
        Mysekai.FixtureDescriptionDialog.Setup(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B31:
        if (x20 != 0) goto B30;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;
    }

    private void OpenToolDescriptionDialog(MasterMysekaiBlueprint blueprint)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMysekaiTool(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;
        goto B9;

    B8:

    B9:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        if (x19 == 0) goto B16;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B16;
        ItemDetailDialog.Setup(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public void SetActive(bool flag)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void SetReactionUI(int reactionCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #0
        if (ArmCondition.LE) goto B11;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B17;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B6:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.GetFormat(/* … */);
        if (x21 != 0) goto B14;
        goto B17;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B17;

    B14:
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(MasterMysekaiBlueprint masterMysekaiBlueprint, Func<Nullable<int>> getSelectedTextureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B4;
        MysekaiUserDataUtility.GetReactionCount(/* … */);
        Mysekai.MysekaiCharacterReactionCountView.SetReactionUI(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B4:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    public void SetupEmpty()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
