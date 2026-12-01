// Sekai.GachaMemberDetailCell
namespace Sekai;

class GachaMemberDetailCell
{
    public GachaMemberDetailCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void MarkLayoutForRebuild()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (w8 == 0) goto B5;

    B3:
        if (x19 == 0) goto B6;

    B4:
        // cmp x9, x8
        TailCall(UnityEngine.UI.LayoutRebuilder.MarkLayoutForRebuild);

    B9:
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B3;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B4;

    B6:
        TailCall(UnityEngine.UI.LayoutRebuilder.MarkLayoutForRebuild);
    }

    public void OnClickChangeButton()
    {
        if (x0 == 0) goto B3;
        UIPartsCardHorizontal.UpdateCard(/* … */);
        if (x8 == 0) goto B3;
        TailCall(Sekai.GachaMemberDetailCell.SetupSkillInfo);

    B3:
        UnresolvedCall();
    }

    private void SetActiveSideStoryView(bool hasSideStory)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public UniTask Setup(int cardId)
    {
        // Async MoveNext: 2520 bytes, 164 blocks, 60 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.CardUtility.CanDoSpecialTraining x1
        // Async call: Sekai.CardUtility.GetCardLvMax x1
        // Async call: Sekai.CardViewDataBase..ctor x1
        // Async call: Sekai.CardViewDataBase.get_CardTrainingType x1
        // Async call: Sekai.CardViewDataBase.get_IsOnlyAfterTraining x1
        // Async call: Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener x1
        // Async call: Sekai.GachaMemberDetailCell.SetupSkillInfo x1
        // Async call: Sekai.MasterCard.get_HasSpecialTrainingSkill x1
        // Async call: Sekai.MasterDataManager.GetMasterCard x1
        // Async call: Sekai.UI.CardUnitInfo.Setup x1
        // Async call: Sekai.UI.TotalPowerInfoView.Setup x1
        // Async call: Sekai.UIPartsBalloon.set_Enable x1
        // Async call: Sekai.UIPartsCardHorizontal.Setup x1
        // Async call: System.Action..ctor x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.RectTransform.get_sizeDelta x2
        // Async call: UnityEngine.RectTransform.set_sizeDelta x1
        // Generated implementations: 2, 2532 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SetupCardEpisodeCharacter(int cardId)
    {
        // Async MoveNext: 2800 bytes, 146 blocks, 52 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.AssetBundleNames.GetCardStoryScenarioBundleName x1
        // Async call: Sekai.CardUtility.GetMasterCard x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.GachaMemberDetailCell.SetActiveSideStoryView x3
        // Async call: Sekai.GachaMemberDetailEpisode.Setup x1
        // Async call: Sekai.MasterDataManager.GetMasterCardEpisodeByCardId x1
        // Async call: Sekai.ScenarioUtility.GetScenarioCharacters x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Component.get_transform x2
        // Async call: UnityEngine.UI.LayoutRebuilder.MarkLayoutForRebuild x2
        // Generated implementations: 4, 3000 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupSkillInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        if (x20 == 0) goto B20;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (x0 == 0) goto B20;
        _ = CardViewDataBase.IsShowDoubleSkill;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w21 == 0) goto B12;
        if (x0 == 0) goto B20;
        // cmp w22, #0
        goto B22;

    B12:
        if (x0 == 0) goto B20;

    B22:
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        _ = CardViewDataBase.CurrentMasterSkill;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CardUtility.GetSkillLvMax(/* … */);
        if (x21 == 0) goto B20;
        CardUtility.GetDisplaySkillDescription(/* … */);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x19 == 0) goto B20;
        TailJumpIndirect(x3);

    B20:
        UnresolvedCall();
    }

    public void Unload()
    {
        if (x0 == 0) goto B8;
        UIPartsCardHorizontal.Unload(/* … */);
        if (x8 == 0) goto B8;
        if (x19 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x0 == 0) goto B8;
        GachaMemberDetailEpisodeCharacter.Dispose(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B5;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

}
