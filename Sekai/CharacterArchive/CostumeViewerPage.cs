// Sekai.CharacterArchive.CostumeViewerPage
namespace Sekai.CharacterArchive;

class CostumeViewerPage
{
    public CostumeViewerPage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeColor(CharacterArchiveCostumeColorCell.ViewData viewData)
    {
        if (x1 == 0) goto B11;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B11;
        _ = MasterCostume3DDataModel.Id;
        TailCall(Sekai.CharacterArchive.CostumeViewerPage.SetCostumeHead);

    B6:
        if (x0 == 0) goto B11;
        _ = MasterCostume3DDataModel.Id;
        TailCall(Sekai.CharacterArchive.CostumeViewerPage.SetCostumeHair);

    B8:
        if (x0 == 0) goto B11;
        _ = MasterCostume3DDataModel.Id;
        TailCall(Sekai.CharacterArchive.CostumeViewerPage.SetCostumeBody);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void Initialize()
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
        if (x0 == 0) goto B14;
        UIParts3DViewerBase.Initialize(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if (x9 == 0) goto B14;
        if (x9 == 0) goto B9;
        // cmp w13, w12
        if (ArmCondition.HS) goto B11;

    B9:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 != 0) goto B12;
        goto B14;

    B11:
        // cmp x11, x10
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;

    B12:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return;

    B14:
        UnresolvedCall();
    }

    private void OnChangeModel(CharacterModelRenderStudio studio)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x19 == 0) goto B7;
        TailCall(Sekai.CharacterModelRenderStudio.PlayMotion);

    B7:
        UnresolvedCall();
    }

    public void Refresh(CharacterArchiveCostumeCell.ViewData viewData, int characterId, bool updateModel = true)
    {
        CharacterArchive.CostumeViewerPage.Initialize(/* … */);
        if (x20 == 0) goto B12;
        if (w21 == 0) goto B7;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B12;
        _ = MasterCostume3DDataModel.Id;
        TailCall(Sekai.CharacterArchive.CostumeViewerPage.SetCostumeHead);

    B7:
        return;

    B8:
        if (x0 == 0) goto B12;
        _ = MasterCostume3DDataModel.Id;
        TailCall(Sekai.CharacterArchive.CostumeViewerPage.SetCostumeHair);

    B10:
        if (x0 == 0) goto B12;
        _ = MasterCostume3DDataModel.Id;
        TailCall(Sekai.CharacterArchive.CostumeViewerPage.SetCostumeBody);

    B12:
        UnresolvedCall();
    }

    public UniTask ReleaseCostumeViewer()
    {
        // Async MoveNext: 988 bytes, 59 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 1000 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetCostume(int hairId, int headId, int bodyId)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIParts3DCharacterViewer.SetupCurrentEquipCostume);

    B2:
        UnresolvedCall();
    }

    public void SetCostumeBody(int bodyId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterCostume3DModels(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CostumeUtility.GetDefaultCostumeId(/* … */);
        CostumeUtility.GetDefaultCostumeId(/* … */);
        if (x0 == 0) goto B8;
        UIParts3DCharacterViewer.SetupCurrentEquipCostume(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void SetCostumeHair(int hairId)
    {
        // Generated implementations: 3, 312 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B41;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterCostume3DModels(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B41;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (w8 == 0) goto B9;
        CostumeUtility.IsChangeableUnit(/* … */);
        if (w0 != 0) goto B10;
        goto B30;

    B9:
        UnresolvedCall();
        CostumeUtility.IsChangeableUnit(/* … */);
        if (w0 == 0) goto B30;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterCostume3dModelDefaultHairs(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;

    B13:
        if (w8 == 0) goto B16;
        if (x22 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x22 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B30;
        if (w8 == 0) goto B24;
        if (x22 != 0) goto B28;
        goto B25;

    B24:
        UnresolvedCall();
        if (x22 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B41;

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CostumeUtility.GetDefaultCostumeId(/* … */);
        CostumeUtility.GetDefaultCostumeId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.AnyMasterCostume3dModelAvailablePatterns(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        if (w8 == 0) goto B39;
        CostumeUtility.GetAvailableHeadCostume3D(/* … */);
        if (x0 == 0) goto B40;

    B36:

    B37:
        if (x0 == 0) goto B41;

    B38:
        UIParts3DCharacterViewer.SetupCurrentEquipCostume(/* … */);
        return;

    B39:
        UnresolvedCall();
        CostumeUtility.GetAvailableHeadCostume3D(/* … */);
        if (x0 != 0) goto B36;

    B40:
        if (x0 != 0) goto B38;

    B41:
        UnresolvedCall();
    }

    public void SetCostumeHead(int headId)
    {
        // Generated implementations: 3, 312 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterCostume3DModels(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (w8 == 0) goto B9;
        CostumeUtility.IsChangeableUnit(/* … */);
        if (w0 != 0) goto B10;
        goto B30;

    B9:
        UnresolvedCall();
        CostumeUtility.IsChangeableUnit(/* … */);
        if (w0 == 0) goto B30;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterCostume3dModelDefaultHairs(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;

    B13:
        if (w8 == 0) goto B16;
        if (x22 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x22 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B30;
        if (w8 == 0) goto B24;
        if (x22 != 0) goto B28;
        goto B25;

    B24:
        UnresolvedCall();
        if (x22 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B34;

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CostumeUtility.GetDefaultCostumeId(/* … */);
        CostumeUtility.GetDefaultCostumeId(/* … */);
        if (x0 == 0) goto B34;
        UIParts3DCharacterViewer.SetupCurrentEquipCostume(/* … */);
        return;

    B34:
        UnresolvedCall();
    }

    public override void SetPageActions()
    {
        return;
    }

    public override void SetPageInputs()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B10;
        if (x9 == 0) goto B5;
        // cmp w13, w12
        if (ArmCondition.HS) goto B7;

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 != 0) goto B8;
        goto B10;

    B7:
        // cmp x11, x10
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B10;

    B8:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return;

    B10:
        UnresolvedCall();
    }

    public bool get_IsError()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIParts3DViewerBase.get_IsError);

    B2:
        UnresolvedCall();
    }

    public bool get_IsShow()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIParts3DViewerBase.get_IsShow);

    B2:
        UnresolvedCall();
    }

}
