# Sekai iOS 6.4.0 → 6.4.1

| Scope | Added | Removed |
|---|---:|---:|
| Namespaces | 0 | 0 |
| Types | 0 | 0 |
| Methods | 4 | 0 |

## Added namespaces

None.

## Removed namespaces

None.

## Added types

None.

## Removed types

None.

## Method signature changes (1 candidates)

[Sekai.GachaRateChoiceMemberContent](https://github.com/middlered/sekay/blob/dab2f345c942222ddbc3792a874f02aabf8c67fe/Sekai/GachaRateChoiceMemberContent.cs)

[6.4.0](https://github.com/middlered/sekay/blob/7f40b79f8c812ac16187c5094b16fa219b065348/Sekai/GachaRateChoiceMemberContent.cs#L30) <code><mark>private</mark> UniTask CreateNormalRarityContent(CardRarityType rarityType, List&lt;MasterGachaDetail&gt; gachaDetails, int weightSum)</code><br>
[6.4.1](https://github.com/middlered/sekay/blob/dab2f345c942222ddbc3792a874f02aabf8c67fe/Sekai/GachaRateChoiceMemberContent.cs#L49) <code><mark>protected virtual</mark> UniTask CreateNormalRarityContent(CardRarityType rarityType, List&lt;MasterGachaDetail&gt; gachaDetails, int weightSum)</code>



## Added methods

<details>
<summary>Sekai.GachaRateChoiceFixedMemberContent · 2</summary>

- [`protected override UniTask CreateNormalRarityContent(CardRarityType rarityType, List<MasterGachaDetail> gachaDetails, int weightSum)`](https://github.com/middlered/sekay/blob/dab2f345c942222ddbc3792a874f02aabf8c67fe/Sekai/GachaRateChoiceFixedMemberContent.cs#L11)
- [`private GachaBehaviourType GetGachaBehaviourType()`](https://github.com/middlered/sekay/blob/dab2f345c942222ddbc3792a874f02aabf8c67fe/Sekai/GachaRateChoiceFixedMemberContent.cs#L224)

</details>

<details>
<summary>Sekai.GachaRateChoiceMemberContent · 2</summary>

- [`protected UniTask CreateContent(CardRarityType rarityType, List<MasterGachaDetail> gachaDetails, int weightSum, float rate)`](https://github.com/middlered/sekay/blob/dab2f345c942222ddbc3792a874f02aabf8c67fe/Sekai/GachaRateChoiceMemberContent.cs#L30)
- [`private UniTask CreateNotSelectedContent(CardRarityType rarityType, List<MasterGachaDetail> gachaDetails, int weightSum)`](https://github.com/middlered/sekay/blob/dab2f345c942222ddbc3792a874f02aabf8c67fe/Sekai/GachaRateChoiceMemberContent.cs#L66)

</details>


## Removed methods

## Methods with over 20% body-summary change (5)

| Type | Method | Unmatched / total lines | Change |
|---|---|---:|---:|
| [Sekai.LongTapEffectView](https://github.com/middlered/sekay/blob/dab2f345c942222ddbc3792a874f02aabf8c67fe/Sekai/LongTapEffectView.cs) | [`public void Setup()`](https://github.com/middlered/sekay/blob/dab2f345c942222ddbc3792a874f02aabf8c67fe/Sekai/LongTapEffectView.cs#L732) | 164/234 | 70.09% |
| [Sekai.LongTapEffectView](https://github.com/middlered/sekay/blob/dab2f345c942222ddbc3792a874f02aabf8c67fe/Sekai/LongTapEffectView.cs) | [`public void Remove(INote note)`](https://github.com/middlered/sekay/blob/dab2f345c942222ddbc3792a874f02aabf8c67fe/Sekai/LongTapEffectView.cs#L673) | 47/71 | 66.20% |
| [Sekai.LongTapEffectView](https://github.com/middlered/sekay/blob/dab2f345c942222ddbc3792a874f02aabf8c67fe/Sekai/LongTapEffectView.cs) | [`public void Excute(float time)`](https://github.com/middlered/sekay/blob/dab2f345c942222ddbc3792a874f02aabf8c67fe/Sekai/LongTapEffectView.cs#L214) | 330/682 | 48.39% |
| [Sekai.LongTapEffectView](https://github.com/middlered/sekay/blob/dab2f345c942222ddbc3792a874f02aabf8c67fe/Sekai/LongTapEffectView.cs) | [`public void Clear()`](https://github.com/middlered/sekay/blob/dab2f345c942222ddbc3792a874f02aabf8c67fe/Sekai/LongTapEffectView.cs#L93) | 82/170 | 48.24% |
| [Sekai.GachaRateChoiceMemberContent](https://github.com/middlered/sekay/blob/dab2f345c942222ddbc3792a874f02aabf8c67fe/Sekai/GachaRateChoiceMemberContent.cs) | [`protected virtual UniTask CreateNormalRarityContent(CardRarityType rarityType, List<MasterGachaDetail> gachaDetails, int weightSum)`](https://github.com/middlered/sekay/blob/dab2f345c942222ddbc3792a874f02aabf8c67fe/Sekai/GachaRateChoiceMemberContent.cs#L49) | 7/27 | 25.93% |
