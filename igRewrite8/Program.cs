/*
	Copyright (c) 2022-2025, The igCauldron Contributors.
	igCauldron and its libraries are free software: You can redistribute it and
	its libraries under the terms of the Apache License 2.0 as published by
	The Apache Software Foundation.
	Please see the LICENSE file for more details.
*/


using igLibrary.Core;
using igLibrary;
using igRewrite8.Devel;

using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Diagnostics;

namespace igRewrite8
{
	public static class Program
	{
		public static void Main(string[] args)
		{
			DumpToyDataToRunes(args); return;
			//DumpAllArchives(args); return;
			//ReadFromTextFile(args); return;
			//TestArchives(args); return;

			igArkCore.ReadFromFile(igArkCore.EGame.EV_SkylandersSuperchargers);

			igFileContext.Singleton.Initialize(args[0]);

			TypeBuilder item = igArkCore.GetNewTypeBuilder("notAComponent");
			TypeBuilder list = igArkCore.GetNewTypeBuilder("notAComponentList");
			TypeBuilder reference = igArkCore.GetNewTypeBuilder("notAnEntity");

			item.SetParent(typeof(igObject));
			list.SetParent(typeof(igTObjectList<>).MakeGenericType(item));

			item.DefineField("_refToEntity", reference, FieldAttributes.Public);
			reference.DefineField("_refToItem", list, FieldAttributes.Public);

			//item has to come before list

			reference.CreateType();
			item.CreateType();
			list.CreateType();

			return;
		}

		class RunesToyData
		{
			public class Variant
			{
				public int decoId = 0;
				public int yearCode = 0;
				public bool lightcore = false;
				public bool fullAltDeco = false;
				public bool wowPow = false;
				public Dictionary<string, string> variantText = new Dictionary<string, string>();
				public Dictionary<string, string> toyName = new Dictionary<string, string>();
			}

			public int toyId;
			public Dictionary<string, string> toyName = new Dictionary<string, string>();
			public int element;
			public List<Variant> variants = new List<Variant>();
		}

		private static void DumpToyDataToRunes(string[] args)
		{
			igAlchemyCore.InitializeSystems();

			igArkCore.ReadFromXmlFile(igArkCore.EGame.EV_SkylandersImaginators);

			igFileContext.Singleton.Initialize(args[0]);

			igFileContext.Singleton.LoadArchive("data:/archives/permanent.pak");

			//igFileContext.Singleton.Open("packages:/generated/packageXmls/permanent_pkg.igz", igFileContext.GetOpenFlags(FileAccess.Read, FileMode.Open), out igFileDescriptor fd, igBlockingType.kBlocking, igFileWorkItem.Priority.kPriorityNormal);

			igObjectDirectory? dir = igObjectStreamManager.Singleton.Load("packages:/generated/packageXmls/permanent_pkg.igz");
			Debug.Assert(dir != null);

			string[] languages = new string[]
			{
				"en", "fr", "it", "de", "es", "mx",
				"nl", "da", "sv", "fi", "no", "pt"
			};

			igMetaObject? toydataType = igArkCore.GetObjectMeta("CToyData");
			igMetaObject? vidListType = igArkCore.GetObjectMeta("CVariantIdentifierList");
			igMetaObject? vidType = igArkCore.GetObjectMeta("CVariantIdentifier");

			Debug.Assert(toydataType != null);
			Debug.Assert(vidListType != null);
			Debug.Assert(vidType     != null);

			toydataType.GatherDependancies();
			vidListType.GatherDependancies();
			vidType.GatherDependancies();
			igArkCore.FlushPendingTypes();

			Debug.Assert(toydataType._vTablePointer != null);
			Debug.Assert(vidListType._vTablePointer != null);
			Debug.Assert(vidType._vTablePointer     != null);

			FieldInfo? ttField = toydataType._vTablePointer.GetField("_toyId");
			FieldInfo? etField = toydataType._vTablePointer.GetField("_elementType");
			FieldInfo? tnField = toydataType._vTablePointer.GetField("_toyName");
			FieldInfo? varField = toydataType._vTablePointer.GetField("_variants");

			FieldInfo? decoField = vidType._vTablePointer.GetField("_decoId");
			FieldInfo? ycField = vidType._vTablePointer.GetField("_yearCode");
			FieldInfo? lcField = vidType._vTablePointer.GetField("_lightCoreFlag");
			FieldInfo? fadField = vidType._vTablePointer.GetField("_fullAltDecoFlag");
			FieldInfo? wowField = vidType._vTablePointer.GetField("_wowPowFlag");
			FieldInfo? varTxtField = vidType._vTablePointer.GetField("_variantText");
			FieldInfo? varTnField = vidType._vTablePointer.GetField("_toyName");

			Debug.Assert(ttField != null);
			Debug.Assert(etField != null);
			Debug.Assert(tnField != null);
			Debug.Assert(varField != null);
			Debug.Assert(decoField != null);
			Debug.Assert(ycField != null);
			Debug.Assert(lcField != null);
			Debug.Assert(fadField != null);
			Debug.Assert(wowField != null);
			Debug.Assert(varTxtField != null);
			Debug.Assert(varTnField != null);

			Dictionary<igObject, RunesToyData> runesToyDatas = new Dictionary<igObject, RunesToyData>();
			Dictionary<igObject, RunesToyData.Variant> runesVariants = new Dictionary<igObject, RunesToyData.Variant>();

			igStringRefList list = (igStringRefList)dir._objectList[0];

			for(int i = 0; i < list._count; i += 2)
			{
				if(list[i] == "igx_file")
				{
					if(list[i+1].Contains("toydata"))
					{
						igObjectDirectory? toydataDir = igObjectStreamManager.Singleton.Load(list[i+1]);
						Debug.Assert(toydataDir != null);
						for(int j = 0; j < toydataDir._objectList._count; j++)
						{
							if(toydataDir._objectList[j].GetMeta().CanBeAssignedTo(toydataType))
							{
								igObject toydataObject = toydataDir._objectList[j];
								RunesToyData runesToy = new RunesToyData();
								runesToy.toyId = (int)ttField.GetValue(toydataObject)!;
								runesToy.element = (int)etField.GetValue(toydataObject)!;
								string? toyName = (string?)tnField.GetValue(toydataObject)!;
								foreach (string langcode in languages)
								{
									runesToy.toyName.Add(langcode, toyName);
								}
								IigDataList? variants = (IigDataList?)varField.GetValue(toydataObject)!;
								if (variants != null)
								{
									for(int v = 0; v < variants.GetCount(); v++)
									{
										igObject variant = (igObject)variants.GetObject(v);
										RunesToyData.Variant runesVariant = new RunesToyData.Variant();
										runesVariant.decoId      = (int)decoField.GetValue(variant)!;
										runesVariant.yearCode    = (int)ycField.GetValue(variant)!;
										runesVariant.lightcore   = (bool)lcField.GetValue(variant)!;
										runesVariant.fullAltDeco = (bool)fadField.GetValue(variant)!;
										runesVariant.wowPow      = (bool)wowField.GetValue(variant)!;
										string? variantToyName   = (string?)varTnField.GetValue(variant)!;
										string? variantText      = (string?)varTxtField.GetValue(variant)!;
										foreach (string langcode in languages)
										{
											runesVariant.toyName.Add(langcode, variantToyName);
											runesVariant.variantText.Add(langcode, variantText);
										}
										runesToy.variants.Add(runesVariant);
										runesVariants.Add(variant, runesVariant);
									}
								}
								runesToyDatas.Add(toydataObject, runesToy);
							}
						}

						foreach (string langcode in languages)
						{
							string langFilePath = list[i+1].Remove(list[i+1].Length - 4) + "_" + langcode + ".lng";

							try
							{
								igObjectDirectory? toydataLangDir = igObjectStreamManager.Singleton.Load(langFilePath);
								Debug.Assert(toydataLangDir != null);
								for(int j = 0; j < toydataLangDir._objectList._count; j++)
								{
									if(toydataLangDir._objectList[j] is igLocalizedStringDataList localData)
									{
										for(int l = 0; l < localData._count; l++)
										{
											igObject? target = localData[l]._object.GetObjectAlias<igObject>();
											Debug.Assert(target != null);

											Type? t = target.GetType();

											FieldInfo? stringField = localData[l]._field._fieldHandle;
											Debug.Assert(stringField != null);

											if (runesToyDatas.TryGetValue(target, out RunesToyData? targetToyData))
											{
												if (stringField == tnField)
												{
													targetToyData.toyName[langcode] = localData[l]._string;
												}
											}
											if (runesVariants.TryGetValue(target, out RunesToyData.Variant? targetVariant))
											{
												if (stringField == varTnField)
												{
													targetVariant.toyName[langcode] = localData[l]._string;
												}
												if (stringField == varTxtField)
												{
													targetVariant.variantText[langcode] = localData[l]._string;
												}
											}
										}
									}
								}
							}
							catch(IOException){}
						}
					}
				}
			}

			List<RunesToyData> sortedToys = runesToyDatas.Values.OrderBy(x => x.toyId).ToList();
			StreamWriter f = File.CreateText("runes.yaml");
			f.WriteLine("list:");
			for(int i = 0; i < sortedToys.Count; i++)
			{
				RunesToyData runesToyData = sortedToys[i];
				f.WriteLine("  - toyId: {0}", runesToyData.toyId);
				f.WriteLine("    toyName:");
				foreach (KeyValuePair<string, string> kvp in runesToyData.toyName)
				{
					f.WriteLine("      {0}: {1}", kvp.Key, kvp.Value);
				}
				f.WriteLine("    element: {0}", runesToyData.element);
				f.WriteLine("    variants:");
				for(int j = 0; j < runesToyData.variants.Count; j++)
				{
					RunesToyData.Variant variant = runesToyData.variants[j];
					f.WriteLine("    - decoId: {0}",      variant.decoId);
					f.WriteLine("      yearCode: {0}",    variant.yearCode);
					f.WriteLine("      lightcore: {0}",   variant.lightcore   ? "True" : "False");
					f.WriteLine("      fullAltDeco: {0}", variant.fullAltDeco ? "True" : "False");
					f.WriteLine("      wowPow: {0}",      variant.wowPow      ? "True" : "False");
					f.WriteLine("      variantText:");
					foreach (KeyValuePair<string, string> kvp in variant.variantText)
					{
						f.WriteLine("        {0}: {1}", kvp.Key, kvp.Value);
					}
					f.WriteLine("      toyName:");
					foreach (KeyValuePair<string, string> kvp in variant.toyName)
					{
						f.WriteLine("        {0}: {1}", kvp.Key, kvp.Value);
					}
				}
			}
			f.Close();
			return;
		}
		private static void DumpAllArchives(string[] args)
		{
			igFileContext.Singleton.Initialize(args[0]);
			DirectoryInfo di = new DirectoryInfo(args[0]);
			FileInfo[] archiveFilePaths = di.GetFiles("*.iga*");
			for(int i = 0; i < archiveFilePaths.Length; i++)
			{
				string fileName = Path.GetFileName(archiveFilePaths[i].FullName);
				igArchive arc = igFileContext.Singleton.LoadArchive(fileName);
				for(int j = 0; j < arc._files.Count; j++)
				{
					string outputPath = Path.Combine(args[1], arc._files[j]._logicalName);
					Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
					FileStream fs = File.Create(outputPath);
					arc.Decompress(arc._files[j], fs);
					fs.Flush();
					fs.Close();
				}
			}
			return;
		}
		private static void ReadFromTextFile(string[] args)
		{
			TextParser parser = new TextParser();
			parser.ReadMetaEnumFile(args[0]);
			parser.ReadMetaFieldFile(args[1]);
			parser.ReadMetaObjectFile(args[2]);	//regular one
			//parser.ReadMetaObjectFile(args[3]);	//extra one
			
			igArkCore.WriteToFile(igArkCore.EGame.EV_SkylandersSuperchargers);
			
			igArkCore.Reset();
		}
		private static void TestArchives(string[] args)
		{
			igFileContext.Singleton.Initialize(args[0]);
			igArchive archive = new igArchive();
			archive.Open("archives/permanent.backup.pak", igBlockingType.kMayBlock);
			for(int i = 0; i < archive._files.Count; i++)
			{
				MemoryStream uwu = new MemoryStream();
				archive.Decompress(archive._files[0], uwu);
				archive.Compress(archive._files[0], uwu);
				uwu.Close();
			}
			archive.Save("test.pak");
			return;
		}
	}
}