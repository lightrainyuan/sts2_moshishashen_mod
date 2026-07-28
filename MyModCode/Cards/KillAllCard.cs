using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MyMod.MyModCode.Cards;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models.CardPools;
using BaseLib.Cards;
using MyMod.MyModCode.Character;

namespace MyMod.MyModCode.Cards;

[Pool(typeof(MyModCardPool))]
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
                #pragma warning disable CS4014
                Log.Debug("这里执行了循环");
                Random rand = new Random();
                int num = rand.Next(1, 999); 

                DamageCmd.Attack(num)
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