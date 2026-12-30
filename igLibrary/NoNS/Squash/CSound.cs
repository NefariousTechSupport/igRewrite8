/*
	Copyright (c) 2022-2026, The igLibrary Contributors.
	igLibrary and its libraries are free software: You can redistribute it and
	its libraries under the terms of the Apache License 2.0 as published by
	The Apache Software Foundation.
	Please see the LICENSE file for more details.
*/

using igLibrary.Audio;


namespace igLibrary
{
	public class CSound : igObject
	{
		public uint _soundFlags;
		public uint _runtimeSoundFlags;
		public CSoundInstanceHandleList _currentlyPlayingSounds;
		public igTime _lastPlayTime;
		public igIntList _orderToPlayList;
		public string _name;
		public float _startTime;
		public byte _playPercentage;
		public byte _maxPlaybacks;
		public byte _priority;
		public byte _pitch;
		public byte _pitchRandomnessRange;
		public byte _duckingGroup;
		public float _delay;
		public string _soundGroupName;
		public igHandle _dspOverrideSet;
		public igSoundUpdateMethodList _dynamicUpdateData;
		public CSubSoundList _subSoundList;
		public int _numSubSoundsToLoad;
		public float _volume;
		public float _volumeRandomnessRange;
		public float _fadeIn;
		public float _fadeOut;
		public string _channelGroupName;
		public float _duckingAmount;
		public float _cooldown;
		public CSoundAttenuateOnUse _attenuateOnUse;
		public float _min3d;
		public float _max3d;
		public float _coneInsideAngle;
		public float _coneOutsideAngle;
		public float _coneOutsideLevel;
		public float _delayRandomnessRange;
		public CSpeakerVolumes _speakerVolumes;
		public object? _additionalSoundsToPlay; // This is either a CSoundHandleList or a CSoundHandleOrNameList
		public igHandle _nextSound;
		public bool _edcSynced;
		public bool _movieSynced;
		public bool _trackPCMVolume;
		public igHandle _channelGroup;
		public igHandle _soundGroup;
		public bool _shouldLoad;
		public bool _looping;
		public ESoundPauseType _pauseType;
		public EPlayBehavior _playBehavior;
		public EPlayFeature _playFeature;
		public bool _useDuckingGainDirectly;
		public bool _duckingInverted;
		public bool _canBeDucked;
		public ESound3dBehavior _threeDBehavior;
		public bool _streaming;
		public bool _playingAdditionalSounds;
		public bool _initialized;
		public bool _isStreamed;
		public bool _loadInVram;
		public bool _mute;
		public bool _solo;
	}

	public class CSoundHandleList : igSmartHandleList {}
}
