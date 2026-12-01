using System.Collections.Generic;
using Newtonsoft.Json;
using ProjectAAA.Utils.DataTable;
using UnityEngine;

namespace ProjectAAA.SO.Debug
{
    [CreateAssetMenu(fileName = "MonsterSkillDebugDataGroup", menuName = "Scriptable Objects/DataTable/Debug/MonsterSkill")]
    public class MonsterSkillDebugDataGroup : DebugDataGroup
    {
        [SerializeField] private List<MonsterSkillData> monsterSkills;
        
        protected override void FromJson(string json)
        {
            monsterSkills.Clear();
            monsterSkills = JsonConvert.DeserializeObject<List<MonsterSkillData>>(json);
        }

        public override string ToJson()
        {
            return JsonConvert.SerializeObject(monsterSkills);
        }
    }
}