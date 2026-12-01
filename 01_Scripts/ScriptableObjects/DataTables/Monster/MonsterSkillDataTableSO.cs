using System.Collections.Generic;
using Newtonsoft.Json;
using ProjectAAA.Utils.DataTable;
using UnityEngine;
using Logger = ProjectAAA.Utils.Logger;

namespace ProjectAAA.SO
{
    [CreateAssetMenu(fileName = "MonsterSkillSO", menuName = "Scriptable Objects/DataTable/MonsterSkillSO")]
    public class MonsterSkillDataTableSO : DataTableSO
    {
        private Dictionary<int, SortedList<int, MonsterSkillData>> _monsterSkills;

        protected override void FromJson(string json)
        {
            List<MonsterSkillData> skills = JsonConvert.DeserializeObject<List<MonsterSkillData>>(json);

            _monsterSkills = new Dictionary<int, SortedList<int, MonsterSkillData>>(skills.Count);
            foreach (MonsterSkillData skill in skills)
            {
                AddSkill(skill);
            }
        }

        public SortedList<int, MonsterSkillData> GetSkills(int monsterId)
        {
            _monsterSkills.TryGetValue(monsterId, out SortedList<int, MonsterSkillData> skills);
            return skills;
        }

        private void AddSkill(MonsterSkillData skillData)
        {
            int id = skillData.MonsterId;
            if (!_monsterSkills.ContainsKey(id))
            {
                _monsterSkills[id] = new SortedList<int, MonsterSkillData>();
            }
            _monsterSkills[id].Add(skillData.Seq, skillData);
        }
    }
}