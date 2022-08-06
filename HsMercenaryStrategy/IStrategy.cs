using System;
using System.Collections.Generic;

namespace HsMercenaryStrategy
{
	
	public interface IStrategy
	{
		
		List<BattleTarget> GetBattleTargets(List<Mercenary> mercenaries, List<Target> targets_opposite, List<Target> targets_friendly);

		
		string Name();
	}
}
