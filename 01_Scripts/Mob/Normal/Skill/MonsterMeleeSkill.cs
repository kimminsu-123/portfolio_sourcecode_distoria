using Cysharp.Threading.Tasks;
using ProjectAAA.Core.Entity;
using ProjectAAA.Utils;
using ProjectAAA.Utils.DataTable;
using UnityEngine;
using Logger = ProjectAAA.Utils.Logger;

namespace ProjectAAA.Mob.Normal
{
    public class MonsterMeleeSkill : MonsterSkillBase
    {
        public MonsterMeleeSkill(MonsterBase monsterBase, MonsterSkillData skillData) : base(monsterBase, skillData)
        {
        }
        
        public override async UniTask PerformSkill()
        {
            if (TargetColliders.Length > 0)
            {
                HurtBox damageable = TargetColliders[0].GetComponentInChildren<HurtBox>();
                if (damageable != null)
                {
                    Logger.Log("Damageable", $"{damageable.gameObject}!", Color.red);
                    HitInfo hitInfo = new HitInfo()
                    {
                        Hitter = MonsterBase.gameObject,
                        Target = damageable.gameObject,
                        Damage = SkillData.Attack * MonsterBase.AttackFactor
                    };
                    
                    damageable.TakeDamage(hitInfo);
                }
            }
            
            await base.PerformSkill();
        }
    }
}