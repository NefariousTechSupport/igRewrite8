/*
	Copyright (c) 2022-2026, The igLibrary Contributors.
	igLibrary and its libraries are free software: You can redistribute it and
	its libraries under the terms of the Apache License 2.0 as published by
	The Apache Software Foundation.
	Please see the LICENSE file for more details.
*/

using igLibrary.Vfx;


namespace igLibrary
{
	public class CActionEntityData : CEntityData
	{
		// uint _actionEntityFlags is defined in CEntityData
		public uint _actFlags;
		public igHandle _loopEffect; // igVfxEffect
		public igHandle _loopEffectBoltPoint; // CBoltPoint
		public EffectKillType _loopEffectKillType;
		public CAudioArchive _soundBankSfx;
		public CSound _ambientSound;
		public float _ambientSoundMinRepeatDelay;
		public float _ambientSoundMaxRepeatDelay;
	}
}
