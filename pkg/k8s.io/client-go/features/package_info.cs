// go2cs code converter defines `global using` statements here for imported type
// aliases as package references are encountered via `import' statements. Exported
// type aliases that need a `global using` declaration will be loaded from the
// referenced package by parsing its 'package_info.cs' source file and reading its
// defined `GoTypeAlias` attributes.

// Package name separator "dot" used in imported type aliases is extended Unicode
// character '\uA4F8' which is a valid character in a C# identifier name. This is
// used to simulate Go's package level type aliases since C# does not yet support
// importing type aliases at a namespace level.

// <ImportedTypeAliases>
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.features_package;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// For encountered type alias declarations, e.g., `type Table = map[string]int`,
// go2cs code converter will generate a `global using` statement for the alias in
// the converted source, e.g.: `global using Table = go.map<go.@string, nint>;`.
// Although scope of `global using` is available to all files in the project, all
// converted Go code for the project targets the same package, so `global using`
// statements will effectively have package level scope.

// Additionally, `GoTypeAlias` attributes will be generated here for exported type
// aliases. This allows the type alias to be imported and used from other packages
// when referenced.

// <ExportedTypeAliases>
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<envVarFeatureGates, Gates>(Pointer = true)]
[assembly: GoImplement<featureGatesWrapper, Gates>(Promoted = true)]
[assembly: GoImplement<featureGatesWrapper, Gates>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(envVarFeatureGates))]
[assembly: GoFieldAccess(typeof(featureGatesWrapper))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/features/envvar.go", "envvar.cs", "ACJClAABJoKCgqa4gpQADEKigIiClKSAgqSAgqSuggACEoKmooKClIKCuIKClOyCjJSCgoKClIKUtIKClLTGgpSCgoKUpqaigpSCpoI=", "159-197:1", "", "45=GetNameFromCallsite/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/features/features.go", "features.cs", "ADnAAYKsgq6CAAIggoa4gpSCgqaClKqCgoKClIKClKaClIIABhw=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/features/known_features.go", "known_features.cs", "ACPeAQ==", "", "", "36=MustParse/1/13/2,MustParse/2/13/5,MustParse/3/13/8,MustParse/4/13/11,MustParse/5/13/14,MustParse/6/13/17,MustParse/7/13/18,MustParse/8/13/21,MustParse/9/13/24,MustParse/10/13/25,MustParse/11/13/28,MustParse/12/13/31,MustParse/13/13/32")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go;

using static go.k8s.io.client_go.features_package;

[GoPackage("features", ImportPath = "k8s.io/client-go/features")]
public static partial class features_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] internal partial struct envVarFeatureGates {}
    internal partial struct featureGatesWrapper {}
    public partial interface Gates {}
    public partial interface Registry {}
    public partial interface VersionedRegistry {}
    public partial struct Feature {}
    public partial struct FeatureSpec {}
    public partial struct VersionedSpecs {}
    public partial struct prerelease {}
    // </TypeAccessibility>

    // This package initializes from ᴛᴛinit (package_init.cs). A program's entry point runs
    // it before main; with no Go main to do that (a library used from C#, a test host), this runs it.

    // <PackageInitializers>
    [GoInit] internal static void initᴛᴛpackage() => builtin.initLibrary(ᴛᴛinit);
    // </PackageInitializers>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸnaming() => builtin.initPackage(typeof(go.k8s.io.apimachinery.pkg.util.naming_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸversion() => builtin.initPackage(typeof(go.k8s.io.apimachinery.pkg.util.version_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyncꓸatomic() => builtin.initPackage(typeof(go.sync.atomic_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(features_package.envVarFeatureGates)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class featuresᴛenvVarFeatureGates;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class featuresᴛenvVarFeatureGates {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Enabled(this ж<envVarFeatureGates> Ꮡf, Feature key) => features_package.Enabled⁔(Ꮡf, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Set(this ж<envVarFeatureGates> Ꮡf, Feature featureName, bool featureValue) => features_package.Set⁔(Ꮡf, featureName, featureValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error SetForTesting(this ж<envVarFeatureGates> Ꮡf, Feature featureName, bool featureValue) => features_package.SetForTesting⁔(Ꮡf, featureName, featureValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error set(this ж<envVarFeatureGates> Ꮡf, Feature featureName, bool featureValue, bool allowChangingLockedFeatures) => features_package.set⁔(Ꮡf, featureName, featureValue, allowChangingLockedFeatures);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static map<Feature, bool> getEnabledMapFromEnvVar(this ж<envVarFeatureGates> Ꮡf) => features_package.getEnabledMapFromEnvVar⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (bool, bool) wasFeatureEnabledViaSetMethod(this ж<envVarFeatureGates> Ꮡf, Feature key) => features_package.wasFeatureEnabledViaSetMethod⁔(Ꮡf, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool hasAlreadyReadEnvVar(this ж<envVarFeatureGates> Ꮡf) => features_package.hasAlreadyReadEnvVar⁔(Ꮡf);
}
// </MethodForwarders>
