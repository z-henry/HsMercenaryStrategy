using System;
using System.Collections.Generic;

namespace HsMercenaryStrategy
{
	
	public class PvpShadowSword : IStrategy
	{

		public (int hand_index, int play_index) GetEnterOrder(List<Mercenary> hand_mercenaries, List<Mercenary> play_mercenaries)
		{
			return (0, play_mercenaries.Count);
		}
		public List<BattleTarget> GetBattleTargets(List<Mercenary> mercenaries, List<Target> targets_opposite, List<Target> targets_friendly)
		{
			List<BattleTarget> list = new List<BattleTarget>();
			Mercenary mercenary = StrategyUtils.FindMercenaryForName("魔像师卡扎库斯", mercenaries);
			Mercenary mercenary2 = StrategyUtils.FindMercenaryForName("鞭笞者特里高雷", mercenaries);
			Mercenary mercenary3 = StrategyUtils.FindMercenaryForName("剑圣萨穆罗", mercenaries);
			Mercenary mercenary4 = StrategyUtils.FindMercenaryForName("塔姆辛·罗姆", mercenaries);
			Mercenary mercenary5 = StrategyUtils.FindMercenaryForName("沃金", mercenaries);
			Mercenary mercenary6 = StrategyUtils.FindMercenaryForName("希尔瓦娜斯·风行者", mercenaries);
			bool flag = mercenary != null && mercenary5 != null;
			if (flag)
			{
				List<BattleTarget> list2 = list;
				BattleTarget battleTarget = new BattleTarget();
				Skill skill = StrategyUtils.FindSkillForName("暗影之爪", mercenary);
				battleTarget.SkillId = ((skill != null) ? skill.Id : -1);
				list2.Add(battleTarget);
			}
			else
			{
				bool flag2 = mercenary != null;
				if (flag2)
				{
					List<BattleTarget> list3 = list;
					BattleTarget battleTarget2 = new BattleTarget();
					Skill skill2 = StrategyUtils.FindSkillForName("构筑魔像", mercenary);
					battleTarget2.SkillId = ((skill2 != null) ? skill2.Id : -1);
					list3.Add(battleTarget2);
				}
			}
			bool flag3 = mercenary2 != null;
			if (flag3)
			{
				Target target = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list4 = list;
				BattleTarget battleTarget3 = new BattleTarget();
				battleTarget3.TargetId = ((target != null) ? target.Id : -1);
				Skill skill3 = StrategyUtils.FindSkillForName("反冲", mercenary2);
				battleTarget3.SkillId = ((skill3 != null) ? skill3.Id : -1);
				list4.Add(battleTarget3);
			}
			bool flag4 = mercenary3 != null;
			if (flag4)
			{
				Target target2 = StrategyUtils.FindMaxHealthTarget(targets_opposite);
				List<BattleTarget> list5 = list;
				BattleTarget battleTarget4 = new BattleTarget();
				battleTarget4.TargetId = ((target2 != null) ? target2.Id : -1);
				Skill skill4 = StrategyUtils.FindSkillForName("镜像", mercenary3);
				battleTarget4.SkillId = ((skill4 != null) ? skill4.Id : -1);
				list5.Add(battleTarget4);
				List<BattleTarget> list6 = list;
				BattleTarget battleTarget5 = new BattleTarget();
				battleTarget5.TargetId = ((target2 != null) ? target2.Id : -1);
				Skill skill5 = StrategyUtils.FindSkillForName("二连击", mercenary3);
				battleTarget5.SkillId = ((skill5 != null) ? skill5.Id : -1);
				list6.Add(battleTarget5);
			}
			bool flag5 = mercenary4 != null;
			if (flag5)
			{
				Target target3 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list7 = list;
				BattleTarget battleTarget6 = new BattleTarget();
				battleTarget6.TargetId = ((target3 != null) ? target3.Id : -1);
				Skill skill6 = StrategyUtils.FindSkillForName("暗影之幕", mercenary4);
				battleTarget6.SkillId = ((skill6 != null) ? skill6.Id : -1);
				list7.Add(battleTarget6);
				List<BattleTarget> list8 = list;
				BattleTarget battleTarget7 = new BattleTarget();
				battleTarget7.TargetId = ((target3 != null) ? target3.Id : -1);
				Skill skill7 = StrategyUtils.FindSkillForName("暗影箭", mercenary4);
				battleTarget7.SkillId = ((skill7 != null) ? skill7.Id : -1);
				list8.Add(battleTarget7);
			}
			bool flag6 = mercenary5 != null;
			if (flag6)
			{
				Target target4 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list9 = list;
				BattleTarget battleTarget8 = new BattleTarget();
				Skill skill8 = StrategyUtils.FindSkillForName("暗影涌动", mercenary5);
				battleTarget8.SkillId = ((skill8 != null) ? skill8.Id : -1);
				list9.Add(battleTarget8);
				List<BattleTarget> list10 = list;
				BattleTarget battleTarget9 = new BattleTarget();
				Skill skill9 = StrategyUtils.FindSkillForName("虚弱诅咒", mercenary5);
				battleTarget9.SkillId = ((skill9 != null) ? skill9.Id : -1);
				list10.Add(battleTarget9);
				List<BattleTarget> list11 = list;
				BattleTarget battleTarget10 = new BattleTarget();
				battleTarget10.TargetId = ((target4 != null) ? target4.Id : -1);
				Skill skill10 = StrategyUtils.FindSkillForName("暗影震击", mercenary5);
				battleTarget10.SkillId = ((skill10 != null) ? skill10.Id : -1);
				list11.Add(battleTarget10);
			}
			bool flag7 = mercenary6 != null;
			if (flag7)
			{
				Target target5 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list12 = list;
				BattleTarget battleTarget11 = new BattleTarget();
				Skill skill11 = StrategyUtils.FindSkillForName("重拾灵魂", mercenary6);
				battleTarget11.SkillId = ((skill11 != null) ? skill11.Id : -1);
				list12.Add(battleTarget11);
				List<BattleTarget> list13 = list;
				BattleTarget battleTarget12 = new BattleTarget();
				battleTarget12.TargetId = ((target5 != null) ? target5.Id : -1);
				Skill skill12 = StrategyUtils.FindSkillForName("女妖之箭", mercenary6);
				battleTarget12.SkillId = ((skill12 != null) ? skill12.Id : -1);
				list13.Add(battleTarget12);
			}
			return list;
		}

		
		public string Name()
		{
			return PvpShadowSword.StrategyName;
		}

		
		public static string StrategyName = "暗影剑";
	}
}
