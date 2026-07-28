using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MyMod.MyModCode.Cards;
using MegaCrit.Sts2.Core.Logging;
using MyMod.MyModCode.Character;

namespace MyMod.MyModCode.Cards;

[Pool(typeof(MyModCardPool))]
public class ShuiShouYiPaoCard() : MyModCard(0,
    CardType.Attack, CardRarity.Basic,
    TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        //丢弃手中所有指定卡牌
        //1、获取手中所有卡牌
        GD.Print("日志里有吗？");
        
    }

    protected override void OnUpgrade()
    {

    }
}