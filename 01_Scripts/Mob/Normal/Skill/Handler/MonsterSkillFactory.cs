using ProjectAAA.Utils;
using ProjectAAA.Utils.DataTable;

namespace ProjectAAA.Mob.Normal
{
    public class MonsterSkillFactory : Singleton<MonsterSkillFactory>
    {
        public MonsterSkillBase Generate(MonsterBase monsterBase, MonsterSkillData data)
        {
            MonsterSkillBase skill = null;
            switch (data.Type)
            {
                case SkillType.Melee:
                    skill = new MonsterMeleeSkill(monsterBase, data);
                    break;
                case SkillType.Ranged:
                    skill = new MonsterRangeSkill(monsterBase, data);
                    break;
                case SkillType.Area:
                    break;
                case SkillType.Jump:
                    skill = new MonsterJumpAttackSkill(monsterBase, data);
                    break;
            }
            return skill;
        }
    }
}