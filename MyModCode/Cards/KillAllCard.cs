using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MyMod.MyModCode.Cards;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Logging;

namespace MyMod.MyModCode.Cards;

  
public class KillAllCard() : MyModCard(0, CardType.Attack,
    CardRarity.Basic, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        
        if (CombatState != null && CombatState.Enemies.Count>0)
        {
            await base.OnPlay(choiceContext, play);
            foreach (var enemy in CombatState.Enemies)
            {
                Log.Debug("这里执行了循环");
                DamageCmd.Attack(99999)
                    .FromCard(this)
                    .Targeting(enemy)
                    .Execute(choiceContext);
            }
        }
        
        
    }

    

    protected override void OnUpgrade()
    {

    }
}