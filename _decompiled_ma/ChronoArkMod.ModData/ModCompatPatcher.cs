using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Collections.Generic;
using UnityEngine;

namespace ChronoArkMod.ModData;

public static class ModCompatPatcher
{
	private class IgnoreFailureResolver : BaseAssemblyResolver
	{
		private readonly HashSet<string> _registeredPaths = new HashSet<string>();

		public void TryAddSearchDirectory(string path)
		{
			if (!string.IsNullOrEmpty(path) && Directory.Exists(path) && _registeredPaths.Add(path))
			{
				AddSearchDirectory(path);
			}
		}

		public override AssemblyDefinition Resolve(AssemblyNameReference name)
		{
			try
			{
				return base.Resolve(name);
			}
			catch
			{
				return null;
			}
		}

		public override AssemblyDefinition Resolve(AssemblyNameReference name, ReaderParameters parameters)
		{
			try
			{
				return base.Resolve(name, parameters);
			}
			catch
			{
				return null;
			}
		}
	}

	private static readonly HashSet<string> SkipPrefixes = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Mono", "0Harmony", "MonoMod", "System", "mscorlib", "netstandard", "Unity" };

	private static Dictionary<string, bool> _gameTypeCache;

	private static IgnoreFailureResolver _sharedResolver;

	private static Dictionary<string, bool> GameTypeCache
	{
		get
		{
			if (_gameTypeCache != null)
			{
				return _gameTypeCache;
			}
			_gameTypeCache = new Dictionary<string, bool>();
			try
			{
				Type[] types = typeof(SaveManager).Assembly.GetTypes();
				foreach (Type type in types)
				{
					if (!type.IsNested && !string.IsNullOrEmpty(type.Name))
					{
						_gameTypeCache[type.Name] = type.IsValueType;
					}
				}
			}
			catch (ReflectionTypeLoadException ex)
			{
				Type[] types = ex.Types;
				foreach (Type type2 in types)
				{
					if (type2 != null && !type2.IsNested && !string.IsNullOrEmpty(type2.Name))
					{
						_gameTypeCache[type2.Name] = type2.IsValueType;
					}
				}
			}
			return _gameTypeCache;
		}
	}

	private static IgnoreFailureResolver GetResolver(string modAssembliesPath)
	{
		if (_sharedResolver == null)
		{
			_sharedResolver = new IgnoreFailureResolver();
			string location = typeof(SaveManager).Assembly.Location;
			if (!string.IsNullOrEmpty(location))
			{
				_sharedResolver.TryAddSearchDirectory(Path.GetDirectoryName(location));
			}
			string dataPath = Application.dataPath;
			_sharedResolver.TryAddSearchDirectory(Path.Combine(dataPath, "Managed"));
			_sharedResolver.TryAddSearchDirectory(Path.Combine(dataPath, "..", "Library", "ScriptAssemblies"));
		}
		if (!string.IsNullOrEmpty(modAssembliesPath))
		{
			_sharedResolver.TryAddSearchDirectory(modAssembliesPath);
		}
		return _sharedResolver;
	}

	public static byte[] PatchAssemblyBytes(byte[] dllBytes, string fileName, string modId)
	{
		return PatchAssemblyBytes(dllBytes, fileName, modId, null);
	}

	public static byte[] PatchAssemblyBytes(byte[] dllBytes, string fileName, string modId, string modAssembliesPath)
	{
		if (ShouldSkip(fileName))
		{
			return dllBytes;
		}
		try
		{
			using MemoryStream stream = new MemoryStream(dllBytes);
			using AssemblyDefinition assemblyDefinition = AssemblyDefinition.ReadAssembly(stream, new ReaderParameters
			{
				ReadWrite = false,
				ReadingMode = ReadingMode.Immediate,
				AssemblyResolver = GetResolver(modAssembliesPath)
			});
			HashSet<string> hashSet = new HashSet<string>();
			int num = 0;
			int num2 = 0;
			foreach (ModuleDefinition module in assemblyDefinition.Modules)
			{
				num += FixAllTypeReferences(module, hashSet);
				if (hashSet.Count > 0)
				{
					num2 += FixAllOpcodes(module, hashSet);
				}
			}
			if (num + num2 > 0)
			{
				try
				{
					using MemoryStream memoryStream = new MemoryStream();
					assemblyDefinition.Write(memoryStream);
					Debug.Log(string.Format("[ModCompatPatcher] {0}/{1}: {2} typeref, {3} opcode ({4})", modId, fileName, num, num2, string.Join(", ", hashSet)));
					return memoryStream.ToArray();
				}
				catch (Exception ex)
				{
					Debug.LogWarning("[ModCompatPatcher] " + modId + "/" + fileName + ": Write failed (" + ex.Message + "), loading original");
					return dllBytes;
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.LogWarning("[ModCompatPatcher] " + modId + "/" + fileName + " failed: " + ex2.Message);
		}
		return dllBytes;
	}

	private static bool ShouldSkip(string fileName)
	{
		int num = fileName.IndexOf('.');
		string item = ((num > 0) ? fileName.Substring(0, num) : fileName);
		return SkipPrefixes.Contains(item);
	}

	private static bool NeedsPatch(TypeReference typeRef)
	{
		if (typeRef == null || !typeRef.IsValueType || typeRef.Scope?.Name != "Assembly-CSharp")
		{
			return false;
		}
		if (GameTypeCache.TryGetValue(typeRef.Name, out var value))
		{
			return !value;
		}
		return false;
	}

	private static bool FixType(TypeReference typeRef, HashSet<string> patchedTypes)
	{
		if (!NeedsPatch(typeRef))
		{
			return false;
		}
		typeRef.IsValueType = false;
		patchedTypes.Add(typeRef.Name);
		return true;
	}

	private static bool IsPatchedType(TypeReference typeRef, HashSet<string> patchedTypes)
	{
		if (typeRef?.Scope?.Name == "Assembly-CSharp")
		{
			return patchedTypes.Contains(typeRef.Name);
		}
		return false;
	}

	private static int FixMethodSignature(MethodReference methodRef, HashSet<string> patchedTypes)
	{
		int num = (FixType(methodRef.ReturnType, patchedTypes) ? 1 : 0);
		foreach (ParameterDefinition parameter in methodRef.Parameters)
		{
			num += (FixType(parameter.ParameterType, patchedTypes) ? 1 : 0);
		}
		return num;
	}

	private static TypeReference GetNullableInner(TypeReference typeRef, HashSet<string> patchedTypes)
	{
		if (typeRef is GenericInstanceType genericInstanceType && genericInstanceType.ElementType.FullName == "System.Nullable`1" && genericInstanceType.GenericArguments.Count == 1)
		{
			TypeReference typeReference = genericInstanceType.GenericArguments[0];
			if (IsPatchedType(typeReference, patchedTypes) || NeedsPatch(typeReference))
			{
				return typeReference;
			}
		}
		return null;
	}

	private static TypeReference GetNullableInnerFromMethod(MethodReference methodRef, HashSet<string> patchedTypes)
	{
		return GetNullableInner(methodRef.DeclaringType, patchedTypes);
	}

	private static TypeReference UnwrapNullable(TypeReference typeRef, HashSet<string> patchedTypes)
	{
		TypeReference nullableInner = GetNullableInner(typeRef, patchedTypes);
		if (nullableInner != null)
		{
			FixType(nullableInner, patchedTypes);
		}
		return nullableInner;
	}

	private static int FixAllTypeReferences(ModuleDefinition module, HashSet<string> patchedTypes)
	{
		int num = 0;
		foreach (TypeReference typeReference2 in module.GetTypeReferences())
		{
			if (FixType(typeReference2, patchedTypes))
			{
				num++;
			}
		}
		foreach (MemberReference memberReference in module.GetMemberReferences())
		{
			if (memberReference is FieldReference fieldReference)
			{
				if (FixType(fieldReference.FieldType, patchedTypes))
				{
					num++;
				}
				TypeReference typeReference = UnwrapNullable(fieldReference.FieldType, patchedTypes);
				if (typeReference != null)
				{
					fieldReference.FieldType = typeReference;
					num++;
				}
			}
			else if (memberReference is MethodReference methodRef)
			{
				num += FixMethodSignatureWithNullable(methodRef, patchedTypes);
			}
		}
		foreach (TypeDefinition type in module.Types)
		{
			num += FixInlineTypeRefs(type, patchedTypes);
		}
		return num;
	}

	private static int FixMethodSignatureWithNullable(MethodReference methodRef, HashSet<string> patchedTypes)
	{
		int num = FixMethodSignature(methodRef, patchedTypes);
		TypeReference typeReference = UnwrapNullable(methodRef.ReturnType, patchedTypes);
		if (typeReference != null)
		{
			methodRef.ReturnType = typeReference;
			num++;
		}
		foreach (ParameterDefinition parameter in methodRef.Parameters)
		{
			TypeReference typeReference2 = UnwrapNullable(parameter.ParameterType, patchedTypes);
			if (typeReference2 != null)
			{
				parameter.ParameterType = typeReference2;
				num++;
			}
		}
		return num;
	}

	private static int FixInlineTypeRefs(TypeDefinition typeDef, HashSet<string> patchedTypes)
	{
		int num = 0;
		foreach (MethodDefinition method in typeDef.Methods)
		{
			if (!method.HasBody)
			{
				continue;
			}
			if (method.Body.HasVariables)
			{
				foreach (VariableDefinition variable in method.Body.Variables)
				{
					if (FixType(variable.VariableType, patchedTypes))
					{
						num++;
					}
					TypeReference typeReference = UnwrapNullable(variable.VariableType, patchedTypes);
					if (typeReference != null)
					{
						variable.VariableType = typeReference;
						num++;
					}
				}
			}
			foreach (Instruction instruction in method.Body.Instructions)
			{
				if (instruction.Operand is MethodReference methodRef)
				{
					num += FixMethodSignatureWithNullable(methodRef, patchedTypes);
				}
				if (instruction.Operand is FieldReference fieldReference)
				{
					if (FixType(fieldReference.FieldType, patchedTypes))
					{
						num++;
					}
					TypeReference typeReference2 = UnwrapNullable(fieldReference.FieldType, patchedTypes);
					if (typeReference2 != null)
					{
						fieldReference.FieldType = typeReference2;
						num++;
					}
				}
			}
		}
		foreach (TypeDefinition nestedType in typeDef.NestedTypes)
		{
			num += FixInlineTypeRefs(nestedType, patchedTypes);
		}
		return num;
	}

	private static int FixAllOpcodes(ModuleDefinition module, HashSet<string> patchedTypes)
	{
		int num = 0;
		foreach (TypeDefinition type in module.Types)
		{
			num += FixTypeOpcodes(type, patchedTypes);
		}
		return num;
	}

	private static int FixTypeOpcodes(TypeDefinition typeDef, HashSet<string> patchedTypes)
	{
		int num = 0;
		foreach (MethodDefinition method in typeDef.Methods)
		{
			if (method.HasBody)
			{
				num += FixMethodOpcodes(method, patchedTypes);
			}
		}
		foreach (TypeDefinition nestedType in typeDef.NestedTypes)
		{
			num += FixTypeOpcodes(nestedType, patchedTypes);
		}
		return num;
	}

	private static int FixMethodOpcodes(MethodDefinition method, HashSet<string> patchedTypes)
	{
		int num = 0;
		Mono.Cecil.Cil.MethodBody body = method.Body;
		ILProcessor iLProcessor = body.GetILProcessor();
		HashSet<int> hashSet = new HashSet<int>();
		if (body.HasVariables)
		{
			foreach (VariableDefinition variable in body.Variables)
			{
				if (IsPatchedType(variable.VariableType, patchedTypes))
				{
					hashSet.Add(variable.Index);
				}
			}
		}
		Collection<Instruction> instructions = body.Instructions;
		for (int i = 0; i < instructions.Count; i++)
		{
			Instruction instruction = instructions[i];
			if (instruction.OpCode == OpCodes.Ldflda && instruction.Operand is FieldReference fieldReference && IsPatchedType(fieldReference.FieldType, patchedTypes))
			{
				instruction.OpCode = OpCodes.Ldfld;
				num++;
			}
			if (instruction.OpCode == OpCodes.Ldsflda && instruction.Operand is FieldReference fieldReference2 && IsPatchedType(fieldReference2.FieldType, patchedTypes))
			{
				instruction.OpCode = OpCodes.Ldsfld;
				num++;
			}
			if ((instruction.OpCode == OpCodes.Ldloca || instruction.OpCode == OpCodes.Ldloca_S) && instruction.Operand is VariableDefinition variableDefinition && hashSet.Contains(variableDefinition.Index))
			{
				instruction.OpCode = ((instruction.OpCode == OpCodes.Ldloca_S) ? OpCodes.Ldloc_S : OpCodes.Ldloc);
				num++;
			}
			if (instruction.OpCode == OpCodes.Stobj && instruction.Operand is TypeReference typeRef && IsPatchedType(typeRef, patchedTypes))
			{
				instruction.OpCode = OpCodes.Stind_Ref;
				instruction.Operand = null;
				num++;
			}
			if (instruction.OpCode == OpCodes.Ldobj && instruction.Operand is TypeReference typeRef2 && IsPatchedType(typeRef2, patchedTypes))
			{
				instruction.OpCode = OpCodes.Ldind_Ref;
				instruction.Operand = null;
				num++;
			}
			if (instruction.OpCode == OpCodes.Initobj && instruction.Operand is TypeReference typeRef3 && IsPatchedType(typeRef3, patchedTypes))
			{
				instruction.OpCode = OpCodes.Pop;
				instruction.Operand = null;
				num++;
			}
			if (instruction.OpCode == OpCodes.Box && instruction.Operand is TypeReference typeRef4 && IsPatchedType(typeRef4, patchedTypes))
			{
				instruction.OpCode = OpCodes.Nop;
				instruction.Operand = null;
				num++;
			}
			if (instruction.OpCode == OpCodes.Unbox_Any && instruction.Operand is TypeReference typeRef5 && IsPatchedType(typeRef5, patchedTypes))
			{
				instruction.OpCode = OpCodes.Castclass;
				num++;
			}
			if (instruction.OpCode == OpCodes.Unbox && instruction.Operand is TypeReference typeRef6 && IsPatchedType(typeRef6, patchedTypes))
			{
				instruction.OpCode = OpCodes.Nop;
				instruction.Operand = null;
				num++;
			}
			if (instruction.OpCode == OpCodes.Constrained && instruction.Operand is TypeReference typeRef7 && IsPatchedType(typeRef7, patchedTypes))
			{
				instruction.OpCode = OpCodes.Nop;
				instruction.Operand = null;
				num++;
			}
			if (instruction.OpCode == OpCodes.Newobj && instruction.Operand is MethodReference { Name: ".ctor" } methodReference && GetNullableInnerFromMethod(methodReference, patchedTypes) != null)
			{
				instruction.OpCode = OpCodes.Nop;
				instruction.Operand = null;
				num++;
			}
			if ((instruction.OpCode == OpCodes.Call || instruction.OpCode == OpCodes.Callvirt) && instruction.Operand is MethodReference { Name: "get_HasValue" } methodReference2 && GetNullableInnerFromMethod(methodReference2, patchedTypes) != null)
			{
				instruction.OpCode = OpCodes.Ldnull;
				instruction.Operand = null;
				iLProcessor.InsertAfter(instruction, iLProcessor.Create(OpCodes.Cgt_Un));
				i++;
				num++;
			}
			if ((instruction.OpCode == OpCodes.Call || instruction.OpCode == OpCodes.Callvirt) && instruction.Operand is MethodReference { Name: "get_Value" } methodReference3 && GetNullableInnerFromMethod(methodReference3, patchedTypes) != null)
			{
				instruction.OpCode = OpCodes.Nop;
				instruction.Operand = null;
				num++;
			}
			if ((instruction.OpCode == OpCodes.Call || instruction.OpCode == OpCodes.Callvirt) && instruction.Operand is MethodReference { Name: "GetValueOrDefault" } methodReference4 && GetNullableInnerFromMethod(methodReference4, patchedTypes) != null)
			{
				instruction.OpCode = OpCodes.Nop;
				instruction.Operand = null;
				num++;
			}
			if (instruction.OpCode == OpCodes.Initobj && instruction.Operand is TypeReference typeRef8 && GetNullableInner(typeRef8, patchedTypes) != null && i > 0)
			{
				Instruction instruction2 = instructions[i - 1];
				if ((instruction2.OpCode == OpCodes.Ldloc || instruction2.OpCode == OpCodes.Ldloc_S || instruction2.OpCode == OpCodes.Ldloca || instruction2.OpCode == OpCodes.Ldloca_S) && instruction2.Operand is VariableDefinition variableDefinition2)
				{
					instruction2.OpCode = OpCodes.Ldnull;
					instruction2.Operand = null;
					instruction.OpCode = ((variableDefinition2.Index <= 3) ? (new OpCode[4]
					{
						OpCodes.Stloc_0,
						OpCodes.Stloc_1,
						OpCodes.Stloc_2,
						OpCodes.Stloc_3
					})[variableDefinition2.Index] : OpCodes.Stloc_S);
					instruction.Operand = ((variableDefinition2.Index > 3) ? variableDefinition2 : null);
					num++;
				}
				else
				{
					instruction.OpCode = OpCodes.Pop;
					instruction.Operand = null;
					num++;
				}
			}
		}
		return num;
	}
}
