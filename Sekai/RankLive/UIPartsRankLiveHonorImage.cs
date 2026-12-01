// Sekai.RankLive.UIPartsRankLiveHonorImage
namespace Sekai.RankLive;

class UIPartsRankLiveHonorImage
{
    public UIPartsRankLiveHonorImage()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void KillIfLoading()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B5:
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private IEnumerator LoadAsync(MasterRankMatchTier masterTier, HonorSlot slotType)
    {
        // Generated implementations: 6, 1320 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void Refresh(MasterHonor masterHonor, MasterRankMatchTier masterTier, HonorSlot slotType, UIPartsHonorImage.Size size = (UIPartsHonorImage.Size)2)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        RankLive.UIPartsRankLiveHonorImage.SetSlot(/* … */);
        RankLive.UIPartsRankLiveHonorImage.SetScale(/* … */);
        if (x21 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
        goto B31;

    B15:
        UnresolvedCall();
        goto B31;

    B16:
        UnresolvedCall();
        goto B31;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        TailCall(CP.LogUtility.LogException);

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Release()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B12;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B12:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B14;
        TailCall(UnityEngine.Object.Destroy);

    B14:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B11:
        UnresolvedCall();
    }

    public void SetActive(bool acitve)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void SetScale(UIPartsHonorImage.Size size)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        HonorUtility.GetScaleFactorValue(/* … */);
        if (x20 == 0) goto B8;
        TailCall(UnityEngine.Transform.set_localScale);

    B8:
        UnresolvedCall();
    }

    public void SetSlot(HonorSlot slotType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        HonorUtility.GetSlotSize(/* … */);
        if (x21 == 0) goto B9;
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B9;
        _ = MasterHonor.Rarity;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        HonorUtility.GetFrameSpriteName(/* … */);
        if (x20 == 0) goto B9;
        AtlasImage.set_SpriteName(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public MasterHonor get_CachedMasterHonor()
    {
        return Result();
    }

    public bool get_Enabled()
    {
        return Result();
    }

    public int get_Id()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public bool get_IsLoading()
    {
        // cmp x8, #0
        return Result();
    }

    public GameObject get_Obj()
    {
        TailCall(UnityEngine.Component.get_gameObject);
    }

    public Vector2 get_SizeDelta()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        TailCall(UnityEngine.RectTransform.get_sizeDelta);

    B5:
        UnresolvedCall();
    }

    public HonorType get_Type()
    {
        return Result();
    }

    public void set_Enabled(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B23:
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x20 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        goto B25;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x20 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;

    B25:
        TailJumpIndirect(x2);

    B22:
        UnresolvedCall();
    }

}
