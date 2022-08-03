using System;
using System.Collections.Generic;

namespace HsMercenaryStrategy
{
	
	public class PvpArcaneDragon : IStrategy
	{
		
		public List<BattleTarget> GetBattleTargets(List<Mercenary> mercenaries, List<Target> targets_opposite, List<Target> targets_friendly)
		{
			List<BattleTarget> list = new List<BattleTarget>();
			Mercenary 奈法利安 = StrategyUtils.FindMercenaryForName("奈法利安", mercenaries);
			Mercenary 鞭笞者特里高雷 = StrategyUtils.FindMercenaryForName("鞭笞者特里高雷", mercenaries);
			Mercenary 雷诺 = StrategyUtils.FindMercenaryForName("雷诺·杰克逊", mercenaries);
			Mercenary 穆克拉 = StrategyUtils.FindMercenaryForName("穆克拉", mercenaries);
			Mercenary 米尔豪斯 = StrategyUtils.FindMercenaryForName("米尔豪斯·法力风暴", mercenaries);
			Mercenary 凯恩 = StrategyUtils.FindMercenaryForName("凯恩·血蹄", mercenaries);
			Mercenary 珑心 = StrategyUtils.FindMercenaryForName("珑心", mercenaries);
			Mercenary 泰兰德 = StrategyUtils.FindMercenaryForName("泰兰德·语风", mercenaries);
			if (鞭笞者特里高雷 != null)
			{
				List<BattleTarget> list2 = list;
				BattleTarget battleTarget = new BattleTarget();
				Skill skill = StrategyUtils.FindSkillForName("反冲", 鞭笞者特里高雷);
				battleTarget.SkillId = ((skill != null) ? skill.Id : -1);
				list2.Add(battleTarget);
			}
			if (奈法利安 != null)
			{
				Target target = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list3 = list;
				BattleTarget battleTarget2 = new BattleTarget();
				battleTarget2.TargetId = ((target != null) ? target.Id : -1);
				Skill skill2 = StrategyUtils.FindSkillForName("龙人突袭", 奈法利安);
				battleTarget2.SkillId = ((skill2 != null) ? skill2.Id : -1);
				list3.Add(battleTarget2);
			}
			if (穆克拉 != null)
			{
				Target target2 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list4 = list;
				BattleTarget battleTarget3 = new BattleTarget();
				battleTarget3.TargetId = ((target2 != null) ? target2.Id : -1);
				Skill skill3 = StrategyUtils.FindSkillForName("暴食香蕉", 穆克拉);
				battleTarget3.SkillId = ((skill3 != null) ? skill3.Id : -1);
				list4.Add(battleTarget3);
			}
			if (凯恩 != null)
			{
				List<BattleTarget> list5 = list;
				BattleTarget battleTarget4 = new BattleTarget();
				Skill skill4 = StrategyUtils.FindSkillForName("大地践踏", 凯恩);
				battleTarget4.SkillId = ((skill4 != null) ? skill4.Id : -1);
				list5.Add(battleTarget4);
				List<BattleTarget> list6 = list;
				BattleTarget battleTarget5 = new BattleTarget();
				Skill skill5 = StrategyUtils.FindSkillForName("坚韧光环", 凯恩);
				battleTarget5.SkillId = ((skill5 != null) ? skill5.Id : -1);
				list6.Add(battleTarget5);
			}
			if (泰兰德 != null)
			{
				List<BattleTarget> list7 = list;
				BattleTarget battleTarget6 = new BattleTarget();
				Skill skill6 = StrategyUtils.FindSkillForName("奥术齐射", 泰兰德);
				battleTarget6.SkillId = ((skill6 != null) ? skill6.Id : -1);
				list7.Add(battleTarget6);
			}
			if (米尔豪斯 != null)
			{
				Target target3 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list8 = list;
				BattleTarget battleTarget7 = new BattleTarget();
				battleTarget7.TargetId = ((target3 != null) ? target3.Id : -1);
				Skill skill7 = StrategyUtils.FindSkillForName("奥术箭", 米尔豪斯);
				battleTarget7.SkillId = ((skill7 != null) ? skill7.Id : -1);
				list8.Add(battleTarget7);
			}
			if (珑心 != null)
			{
				if (泰兰德 == null && 穆克拉 == null && 奈法利安 == null && 鞭笞者特里高雷 == null && 雷诺 == null && 米尔豪斯 == null)
				{
					Target target4 = StrategyUtils.FindMinHealthTarget(targets_opposite);
					List<BattleTarget> list9 = list;
					BattleTarget battleTarget8 = new BattleTarget();
					battleTarget8.TargetId = ((target4 != null) ? target4.Id : -1);
					Skill skill8 = StrategyUtils.FindSkillForName("天神之息", 珑心);
					battleTarget8.SkillId = ((skill8 != null) ? skill8.Id : -1);
					list9.Add(battleTarget8);
				}
				else
				{
					Target target5 = StrategyUtils.FindMinHealthTarget(targets_opposite);
					List<BattleTarget> list10 = list;
					BattleTarget battleTarget9 = new BattleTarget();
					Skill skill9 = StrategyUtils.FindSkillForName("星火祝福", 珑心);
					battleTarget9.SkillId = ((skill9 != null) ? skill9.Id : -1);
					list10.Add(battleTarget9);
					List<BattleTarget> list11 = list;
					BattleTarget battleTarget10 = new BattleTarget();
					battleTarget10.TargetId = ((target5 != null) ? target5.Id : -1);
					Skill skill10 = StrategyUtils.FindSkillForName("天神之息", 珑心);
					battleTarget10.SkillId = ((skill10 != null) ? skill10.Id : -1);
					list11.Add(battleTarget10);
				}
			}
			if (雷诺 != null)
			{
				Target target6 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list12 = list;
				BattleTarget battleTarget11 = new BattleTarget();
				Skill skill11 = StrategyUtils.FindSkillForName("宝藏是我的", 雷诺);
				battleTarget11.SkillId = ((skill11 != null) ? skill11.Id : -1);
				list12.Add(battleTarget11);
				List<BattleTarget> list13 = list;
				BattleTarget battleTarget12 = new BattleTarget();
				battleTarget12.TargetId = ((target6 != null) ? target6.Id : -1);
				Skill skill12 = StrategyUtils.FindSkillForName("傲人肌肉", 雷诺);
				battleTarget12.SkillId = ((skill12 != null) ? skill12.Id : -1);
				list13.Add(battleTarget12);
			}
			return list;
		}

		
		public string Name()
		{
			return PvpArcaneDragon.StrategyName;
		}

		
		public static string StrategyName = "奥术龙";
	}
}
