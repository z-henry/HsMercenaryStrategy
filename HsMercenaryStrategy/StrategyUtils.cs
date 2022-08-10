using System;
using System.Collections.Generic;
using System.Linq;

namespace HsMercenaryStrategy
{

	public static class StrategyUtils
	{

		public static Mercenary FindMercenaryForName(string name, List<Mercenary> mercenaries)
		{
			return mercenaries.Find((Mercenary m) => m.Name == name);
		}
		public static int FindMercenaryIndexForName(string name, List<Mercenary> mercenaries)
		{
			return mercenaries.FindIndex((Mercenary m) => m.Name == name);
		}


		public static Skill FindSkillForName(string name, Mercenary mercenary)
		{
			return mercenary.Skills.Find((Skill s) => s.Name == name);
		}


		public static Target FindSlowestTarget(List<Target> targetEntities)
		{
			if (targetEntities.Count > 0)
			{
				int speed = targetEntities.Max((Target i) => i.Speed);
				return targetEntities.Find((Target i) => i.Speed == speed);
			}
			return null;
		}


		public static Target FindMaxHealthTarget(List<Target> targetEntities)
		{
			if (targetEntities.Count > 0)
			{
				int health = targetEntities.Max((Target i) => i.Health);
				return targetEntities.Find((Target i) => i.Health == health);
			}
			return null;
		}


		public static Target FindMinHealthTarget(List<Target> targetEntities)
		{
			if (targetEntities.Count > 0)
			{
				int health = Enumerable.Min<Target>(targetEntities, (Target i) => i.Health);
				return targetEntities.Find((Target i) => i.Health == health);
			}
			return null;
		}

		public static Target FindMaxLossHealthTarget(List<Target> targetEntities)
		{
			if (targetEntities.Count > 0)
			{
				int losshealth = Enumerable.Max<Target>(targetEntities, (Target i) => i.DefHealth - i.Health);
				if (losshealth > 0)
					return targetEntities.Find((Target i) => i.DefHealth - i.Health == losshealth);
			}
			return null;
		}
		public static Target FindSpecNameTarget(string name, List<Target> targetEntities)
		{
			if (targetEntities.Count > 0)
			{
				return targetEntities.Find((Target i) => i.Name == name);
			}
			return null;
		}
		public static int GetTargetId(List<Target> targetEntities)
		{
			foreach (var target in targetEntities)
			{
				if (target == null)
					continue;

				if (target.Enable == false)
					continue;

				return target.Id;
			}
			return -1;
		}
	}
}
