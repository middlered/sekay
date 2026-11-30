// Sekai.Honor.UIPartsLiveMasterHonorLevel
namespace Sekai.Honor;

class UIPartsLiveMasterHonorLevel
{
    public UIPartsLiveMasterHonorLevel()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (x8 == 0) goto B13;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B3:
        if (w8 == 0) goto B15;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B8:
        if (w8 == 0) goto B19;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);

    B12:
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B5;
        goto B6;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;
    }

    public void Initialize()
    {
        // Generated implementations: 2, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B10;
        if (x21 != 0) goto B14;
        goto B11;

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B18;
        if (x21 == 0) goto B19;

    B16:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B22;

    B17:
        TailCall(Sekai.RankLive.NumberView.Setup);

    B18:
        UnresolvedCall();
        if (x21 != 0) goto B16;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B17;

    B22:
        UnresolvedCall();
    }

    public void SetActive(bool value)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void SetClearCount(uint honorLevel, int clearCount, HonorSlot slotType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        if (w8 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;
        // cmp w8, #2
        if (ArmCondition.LS) goto B17;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B17;
        // cmp w8, #4
        if (ArmCondition.LS) goto B17;
        // cmp w8, #5
        if (ArmCondition.EQ) goto B17;
        // cmp w8, #6
        if (ArmCondition.LS) goto B17;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B17;
        // cmp w8, #8
        if (ArmCondition.LS) goto B17;
        // cmp w8, #9
        if (ArmCondition.EQ) goto B17;
        if (x0 == 0) goto B18;
        RankLive.NumberView.UpdateNumber(/* … */);
        TailCall(Sekai.Honor.UIPartsLiveMasterHonorLevel.UpdateStarImages);

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    public void SetColor(Color color)
    {
        // Generated implementations: 2, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        RankLive.NumberView.SetColor(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
    }

    public void SetScrollTexture(Texture texture)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B2:
        UnresolvedCall();
    }

    public void Setup(uint honorLevel, int clearCount, HonorSlot slotType, bool emitLusterEffect = true)
    {
        Honor.UIPartsLiveMasterHonorLevel.SetClearCount(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    private void UpdateStarImages(uint honorLevel, HonorSlot slotType)
    {
        // Generated implementations: 5, 1280 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w22, #1
        if (ArmCondition.NE) goto B6;
        if (w8 == 0) goto B9;
        if (x22 != 0) goto B13;
        goto B10;

    B6:
        if (w8 == 0) goto B17;
        if (x21 != 0) goto B21;
        goto B18;

    B9:
        UnresolvedCall();
        if (x22 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        // cmp w8, w9
        if (ArmCondition.LS) goto B24;
        // fcmp s0, s1
        TailCall(Sekai.Honor.UIPartsLiveMasterHonorLevel.<UpdateStarImages>g__UpdateStarImagesInternal|11_0);

    B17:
        UnresolvedCall();
        if (x21 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B25;
        if (x20 != 0) goto B29;
        goto B26;

    B24:
        TailCall(Sekai.Honor.UIPartsLiveMasterHonorLevel.<UpdateStarImages>g__UpdateStarImagesInternal|11_0);

    B25:
        UnresolvedCall();
        if (x20 != 0) goto B29;

    B26:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);
    }

}
