using System.Collections.Generic;
using Newtonsoft.Json;
using ProjectAAA.Utils.DataTable;
using UnityEngine;

namespace ProjectAAA.SO.Debug
{
    [CreateAssetMenu(fileName = "MonsterStatDebugDataGroup", menuName = "Scriptable Objects/DataTable/Debug/MonsterStat")]
    public class MonsterStatDebugDataGroup : DebugDataGroup
    {
        [SerializeField] private List<MonsterStatData> monsterStats;
        
        protected override void FromJson(string json)
        {
            monsterStats.Clear();
            monsterStats = JsonConvert.DeserializeObject<List<MonsterStatData>>(json);
        }

        public override string ToJson()
        {
            return JsonConvert.SerializeObject(monsterStats);
        }
    }
}