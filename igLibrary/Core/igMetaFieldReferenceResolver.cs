/*
	Copyright (c) 2022-2025, The igLibrary Contributors.
	igLibrary and its libraries are free software: You can redistribute it and
	its libraries under the terms of the Apache License 2.0 as published by
	The Apache Software Foundation.
	Please see the LICENSE file for more details.
*/


namespace igLibrary.Core
{
	public class igMetaFieldReferenceResolver : igReferenceResolver
	{
		public override string? MakeReference(igObject reference, igReferenceResolverContext? ctx)
		{
			igMetaField field = (igMetaField)reference;
			return field._parentMeta._name + "::" + field._fieldName;
		}

		public override igObject? ResolveReference(string reference, igReferenceResolverContext? ctx)
		{
			return igArkCore.GetFieldMetaForObject(reference);
		}
	}
}