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
using bytes = go.bytes_package;
using context = go.context_package;
using gzip = go.compress.gzip_package;
using hpack = go.golang.org.x.net.http2.hpack_package;
using httpcommon = go.golang.org.x.net.@internal.httpcommon_package;
using net = go.net_package;
using textproto = go.net.textproto_package;
using time = go.time_package;
using tls = go.crypto.tls_package;
using Δhttp = go.net.http_package;
// </ImportedTypeAliases>

using go;
using static go.golang.org.x.net.http2_package;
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
[assembly: GoDynamicTypeLift("676f6c616e672e6f72672f782f6e65742f68747470322e49", "h1ServerKeepAlivesDisabled_I")]
[assembly: GoDynamicTypeLift("676f6c616e672e6f72672f782f6e65742f68747470322e62617365436f6e746578746572", "configureServer_baseContexter")]
[assembly: GoDynamicTypeLift("696e746572666163657b497348545450324e6f436163686564436f6e6e4572726f7228297d", "isNoCachedConnError_type")]
[assembly: GoDynamicTypeLift("696e746572666163657b556e656e637279707465644e6574436f6e6e2829206e65742e436f6e6e7d", "unencryptedNetConnFromTLSConn_type")]
[assembly: GoDynamicTypeLift("7374727563747b73747265616d49442075696e7433323b207072696f7269747920676f6c616e672e6f72672f782f6e65742f68747470322e5072696f72697479506172616d7d", "priorityWriteSchedulerRFC9218_priorityUpdateBuf")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<ConnectionError, error>]
[assembly: GoImplement<ContinuationFrame, Frame>(Pointer = true)]
[assembly: GoImplement<ContinuationFrame, headersOrContinuation>(Pointer = true)]
[assembly: GoImplement<DataFrame, Frame>(Pointer = true)]
[assembly: GoImplement<FrameHeader, Frame>(Pointer = true)]
[assembly: GoImplement<GoAwayError, error>]
[assembly: GoImplement<GoAwayFrame, Frame>(Pointer = true)]
[assembly: GoImplement<HeadersFrame, Frame>(Pointer = true)]
[assembly: GoImplement<HeadersFrame, headersOrContinuation>(Pointer = true)]
[assembly: GoImplement<MetaHeadersFrame, Frame>(Pointer = true)]
[assembly: GoImplement<PingFrame, Frame>(Pointer = true)]
[assembly: GoImplement<PriorityFrame, Frame>(Pointer = true)]
[assembly: GoImplement<PriorityUpdateFrame, Frame>(Pointer = true)]
[assembly: GoImplement<PushPromiseFrame, Frame>(Pointer = true)]
[assembly: GoImplement<RSTStreamFrame, Frame>(Pointer = true)]
[assembly: GoImplement<SettingsFrame, Frame>(Pointer = true)]
[assembly: GoImplement<StreamError, error>]
[assembly: GoImplement<StreamError, writeFramer>]
[assembly: GoImplement<Transport, go.net.http_package.RoundTripper>(Pointer = true)]
[assembly: GoImplement<UnknownFrame, Frame>(Pointer = true)]
[assembly: GoImplement<WindowUpdateFrame, Frame>(Pointer = true)]
[assembly: GoImplement<bufferedWriter, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<bufferedWriterTimeoutWriter, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<bufio_package.Reader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<bufio_package.Writer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<bytes_package.Buffer, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<bytes_package.Buffer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<chunkWriter, io_package.Writer>]
[assembly: GoImplement<clientConnPool, ClientConnPool>(Pointer = true)]
[assembly: GoImplement<clientConnPool, clientConnPoolIdleCloser>(Pointer = true)]
[assembly: GoImplement<connError, error>]
[assembly: GoImplement<dataBuffer, pipeBuffer>(Pointer = true)]
[assembly: GoImplement<duplicatePseudoHeaderError, error>]
[assembly: GoImplement<eofReader, go.compress.flate_package.Reader>]
[assembly: GoImplement<erringRoundTripper, go.net.http_package.RoundTripper>]
[assembly: GoImplement<flushFrameWriter, writeFramer>]
[assembly: GoImplement<go.net.http_package.ResponseWriter, io_package.Writer>]
[assembly: GoImplement<goAwayFlowError, error>]
[assembly: GoImplement<gzipReader, io_package.ReadCloser>(Pointer = true)]
[assembly: GoImplement<handlerPanicRST, writeFramer>]
[assembly: GoImplement<headerFieldNameError, error>]
[assembly: GoImplement<headerFieldValueError, error>]
[assembly: GoImplement<httpError, error>(Pointer = true)]
[assembly: GoImplement<missingBody, io_package.ReadCloser>]
[assembly: GoImplement<netHTTPClientConn, go.net.http_package.RoundTripper>]
[assembly: GoImplement<net_package.Conn, io_package.Reader>]
[assembly: GoImplement<noBodyReader, io_package.ReadCloser>]
[assembly: GoImplement<noCachedConnError, error>]
[assembly: GoImplement<noDialClientConnPool, clientConnPoolIdleCloser>]
[assembly: GoImplement<noDialH2RoundTripper, go.net.http_package.RoundTripper>]
[assembly: GoImplement<priorityWriteSchedulerRFC7540, WriteScheduler>(Pointer = true)]
[assembly: GoImplement<priorityWriteSchedulerRFC9218, WriteScheduler>(Pointer = true)]
[assembly: GoImplement<pseudoHeaderError, error>]
[assembly: GoImplement<randomWriteScheduler, WriteScheduler>(Pointer = true)]
[assembly: GoImplement<requestBody, io_package.ReadCloser>(Pointer = true)]
[assembly: GoImplement<responseWriter, go.net.http_package.CloseNotifier>(Pointer = true)]
[assembly: GoImplement<responseWriter, go.net.http_package.Flusher>(Pointer = true)]
[assembly: GoImplement<responseWriter, go.net.http_package.Pusher>(Pointer = true)]
[assembly: GoImplement<responseWriter, go.net.http_package.ResponseWriter>(Pointer = true)]
[assembly: GoImplement<responseWriter, stringWriter>(Pointer = true)]
[assembly: GoImplement<roundRobinWriteScheduler, WriteScheduler>(Pointer = true)]
[assembly: GoImplement<serverConn, writeContext>(Pointer = true)]
[assembly: GoImplement<sortPriorityNodeSiblingsRFC7540, sort_package.Interface>]
[assembly: GoImplement<sorter, sort_package.Interface>(Pointer = true)]
[assembly: GoImplement<stickyErrWriter, io_package.Writer>]
[assembly: GoImplement<strings_package.Reader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<transportResponseBody, io_package.ReadCloser>]
[assembly: GoImplement<unencryptedTransport, go.net.http_package.RoundTripper>(Pointer = true)]
[assembly: GoImplement<write100ContinueHeadersFrame, writeFramer>]
[assembly: GoImplement<writeData, writeFramer>(Pointer = true)]
[assembly: GoImplement<writeGoAway, writeFramer>(Pointer = true)]
[assembly: GoImplement<writePing, writeFramer>(Pointer = true)]
[assembly: GoImplement<writePingAck, writeFramer>]
[assembly: GoImplement<writePushPromise, writeFramer>(Pointer = true)]
[assembly: GoImplement<writeResHeaders, writeFramer>(Pointer = true)]
[assembly: GoImplement<writeSettings, writeFramer>]
[assembly: GoImplement<writeSettingsAck, writeFramer>]
[assembly: GoImplement<writeWindowUpdate, writeFramer>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(ClientConn))]
[assembly: GoFieldAccess(typeof(DataFrame))]
[assembly: GoFieldAccess(typeof(Framer))]
[assembly: GoFieldAccess(typeof(GoAwayFrame))]
[assembly: GoFieldAccess(typeof(HeadersFrame))]
[assembly: GoFieldAccess(typeof(MetaHeadersFrame))]
[assembly: GoFieldAccess(typeof(PingFrame))]
[assembly: GoFieldAccess(typeof(PushPromiseFrame))]
[assembly: GoFieldAccess(typeof(RSTStreamFrame))]
[assembly: GoFieldAccess(typeof(Server))]
[assembly: GoFieldAccess(typeof(Transport))]
[assembly: GoFieldAccess(typeof(WindowUpdateFrame))]
[assembly: GoFieldAccess(typeof(addConnCall))]
[assembly: GoFieldAccess(typeof(clientConnPool))]
[assembly: GoFieldAccess(typeof(clientStream))]
[assembly: GoFieldAccess(typeof(dialCall))]
[assembly: GoFieldAccess(typeof(frameCache))]
[assembly: GoFieldAccess(typeof(go.crypto.tls_package.Config))]
[assembly: GoFieldAccess(typeof(go.crypto.tls_package.ConnectionState))]
[assembly: GoFieldAccess(typeof(go.net.http.httptrace_package.ClientTrace))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Request))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Response))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Server))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Transport))]
[assembly: GoFieldAccess(typeof(go.net.url_package.URL))]
[assembly: GoFieldAccess(typeof(net_package.OpError))]
[assembly: GoFieldAccess(typeof(os_package.SyscallError))]
[assembly: GoFieldAccess(typeof(outflow))]
[assembly: GoFieldAccess(typeof(pipe))]
[assembly: GoFieldAccess(typeof(priorityNodeRFC7540))]
[assembly: GoFieldAccess(typeof(priorityWriteSchedulerRFC7540))]
[assembly: GoFieldAccess(typeof(requestBody))]
[assembly: GoFieldAccess(typeof(responseWriterState))]
[assembly: GoFieldAccess(typeof(serverConn))]
[assembly: GoFieldAccess(typeof(serverInternalState))]
[assembly: GoFieldAccess(typeof(startPushRequest))]
[assembly: GoFieldAccess(typeof(stream))]
[assembly: GoFieldAccess(typeof(time_package.Timer))]
[assembly: GoFieldAccess(typeof(transportTestHooks))]
[assembly: GoFieldAccess(typeof(writeData))]
[assembly: GoFieldAccess(typeof(writePushPromise))]
[assembly: GoFieldAccess(typeof(writeQueue))]
[assembly: GoFieldAccess(typeof(writeResHeaders))]

// The go statements whose goroutine the converter proved cannot recurse, by the file, line and column of
// their goǃ call: go2cs-gen starts each on golib's bounded stack reservation rather than the Go-scale default.
[assembly: GoBoundedGoroutine("server.cs", 2563, 9, 8)]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/ascii.go", "ascii.cs", "AAoegoKUgoKmqIKClKqCgoKmqoKClA==")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/ciphers.go", "ciphers.cs", "AM8CzgWCAAGqBKQ=")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/client_conn_pool.go", "client_conn_pool.cs", "ABU2ggAKIIIABRC0hIKCkoKUlIKCgoiClIKCpoKClIKCgoKClIKClIIADSSihJSCgpSCkqiCgpSCgoKUlAACFqKCgoKCpoKCgpS4gqSUgoKUAAkUgpSCgoKUgpSCgqiCgoKmgpSClIKmooKCgoKClIKClKaClKKCjoKCppSCgoKCqoKUAAYQgq6ihJSYlIaY")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/client_priority_go126.go", "client_priority_go126.cs", "AAskgg==")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/clientconn.go", "clientconn.cs", "AAwYgqiCAAIQgqyCqIKogqyCqII=")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/config.go", "config.cs", "ABxeggAMGoKCqoIACRiCgoKmgpSCpqKCuIKCgoKClJSClJSCqoaCgqaigpSClIKUgpSClIKUgpSClIKUgpSClIKUgpSC")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/config_go126.go", "config_go126.cs", "AAsagg==")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/databuffer.go", "databuffer.cs", "AAwuAAgQgpSkpKSkyIKUtLS0tLQADSKYgoKUgoKCgoKCgoSCgoKCgoKmpoKClKiCqIKCiIKClIKCgoKClKaCgoKCpoKCgg==")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/errors.go", "errors.cs", "ABxAABAigoKUpoKClM4ABxqUgqaCgpQABRQABhyCyoLKgsqCyoKogg==")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/flow.go", "flow.cs", "AA8sggACFIKClIaCgpSChpSCgqqCgpSCrIKClIKCAAgilIKCgpSmgoKUgoK8goKCgpQ=")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/frame.go", "frame.cs", "ABwyAA8qAA0cgoKUAAQQggAOOAAVPgANHIKCgqYACjyUgoKCgoKmooKCgoKCgpSCgpSCgpS4gpSmgoK4mJSCyIKCqoKCgqaCgoKUACnAAYKClKaEAAsYpoKClLiCpoKClKaigoKChpSCgoKClKaCgoKCAAUWgoKU7oKClKiCAAkSkoKUgpSCroKClAACFIKqmIKClAACGoKCgoKUgoKUlIKUrqKClIKCgpSUgoKClJSCgpSClAACGqKCgpSugoKsgoKCgqaCgsqCuIKmlIKUyAAHFoKugoKmgoyClIKUgoKCgoKCpoqClIKogoKCloKmggACEIIAAhiigpSqgoKUgoKUgoKEyoKClIKUgoKUgoIABxqCjoKUAAAQgpSChJSCgoiUpoKmgoKCgqaqgoLcloKCgpiCgoKCgoK4lIKCgoKUlKqCgoKCpgACELKCgoKUrqKCAAcYlIKCgpSCgpSCgqaygoKUgoIACSCCgqaCgoKUgoKUAAcQooKCgoIABx6CgqaCAAcUgoKClIKOgoKUgpQABRSkgpSCggAIHIKCpoKmgqaCpqKmioKUgoKCgqaCgoKCgpSCgoKCgqaCgpSCAAtMooKUgoKUgpSClIKUgoKUgoKClIKUgpSCggAHNoKCygANUoKmgoKClIKClIKCAAkcooKUgpSCgoKUgoIACBaygoKUgsaCgpTqgpSmgoKClIKClIKCgoKUAAYWooKUgoKCAAcUgoKClIKClK6igpSCggAHFIKCgpSmgoKmgq6igpSCgpSCggAIFoKCpoKmoqaOgpiCgoKCuIKCgpSUhIKUggAKQKKClIKClIKUgoKUgpSCgoKqooKCpoKClKaCgpQAFlqCgoKUgqaqgoKCpqqCgoKmprKCgoKClIKqgqaCgoKCpLS0qoKCuIKUpoKChJSsooKUpoKUgoKCgqKClISUgoKCpoKCuIKCpoKCgoKClJSWtIKCAAEUgoKYrIKCmKaAgraClICClMiClICCpIKCgpSUgIKCgpSkpoKCgpSCgoKClIKUgsaCgoKUgoLGgpS0tMak", "449-449:1;455-461:2;1312-1327:1;1721-1756:1;1758-1758:2;1836-1843:1", "", "208=Uint32/1/1/4;453=Sprintf/1/1/1;459=Sprintf/1/1/1;619=Uint16/1/1/1,Uint32/1/1/2;739=Uint32/1/2/2,Uint32/2/2/3")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/gotrack.go", "gotrack.cs", "ABIqAAccgoKUpoKClIK4goKUgriUgoKCgoSCgoKUgoKClKaUgsqylIKmgpSC7pSCgoKCxrTograCgpSCgoKUtLS0goK0goKCpoSCgpSUgoSCgpSmlIKogoKU")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/http2.go", "http2.cs", "ACFogoKClIKCgpSCAAo0AAkyAAcQggAHGoKohJSCxoLGgsaCxgANJAAKFoKClAACGIKClIKClIKmpoKUpKQACB6CqIKoggAJGoIABxzMgoKUpqKCgoKUpoKCgpSCgoKCyoKsooKUgoKCgoaCyoKClKqClKSkpAAIEoKClNzsgoKcooKClIKCpqaCgoI=")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/pipe.go", "pipe.cs", "AB9GooKCgpSClKKCgoKUqqKCgoKUgoKUgpSCgoKUgpS6gpqigoKClIKCmoKUAAIQmpiUsoKUgoKClIKElIKCgqSUgoKWgoKY1sqigoKClKqigoKCgoSm")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/server.go", "server.cs", "AC+OAYKCgpaUgoIAETCigpSCgqaigpSCgqaygpSCgpSqyIKClKaCgoKU5rKClIKUuIKClKaUgoKIgoKaxoIAAxaUgpSCpoKUgoKegoiU7pKakoKCgpSUgpSUprKCpIKCABk0gpSCpoKegqaUtLS8goKClIKClIKCgpSCggABFoKCpgACGAAAFoK4griAgoKkpoKmgoKmgpSChIKCAEGWAYKUpKSkyIKCgpSmgoIAGEiCgoKipoKEggABEIKCpoKmrIKCuKKCuKKClAADEIKClKqCgqaCroKCgoKCgsqmooKUhJQABRaCgoKClIKClIKUgoKCgpQACCKCgpCSgoLmlOaUggAKIKKCgpSUpqKCgriCgoK4pIKClIKCgriUooKCgoKClIKm/oKUgpSmmIKmgoKcgpSCgqaCgoKmlIKkgoKCguSCgpS0tIaCpOiClIKCgsa0lLSUgqSCtLSCpLS05rTE3oKCrIKCgsqigoKClIKmgoKGkqaGgqbOgoKCgoKWoKKgoqCioKSCggAKDJqigpSClIKCgoKUpoKStKSCgqbIzKKCgoLKgpSCxLQAAhKktLaCgpQAAhSCgrSoAAQYopYAASiCgoK8lLSGgpTIgoKGgqaUrKKCgqaCgpTq5saCgoKCgoK4goKSgoKCiIKClIK+mKKCgpSClIKmlIKCgpQAARiKtMaWgsbKlAACGqKCgpSCgoKC3JSCgoKUgoKClIKmgoKClJQAAhSigoAABSqCpqKCgoKUlIKCgqaigqaigoKCvqKCgoKCgpSCAAASpoKClIKCuJSCpIKkgoKmgoK0gpSUuKKWgoKUroSCgpSUppSkpKSkpKSkqKS0griygoKEgpiUjJSCprKClIKKlIyUgsaCxoKmspSCjJSCgpSmsoKClIKClIKUgpSUgoKCgpSCpoaUlIKClKaCgoKmsoKCgoiUlIiUgIKogoKmooKClIKUlLS0tKS06oLMgsamogABFIKCgoKOpqaygpSCggAAFqwAABSClJSElJSCqIKClJSYlISCpoKCgoiClIIAAxKCgpSClKaygoKUlIaCqIKqooKUgraClKqigoTOoobMov6ygoyCnIKGnIKUAAIQgpSUggACEoKEnqaCggACFoKCgoKCgqaUgoKUgriCgpSCgpSClIKEgoIAAhSCgqamsoKCgoKCgpSYgqyCprKCgoKUgoKmgpSCgoKIlKaCpoKKlKaygp6ClIKmsoKClIKClIKmooKCpoLugoKCgoKmgoKClJSCpqaylAAHEoKmgoKClAAAFqaCgoKUgpSCpoKClIKCgoKUppS4prKUgoKmgoKmygANHIKmooKCgoKCgoKCAAkYooKCgoKClIKU3KaigoKCgoKChJSClIKClIKCuoKCgoKCgpSCgrqCgoKClJSUgoKUioKCqrKCgoqUgMqkgsSCpKS2qKIACiCCgoIACw6ygoKGuoKosoKCgoKUgpSClAAPJIKCgqamsoKClIKUgoKUgpSCAAYegoIAFzyygoaUppSCgoKmrIKChIKUggADFLKCpoKmgoKCkoKCgpSmgoKUhoKCgpSChKaCAAIQgoKCgriCAAgSgpSCpoKUgqqCgoSCuILclAACMIKCgpSCgraCgoK4goKGgpSigoSmgoKClMamgoKGgpSigoSmgoKClMamhKaCpoKCgpSCgpyCgqT6poKCgpSCgoKCgoKigqaCpoKCgpSClKgAABaCuIKCgpSmgoKmloSUgoKCgoKm/qaCgoK4goKCgoKUAAIWgqaCqIKCgpSClIKUgoSmgpS4goKCgoKmlKKCgpiCpoKogpSClIKCqIKClIKClIKUgpSCpoKCnIymgqyCpgAJEMSk2MSkpIIADBiymoSCqIKCrIKYgpaCroKClIKeogAIDoSmgoKmAAwegoKClIKClKKCzAAHFoKCgqaCgpSmgoL+goKIlKaigpSCgpSCgpSCtILElIKClII=", "164-164:1;215-237:2;238-240:3;244-256:4;697-697:1;979-989:1;1317-1317:1;2299-2320:1;2444-2448:1;2706-2720:1;2732-2746:1;2795-2798:1;3068-3113:1;3172-3174:1", "", "233=RemoteAddr/1/1/5,String/1/1/5,newBufferedWriter/1/1/6,handler/1/1/7,newGoroutineLock/1/1/22;686=maxHeaderListSize/1/1/3;1945=PseudoValue/1/5/1,PseudoValue/2/5/2,PseudoValue/3/5/3,PseudoValue/4/5/4,PseudoValue/5/5/5;2021=WithContext/1/1/13;2615=hasTrailers/1/1/4;2732=asciiEqualFold/2/6/1,asciiEqualFold/3/6/2,asciiEqualFold/4/6/3,asciiEqualFold/5/6/4,asciiEqualFold/6/6/5;2744=cloneHeader/1/1/4,getErrChan/1/1/5;2829=RequestURI/1/1/4,cloneHeader/1/1/5", "215:23,680:17,718:21,724:21,731:17,947:17", "2110:102,2111:9")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/server_common.go", "server_common.cs", "ABFAggABEIIAHZYCooKUpqKClKaigpSmooKClIKmprKSkoKU")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/transport.go", "transport.cs", "AD+kAYKCgoKCpoKUgpSmgqaCgqaigtyCgIKkgpSClIKUooKAgoKCiqSClJSClJiSgoKClJTOgqaigqaygpQAYbgCgoKUpqKCgoKUooKClIKWhLiigoKSgoKUlKKClIKCkoIACRSygpSCgqay2ILGpKaCgriigoKUgoKUpoKCgpSClIKUqoKmgoKUpqKmooIAFSyCgpSCpoKYyoKCgoKUgpKkgoKUgoKmuIKClIKmgoKCgoKCgqiAgoK2kqayhoKCgoKCgpSUlKKCgoKUsoKUgpaClIKUgoKIlIiYppSigoKmooKCgpSCpqKCgoKUlIKCAA4iooKCpqKClIKKAAEQpgABEoKmpoIAAhyCgpSClKqCpoKCqIKClLqKAAISoqaigpKCgpiigoKUgriigoKClIKChJSClKaCgriigoKmpKKCloKCkoKCgoKCgpSClJSCgrSCpISCgoLIooKCgoKChKaChICCpICCpqqigoKClIKCpoKCqKKCgpSqlIKCnKyCgpSClKaigoKClIKCuIKmsoIADxykpKLEpKTIooIAABSUgoKIgqamgoKCAAAcgpSmgtSkrKSCxoKCpIIABRCCgqYAARKygpiCgqyClILEpKSCyPakpoKClIKCgoKUgoKUlIKmgoKClAADEIKCgqaCgpSCgoLktLS0tKSCgoK4goKCpriUgoKAgoKSgqqC9KSkgrSkpMqigpSCpsSkpAAFEoKSlIKUloKCgoKmogAQJqKUhK6CgoKClIKEgoKCgpSCpoik6IKCgoKCAAIogoKGgoKUlJSmlIKUlIKmgoKCgqaCqqKChpSCgpSCgpSCgoKk/oKCgoKClIKCgtyUpoKshoQAARCCgoKClIqUgpQABBiCgpSCgoKClKaygoKUgoKUgoKWgoKCgIKClIK2goKCgoIAABCCgoKUgoKmgoKCgpSkgrTIgoKCgoKUgoKCgoKOlJSCuIisgoKCgoKmgpKCgoKCvIKUlIKUnqKCgoKSgoKUgpTEpKTGgoKElIKUgpS6gpSCgoKCpoKmgoKGmIKmpoKClAAIFLKCgoKCgoKCuKKCgoKClIKCgpiUgoKClIKmggAGEqKCkoKCgoKUlIKClIKmooKSlIKsgoKCyoKUAAEQgoKUgoKSpoKCpoLatoKUhoKUmIKCgpSCgoKUgoKUgoKUgoKUpqKCgoKCgpSCgoKUgpSCgoKUlIKCgpSClIKCgpSmlLS0tLS0tLTEpIKClMqygoiUgtqUgoqUlIKUpoKCgpbKlISUgoKCgpQAAhKygqaCgpSSgqaCgoLugoKCgoKClIK2goqCgpTKgoKUiIIAAhSCgpSCpIKClKaCggAICoKmgoKCqoaCpoKCpoKClJSmgoKUgoKCgoKUprKElIKGlIamgoKClJSCAAYSgoKUgpSCgoKCgoKUgpSCgoKCpoSmgoKCgpSUgoKSgqSCpJSWlIKClIKUgoKEgpiEgpSCpvyklKaygoKCgoKCgoSCAAIQgoKCgoKClIKCgoKmlIKCuJSCgriUgoKCuJaCgoKYgoKmgoKChoK4goKClJSCgoKUgpSCpoKCuIKUpraCioKCgpSUooKmooIABRaigoKGlIKCgpSmooKCgpS4ooKChIKCpoKmsoaCpIKUgoKUprKCkoKkgoKClKaCkoKUlLSCtLyCrIKClJS0ggADFILGtJSCpoKKlIKmprKCgoKmgqSCgpSEgrimlIKmsoKElIKCgpSClJSCqKKEgoKClISCgoKUlIKCooKCgoKUgoKUgtSkpKbIsoKCkoKUgoKUhIKClJSCgpKClKYAABCqqoKCgoKClIKokpaipqKmyILIgpSCgoKm6oKUAAwggpSmgoKCgpSopoKCqqKCgoKUgoKCpoKCqLKCgoKUlJiigoKCgpSClIKCgpSUpqKUqoKqgoKCpoIABhqCgoKUpoKCgoKqlAAGEoKmgqaCgpKClKaCkoKSgpSCpoKSgpqClJSCgpKmgoKSpoKCuIiCpoKmpqKCgpSmsoKClIKCgoKClJSmooK4ooK4ooK4ooK4ooK4ooKU", "129-145:1;149-151:2;153-160:3;351-354:1;381-384:1;823-837:1;968-977:1;979-1004:2;1006-1027:3;1241-1243:1;1813-1815:1;2033-2035:1;2487-2537:1;2627-2638:1;2855-2859:1", "", "420=Now/1/1/19;645=tooIdleLocked/1/1/5;882=actualContentLength/1/1/6,ContextClientTrace/1/1/7;1214=actualContentLength/1/1/7;1858=New/1/1/3;1923=StatusText/1/1/5", "121:27,124:27,141:23,690:17,1131:25,1681:17", "2747:57,2748:9")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/transport_common.go", "transport_common.cs", "ABs2gqyCABb6AYKCgoIAFXqCqIKsgqaCqoKCgoKUgoKCpoKWgpSmooKCgoKClIKCgoKCgISCgpSCgoKCtIK0gtgAABaClIKClAADEKKCmIKqgoKClIKCrIKmpoKClIKUpqKCuKKmgoKCgqaCgpSCgpSClKqCpoKClIIACBaCAAYYgtqCgqY=")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/unencrypted.go", "unencrypted.cs", "ABMwooaClA==")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/write.go", "write.cs", "ACFmgpSkqqTagqa4goKoggAHEIKCgqYABxCCpoKmggAGEoKmlIKm3KKmoOiCpsiCppqOlIKCgoKUgoKUlAANIoKClKYAABCmooKUgqaUgpSClIKmgoKmpoKC7gAMIoSmooKUgoKCgpSCgqamgoLuAAcQgoKCggAHEIQABxCUgqqCgoiClIKCgoaUiJSCgoaWgpSm", "", "", "288=Bytes/1/1/2")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/writesched.go", "writesched.cs", "ABBCgoKKlJSqgqqCgpQAAhqCloKCqIKClIKUgpSCggAIHAAIEqqCqIKCgpSUqoKClNakAAk0gqaCpoKClIKUgoKCpoKClIKUroKClIKUpLS0zKKClIKUgoKCqIKCgpSCgoKC")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/writesched_priority_rfc7540.go", "writesched_priority_rfc7540.cs", "AA4wgqaihu7cgoKUlAAUOLKClIKWgoKUlIKsgoKClIKCgpS4ooKCAAMUsoKUgqqCrIKCgoKCpoKCgqaqgoKClIKClIKCpsqCgoaCgoKUgpQAD0CkgoKUgq6CgpTcgoKCuKKClIKUgqaCgpSCgoKUuKKCrIKCgpSC3IKCqoKCgoKoggACFIKCgr6CgoKCgpS4gqaigoKUgoKIgpSmprKCgoKUgoKUiIKCgpSClJSmooKUhIKCgpSmooKUgg==", "374-396:1", "", "199=get/1/1/1;251=get/1/1/1")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/writesched_priority_rfc9218.go", "writesched_priority_rfc9218.cs", "AB5qgqamgoKUgoKUgsqCgoKCmIKCgriCgoKClISUgoKCpoKmgoKCgoKCqISUgoKCuoKCgoKYgoKCqNyCgoKUkoiClIKUpoSCAAISloKWgpSCgpSCgogAARSUlIKCzA==")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/writesched_random.go", "writesched_random.cs", "AAoiggAIIKiCgoKUgqaogoKClIKCgoKUpoSCloKCgoKUpg==")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/http2/writesched_roundrobin.go", "writesched_roundrobin.cs", "ABJEgqamgoKUgoKCgoKYgoKCuIKCgpSElIKCgqaCppSCgoKUkoiClIKUpoSClIKUgoKCgpSCgqY=")]
// </GoSourcePositionMaps>

namespace go.golang.org.x.net;

using static go.golang.org.x.net.http2_package;
using bytes = go.bytes_package;
using context = go.context_package;
using gzip = go.compress.gzip_package;
using hpack = go.golang.org.x.net.http2.hpack_package;
using httpcommon = go.golang.org.x.net.@internal.httpcommon_package;
using net = go.net_package;
using textproto = go.net.textproto_package;
using time = go.time_package;
using tls = go.crypto.tls_package;
using Δhttp = go.net.http_package;
using ꓸꓸꓸSetting = variadic<http2_package.Setting>;
using ꓸꓸꓸany = variadic<any>;

[GoPackage("http2", ImportPath = "golang.org/x/net/http2")]
public static partial class http2_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface clientConnPoolIdleCloser {}
    [GoLocalName("baseContexter")] internal partial interface configureServer_baseContexter {}
    internal partial interface connectionStater {}
    [GoLocalName("I")] internal partial interface h1ServerKeepAlivesDisabled_I {}
    internal partial interface headersEnder {}
    internal partial interface headersOrContinuation {}
    internal partial interface isNoCachedConnError_type {}
    internal partial interface pipeBuffer {}
    internal partial interface streamEnder {}
    internal partial interface stringWriter {}
    internal partial interface unencryptedNetConnFromTLSConn_type {}
    internal partial interface writeContext {}
    internal partial interface writeFramer {}
    internal partial struct addConnCall {}
    internal partial struct bodyReadMsg {}
    internal partial struct bufferedWriter {}
    internal partial struct bufferedWriterTimeoutWriter {}
    internal partial struct chunkWriter {}
    internal partial struct clientConnIdleState {}
    [GoBoxViews] internal partial struct clientConnPool {}
    internal partial struct clientConnReadLoop {}
    [GoBoxViews] internal partial struct clientStream {}
    internal partial struct closeWaiter {}
    internal partial struct connError {}
    internal partial struct dataBuffer {}
    internal partial struct dialCall {}
    internal partial struct duplicatePseudoHeaderError {}
    internal partial struct eofReader {}
    internal partial struct erringRoundTripper {}
    internal partial struct flushFrameWriter {}
    [GoBoxViews] internal partial struct frameCache {}
    internal partial struct frameWriteResult {}
    internal partial struct goAwayFlowError {}
    internal partial struct goroutineLock {}
    internal partial struct gzipReader {}
    internal partial struct handlerPanicRST {}
    internal partial struct headerFieldNameError {}
    internal partial struct headerFieldValueError {}
    internal partial struct http2Config {}
    internal partial struct httpError {}
    internal partial struct incomparable {}
    internal partial struct inflow {}
    internal partial struct missingBody {}
    internal partial struct netHTTPClientConn {}
    internal partial struct noBodyReader {}
    internal partial struct noCachedConnError {}
    internal partial struct noDialClientConnPool {}
    internal partial struct noDialH2RoundTripper {}
    internal partial struct outflow {}
    [GoBoxViews] internal partial struct pipe {}
    [GoBoxViews] internal partial struct priorityNodeRFC7540 {}
    internal partial struct priorityNodeStateRFC7540 {}
    [GoBoxViews] internal partial struct priorityWriteSchedulerRFC7540 {}
    [GoValueClone("heads")] internal partial struct priorityWriteSchedulerRFC9218 {}
    internal partial struct priorityWriteSchedulerRFC9218_priorityUpdateBuf {}
    internal partial struct pseudoHeaderError {}
    internal partial struct randomWriteScheduler {}
    internal partial struct readFrameResult {}
    [GoBoxViews] internal partial struct requestBody {}
    internal partial struct resAndError {}
    internal partial struct responseWriter {}
    [GoBoxViews] internal partial struct responseWriterState {}
    internal partial struct roundRobinWriteScheduler {}
    [GoBoxViews] internal partial struct serverInternalState {}
    internal partial struct serverMessage {}
    internal partial struct sortPriorityNodeSiblingsRFC7540 {}
    internal partial struct sorter {}
    internal partial struct startPushRequest {}
    internal partial struct stickyErrWriter {}
    [GoBoxViews] internal partial struct stream {}
    internal partial struct streamMetadata {}
    internal partial struct streamState {}
    internal partial struct transportInternal {}
    internal partial struct transportResponseBody {}
    internal partial struct transportTestHooks {}
    internal partial struct unencryptedTransport {}
    internal partial struct unstartedHandler {}
    internal partial struct write100ContinueHeadersFrame {}
    internal partial struct writeData {}
    internal partial struct writeGoAway {}
    [GoValueClone("data")] internal partial struct writePing {}
    internal partial struct writePingAck {}
    internal partial struct writePushPromise {}
    internal partial struct writeQueue {}
    internal partial struct writeQueuePool {}
    internal partial struct writeResHeaders {}
    internal partial struct writeSettings {}
    internal partial struct writeSettingsAck {}
    internal partial struct writeWindowUpdate {}
    public partial interface ClientConnPool {}
    public partial interface Frame {}
    public partial interface WriteScheduler {}
    [GoBoxViews] public partial struct ClientConn {}
    public partial struct ClientConnState {}
    public partial struct ConnectionError {}
    public partial struct ContinuationFrame {}
    [GoBoxViews] public partial struct DataFrame {}
    public partial struct ErrCode {}
    public partial struct Flags {}
    public partial struct FrameHeader {}
    public partial struct FrameType {}
    public partial struct FrameWriteRequest {}
    [GoValueClone("headerBuf")] public partial struct Framer {}
    public partial struct GoAwayError {}
    public partial struct GoAwayFrame {}
    [GoBoxViews] public partial struct HeadersFrame {}
    public partial struct HeadersFrameParam {}
    [GoBoxViews] public partial struct MetaHeadersFrame {}
    public partial struct OpenStreamOptions {}
    [GoValueClone("Data")] public partial struct PingFrame {}
    public partial struct PriorityFrame {}
    public partial struct PriorityParam {}
    public partial struct PriorityUpdateFrame {}
    public partial struct PriorityWriteSchedulerConfig {}
    [GoBoxViews] public partial struct PushPromiseFrame {}
    public partial struct PushPromiseParam {}
    public partial struct RSTStreamFrame {}
    public partial struct RoundTripOpt {}
    public partial struct ServeConnOpts {}
    public partial struct Server {}
    public partial struct Setting {}
    public partial struct SettingID {}
    public partial struct SettingsFrame {}
    public partial struct StreamError {}
    [GoBoxViews] public partial struct Transport {}
    public partial struct UnknownFrame {}
    [GoBoxViews] public partial struct WindowUpdateFrame {}
    [GoBoxViews] [GoValueClone("sentPingData")] public partial struct serverConn {}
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
    [GoInit] internal static void initᴛᴛimportꓸbufio() => builtin.initPackage(typeof(bufio_package));
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸcompressꓸflate() => builtin.initPackage(typeof(compress.flate_package));
    [GoInit] internal static void initᴛᴛimportꓸcompressꓸgzip() => builtin.initPackage(typeof(compress.gzip_package));
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸrand() => builtin.initPackage(typeof(crypto.rand_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸtls() => builtin.initPackage(typeof(crypto.tls_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbinary() => builtin.initPackage(typeof(encoding.binary_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸnetꓸhttp2ꓸhpack() => builtin.initPackage(typeof(go.golang.org.x.net.http2.hpack_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸnetꓸhttpꓸhttpguts() => builtin.initPackage(typeof(go.golang.org.x.net.http.httpguts_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸnetꓸidna() => builtin.initPackage(typeof(go.golang.org.x.net.idna_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸnetꓸinternalꓸhttpcommon() => builtin.initPackage(typeof(go.golang.org.x.net.@internal.httpcommon_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸnetꓸinternalꓸhttpsfv() => builtin.initPackage(typeof(go.golang.org.x.net.@internal.httpsfv_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸioꓸfs() => builtin.initPackage(typeof(go.io.fs_package));
    [GoInit] internal static void initᴛᴛimportꓸlog() => builtin.initPackage(typeof(log_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbits() => builtin.initPackage(typeof(go.math.bits_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸrand() => builtin.initPackage(typeof(go.math.rand_package));
    [GoInit] internal static void initᴛᴛimportꓸnet() => builtin.initPackage(typeof(net_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(go.net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttpꓸhttptrace() => builtin.initPackage(typeof(go.net.http.httptrace_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸtextproto() => builtin.initPackage(typeof(go.net.textproto_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(go.net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸruntime() => builtin.initPackage(typeof(runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyncꓸatomic() => builtin.initPackage(typeof(go.sync.atomic_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(http2_package.ClientConn)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛClientConn;
[GoMethodHost(typeof(http2_package.ConnectionError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛConnectionError;
[GoMethodHost(typeof(http2_package.ContinuationFrame)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛContinuationFrame;
[GoMethodHost(typeof(http2_package.DataFrame)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛDataFrame;
[GoMethodHost(typeof(http2_package.ErrCode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛErrCode;
[GoMethodHost(typeof(http2_package.Flags)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛFlags;
[GoMethodHost(typeof(http2_package.FrameHeader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛFrameHeader;
[GoMethodHost(typeof(http2_package.FrameType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛFrameType;
[GoMethodHost(typeof(http2_package.FrameWriteRequest)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛFrameWriteRequest;
[GoMethodHost(typeof(http2_package.Framer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛFramer;
[GoMethodHost(typeof(http2_package.GoAwayError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛGoAwayError;
[GoMethodHost(typeof(http2_package.GoAwayFrame)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛGoAwayFrame;
[GoMethodHost(typeof(http2_package.HeadersFrame)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛHeadersFrame;
[GoMethodHost(typeof(http2_package.MetaHeadersFrame)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛMetaHeadersFrame;
[GoMethodHost(typeof(http2_package.PingFrame)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛPingFrame;
[GoMethodHost(typeof(http2_package.PriorityParam)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛPriorityParam;
[GoMethodHost(typeof(http2_package.PushPromiseFrame)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛPushPromiseFrame;
[GoMethodHost(typeof(http2_package.ServeConnOpts)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛServeConnOpts;
[GoMethodHost(typeof(http2_package.Server)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛServer;
[GoMethodHost(typeof(http2_package.Setting)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛSetting;
[GoMethodHost(typeof(http2_package.SettingID)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛSettingID;
[GoMethodHost(typeof(http2_package.SettingsFrame)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛSettingsFrame;
[GoMethodHost(typeof(http2_package.StreamError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛStreamError;
[GoMethodHost(typeof(http2_package.Transport)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛTransport;
[GoMethodHost(typeof(http2_package.UnknownFrame)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛUnknownFrame;
[GoMethodHost(typeof(http2_package.addConnCall)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛaddConnCall;
[GoMethodHost(typeof(http2_package.bufferedWriter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛbufferedWriter;
[GoMethodHost(typeof(http2_package.bufferedWriterTimeoutWriter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛbufferedWriterTimeoutWriter;
[GoMethodHost(typeof(http2_package.chunkWriter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛchunkWriter;
[GoMethodHost(typeof(http2_package.clientConnPool)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛclientConnPool;
[GoMethodHost(typeof(http2_package.clientConnReadLoop)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛclientConnReadLoop;
[GoMethodHost(typeof(http2_package.clientStream)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛclientStream;
[GoMethodHost(typeof(http2_package.closeWaiter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛcloseWaiter;
[GoMethodHost(typeof(http2_package.connError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛconnError;
[GoMethodHost(typeof(http2_package.dataBuffer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛdataBuffer;
[GoMethodHost(typeof(http2_package.dialCall)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛdialCall;
[GoMethodHost(typeof(http2_package.duplicatePseudoHeaderError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛduplicatePseudoHeaderError;
[GoMethodHost(typeof(http2_package.eofReader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛeofReader;
[GoMethodHost(typeof(http2_package.erringRoundTripper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛerringRoundTripper;
[GoMethodHost(typeof(http2_package.flushFrameWriter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛflushFrameWriter;
[GoMethodHost(typeof(http2_package.frameCache)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛframeCache;
[GoMethodHost(typeof(http2_package.goAwayFlowError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛgoAwayFlowError;
[GoMethodHost(typeof(http2_package.goroutineLock)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛgoroutineLock;
[GoMethodHost(typeof(http2_package.gzipReader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛgzipReader;
[GoMethodHost(typeof(http2_package.handlerPanicRST)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛhandlerPanicRST;
[GoMethodHost(typeof(http2_package.headerFieldNameError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛheaderFieldNameError;
[GoMethodHost(typeof(http2_package.headerFieldValueError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛheaderFieldValueError;
[GoMethodHost(typeof(http2_package.httpError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛhttpError;
[GoMethodHost(typeof(http2_package.inflow)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛinflow;
[GoMethodHost(typeof(http2_package.missingBody)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛmissingBody;
[GoMethodHost(typeof(http2_package.netHTTPClientConn)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛnetHTTPClientConn;
[GoMethodHost(typeof(http2_package.noBodyReader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛnoBodyReader;
[GoMethodHost(typeof(http2_package.noCachedConnError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛnoCachedConnError;
[GoMethodHost(typeof(http2_package.noDialClientConnPool)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛnoDialClientConnPool;
[GoMethodHost(typeof(http2_package.noDialH2RoundTripper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛnoDialH2RoundTripper;
[GoMethodHost(typeof(http2_package.outflow)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛoutflow;
[GoMethodHost(typeof(http2_package.pipe)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛpipe;
[GoMethodHost(typeof(http2_package.priorityNodeRFC7540)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛpriorityNodeRFC7540;
[GoMethodHost(typeof(http2_package.priorityWriteSchedulerRFC7540)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛpriorityWriteSchedulerRFC7540;
[GoMethodHost(typeof(http2_package.priorityWriteSchedulerRFC9218)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛpriorityWriteSchedulerRFC9218;
[GoMethodHost(typeof(http2_package.pseudoHeaderError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛpseudoHeaderError;
[GoMethodHost(typeof(http2_package.randomWriteScheduler)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛrandomWriteScheduler;
[GoMethodHost(typeof(http2_package.requestBody)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛrequestBody;
[GoMethodHost(typeof(http2_package.responseWriter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛresponseWriter;
[GoMethodHost(typeof(http2_package.responseWriterState)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛresponseWriterState;
[GoMethodHost(typeof(http2_package.roundRobinWriteScheduler)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛroundRobinWriteScheduler;
[GoMethodHost(typeof(http2_package.serverConn)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛserverConn;
[GoMethodHost(typeof(http2_package.serverInternalState)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛserverInternalState;
[GoMethodHost(typeof(http2_package.sortPriorityNodeSiblingsRFC7540)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛsortPriorityNodeSiblingsRFC7540;
[GoMethodHost(typeof(http2_package.sorter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛsorter;
[GoMethodHost(typeof(http2_package.stickyErrWriter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛstickyErrWriter;
[GoMethodHost(typeof(http2_package.stream)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛstream;
[GoMethodHost(typeof(http2_package.streamState)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛstreamState;
[GoMethodHost(typeof(http2_package.transportResponseBody)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛtransportResponseBody;
[GoMethodHost(typeof(http2_package.unencryptedTransport)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛunencryptedTransport;
[GoMethodHost(typeof(http2_package.write100ContinueHeadersFrame)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛwrite100ContinueHeadersFrame;
[GoMethodHost(typeof(http2_package.writeData)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛwriteData;
[GoMethodHost(typeof(http2_package.writeGoAway)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛwriteGoAway;
[GoMethodHost(typeof(http2_package.writePing)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛwritePing;
[GoMethodHost(typeof(http2_package.writePingAck)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛwritePingAck;
[GoMethodHost(typeof(http2_package.writePushPromise)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛwritePushPromise;
[GoMethodHost(typeof(http2_package.writeQueue)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛwriteQueue;
[GoMethodHost(typeof(http2_package.writeQueuePool)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛwriteQueuePool;
[GoMethodHost(typeof(http2_package.writeResHeaders)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛwriteResHeaders;
[GoMethodHost(typeof(http2_package.writeSettings)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛwriteSettings;
[GoMethodHost(typeof(http2_package.writeSettingsAck)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛwriteSettingsAck;
[GoMethodHost(typeof(http2_package.writeWindowUpdate)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class http2ᴛwriteWindowUpdate;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class http2ᴛClientConn {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<Δhttp.Response>, error) RoundTrip(this ж<ClientConn> Ꮡcc, ж<Δhttp.Request> Ꮡreq) => http2_package.RoundTrip⁔(Ꮡcc, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetDoNotReuse(this ж<ClientConn> Ꮡcc) => http2_package.SetDoNotReuse⁔(Ꮡcc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool CanTakeNewRequest(this ж<ClientConn> Ꮡcc) => http2_package.CanTakeNewRequest⁔(Ꮡcc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ReserveNewRequest(this ж<ClientConn> Ꮡcc) => http2_package.ReserveNewRequest⁔(Ꮡcc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ClientConnState State(this ж<ClientConn> Ꮡcc) => http2_package.State⁔(Ꮡcc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Shutdown(this ж<ClientConn> Ꮡcc, context.Context ctx) => http2_package.Shutdown⁔(Ꮡcc, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Close(this ж<ClientConn> Ꮡcc) => http2_package.Close⁔(Ꮡcc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Ping(this ж<ClientConn> Ꮡcc, context.Context ctx) => http2_package.Ping⁔(Ꮡcc, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void healthCheck(this ж<ClientConn> Ꮡcc) => http2_package.healthCheck⁔(Ꮡcc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setDoNotReuse(this ж<ClientConn> Ꮡcc) => http2_package.setDoNotReuse⁔(Ꮡcc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setGoAway(this ж<ClientConn> Ꮡcc, ж<GoAwayFrame> Ꮡf) => http2_package.setGoAway⁔(Ꮡcc, Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool canTakeNewRequest(this ж<ClientConn> Ꮡcc) => http2_package.canTakeNewRequest⁔(Ꮡcc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool reserveNewRequest(this ж<ClientConn> Ꮡcc) => http2_package.reserveNewRequest⁔(Ꮡcc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ClientConnState state(this ж<ClientConn> Ꮡcc) => http2_package.state⁔(Ꮡcc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static clientConnIdleState idleState(this ж<ClientConn> Ꮡcc) => http2_package.idleState⁔(Ꮡcc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static clientConnIdleState /*st*/ idleStateLocked(this ref ClientConn cc) => http2_package.idleStateLocked⁔(ref cc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isUsableLocked(this ref ClientConn cc) => http2_package.isUsableLocked⁔(ref cc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool canReserveLocked(this ref ClientConn cc) => http2_package.canReserveLocked⁔(ref cc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint currentRequestCountLocked(this ref ClientConn cc) => http2_package.currentRequestCountLocked⁔(ref cc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool canTakeNewRequestLocked(this ref ClientConn cc) => http2_package.canTakeNewRequestLocked⁔(ref cc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint availableLocked(this ref ClientConn cc) => http2_package.availableLocked⁔(ref cc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool tooIdleLocked(this ref ClientConn cc) => http2_package.tooIdleLocked⁔(ref cc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void onIdleTimeout(this ж<ClientConn> Ꮡcc) => http2_package.onIdleTimeout⁔(Ꮡcc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void closeConn(this ж<ClientConn> Ꮡcc) => http2_package.closeConn⁔(Ꮡcc);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void forceCloseConn(this ref ClientConn cc) => http2_package.forceCloseConn⁔(ref cc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void closeIfIdle(this ж<ClientConn> Ꮡcc) => http2_package.closeIfIdle⁔(Ꮡcc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void stopIdleTimer(this ref ClientConn cc) => http2_package.stopIdleTimer⁔(ref cc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isDoNotReuseAndIdle(this ж<ClientConn> Ꮡcc) => http2_package.isDoNotReuseAndIdle⁔(Ꮡcc);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error shutdown(this ж<ClientConn> Ꮡcc, context.Context ctx) => http2_package.shutdown⁔(Ꮡcc, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error sendGoAway(this ж<ClientConn> Ꮡcc) => http2_package.sendGoAway⁔(Ꮡcc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void closeForError(this ж<ClientConn> Ꮡcc, error err) => http2_package.closeForError⁔(Ꮡcc, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error close(this ж<ClientConn> Ꮡcc) => http2_package.close⁔(Ꮡcc);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void closeForLostPing(this ж<ClientConn> Ꮡcc) => http2_package.closeForLostPing⁔(Ꮡcc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static time.Duration responseHeaderTimeout(this ref ClientConn cc) => http2_package.responseHeaderTimeout⁔(ref cc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void decrStreamReservations(this ж<ClientConn> Ꮡcc) => http2_package.decrStreamReservations⁔(Ꮡcc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void decrStreamReservationsLocked(this ref ClientConn cc) => http2_package.decrStreamReservationsLocked⁔(ref cc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Δhttp.Response>, error) roundTrip(this ж<ClientConn> Ꮡcc, ж<Δhttp.Request> Ꮡreq) => http2_package.roundTrip⁔(Ꮡcc, Ꮡreq);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<Δhttp.Response>, error) internalRoundTrip(this ж<ClientConn> Ꮡcc, ж<Δhttp.Request> Ꮡreq, Action<ж<clientStream>> streamf) => http2_package.internalRoundTrip⁔(Ꮡcc, Ꮡreq, streamf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error awaitOpenSlotForStreamLocked(this ref ClientConn cc, ж<clientStream> Ꮡcs) => http2_package.awaitOpenSlotForStreamLocked⁔(ref cc, Ꮡcs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error writeHeaders(this ref ClientConn cc, uint32 streamID, bool endStream, nint maxFrameSize, slice<byte> hdrs) => http2_package.writeHeaders⁔(ref cc, streamID, endStream, maxFrameSize, hdrs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) encodeTrailers(this ref ClientConn cc, Δhttp.Header trailer) => http2_package.encodeTrailers⁔(ref cc, trailer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void writeHeader(this ref ClientConn cc, @string name, @string value) => http2_package.writeHeader⁔(ref cc, name, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addStreamLocked(this ж<ClientConn> Ꮡcc, ж<clientStream> Ꮡcs) => http2_package.addStreamLocked⁔(Ꮡcc, Ꮡcs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void forgetStreamID(this ж<ClientConn> Ꮡcc, uint32 id) => http2_package.forgetStreamID⁔(Ꮡcc, id);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void readLoop(this ж<ClientConn> Ꮡcc) => http2_package.readLoop⁔(Ꮡcc);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void countReadFrameError(this ref ClientConn cc, error err) => http2_package.countReadFrameError⁔(ref cc, err);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error ping(this ж<ClientConn> Ꮡcc, context.Context ctx) => http2_package.ping⁔(Ꮡcc, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void writeStreamReset(this ж<ClientConn> Ꮡcc, uint32 streamID, ErrCode code, bool ping, error err) => http2_package.writeStreamReset⁔(Ꮡcc, streamID, code, ping, err);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void logf(this ref ClientConn cc, @string format, params ꓸꓸꓸany argsʗp) => http2_package.logf⁔(ref cc, format, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void vlogf(this ref ClientConn cc, @string format, params ꓸꓸꓸany argsʗp) => http2_package.vlogf⁔(ref cc, format, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void maybeCallStateHook(this ref ClientConn cc) => http2_package.maybeCallStateHook⁔(ref cc);
}
partial class http2ᴛConnectionError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ConnectionError e) => http2_package.Error⁔(e);
}
partial class http2ᴛContinuationFrame {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> HeaderBlockFragment(this ref ContinuationFrame f) => http2_package.HeaderBlockFragment⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HeadersEnded(this ref ContinuationFrame f) => http2_package.HeadersEnded⁔(ref f);
}
partial class http2ᴛDataFrame {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool StreamEnded(this ref DataFrame f) => http2_package.StreamEnded⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> Data(this ref DataFrame f) => http2_package.Data⁔(ref f);
}
partial class http2ᴛErrCode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ErrCode e) => http2_package.String⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string stringToken(this ErrCode e) => http2_package.stringToken⁔(e);
}
partial class http2ᴛFlags {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has(this Flags f, Flags v) => http2_package.Has⁔(f, v);
}
partial class http2ᴛFrameHeader {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FrameHeader Header(this FrameHeader h) => http2_package.Header⁔(h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this FrameHeader h) => http2_package.String⁔(h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void writeDebug(this FrameHeader h, ж<bytes.Buffer> Ꮡbuf) => http2_package.writeDebug⁔(h, Ꮡbuf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void checkValid(this ref FrameHeader h) => http2_package.checkValid⁔(ref h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void invalidate(this ref FrameHeader h) => http2_package.invalidate⁔(ref h);
}
partial class http2ᴛFrameType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this FrameType t) => http2_package.String⁔(t);
}
partial class http2ᴛFrameWriteRequest {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static uint32 StreamID(this FrameWriteRequest wr) => http2_package.StreamID⁔(wr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isControl(this FrameWriteRequest wr) => http2_package.isControl⁔(wr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint DataSize(this FrameWriteRequest wr) => http2_package.DataSize⁔(wr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (FrameWriteRequest, FrameWriteRequest, nint) Consume(this FrameWriteRequest wr, int32 n) => http2_package.Consume⁔(wr, n);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string String(this FrameWriteRequest wr) => http2_package.String⁔(wr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void replyToWriter(this ref FrameWriteRequest wr, error err) => http2_package.replyToWriter⁔(ref wr, err);
}
partial class http2ᴛFramer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static uint32 maxHeaderListSize(this ref Framer fr) => http2_package.maxHeaderListSize⁔(ref fr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void startWrite(this ref Framer f, FrameType ftype, Flags flags, uint32 streamID) => http2_package.startWrite⁔(ref f, ftype, flags, streamID);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error endWrite(this ж<Framer> Ꮡf) => http2_package.endWrite⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void logWrite(this ж<Framer> Ꮡf) => http2_package.logWrite⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void writeByte(this ref Framer f, byte v) => http2_package.writeByte⁔(ref f, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void writeBytes(this ref Framer f, slice<byte> v) => http2_package.writeBytes⁔(ref f, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void writeUint16(this ref Framer f, uint16 v) => http2_package.writeUint16⁔(ref f, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void writeUint32(this ref Framer f, uint32 v) => http2_package.writeUint32⁔(ref f, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetReuseFrames(this ref Framer fr) => http2_package.SetReuseFrames⁔(ref fr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetMaxReadFrameSize(this ref Framer fr, uint32 v) => http2_package.SetMaxReadFrameSize⁔(ref fr, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error ErrorDetail(this ref Framer fr) => http2_package.ErrorDetail⁔(ref fr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (FrameHeader, error) ReadFrameHeader(this ref Framer fr) => http2_package.ReadFrameHeader⁔(ref fr);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (Frame, error) ReadFrameForHeader(this ж<Framer> Ꮡfr, FrameHeader fh) => http2_package.ReadFrameForHeader⁔(Ꮡfr, fh);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Frame, error) ReadFrame(this ж<Framer> Ꮡfr) => http2_package.ReadFrame⁔(Ꮡfr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error connError(this ref Framer fr, ErrCode code, @string reason) => http2_package.connError⁔(ref fr, code, reason);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error checkFrameOrder(this ref Framer fr, FrameHeader fh) => http2_package.checkFrameOrder⁔(ref fr, fh);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteData(this ж<Framer> Ꮡf, uint32 streamID, bool endStream, slice<byte> data) => http2_package.WriteData⁔(Ꮡf, streamID, endStream, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteDataPadded(this ж<Framer> Ꮡf, uint32 streamID, bool endStream, slice<byte> data, slice<byte> pad) => http2_package.WriteDataPadded⁔(Ꮡf, streamID, endStream, data, pad);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error startWriteDataPadded(this ref Framer f, uint32 streamID, bool endStream, slice<byte> data, slice<byte> pad) => http2_package.startWriteDataPadded⁔(ref f, streamID, endStream, data, pad);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteSettings(this ж<Framer> Ꮡf, params ꓸꓸꓸSetting settingsʗp) => http2_package.WriteSettings⁔(Ꮡf, settingsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteSettingsAck(this ж<Framer> Ꮡf) => http2_package.WriteSettingsAck⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WritePing(this ж<Framer> Ꮡf, bool ack, /*[8]*/ array<byte> data) => http2_package.WritePing⁔(Ꮡf, ack, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteGoAway(this ж<Framer> Ꮡf, uint32 maxStreamID, ErrCode code, slice<byte> debugData) => http2_package.WriteGoAway⁔(Ꮡf, maxStreamID, code, debugData);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteWindowUpdate(this ж<Framer> Ꮡf, uint32 streamID, uint32 incr) => http2_package.WriteWindowUpdate⁔(Ꮡf, streamID, incr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteHeaders(this ж<Framer> Ꮡf, HeadersFrameParam p) => http2_package.WriteHeaders⁔(Ꮡf, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WritePriority(this ж<Framer> Ꮡf, uint32 streamID, PriorityParam p) => http2_package.WritePriority⁔(Ꮡf, streamID, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WritePriorityUpdate(this ж<Framer> Ꮡf, uint32 streamID, @string priority) => http2_package.WritePriorityUpdate⁔(Ꮡf, streamID, priority);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteRSTStream(this ж<Framer> Ꮡf, uint32 streamID, ErrCode code) => http2_package.WriteRSTStream⁔(Ꮡf, streamID, code);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteContinuation(this ж<Framer> Ꮡf, uint32 streamID, bool endHeaders, slice<byte> headerBlockFragment) => http2_package.WriteContinuation⁔(Ꮡf, streamID, endHeaders, headerBlockFragment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WritePushPromise(this ж<Framer> Ꮡf, PushPromiseParam p) => http2_package.WritePushPromise⁔(Ꮡf, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteRawFrame(this ж<Framer> Ꮡf, FrameType t, Flags flags, uint32 streamID, slice<byte> payload) => http2_package.WriteRawFrame⁔(Ꮡf, t, flags, streamID, payload);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint maxHeaderStringLen(this ref Framer fr) => http2_package.maxHeaderStringLen⁔(ref fr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Frame, error) readMetaFrame(this ж<Framer> Ꮡfr, ж<HeadersFrame> Ꮡhf) => http2_package.readMetaFrame⁔(Ꮡfr, Ꮡhf);
}
partial class http2ᴛGoAwayError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this GoAwayError e) => http2_package.Error⁔(e);
}
partial class http2ᴛGoAwayFrame {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> DebugData(this ref GoAwayFrame f) => http2_package.DebugData⁔(ref f);
}
partial class http2ᴛHeadersFrame {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> HeaderBlockFragment(this ref HeadersFrame f) => http2_package.HeaderBlockFragment⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HeadersEnded(this ref HeadersFrame f) => http2_package.HeadersEnded⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool StreamEnded(this ref HeadersFrame f) => http2_package.StreamEnded⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasPriority(this ref HeadersFrame f) => http2_package.HasPriority⁔(ref f);
}
partial class http2ᴛMetaHeadersFrame {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string PseudoValue(this ref MetaHeadersFrame mh, @string pseudo) => http2_package.PseudoValue⁔(ref mh, pseudo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<hpack.HeaderField> RegularFields(this ref MetaHeadersFrame mh) => http2_package.RegularFields⁔(ref mh);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<hpack.HeaderField> PseudoFields(this ref MetaHeadersFrame mh) => http2_package.PseudoFields⁔(ref mh);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (PriorityParam p, bool priorityAwareAfter, bool hasIntermediary) rfc9218Priority(this ref MetaHeadersFrame mh, bool priorityAware) => http2_package.rfc9218Priority⁔(ref mh, priorityAware);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error checkPseudos(this ref MetaHeadersFrame mh) => http2_package.checkPseudos⁔(ref mh);
}
partial class http2ᴛPingFrame {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsAck(this ref PingFrame f) => http2_package.IsAck⁔(ref f);
}
partial class http2ᴛPriorityParam {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsZero(this PriorityParam p) => http2_package.IsZero⁔(p);
}
partial class http2ᴛPushPromiseFrame {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> HeaderBlockFragment(this ref PushPromiseFrame f) => http2_package.HeaderBlockFragment⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HeadersEnded(this ref PushPromiseFrame f) => http2_package.HeadersEnded⁔(ref f);
}
partial class http2ᴛServeConnOpts {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static context.Context context(this ж<ServeConnOpts> Ꮡo) => http2_package.context⁔(Ꮡo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<Δhttp.Server> baseConfig(this ж<ServeConnOpts> Ꮡo) => http2_package.baseConfig⁔(Ꮡo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Δhttp.Handler handler(this ж<ServeConnOpts> Ꮡo) => http2_package.handler⁔(Ꮡo);
}
partial class http2ᴛServer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void serveConn(this ж<Server> Ꮡs, net.Conn c, ж<ServeConnOpts> Ꮡopts, Action<ж<serverConn>> newf) => http2_package.serveConn⁔(Ꮡs, c, Ꮡopts, newf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ServeConn(this ж<Server> Ꮡs, net.Conn c, ж<ServeConnOpts> Ꮡopts) => http2_package.ServeConn⁔(Ꮡs, c, Ꮡopts);
}
partial class http2ᴛSetting {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Setting s) => http2_package.String⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Valid(this Setting s) => http2_package.Valid⁔(s);
}
partial class http2ᴛSettingID {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this SettingID s) => http2_package.String⁔(s);
}
partial class http2ᴛSettingsFrame {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsAck(this ref SettingsFrame f) => http2_package.IsAck⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (uint32 v, bool ok) Value(this ref SettingsFrame f, SettingID id) => http2_package.Value⁔(ref f, id);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Setting Setting(this ref SettingsFrame f, nint i) => http2_package.Setting⁔(ref f, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint NumSettings(this ref SettingsFrame f) => http2_package.NumSettings⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasDuplicates(this ref SettingsFrame f) => http2_package.HasDuplicates⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error ForeachSetting(this ref SettingsFrame f, Func<Setting, error> fn) => http2_package.ForeachSetting⁔(ref f, fn);
}
partial class http2ᴛStreamError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this StreamError e) => http2_package.Error⁔(e);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error writeFrame(this StreamError se, writeContext ctx) => http2_package.writeFrame⁔(se, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool staysWithinBuffer(this StreamError se, nint max) => http2_package.staysWithinBuffer⁔(se, max);
}
partial class http2ᴛTransport {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static uint32 maxHeaderListSize(this ref Transport t) => http2_package.maxHeaderListSize⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool disableCompression(this ref Transport t) => http2_package.disableCompression⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ClientConnPool connPool(this ж<Transport> Ꮡt) => http2_package.connPool⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void initConnPool(this ж<Transport> Ꮡt) => http2_package.initConnPool⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Δhttp.Response>, error) roundTripOpt(this ж<Transport> Ꮡt, ж<Δhttp.Request> Ꮡreq, RoundTripOpt opt) => http2_package.roundTripOpt⁔(Ꮡt, Ꮡreq, opt);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void closeIdleConnections(this ж<Transport> Ꮡt) => http2_package.closeIdleConnections⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<ClientConn>, error) dialClientConn(this ж<Transport> Ꮡt, context.Context ctx, @string addr, bool singleUse) => http2_package.dialClientConn⁔(Ꮡt, ctx, addr, singleUse);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<tls.Config> newTLSConfig(this ref Transport t, @string host) => http2_package.newTLSConfig⁔(ref t, host);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool disableKeepAlives(this ref Transport t) => http2_package.disableKeepAlives⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static time.Duration expectContinueTimeout(this ref Transport t) => http2_package.expectContinueTimeout⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<ClientConn>, error) newUserClientConn(this ж<Transport> Ꮡt, net.Conn c) => http2_package.newUserClientConn⁔(Ꮡt, c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<ClientConn>, error) newClientConn(this ж<Transport> Ꮡt, net.Conn c, bool singleUse, Action internalStateHook) => http2_package.newClientConn⁔(Ꮡt, c, singleUse, internalStateHook);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static time.Duration idleConnTimeout(this ref Transport t) => http2_package.idleConnTimeout⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<Δhttp.Response>, error) RoundTrip(this ж<Transport> Ꮡt, ж<Δhttp.Request> Ꮡreq) => http2_package.RoundTrip⁔(Ꮡt, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<Δhttp.Response>, error) RoundTripOpt(this ж<Transport> Ꮡt, ж<Δhttp.Request> Ꮡreq, RoundTripOpt opt) => http2_package.RoundTripOpt⁔(Ꮡt, Ꮡreq, opt);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void CloseIdleConnections(this ж<Transport> Ꮡt) => http2_package.CloseIdleConnections⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<ClientConn>, error) NewClientConn(this ж<Transport> Ꮡt, net.Conn c) => http2_package.NewClientConn⁔(Ꮡt, c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Δhttp.Response>, error) roundTripViaPool(this ref Transport t, ж<Δhttp.Request> Ꮡreq, RoundTripOpt opt, ClientConnPool pool) => http2_package.roundTripViaPool⁔(ref t, Ꮡreq, opt, pool);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void vlogf(this ref Transport t, @string format, params ꓸꓸꓸany argsʗp) => http2_package.vlogf⁔(ref t, format, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void logf(this ref Transport t, @string format, params ꓸꓸꓸany argsʗp) => http2_package.logf⁔(ref t, format, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (net.Conn, error) dialTLS(this ref Transport t, context.Context ctx, @string network, @string addr, ж<tls.Config> ᏑtlsCfg) => http2_package.dialTLS⁔(ref t, ctx, network, addr, ᏑtlsCfg);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<tls.Conn>, error) dialTLSWithContext(this ref Transport t, context.Context ctx, @string network, @string addr, ж<tls.Config> Ꮡcfg) => http2_package.dialTLSWithContext⁔(ref t, ctx, network, addr, Ꮡcfg);
}
partial class http2ᴛUnknownFrame {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> Payload(this ref UnknownFrame f) => http2_package.Payload⁔(ref f);
}
partial class http2ᴛaddConnCall {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void run(this ref addConnCall c, ж<Transport> Ꮡt, @string key, net.Conn nc) => http2_package.run⁔(ref c, Ꮡt, key, nc);
}
partial class http2ᴛbufferedWriter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Available(this ref bufferedWriter w) => http2_package.Available⁔(ref w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) Write(this ж<bufferedWriter> Ꮡw, slice<byte> p) => http2_package.Write⁔(Ꮡw, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Flush(this ref bufferedWriter w) => http2_package.Flush⁔(ref w);
}
partial class http2ᴛbufferedWriterTimeoutWriter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) Write(this ref bufferedWriterTimeoutWriter w, slice<byte> p) => http2_package.Write⁔(ref w, p);
}
partial class http2ᴛchunkWriter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) Write(this chunkWriter cw, slice<byte> p) => http2_package.Write⁔(cw, p);
}
partial class http2ᴛclientConnPool {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<ClientConn>, error) GetClientConn(this ж<clientConnPool> Ꮡp, ж<Δhttp.Request> Ꮡreq, @string addr) => http2_package.GetClientConn⁔(Ꮡp, Ꮡreq, addr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<ClientConn>, error) getClientConn(this ж<clientConnPool> Ꮡp, ж<Δhttp.Request> Ꮡreq, @string addr, bool dialOnMiss) => http2_package.getClientConn⁔(Ꮡp, Ꮡreq, addr, dialOnMiss);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<dialCall> getStartDialLocked(this ж<clientConnPool> Ꮡp, context.Context ctx, @string addr) => http2_package.getStartDialLocked⁔(Ꮡp, ctx, addr);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (bool used, error err) addConnIfNeeded(this ж<clientConnPool> Ꮡp, @string key, ж<Transport> Ꮡt, net.Conn c) => http2_package.addConnIfNeeded⁔(Ꮡp, key, Ꮡt, c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addConnLocked(this ref clientConnPool p, @string key, ж<ClientConn> Ꮡcc) => http2_package.addConnLocked⁔(ref p, key, Ꮡcc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void MarkDead(this ж<clientConnPool> Ꮡp, ж<ClientConn> Ꮡcc) => http2_package.MarkDead⁔(Ꮡp, Ꮡcc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void closeIdleConnections(this ж<clientConnPool> Ꮡp) => http2_package.closeIdleConnections⁔(Ꮡp);
}
partial class http2ᴛclientConnReadLoop {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void cleanup(this ж<clientConnReadLoop> Ꮡrl) => http2_package.cleanup⁔(Ꮡrl);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error run(this ж<clientConnReadLoop> Ꮡrl) => http2_package.run⁔(Ꮡrl);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error processHeaders(this ж<clientConnReadLoop> Ꮡrl, ж<MetaHeadersFrame> Ꮡf) => http2_package.processHeaders⁔(Ꮡrl, Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Δhttp.Response>, error) handleResponse(this ref clientConnReadLoop rl, ж<clientStream> Ꮡcs, ж<MetaHeadersFrame> Ꮡf) => http2_package.handleResponse⁔(ref rl, Ꮡcs, Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error processTrailers(this ж<clientConnReadLoop> Ꮡrl, ж<clientStream> Ꮡcs, ж<MetaHeadersFrame> Ꮡf) => http2_package.processTrailers⁔(Ꮡrl, Ꮡcs, Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error processData(this ж<clientConnReadLoop> Ꮡrl, ж<DataFrame> Ꮡf) => http2_package.processData⁔(Ꮡrl, Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void endStream(this ж<clientConnReadLoop> Ꮡrl, ж<clientStream> Ꮡcs) => http2_package.endStream⁔(Ꮡrl, Ꮡcs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void endStreamError(this ref clientConnReadLoop rl, ж<clientStream> Ꮡcs, error err) => http2_package.endStreamError⁔(ref rl, Ꮡcs, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void endStreamErrorLocked(this ref clientConnReadLoop rl, ж<clientStream> Ꮡcs, error err) => http2_package.endStreamErrorLocked⁔(ref rl, Ꮡcs, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<clientStream> streamByID(this ж<clientConnReadLoop> Ꮡrl, uint32 id, bool headerOrData) => http2_package.streamByID⁔(Ꮡrl, id, headerOrData);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error processGoAway(this ref clientConnReadLoop rl, ж<GoAwayFrame> Ꮡf) => http2_package.processGoAway⁔(ref rl, Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error processSettings(this ж<clientConnReadLoop> Ꮡrl, ж<SettingsFrame> Ꮡf) => http2_package.processSettings⁔(Ꮡrl, Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error processSettingsNoWrite(this ж<clientConnReadLoop> Ꮡrl, ж<SettingsFrame> Ꮡf) => http2_package.processSettingsNoWrite⁔(Ꮡrl, Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error processWindowUpdate(this ж<clientConnReadLoop> Ꮡrl, ж<WindowUpdateFrame> Ꮡf) => http2_package.processWindowUpdate⁔(Ꮡrl, Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error processResetStream(this ж<clientConnReadLoop> Ꮡrl, ж<RSTStreamFrame> Ꮡf) => http2_package.processResetStream⁔(Ꮡrl, Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error processPing(this ж<clientConnReadLoop> Ꮡrl, ж<PingFrame> Ꮡf) => http2_package.processPing⁔(Ꮡrl, Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error processPushPromise(this ref clientConnReadLoop rl, ж<PushPromiseFrame> Ꮡf) => http2_package.processPushPromise⁔(ref rl, Ꮡf);
}
partial class http2ᴛclientStream {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Func<nint, textproto.MIMEHeader, error> get1xxTraceFunc(this ref clientStream cs) => http2_package.get1xxTraceFunc⁔(ref cs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void abortStream(this ж<clientStream> Ꮡcs, error err) => http2_package.abortStream⁔(Ꮡcs, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void abortStreamLocked(this ж<clientStream> Ꮡcs, error err) => http2_package.abortStreamLocked⁔(Ꮡcs, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void abortRequestBodyWrite(this ж<clientStream> Ꮡcs) => http2_package.abortRequestBodyWrite⁔(Ꮡcs);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void closeReqBodyLocked(this ж<clientStream> Ꮡcs) => http2_package.closeReqBodyLocked⁔(Ꮡcs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void doRequest(this ж<clientStream> Ꮡcs, ж<Δhttp.Request> Ꮡreq, Action<ж<clientStream>> streamf) => http2_package.doRequest⁔(Ꮡcs, Ꮡreq, streamf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ writeRequest(this ж<clientStream> Ꮡcs, ж<Δhttp.Request> Ꮡreq, Action<ж<clientStream>> streamf) => http2_package.writeRequest⁔(Ꮡcs, Ꮡreq, streamf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error encodeAndWriteHeaders(this ж<clientStream> Ꮡcs, ж<Δhttp.Request> Ꮡreq) => http2_package.encodeAndWriteHeaders⁔(Ꮡcs, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void cleanupWriteRequest(this ж<clientStream> Ꮡcs, error err) => http2_package.cleanupWriteRequest⁔(Ꮡcs, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint frameScratchBufferLen(this ref clientStream cs, nint maxFrameSize) => http2_package.frameScratchBufferLen⁔(ref cs, maxFrameSize);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ writeRequestBody(this ж<clientStream> Ꮡcs, ж<Δhttp.Request> Ꮡreq) => http2_package.writeRequestBody⁔(Ꮡcs, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (int32 taken, error err) awaitFlowControl(this ж<clientStream> Ꮡcs, nint maxBytes) => http2_package.awaitFlowControl⁔(Ꮡcs, maxBytes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void copyTrailers(this ref clientStream cs) => http2_package.copyTrailers⁔(ref cs);
}
partial class http2ᴛcloseWaiter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Init(this ref closeWaiter cw) => http2_package.Init⁔(ref cw);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Close(this closeWaiter cw) => http2_package.Close⁔(cw);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Wait(this closeWaiter cw) => http2_package.Wait⁔(cw);
}
partial class http2ᴛconnError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this connError e) => http2_package.Error⁔(e);
}
partial class http2ᴛdataBuffer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Read(this ref dataBuffer b, slice<byte> p) => http2_package.Read⁔(ref b, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> bytesFromFirstChunk(this ref dataBuffer b) => http2_package.bytesFromFirstChunk⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this ref dataBuffer b) => http2_package.Len⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Write(this ref dataBuffer b, slice<byte> p) => http2_package.Write⁔(ref b, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> lastChunkOrAlloc(this ref dataBuffer b, int64 want) => http2_package.lastChunkOrAlloc⁔(ref b, want);
}
partial class http2ᴛdialCall {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void dial(this ref dialCall c, context.Context ctx, @string addr) => http2_package.dial⁔(ref c, ctx, addr);
}
partial class http2ᴛduplicatePseudoHeaderError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this duplicatePseudoHeaderError e) => http2_package.Error⁔(e);
}
partial class http2ᴛeofReader {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Read(this eofReader _Δp0, slice<byte> _Δp1) => http2_package.Read⁔(_Δp0, _Δp1);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (byte, error) ReadByte(this eofReader _) => http2_package.ReadByte⁔(_);
}
partial class http2ᴛerringRoundTripper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error RoundTripErr(this erringRoundTripper rt) => http2_package.RoundTripErr⁔(rt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Δhttp.Response>, error) RoundTrip(this erringRoundTripper rt, ж<Δhttp.Request> _) => http2_package.RoundTrip⁔(rt, _);
}
partial class http2ᴛflushFrameWriter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error writeFrame(this flushFrameWriter _, writeContext ctx) => http2_package.writeFrame⁔(_, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool staysWithinBuffer(this flushFrameWriter _, nint max) => http2_package.staysWithinBuffer⁔(_, max);
}
partial class http2ᴛframeCache {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<DataFrame> getDataFrame(this ж<frameCache> Ꮡfc) => http2_package.getDataFrame⁔(Ꮡfc);
}
partial class http2ᴛgoAwayFlowError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this goAwayFlowError _) => http2_package.Error⁔(_);
}
partial class http2ᴛgoroutineLock {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void check(this goroutineLock g) => http2_package.check⁔(g);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void checkNotOn(this goroutineLock g) => http2_package.checkNotOn⁔(g);
}
partial class http2ᴛgzipReader {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<gzip.Reader>, error) acquire(this ж<gzipReader> Ꮡgz) => http2_package.acquire⁔(Ꮡgz);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void release(this ж<gzipReader> Ꮡgz, ж<gzip.Reader> Ꮡzr) => http2_package.release⁔(Ꮡgz, Ꮡzr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void close(this ж<gzipReader> Ꮡgz) => http2_package.close⁔(Ꮡgz);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) Read(this ж<gzipReader> Ꮡgz, slice<byte> p) => http2_package.Read⁔(Ꮡgz, p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Close(this ж<gzipReader> Ꮡgz) => http2_package.Close⁔(Ꮡgz);
}
partial class http2ᴛhandlerPanicRST {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error writeFrame(this handlerPanicRST hp, writeContext ctx) => http2_package.writeFrame⁔(hp, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool staysWithinBuffer(this handlerPanicRST hp, nint max) => http2_package.staysWithinBuffer⁔(hp, max);
}
partial class http2ᴛheaderFieldNameError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this headerFieldNameError e) => http2_package.Error⁔(e);
}
partial class http2ᴛheaderFieldValueError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this headerFieldValueError e) => http2_package.Error⁔(e);
}
partial class http2ᴛhttpError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this ref httpError e) => http2_package.Error⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Timeout(this ref httpError e) => http2_package.Timeout⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Temporary(this ref httpError e) => http2_package.Temporary⁔(ref e);
}
partial class http2ᴛinflow {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void init(this ref inflow f, int32 n) => http2_package.init⁔(ref f, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static int32 /*connAdd*/ add(this ref inflow f, nint n) => http2_package.add⁔(ref f, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool take(this ref inflow f, uint32 n) => http2_package.take⁔(ref f, n);
}
partial class http2ᴛmissingBody {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Close(this missingBody _) => http2_package.Close⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Read(this missingBody _Δp0, slice<byte> _Δp1) => http2_package.Read⁔(_Δp0, _Δp1);
}
partial class http2ᴛnetHTTPClientConn {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Δhttp.Response>, error) RoundTrip(this netHTTPClientConn cc, ж<Δhttp.Request> Ꮡreq) => http2_package.RoundTrip⁔(cc, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Close(this netHTTPClientConn cc) => http2_package.Close⁔(cc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Err(this netHTTPClientConn cc) => http2_package.Err⁔(cc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Reserve(this netHTTPClientConn cc) => http2_package.Reserve⁔(cc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Release(this netHTTPClientConn cc) => http2_package.Release⁔(cc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Available(this netHTTPClientConn cc) => http2_package.Available⁔(cc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint InFlight(this netHTTPClientConn cc) => http2_package.InFlight⁔(cc);
}
partial class http2ᴛnoBodyReader {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Close(this noBodyReader _) => http2_package.Close⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Read(this noBodyReader _Δp0, slice<byte> _Δp1) => http2_package.Read⁔(_Δp0, _Δp1);
}
partial class http2ᴛnoCachedConnError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void IsHTTP2NoCachedConnError(this noCachedConnError _) => http2_package.IsHTTP2NoCachedConnError⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this noCachedConnError _) => http2_package.Error⁔(_);
}
partial class http2ᴛnoDialClientConnPool {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<ClientConn>, error) GetClientConn(this noDialClientConnPool p, ж<Δhttp.Request> Ꮡreq, @string addr) => http2_package.GetClientConn⁔(p, Ꮡreq, addr);
}
partial class http2ᴛnoDialH2RoundTripper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Δhttp.Response>, error) RoundTrip(this noDialH2RoundTripper rt, ж<Δhttp.Request> Ꮡreq) => http2_package.RoundTrip⁔(rt, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Δhttp.RoundTripper, error) NewClientConn(this noDialH2RoundTripper rt, net.Conn conn, Action internalStateHook) => http2_package.NewClientConn⁔(rt, conn, internalStateHook);
}
partial class http2ᴛoutflow {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setConnFlow(this ref outflow f, ж<outflow> Ꮡcf) => http2_package.setConnFlow⁔(ref f, Ꮡcf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static int32 available(this ref outflow f) => http2_package.available⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void take(this ref outflow f, int32 n) => http2_package.take⁔(ref f, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool add(this ref outflow f, int32 n) => http2_package.add⁔(ref f, n);
}
partial class http2ᴛpipe {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setBuffer(this ж<pipe> Ꮡp, pipeBuffer b) => http2_package.setBuffer⁔(Ꮡp, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this ж<pipe> Ꮡp) => http2_package.Len⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) Read(this ж<pipe> Ꮡp, slice<byte> d) => http2_package.Read⁔(Ꮡp, d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) Write(this ж<pipe> Ꮡp, slice<byte> d) => http2_package.Write⁔(Ꮡp, d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void CloseWithError(this ж<pipe> Ꮡp, error err) => http2_package.CloseWithError⁔(Ꮡp, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void BreakWithError(this ж<pipe> Ꮡp, error err) => http2_package.BreakWithError⁔(Ꮡp, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void closeWithErrorAndCode(this ж<pipe> Ꮡp, error err, Action fn) => http2_package.closeWithErrorAndCode⁔(Ꮡp, err, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void closeWithError(this ж<pipe> Ꮡp, ж<error> Ꮡdst, error err, Action fn) => http2_package.closeWithError⁔(Ꮡp, Ꮡdst, err, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void closeDoneLocked(this ref pipe p) => http2_package.closeDoneLocked⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Err(this ж<pipe> Ꮡp) => http2_package.Err⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static /*<-*/channel<EmptyStruct> Done(this ж<pipe> Ꮡp) => http2_package.Done⁔(Ꮡp);
}
partial class http2ᴛpriorityNodeRFC7540 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setParent(this ж<priorityNodeRFC7540> Ꮡn, ж<priorityNodeRFC7540> Ꮡparent) => http2_package.setParent⁔(Ꮡn, Ꮡparent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addBytes(this ж<priorityNodeRFC7540> Ꮡn, int64 b) => http2_package.addBytes⁔(Ꮡn, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool walkReadyInOrder(this ж<priorityNodeRFC7540> Ꮡn, bool openParent, ж<slice<ж<priorityNodeRFC7540>>> Ꮡtmp, Func<ж<priorityNodeRFC7540>, bool, bool> f) => http2_package.walkReadyInOrder⁔(Ꮡn, openParent, Ꮡtmp, f);
}
partial class http2ᴛpriorityWriteSchedulerRFC7540 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void OpenStream(this ж<priorityWriteSchedulerRFC7540> Ꮡws, uint32 streamID, OpenStreamOptions options) => http2_package.OpenStream⁔(Ꮡws, streamID, options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void CloseStream(this ж<priorityWriteSchedulerRFC7540> Ꮡws, uint32 streamID) => http2_package.CloseStream⁔(Ꮡws, streamID);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void AdjustStream(this ж<priorityWriteSchedulerRFC7540> Ꮡws, uint32 streamID, PriorityParam priority) => http2_package.AdjustStream⁔(Ꮡws, streamID, priority);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Push(this ж<priorityWriteSchedulerRFC7540> Ꮡws, FrameWriteRequest wr) => http2_package.Push⁔(Ꮡws, wr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (FrameWriteRequest wr, bool ok) Pop(this ж<priorityWriteSchedulerRFC7540> Ꮡws) => http2_package.Pop⁔(Ꮡws);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addClosedOrIdleNode(this ref priorityWriteSchedulerRFC7540 ws, ж<slice<ж<priorityNodeRFC7540>>> Ꮡlist, nint maxSize, ж<priorityNodeRFC7540> Ꮡn) => http2_package.addClosedOrIdleNode⁔(ref ws, Ꮡlist, maxSize, Ꮡn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void removeNode(this ref priorityWriteSchedulerRFC7540 ws, ж<priorityNodeRFC7540> Ꮡn) => http2_package.removeNode⁔(ref ws, Ꮡn);
}
partial class http2ᴛpriorityWriteSchedulerRFC9218 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void OpenStream(this ref priorityWriteSchedulerRFC9218 ws, uint32 streamID, OpenStreamOptions opt) => http2_package.OpenStream⁔(ref ws, streamID, opt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void CloseStream(this ref priorityWriteSchedulerRFC9218 ws, uint32 streamID) => http2_package.CloseStream⁔(ref ws, streamID);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void AdjustStream(this ref priorityWriteSchedulerRFC9218 ws, uint32 streamID, PriorityParam priority) => http2_package.AdjustStream⁔(ref ws, streamID, priority);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Push(this ref priorityWriteSchedulerRFC9218 ws, FrameWriteRequest wr) => http2_package.Push⁔(ref ws, wr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (FrameWriteRequest, bool) Pop(this ref priorityWriteSchedulerRFC9218 ws) => http2_package.Pop⁔(ref ws);
}
partial class http2ᴛpseudoHeaderError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this pseudoHeaderError e) => http2_package.Error⁔(e);
}
partial class http2ᴛrandomWriteScheduler {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void OpenStream(this ref randomWriteScheduler ws, uint32 streamID, OpenStreamOptions options) => http2_package.OpenStream⁔(ref ws, streamID, options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void CloseStream(this ref randomWriteScheduler ws, uint32 streamID) => http2_package.CloseStream⁔(ref ws, streamID);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void AdjustStream(this ref randomWriteScheduler ws, uint32 streamID, PriorityParam priority) => http2_package.AdjustStream⁔(ref ws, streamID, priority);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Push(this ref randomWriteScheduler ws, FrameWriteRequest wr) => http2_package.Push⁔(ref ws, wr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (FrameWriteRequest, bool) Pop(this ref randomWriteScheduler ws) => http2_package.Pop⁔(ref ws);
}
partial class http2ᴛrequestBody {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Close(this ж<requestBody> Ꮡb) => http2_package.Close⁔(Ꮡb);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) Read(this ref requestBody b, slice<byte> p) => http2_package.Read⁔(ref b, p);
}
partial class http2ᴛresponseWriter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error SetReadDeadline(this ref responseWriter w, time.Time deadline) => http2_package.SetReadDeadline⁔(ref w, deadline);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error SetWriteDeadline(this ref responseWriter w, time.Time deadline) => http2_package.SetWriteDeadline⁔(ref w, deadline);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error EnableFullDuplex(this ref responseWriter w) => http2_package.EnableFullDuplex⁔(ref w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Flush(this ref responseWriter w) => http2_package.Flush⁔(ref w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error FlushError(this ref responseWriter w) => http2_package.FlushError⁔(ref w);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static /*<-*/channel<bool> CloseNotify(this ref responseWriter w) => http2_package.CloseNotify⁔(ref w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Δhttp.Header Header(this ref responseWriter w) => http2_package.Header⁔(ref w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void WriteHeader(this ref responseWriter w, nint code) => http2_package.WriteHeader⁔(ref w, code);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) Write(this ref responseWriter w, slice<byte> p) => http2_package.Write⁔(ref w, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) WriteString(this ref responseWriter w, @string s) => http2_package.WriteString⁔(ref w, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) write(this ref responseWriter w, nint lenData, slice<byte> dataB, @string dataS) => http2_package.write⁔(ref w, lenData, dataB, dataS);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void handlerDone(this ref responseWriter w) => http2_package.handlerDone⁔(ref w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Push(this ref responseWriter w, @string target, ж<Δhttp.PushOptions> Ꮡopts) => http2_package.Push⁔(ref w, target, Ꮡopts);
}
partial class http2ᴛresponseWriterState {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool hasTrailers(this ref responseWriterState rws) => http2_package.hasTrailers⁔(ref rws);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool hasNonemptyTrailers(this ref responseWriterState rws) => http2_package.hasNonemptyTrailers⁔(ref rws);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void declareTrailer(this ref responseWriterState rws, @string k) => http2_package.declareTrailer⁔(ref rws, k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) writeChunk(this ж<responseWriterState> Ꮡrws, slice<byte> p) => http2_package.writeChunk⁔(Ꮡrws, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void promoteUndeclaredTrailers(this ref responseWriterState rws) => http2_package.promoteUndeclaredTrailers⁔(ref rws);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void writeHeader(this ref responseWriterState rws, nint code) => http2_package.writeHeader⁔(ref rws, code);
}
partial class http2ᴛroundRobinWriteScheduler {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void OpenStream(this ref roundRobinWriteScheduler ws, uint32 streamID, OpenStreamOptions options) => http2_package.OpenStream⁔(ref ws, streamID, options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void CloseStream(this ref roundRobinWriteScheduler ws, uint32 streamID) => http2_package.CloseStream⁔(ref ws, streamID);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void AdjustStream(this ref roundRobinWriteScheduler ws, uint32 streamID, PriorityParam priority) => http2_package.AdjustStream⁔(ref ws, streamID, priority);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Push(this ref roundRobinWriteScheduler ws, FrameWriteRequest wr) => http2_package.Push⁔(ref ws, wr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (FrameWriteRequest, bool) Pop(this ref roundRobinWriteScheduler ws) => http2_package.Pop⁔(ref ws);
}
partial class http2ᴛserverConn {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void rejectConn(this ref serverConn sc, ErrCode err, @string debug) => http2_package.rejectConn⁔(ref sc, err, debug);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool writeSchedIgnoresRFC7540(this ref serverConn sc) => http2_package.writeSchedIgnoresRFC7540⁔(ref sc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static uint32 maxHeaderListSize(this ref serverConn sc) => http2_package.maxHeaderListSize⁔(ref sc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static uint32 curOpenStreams(this ref serverConn sc) => http2_package.curOpenStreams⁔(ref sc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Framer> Framer(this ref serverConn sc) => http2_package.Framer⁔(ref sc);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error CloseConn(this ref serverConn sc) => http2_package.CloseConn⁔(ref sc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Flush(this ref serverConn sc) => http2_package.Flush⁔(ref sc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<hpack.Encoder>, ж<bytes.Buffer>) HeaderEncoder(this ж<serverConn> Ꮡsc) => http2_package.HeaderEncoder⁔(Ꮡsc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (streamState, ж<stream>) state(this ref serverConn sc, uint32 streamID) => http2_package.state⁔(ref sc, streamID);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void setConnState(this ref serverConn sc, Δhttp.ConnState state) => http2_package.setConnState⁔(ref sc, state);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void vlogf(this ref serverConn sc, @string format, params ꓸꓸꓸany argsʗp) => http2_package.vlogf⁔(ref sc, format, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void logf(this ref serverConn sc, @string format, params ꓸꓸꓸany argsʗp) => http2_package.logf⁔(ref sc, format, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void condlogf(this ref serverConn sc, error err, @string format, params ꓸꓸꓸany argsʗp) => http2_package.condlogf⁔(ref sc, err, format, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string canonicalHeader(this ref serverConn sc, @string v) => http2_package.canonicalHeader⁔(ref sc, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void readFrames(this ref serverConn sc) => http2_package.readFrames⁔(ref sc);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void writeFrameAsync(this ж<serverConn> Ꮡsc, FrameWriteRequest wr, ж<writeData> Ꮡwd) => http2_package.writeFrameAsync⁔(Ꮡsc, wr, Ꮡwd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void closeAllStreamsOnConnClose(this ж<serverConn> Ꮡsc) => http2_package.closeAllStreamsOnConnClose⁔(Ꮡsc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void stopShutdownTimer(this ref serverConn sc) => http2_package.stopShutdownTimer⁔(ref sc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void notePanic(this ж<serverConn> Ꮡsc) => http2_package.notePanic⁔(Ꮡsc);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void serve(this ж<serverConn> Ꮡsc, http2Config conf) => http2_package.serve⁔(Ꮡsc, conf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void handlePingTimer(this ж<serverConn> Ꮡsc, time.Time lastFrameReadTime) => http2_package.handlePingTimer⁔(Ꮡsc, lastFrameReadTime);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void onSettingsTimer(this ref serverConn sc) => http2_package.onSettingsTimer⁔(ref sc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void onIdleTimer(this ref serverConn sc) => http2_package.onIdleTimer⁔(ref sc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void onReadIdleTimer(this ref serverConn sc) => http2_package.onReadIdleTimer⁔(ref sc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void onShutdownTimer(this ref serverConn sc) => http2_package.onShutdownTimer⁔(ref sc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void sendServeMsg(this ref serverConn sc, any msg) => http2_package.sendServeMsg⁔(ref sc, msg);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error readPreface(this ж<serverConn> Ꮡsc) => http2_package.readPreface⁔(Ꮡsc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error writeDataFromHandler(this ref serverConn sc, ж<stream> Ꮡstream, slice<byte> data, bool endStream) => http2_package.writeDataFromHandler⁔(ref sc, Ꮡstream, data, endStream);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error writeFrameFromHandler(this ref serverConn sc, FrameWriteRequest wr) => http2_package.writeFrameFromHandler⁔(ref sc, wr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void writeFrame(this ж<serverConn> Ꮡsc, FrameWriteRequest wr) => http2_package.writeFrame⁔(Ꮡsc, wr);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void startFrameWrite(this ж<serverConn> Ꮡsc, FrameWriteRequest wr) => http2_package.startFrameWrite⁔(Ꮡsc, wr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void wroteFrame(this ж<serverConn> Ꮡsc, frameWriteResult res) => http2_package.wroteFrame⁔(Ꮡsc, res);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void scheduleFrameWrite(this ж<serverConn> Ꮡsc) => http2_package.scheduleFrameWrite⁔(Ꮡsc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void startGracefulShutdown(this ж<serverConn> Ꮡsc) => http2_package.startGracefulShutdown⁔(Ꮡsc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void startGracefulShutdownInternal(this ж<serverConn> Ꮡsc) => http2_package.startGracefulShutdownInternal⁔(Ꮡsc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void goAway(this ж<serverConn> Ꮡsc, ErrCode code) => http2_package.goAway⁔(Ꮡsc, code);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void shutDownIn(this ж<serverConn> Ꮡsc, time.Duration d) => http2_package.shutDownIn⁔(Ꮡsc, d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void resetStream(this ж<serverConn> Ꮡsc, StreamError se) => http2_package.resetStream⁔(Ꮡsc, se);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool processFrameFromReader(this ж<serverConn> Ꮡsc, readFrameResult res) => http2_package.processFrameFromReader⁔(Ꮡsc, res);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error processFrame(this ж<serverConn> Ꮡsc, Frame f) => http2_package.processFrame⁔(Ꮡsc, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error processPing(this ж<serverConn> Ꮡsc, ж<PingFrame> Ꮡf) => http2_package.processPing⁔(Ꮡsc, Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error processWindowUpdate(this ж<serverConn> Ꮡsc, ж<WindowUpdateFrame> Ꮡf) => http2_package.processWindowUpdate⁔(Ꮡsc, Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error processResetStream(this ж<serverConn> Ꮡsc, ж<RSTStreamFrame> Ꮡf) => http2_package.processResetStream⁔(Ꮡsc, Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void closeStream(this ж<serverConn> Ꮡsc, ж<stream> Ꮡst, error err) => http2_package.closeStream⁔(Ꮡsc, Ꮡst, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error processSettings(this ж<serverConn> Ꮡsc, ж<SettingsFrame> Ꮡf) => http2_package.processSettings⁔(Ꮡsc, Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error processSetting(this ж<serverConn> Ꮡsc, Setting s) => http2_package.processSetting⁔(Ꮡsc, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error processSettingInitialWindowSize(this ж<serverConn> Ꮡsc, uint32 val) => http2_package.processSettingInitialWindowSize⁔(Ꮡsc, val);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error processData(this ж<serverConn> Ꮡsc, ж<DataFrame> Ꮡf) => http2_package.processData⁔(Ꮡsc, Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error processGoAway(this ж<serverConn> Ꮡsc, ж<GoAwayFrame> Ꮡf) => http2_package.processGoAway⁔(Ꮡsc, Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error processHeaders(this ж<serverConn> Ꮡsc, ж<MetaHeadersFrame> Ꮡf) => http2_package.processHeaders⁔(Ꮡsc, Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void upgradeRequest(this ж<serverConn> Ꮡsc, ж<Δhttp.Request> Ꮡreq) => http2_package.upgradeRequest⁔(Ꮡsc, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error checkPriority(this ж<serverConn> Ꮡsc, uint32 streamID, PriorityParam p) => http2_package.checkPriority⁔(Ꮡsc, streamID, p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error processPriority(this ж<serverConn> Ꮡsc, ж<PriorityFrame> Ꮡf) => http2_package.processPriority⁔(Ꮡsc, Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error processPriorityUpdate(this ж<serverConn> Ꮡsc, ж<PriorityUpdateFrame> Ꮡf) => http2_package.processPriorityUpdate⁔(Ꮡsc, Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<stream> newStream(this ж<serverConn> Ꮡsc, uint32 id, uint32 pusherID, streamState state, PriorityParam priority) => http2_package.newStream⁔(Ꮡsc, id, pusherID, state, priority);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<responseWriter>, ж<Δhttp.Request>, error) newWriterAndRequest(this ж<serverConn> Ꮡsc, ж<stream> Ꮡst, ж<MetaHeadersFrame> Ꮡf) => http2_package.newWriterAndRequest⁔(Ꮡsc, Ꮡst, Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<responseWriter>, ж<Δhttp.Request>, error) newWriterAndRequestNoBody(this ж<serverConn> Ꮡsc, ж<stream> Ꮡst, httpcommon.ServerRequestParam rp) => http2_package.newWriterAndRequestNoBody⁔(Ꮡsc, Ꮡst, rp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<responseWriter> newResponseWriter(this ж<serverConn> Ꮡsc, ж<stream> Ꮡst, ж<Δhttp.Request> Ꮡreq) => http2_package.newResponseWriter⁔(Ꮡsc, Ꮡst, Ꮡreq);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error scheduleHandler(this ж<serverConn> Ꮡsc, uint32 streamID, ж<responseWriter> Ꮡrw, ж<Δhttp.Request> Ꮡreq, Action<Δhttp.ResponseWriter, ж<Δhttp.Request>> handler) => http2_package.scheduleHandler⁔(Ꮡsc, streamID, Ꮡrw, Ꮡreq, handler);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void handlerDone(this ж<serverConn> Ꮡsc) => http2_package.handlerDone⁔(Ꮡsc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void runHandler(this ж<serverConn> Ꮡsc, ж<responseWriter> Ꮡrw, ж<Δhttp.Request> Ꮡreq, Action<Δhttp.ResponseWriter, ж<Δhttp.Request>> handler) => http2_package.runHandler⁔(Ꮡsc, Ꮡrw, Ꮡreq, handler);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error writeHeaders(this ref serverConn sc, ж<stream> Ꮡst, ж<writeResHeaders> ᏑheaderData) => http2_package.writeHeaders⁔(ref sc, Ꮡst, ᏑheaderData);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void write100ContinueHeaders(this ref serverConn sc, ж<stream> Ꮡst) => http2_package.write100ContinueHeaders⁔(ref sc, Ꮡst);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void noteBodyReadFromHandler(this ref serverConn sc, ж<stream> Ꮡst, nint n, error err) => http2_package.noteBodyReadFromHandler⁔(ref sc, Ꮡst, n, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void noteBodyRead(this ж<serverConn> Ꮡsc, ж<stream> Ꮡst, nint n) => http2_package.noteBodyRead⁔(Ꮡsc, Ꮡst, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void sendWindowUpdate32(this ж<serverConn> Ꮡsc, ж<stream> Ꮡst, int32 n) => http2_package.sendWindowUpdate32⁔(Ꮡsc, Ꮡst, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void sendWindowUpdate(this ж<serverConn> Ꮡsc, ж<stream> Ꮡst, nint n) => http2_package.sendWindowUpdate⁔(Ꮡsc, Ꮡst, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void startPush(this ж<serverConn> Ꮡsc, ж<startPushRequest> Ꮡmsg) => http2_package.startPush⁔(Ꮡsc, Ꮡmsg);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error countError(this ж<serverConn> Ꮡsc, @string name, error err) => http2_package.countError⁔(Ꮡsc, name, err);
}
partial class http2ᴛserverInternalState {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void registerConn(this ж<serverInternalState> Ꮡs, ж<serverConn> Ꮡsc) => http2_package.registerConn⁔(Ꮡs, Ꮡsc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void unregisterConn(this ж<serverInternalState> Ꮡs, ж<serverConn> Ꮡsc) => http2_package.unregisterConn⁔(Ꮡs, Ꮡsc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void startGracefulShutdown(this ж<serverInternalState> Ꮡs) => http2_package.startGracefulShutdown⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static channel<error> getErrChan(this ж<serverInternalState> Ꮡs) => http2_package.getErrChan⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void putErrChan(this ж<serverInternalState> Ꮡs, channel<error> ch) => http2_package.putErrChan⁔(Ꮡs, ch);
}
partial class http2ᴛsortPriorityNodeSiblingsRFC7540 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this sortPriorityNodeSiblingsRFC7540 z) => http2_package.Len⁔(z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this sortPriorityNodeSiblingsRFC7540 z, nint i, nint k) => http2_package.Swap⁔(z, i, k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this sortPriorityNodeSiblingsRFC7540 z, nint i, nint k) => http2_package.Less⁔(z, i, k);
}
partial class http2ᴛsorter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this ref sorter s) => http2_package.Len⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this ref sorter s, nint i, nint j) => http2_package.Swap⁔(ref s, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this ref sorter s, nint i, nint j) => http2_package.Less⁔(ref s, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<@string> Keys(this ж<sorter> Ꮡs, Δhttp.Header h) => http2_package.Keys⁔(Ꮡs, h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SortStrings(this ж<sorter> Ꮡs, slice<@string> ss) => http2_package.SortStrings⁔(Ꮡs, ss);
}
partial class http2ᴛstickyErrWriter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) Write(this stickyErrWriter sew, slice<byte> p) => http2_package.Write⁔(sew, p);
}
partial class http2ᴛstream {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isPushed(this ref stream st) => http2_package.isPushed⁔(ref st);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void endStream(this ж<stream> Ꮡst) => http2_package.endStream⁔(Ꮡst);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void copyTrailersToHandlerRequest(this ref stream st) => http2_package.copyTrailersToHandlerRequest⁔(ref st);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void onReadTimeout(this ref stream st) => http2_package.onReadTimeout⁔(ref st);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void onWriteTimeout(this ref stream st) => http2_package.onWriteTimeout⁔(ref st);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error processTrailerHeaders(this ж<stream> Ꮡst, ж<MetaHeadersFrame> Ꮡf) => http2_package.processTrailerHeaders⁔(Ꮡst, Ꮡf);
}
partial class http2ᴛstreamState {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this streamState st) => http2_package.String⁔(st);
}
partial class http2ᴛtransportResponseBody {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) Read(this transportResponseBody b, slice<byte> p) => http2_package.Read⁔(b, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Close(this transportResponseBody b) => http2_package.Close⁔(b);
}
partial class http2ᴛunencryptedTransport {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Δhttp.Response>, error) RoundTrip(this ж<unencryptedTransport> Ꮡt, ж<Δhttp.Request> Ꮡreq) => http2_package.RoundTrip⁔(Ꮡt, Ꮡreq);
}
partial class http2ᴛwrite100ContinueHeadersFrame {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error writeFrame(this write100ContinueHeadersFrame w, writeContext ctx) => http2_package.writeFrame⁔(w, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool staysWithinBuffer(this write100ContinueHeadersFrame w, nint max) => http2_package.staysWithinBuffer⁔(w, max);
}
partial class http2ᴛwriteData {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this ref writeData w) => http2_package.String⁔(ref w);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error writeFrame(this ref writeData w, writeContext ctx) => http2_package.writeFrame⁔(ref w, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool staysWithinBuffer(this ref writeData w, nint max) => http2_package.staysWithinBuffer⁔(ref w, max);
}
partial class http2ᴛwriteGoAway {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error writeFrame(this ref writeGoAway p, writeContext ctx) => http2_package.writeFrame⁔(ref p, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool staysWithinBuffer(this ref writeGoAway _, nint max) => http2_package.staysWithinBuffer⁔(ref _, max);
}
partial class http2ᴛwritePing {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error writeFrame(this writePing w, writeContext ctx) => http2_package.writeFrame⁔(w, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool staysWithinBuffer(this writePing w, nint max) => http2_package.staysWithinBuffer⁔(w, max);
}
partial class http2ᴛwritePingAck {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error writeFrame(this writePingAck w, writeContext ctx) => http2_package.writeFrame⁔(w, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool staysWithinBuffer(this writePingAck w, nint max) => http2_package.staysWithinBuffer⁔(w, max);
}
partial class http2ᴛwritePushPromise {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool staysWithinBuffer(this ref writePushPromise w, nint max) => http2_package.staysWithinBuffer⁔(ref w, max);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error writeFrame(this ж<writePushPromise> Ꮡw, writeContext ctx) => http2_package.writeFrame⁔(Ꮡw, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error writeHeaderBlock(this ref writePushPromise w, writeContext ctx, slice<byte> frag, bool firstFrag, bool lastFrag) => http2_package.writeHeaderBlock⁔(ref w, ctx, frag, firstFrag, lastFrag);
}
partial class http2ᴛwriteQueue {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool empty(this ref writeQueue q) => http2_package.empty⁔(ref q);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void push(this ref writeQueue q, FrameWriteRequest wr) => http2_package.push⁔(ref q, wr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static FrameWriteRequest shift(this ref writeQueue q) => http2_package.shift⁔(ref q);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<FrameWriteRequest> peek(this ref writeQueue q) => http2_package.peek⁔(ref q);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (FrameWriteRequest, bool) consume(this ref writeQueue q, int32 n) => http2_package.consume⁔(ref q, n);
}
partial class http2ᴛwriteQueuePool {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void put(this ref writeQueuePool p, ж<writeQueue> Ꮡq) => http2_package.put⁔(ref p, Ꮡq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<writeQueue> get(this ref writeQueuePool p) => http2_package.get⁔(ref p);
}
partial class http2ᴛwriteResHeaders {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool staysWithinBuffer(this ref writeResHeaders w, nint max) => http2_package.staysWithinBuffer⁔(ref w, max);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error writeFrame(this ж<writeResHeaders> Ꮡw, writeContext ctx) => http2_package.writeFrame⁔(Ꮡw, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error writeHeaderBlock(this ref writeResHeaders w, writeContext ctx, slice<byte> frag, bool firstFrag, bool lastFrag) => http2_package.writeHeaderBlock⁔(ref w, ctx, frag, firstFrag, lastFrag);
}
partial class http2ᴛwriteSettings {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool staysWithinBuffer(this writeSettings s, nint max) => http2_package.staysWithinBuffer⁔(s, max);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error writeFrame(this writeSettings s, writeContext ctx) => http2_package.writeFrame⁔(s, ctx);
}
partial class http2ᴛwriteSettingsAck {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error writeFrame(this writeSettingsAck _, writeContext ctx) => http2_package.writeFrame⁔(_, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool staysWithinBuffer(this writeSettingsAck _, nint max) => http2_package.staysWithinBuffer⁔(_, max);
}
partial class http2ᴛwriteWindowUpdate {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool staysWithinBuffer(this writeWindowUpdate wu, nint max) => http2_package.staysWithinBuffer⁔(wu, max);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error writeFrame(this writeWindowUpdate wu, writeContext ctx) => http2_package.writeFrame⁔(wu, ctx);
}
// </MethodForwarders>
