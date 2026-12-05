/*
	Copyright (c) 2022-2026, The igLibrary Contributors.
	igLibrary and its libraries are free software: You can redistribute it and
	its libraries under the terms of the Apache License 2.0 as published by
	The Apache Software Foundation.
	Please see the LICENSE file for more details.
*/


namespace igLibrary
{
	public class CSoundAttenuateOnUse : igObject
	{
		public float _staticIntroTime;
		public float _attenuateTime;
		public float _resetTime;
		public float _targetVolume;
		public igTime _startTime;
		public igTime _nextResetTime;
	}
}
