using System.Collections.Generic;
using Newtonsoft.Json;
using ProjectAAA.Utils.DataTable;
using UnityEngine;
using Logger = ProjectAAA.Utils.Logger;

namespace ProjectAAA.SO
{
    [CreateAssetMenu(fileName = "MonsterStatSO", menuName = "Scriptable Objects/DataTable/MonsterStatSO")]
    public class MonsterStatDataTableSO : DataTableSO
    {
        private Dictionary<int, MonsterStatData> _monsterStats = new();
        
        protected override void FromJson(string json)
        {
            List<MonsterStatData> list = JsonConvert.DeserializeObject<List<MonsterStatData>>(json);

            Logger.Assert(list != null, "MonsterStat", "몬스터 노멀 데이터 테이블이 비어있습니다.");
            
            _monsterStats = new Dictionary<int, MonsterStatData>(list.Count);
            foreach (MonsterStatData stat in list)
            {
                _monsterStats.TryAdd(stat.MonsterId, stat);
            }
        }
        
        public MonsterStatData Get(int monsterId)
        {
            if (!_monsterStats.ContainsKey(monsterId))
            {
                Logger.LogError("MonsterStatDataTableSO", $"{monsterId} 데이터가 존재하지 않습니다.");
                return null;
            }
            
            return _monsterStats[monsterId];
        }
    }
}