using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MyMod.MyModCode.Cards;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace MyMod.MyModCode.Cards;

[Pool(typeof(ColorlessCardPool))]
public class KillAllCard() : MyModCard(0, CardType.Attack,
    CardRarity.Basic, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];
    
    //卡牌稀有度
    private const CardRarity rarity = CardRarity.Rare;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        
        if (CombatState != null && CombatState.Enemies.Count>0)
        {
            await base.OnPlay(choiceContext, play);
            foreach (var enemy in CombatState.Enemies)
            {
                #pragma warning disable CS4014
                Log.Debug("这里执行了循环");
                DamageCmd.Attack(99999)
                    .FromCard(this)
                    .Targeting(enemy)
                    .Execute(choiceContext);
                #pragma warning restore CS4014
            }
        }
        
        
    }

    

    protected override void OnUpgrade()
    {

    }
}