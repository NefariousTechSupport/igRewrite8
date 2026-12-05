/*
	Copyright (c) 2022-2025, The igLibrary Contributors.
	igLibrary and its libraries are free software: You can redistribute it and
	its libraries under the terms of the Apache License 2.0 as published by
	The Apache Software Foundation.
	Please see the LICENSE file for more details.
*/


using igLibrary.Entity;

namespace igLibrary
{
	public class CEntityData : igEntityData
	{
		public uint _entityFlags = 2879492;
		public uint _actionEntityFlags = 32;
		public EEntityTeam _team;
		public EEntityTeamFaction _teamFaction;
		public float _activationRadius = 600.0f;
		public igObject _tags;
	}
}