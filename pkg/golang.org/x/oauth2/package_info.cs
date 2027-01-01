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
using @internal = go.golang.org.x.oauth2.internal_package;
using context = go.context_package;
using http = go.net.http_package;
using url = go.net.url_package;
// </ImportedTypeAliases>

using go;
using static go.golang.org.x.oauth2_package;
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
[assembly: GoImplement<RetrieveError, error>(Pointer = true)]
[assembly: GoImplement<Transport, go.net.http_package.RoundTripper>(Pointer = true)]
[assembly: GoImplement<challengeOption, AuthCodeOption>]
[assembly: GoImplement<reuseTokenSource, TokenSource>(Pointer = true)]
[assembly: GoImplement<setParam, AuthCodeOption>]
[assembly: GoImplement<staticTokenSource, TokenSource>]
[assembly: GoImplement<strings_package.Reader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<tokenRefresher, TokenSource>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
[assembly: GoImplicitConv<AuthStyle, @internal.AuthStyle>(Inverted = true, ValueType = "nint")]
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Config))]
[assembly: GoFieldAccess(typeof(DeviceAuthResponse))]
[assembly: GoFieldAccess(typeof(RetrieveError))]
[assembly: GoFieldAccess(typeof(Token))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Client))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Request))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Response))]
[assembly: GoFieldAccess(typeof(reuseTokenSource))]
[assembly: GoFieldAccess(typeof(time_package.Ticker))]
[assembly: GoFieldAccess(typeof(tokenRefresher))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("golang.org/x/oauth2@v0.36.0/deviceauth.go", "deviceauth.cs", "AClWooSClAANFKIAAhKClIKUgpSqtKaClIKUAAgGgoKmooKUgpSCgoKmgoKUgsqCloKClIKCtIyClIKCtqaCgoKmhMaowoKCgqjKgpSCqoKCpoKSgrSkgoKmgoKUqILIpA==", "", "", "", "182:21")]
[assembly: GoPositionMap("golang.org/x/oauth2@v0.36.0/oauth2.go", "oauth2.cs", "ABQ2AAEQABuoAYKKAAkUmIIAAiaigoK4gpSClIKUgpSClJSCAAIaosqClAACILK4gpSClK6CrqK4gpQACySCgqbKgpSClAAJJKKCgoKUgoKUgoKsggAGEIIABSKCgpSCAAsuiIKElJQABRSogoaClJSClA==", "", "", "219=ReuseTokenSource/1/1/3")]
[assembly: GoPositionMap("golang.org/x/oauth2@v0.36.0/pkce.go", "pkce.cs", "ABQ2jIKClKqCrIKCrIIACRCCgg==", "", "", "39=S256ChallengeFromVerifier/1/1/2")]
[assembly: GoPositionMap("golang.org/x/oauth2@v0.36.0/token.go", "token.cs", "AB+MAYKClIKUgpSClAACEKK8goKCgqyCgqaCgqaCpICC1oCC2KiYgoKmgoKUqKKqooKUAAkaopKCgpSUAAomgoKCgpSClJQ=")]
[assembly: GoPositionMap("golang.org/x/oauth2@v0.36.0/transport.go", "transport.cs", "ABVAsoKCgoLKgpSCgqaCloIABRKCgriCgpQ=", "35-39:1;65-67:1", "", "", "", "28:62,29:13")]
// </GoSourcePositionMaps>

namespace go.golang.org.x;

using static go.golang.org.x.oauth2_package;
using @internal = go.golang.org.x.oauth2.internal_package;
using context = go.context_package;
using http = go.net.http_package;
using url = go.net.url_package;
using ꓸꓸꓸAuthCodeOption = variadic<oauth2_package.AuthCodeOption>;

[GoPackage("oauth2", ImportPath = "golang.org/x/oauth2")]
public static partial class oauth2_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoLocalName("Alias")] internal partial struct MarshalJSON_Alias {}
    internal partial struct MarshalJSON_type {}
    [GoLocalName("Alias")] internal partial struct UnmarshalJSON_Alias {}
    internal partial struct UnmarshalJSON_aux {}
    internal partial struct challengeOption {}
    internal partial struct retrieveDeviceAuth_tj {}
    internal partial struct reuseTokenSource {}
    internal partial struct setParam {}
    internal partial struct staticTokenSource {}
    internal partial struct tokenRefresher {}
    public partial interface AuthCodeOption {}
    public partial interface TokenSource {}
    public partial struct AuthStyle {}
    [GoBoxViews] public partial struct Config {}
    public partial struct DeviceAuthResponse {}
    public partial struct Endpoint {}
    public partial struct RetrieveError {}
    public partial struct Token {}
    public partial struct Transport {}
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
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸrand() => builtin.initPackage(typeof(crypto.rand_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸsha256() => builtin.initPackage(typeof(crypto.sha256_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbase64() => builtin.initPackage(typeof(encoding.base64_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸoauth2ꓸinternal() => builtin.initPackage(typeof(go.golang.org.x.oauth2.internal_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸlog() => builtin.initPackage(typeof(log_package));
    [GoInit] internal static void initᴛᴛimportꓸmime() => builtin.initPackage(typeof(mime_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(oauth2_package.Config)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class oauth2ᴛConfig;
[GoMethodHost(typeof(oauth2_package.DeviceAuthResponse)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class oauth2ᴛDeviceAuthResponse;
[GoMethodHost(typeof(oauth2_package.RetrieveError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class oauth2ᴛRetrieveError;
[GoMethodHost(typeof(oauth2_package.Token)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class oauth2ᴛToken;
[GoMethodHost(typeof(oauth2_package.Transport)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class oauth2ᴛTransport;
[GoMethodHost(typeof(oauth2_package.challengeOption)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class oauth2ᴛchallengeOption;
[GoMethodHost(typeof(oauth2_package.reuseTokenSource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class oauth2ᴛreuseTokenSource;
[GoMethodHost(typeof(oauth2_package.setParam)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class oauth2ᴛsetParam;
[GoMethodHost(typeof(oauth2_package.staticTokenSource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class oauth2ᴛstaticTokenSource;
[GoMethodHost(typeof(oauth2_package.tokenRefresher)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class oauth2ᴛtokenRefresher;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class oauth2ᴛConfig {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<DeviceAuthResponse>, error) DeviceAuth(this ж<Config> Ꮡc, context.Context ctx, params ꓸꓸꓸAuthCodeOption optsʗp) => oauth2_package.DeviceAuth⁔(Ꮡc, ctx, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<Token>, error) DeviceAccessToken(this ж<Config> Ꮡc, context.Context ctx, ж<DeviceAuthResponse> Ꮡda, params ꓸꓸꓸAuthCodeOption optsʗp) => oauth2_package.DeviceAccessToken⁔(Ꮡc, ctx, Ꮡda, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string AuthCodeURL(this ref Config c, @string state, params ꓸꓸꓸAuthCodeOption optsʗp) => oauth2_package.AuthCodeURL⁔(ref c, state, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<Token>, error) PasswordCredentialsToken(this ж<Config> Ꮡc, context.Context ctx, @string username, @string password) => oauth2_package.PasswordCredentialsToken⁔(Ꮡc, ctx, username, password);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<Token>, error) Exchange(this ж<Config> Ꮡc, context.Context ctx, @string code, params ꓸꓸꓸAuthCodeOption optsʗp) => oauth2_package.Exchange⁔(Ꮡc, ctx, code, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<http.Client> Client(this ж<Config> Ꮡc, context.Context ctx, ж<Token> Ꮡt) => oauth2_package.Client⁔(Ꮡc, ctx, Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static TokenSource TokenSource(this ж<Config> Ꮡc, context.Context ctx, ж<Token> Ꮡt) => oauth2_package.TokenSource⁔(Ꮡc, ctx, Ꮡt);
}
partial class oauth2ᴛDeviceAuthResponse {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this DeviceAuthResponse dʗp) => oauth2_package.MarshalJSON⁔(dʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<DeviceAuthResponse> Ꮡc, slice<byte> data) => oauth2_package.UnmarshalJSON⁔(Ꮡc, data);
}
partial class oauth2ᴛRetrieveError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref RetrieveError r) => oauth2_package.Error⁔(ref r);
}
partial class oauth2ᴛToken {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Type(this ref Token t) => oauth2_package.Type⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetAuthHeader(this ref Token t, ж<http.Request> Ꮡr) => oauth2_package.SetAuthHeader⁔(ref t, Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Token> WithExtra(this ref Token t, any extra) => oauth2_package.WithExtra⁔(ref t, extra);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any Extra(this ref Token t, @string key) => oauth2_package.Extra⁔(ref t, key);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool expired(this ref Token t) => oauth2_package.expired⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Valid(this ж<Token> Ꮡt) => oauth2_package.Valid⁔(Ꮡt);
}
partial class oauth2ᴛTransport {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<http.Response>, error) RoundTrip(this ж<Transport> Ꮡt, ж<http.Request> Ꮡreq) => oauth2_package.RoundTrip⁔(Ꮡt, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void CancelRequest(this ref Transport t, ж<http.Request> Ꮡreq) => oauth2_package.CancelRequest⁔(ref t, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static http.RoundTripper @base(this ref Transport t) => oauth2_package.base⁔(ref t);
}
partial class oauth2ᴛchallengeOption {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setValue(this challengeOption p, url.Values m) => oauth2_package.setValue⁔(p, m);
}
partial class oauth2ᴛreuseTokenSource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Token>, error) Token(this ж<reuseTokenSource> Ꮡs) => oauth2_package.Token⁔(Ꮡs);
}
partial class oauth2ᴛsetParam {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setValue(this setParam p, url.Values m) => oauth2_package.setValue⁔(p, m);
}
partial class oauth2ᴛstaticTokenSource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Token>, error) Token(this staticTokenSource s) => oauth2_package.Token⁔(s);
}
partial class oauth2ᴛtokenRefresher {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Token>, error) Token(this ref tokenRefresher tf) => oauth2_package.Token⁔(ref tf);
}
// </MethodForwarders>
