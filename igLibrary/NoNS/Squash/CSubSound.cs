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
	public class CSubSound : igObject
	{
		public enum CompressionFormat : int
		{
			kDefaultFormat = 0,
			kAac = 1,
			kAdpcm = 2,
			kGcadpcm = 3,
			kFsbMp2 = 4,
			kFsbMp3 = 5,
			kFsbXma = 6,
			kIma4 = 7,
			kWav = 8,
			kXma = 9,
			kExternalSource = 10,
		}

		public string _fileName;
		public CompressionFormat _format;
		public float _volume;
		public int _sampleRate;   // becomes a ushort after SSF
		public int _quality;      // becomes a sbyte after SSF
		public int _channelCount; // becomes a sbyte after SSF
		public bool _looping;
		public uint _externalBufferSize;
		public uint _externalDecodeBufferSamples;
		public igArchive _archive;
		public igSound _parentIgSound;
		public igSound _igSound;
		public uint _sizeInBytes;
		public byte _ref;
		public bool _initialized;
		public bool _dirty;
		public bool _triedLoad;
		public bool _usesVisemes;
	}

	public class CSubSoundList : igTObjectList<CSubSound> {}
}
