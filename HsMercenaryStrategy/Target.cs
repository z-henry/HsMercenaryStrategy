using System.Collections.Generic;

namespace HsMercenaryStrategy
{
	public enum TAG_ROLE
	{
		INVALID,
		CASTER,
		FIGHTER,
		TANK,
		NEUTRAL
	}
	
	public class Target
	{
		public int Id = -1;
		public string Name;
		public int Health;
		public int Speed;
		public int DefHealth;
		public int Attack;
		public TAG_ROLE Role;
		public bool Enable;
		public List<Skill> Skills;
	}
}
