// Sekai.UIPartsBondsHonorWordImage
namespace Sekai;

class UIPartsBondsHonorWordImage
{
    public UIPartsBondsHonorWordImage()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeRarity(int rarity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        // cmp w8, #2
        if (ArmCondition.NE) goto B17;
        return;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B21:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B12:
        UnresolvedCall();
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

    private IEnumerator LoadAsync()
    {
        // Generated implementations: 7, 1408 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator LoadHonorBackgroundAsync(HonorSlot honorSlot)
    {
        // Generated implementations: 7, 1676 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator LoadHonorWordAsync()
    {
        // Generated implementations: 7, 1408 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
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

    public void SetScale(UIPartsHonorImage.Size sizeType)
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
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        HonorUtility.GetSlotSize(/* … */);
        if (x21 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        HonorUtility.GetSlotSize(/* … */);
        if (x21 == 0) goto B8;

    B6:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        HonorUtility.GetFrameSpriteName(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B8:
        UnresolvedCall();
    }

    public void Setup(MasterBondsHonorWord bondsHonorWord, HonorSlot honorSlot, int rarity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        UIPartsBondsHonorWordImage.SetSlot(/* … */);
        UIPartsBondsHonorWordImage.SetScale(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B12:
        UnresolvedCall();
    }

    public void Setup(MasterHonorBackground honorBackground, HonorSlot honorSlot)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        UIPartsBondsHonorWordImage.SetSlot(/* … */);
        UIPartsBondsHonorWordImage.SetScale(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B12:
        UnresolvedCall();
    }

    public void Setup(MasterHonorWord honorWord, HonorSlot honorSlot, int rarity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        UIPartsBondsHonorWordImage.SetSlot(/* … */);
        UIPartsBondsHonorWordImage.SetScale(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B12:
        UnresolvedCall();
    }

    public HonorUtility.HonorGroupData get_GroupData()
    {
        return Result();
    }

    private void set_GroupData(HonorUtility.HonorGroupData value)
    {
        TailCall(Unresolved);
    }

}
