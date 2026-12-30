/*
	Copyright (c) 2022-2026, The igLibrary Contributors.
	igLibrary and its libraries are free software: You can redistribute it and
	its libraries under the terms of the Apache License 2.0 as published by
	The Apache Software Foundation.
	Please see the LICENSE file for more details.
*/


namespace igLibrary.Core
{
	[AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = true)]
	sealed class igSerialiseAsAttribute : Attribute
	{
		readonly igArkCore.EGame _game;
		readonly string _name;


		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="game">The game this applies to</param>
		/// <param name="name">The new name of the field</param>
		public igSerialiseAsAttribute(igArkCore.EGame game, string name)
		{
			_game = game;
			_name = name;
		}
		
		public igArkCore.EGame Game => _game;
		public string Name => _name;
	}
}