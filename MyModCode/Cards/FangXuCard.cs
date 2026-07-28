using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MyMod.MyModCode.Cards;
using MyMod.MyModCode.Character;

using MegaCrit.Sts2.Core.ValueProps;
using MyMod.MyModCode.Extensions;
namespace MyMod.MyModCode.Cards;

[Pool(typeof(MyModCardPool))]
public class FangXuCard() : MyModCard(0, CardType.Skill,
    CardRarity.Ancient, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    public override string CustomPortraitPath => $"jianruopanshi.png".BigCardImagePath();
    public override string PortraitPath =>  $"jianruopanshi.png".BigCardImagePath();
    public override string BetaPortraitPath =>  $"jianruopanshi.png".BigCardImagePath();
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {

        Random rand = new Random();
        decimal num = rand.Next(1,999); 
        BlockVar block = new BlockVar(num, ValueProp.SkipHurtAnim);

        await CreatureCmd.GainBlock(base.Owner.Creature, block, play);
    }

    protected override void OnUpgrade()
    {

    }
}