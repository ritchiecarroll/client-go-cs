/*
Copyright 2015 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.client_go.tools;

using context = context_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using net = net_package;
using http = global::go.net.http_package;
using sort = sort_package;
using strconv = strconv_package;
using strings = strings_package;
using sync = sync_package;
using time = time_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using httpstream = global::go.k8s.io.apimachinery.pkg.util.httpstream_package;
using runtime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using wait = global::go.k8s.io.apimachinery.pkg.util.wait_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using streamhttp = global::go.k8s.io.streaming.pkg.httpstream_package;
using netutils = global::go.k8s.io.utils.net_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.streaming.pkg;
using global::go.net;
using logr = github.com.go_logr.logr_package;
using ꓸꓸꓸhttpstreamꓸStream = variadic<global::go.k8s.io.apimachinery.pkg.util.httpstream_package.Stream>;
using ꓸꓸꓸstring = variadic<@string>;

partial class portforward_package {

public static readonly @string PortForwardProtocolV1Name = "portforward.k8s.io"u8;

public static error ErrLostConnectionToPod = errors.New("lost connection to pod");
internal static @string networkClosedError = "use of closed network connection";

partial struct PortForwarder {
    internal slice<listenAddress> addresses;
    internal slice<ForwardedPort> ports;
    internal /*<-*/channel<EmptyStruct> stopChan = /*<-*/channel<EmptyStruct>.RecvOnly;
    internal logr.Logger logger;
    internal httpstream.Dialer dialer;
    internal httpstream.Connection streamConn;
    internal slice<io.Closer> listeners;
    public channel<EmptyStruct> Ready;
    internal sync.Mutex requestIDLock;
    internal nint requestID;
    internal io.Writer @out;
    internal io.Writer errOut;
}

partial struct ForwardedPort {
    public uint16 Local;
    public uint16 Remote;
}

internal static (slice<ForwardedPort>, error) parsePorts(slice<@string> ports) {
    slice<ForwardedPort> forwards = default;
    foreach (var (_, portString) in range(ports)) {
        var parts = strings.Split(portString, ":");
        @string localString = default, remoteString = default;
        if (len(parts) == 1) {
            localString = parts[0];
            remoteString = parts[0];
        } else if (len(parts) == 2) {
            localString = parts[0];
            if (localString == ""u8) {
                localString = "0";
            }
            remoteString = parts[1];
        } else {
            return (default, fmt.Errorf("invalid port format '%s'"u8, portString));
        }

        var (localPort, err) = strconv.ParseUint(localString, 10, 16);
        if (err != nil) {
            return (default, fmt.Errorf("error parsing local port '%s': %s"u8, localString, err));
        }

        (var remotePort, err) = strconv.ParseUint(remoteString, 10, 16);
        if (err != nil) {
            return (default, fmt.Errorf("error parsing remote port '%s': %s"u8, remoteString, err));
        }
        if (remotePort == 0) {
            return (default, fmt.Errorf("remote port must be > 0"u8));
        }

        forwards = append(forwards, new ForwardedPort((uint16)localPort, (uint16)remotePort));
    }

    return (forwards, default);
}

partial struct listenAddress {
    internal @string address;
    internal @string protocol;
    internal @string failureMode;
}

internal static (slice<listenAddress>, error) parseAddresses(slice<@string> addressesToParse) {
    slice<listenAddress> addresses = default;
    var parsed = new map<@string, listenAddress>();
    foreach (var (_, address) in range(addressesToParse)) {
        if (address == "localhost"u8) {
            if (parsed["127.0.0.1", ꟷ] is not (_, true)) {
                var ip = new listenAddress(address: "127.0.0.1", protocol: "tcp4", failureMode: "all");
                parsed[ip.address] = ip;
            }
            if (parsed["::1", ꟷ] is not (_, true)) {
                var ip = new listenAddress(address: "::1", protocol: "tcp6", failureMode: "all");
                parsed[ip.address] = ip;
            }
        } else if (netutils.ParseIPSloppy(address).To4() != nil) {
            parsed[address] = new listenAddress(address: address, protocol: "tcp4", failureMode: "any");
        } else if (netutils.ParseIPSloppy(address) != nil) {
            parsed[address] = new listenAddress(address: address, protocol: "tcp6", failureMode: "any");
        } else {
            return (default, fmt.Errorf("%s is not a valid IP"u8, address));
        }
    }
    addresses = new slice<listenAddress>(len(parsed));
    nint id = 0;
    foreach (var (_, v) in parsed) {
        addresses[id] = v;
        id++;
    }
    var addressesʗ1 = addresses;
    sort.Slice(addresses, [GoFunc("parseAddresses.func1")] (nint i, nint j) => addressesʗ1[i].address < addressesʗ1[j].address);

    return (addresses, default);
}

public static partial (ж<PortForwarder>, error) New(httpstream.Dialer dialer, slice<@string> ports, /*<-*/channel<EmptyStruct> stopChan, channel<EmptyStruct> readyChan, io.Writer @out, io.Writer errOut) {
    return NewOnAddresses(dialer, ["localhost"], ports, stopChan, readyChan, @out, errOut);
}

public static partial (ж<PortForwarder>, error) NewForStreaming(streamhttp.Dialer dialer, slice<@string> ports, /*<-*/channel<EmptyStruct> stopChan, channel<EmptyStruct> readyChan, io.Writer @out, io.Writer errOut) {
    return NewOnAddressesForStreaming(dialer, ["localhost"], ports, stopChan, readyChan, @out, errOut);
}

public static partial (ж<PortForwarder>, error) NewOnAddresses(httpstream.Dialer dialer, slice<@string> addresses, slice<@string> ports, /*<-*/channel<EmptyStruct> stopChan, channel<EmptyStruct> readyChan, io.Writer @out, io.Writer errOut) {
    return NewOnAddressesWithContext(wait.ContextForChannel(stopChan), dialer, addresses, ports, readyChan, @out, errOut);
}

public static partial (ж<PortForwarder>, error) NewOnAddressesWithContext(context.Context ctx, httpstream.Dialer dialer, slice<@string> addresses, slice<@string> ports, channel<EmptyStruct> readyChan, io.Writer @out, io.Writer errOut) {
    if (len(addresses) == 0) {
        return (default, errors.New("you must specify at least 1 address"));
    }
    var (parsedAddresses, err) = parseAddresses(addresses);
    if (err != nil) {
        return (default, err);
    }
    if (len(ports) == 0) {
        return (default, errors.New("you must specify at least 1 port"));
    }
    (var parsedPorts, err) = parsePorts(ports);
    if (err != nil) {
        return (default, err);
    }
    return (Ꮡ(new PortForwarder(
        logger: klog.FromContext(ctx),
        dialer: dialer,
        addresses: parsedAddresses,
        ports: parsedPorts,
        stopChan: ctx.Done(),
        Ready: readyChan,
        @out: @out,
        errOut: errOut
    )), default);
}

public static partial (ж<PortForwarder>, error) NewOnAddressesForStreaming(streamhttp.Dialer dialer, slice<@string> addresses, slice<@string> ports, /*<-*/channel<EmptyStruct> stopChan, channel<EmptyStruct> readyChan, io.Writer @out, io.Writer errOut) {
    return NewOnAddressesForStreamingWithContext(wait.ContextForChannel(stopChan), dialer, addresses, ports, readyChan, @out, errOut);
}

public static partial (ж<PortForwarder>, error) NewOnAddressesForStreamingWithContext(context.Context ctx, streamhttp.Dialer dialer, slice<@string> addresses, slice<@string> ports, channel<EmptyStruct> readyChan, io.Writer @out, io.Writer errOut) {
    return NewOnAddressesWithContext(ctx, new compatDialerAdapterжDialer(Ꮡ(new compatDialerAdapter(logger: klog.FromContext(ctx), @delegate: dialer))), addresses, ports, readyChan, @out, errOut);
}

partial struct compatDialerAdapter {
    internal logr.Logger logger;
    internal streamhttp.Dialer @delegate;
}

internal static partial (httpstream.Connection, @string, error) Dial⁔(/*this*/ ref compatDialerAdapter d, params ꓸꓸꓸstring protocolsʗp) {
    var protocols = protocolsʗp;

    var (conn, protocol, err) = d.@delegate.Dial(protocols.ꓸꓸꓸ);
    if (err != nil) {
        return (default, "", err);
    }
    return (new compatConnectionAdapterжConnection(Ꮡ(new compatConnectionAdapter(logger: d.logger, @delegate: conn))), protocol, default);
}

partial struct compatConnectionAdapter {
    internal logr.Logger logger;
    internal streamhttp.Connection @delegate;
}

internal static partial (httpstream.Stream, error) CreateStream⁔(/*this*/ ref compatConnectionAdapter c, http.Header headers) {
    var (stream, err) = c.@delegate.CreateStream(headers);
    if (err != nil) {
        return (default, err);
    }
    return (new compatStreamAdapterжStream(Ꮡ(new compatStreamAdapter(@delegate: stream))), default);
}

internal static partial error Close⁔(/*this*/ ref compatConnectionAdapter c) {
    return c.@delegate.Close();
}

internal static partial /*<-*/channel<bool> CloseChan⁔(/*this*/ ref compatConnectionAdapter c) {
    return c.@delegate.CloseChan();
}

internal static partial void SetIdleTimeout⁔(/*this*/ ref compatConnectionAdapter c, time.Duration timeout) {
    c.@delegate.SetIdleTimeout(timeout);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object streamTypeˢ = (@string)"streamType"u8;

internal static void RemoveStreams⁔(/*this*/ ref compatConnectionAdapter c, params ꓸꓸꓸhttpstreamꓸStream streamsʗp) {
    var streams = streamsʗp.sslice();

    var streamingStreams = new slice<streamhttp.Stream>(0, len(streams));
    foreach (var (_, stream) in range(streams)) {
        if (stream == nil) {
            continue;
        }
        {
            var (s, ok) = stream._<ж<compatStreamAdapter>>(ᐧ); if (ok) {
                streamingStreams = append(streamingStreams, s.@delegate);
                continue;
            }
        }
        {
            var (s, ok) = stream._<streamhttp.Stream>(ᐧ); if (ok) {
                streamingStreams = append(streamingStreams, s);
                continue;
            }
        }
        c.logger.V(5).Info("dropping unadaptable stream in portforward RemoveStreams", streamTypeˢ, fmt.Sprintf("%T"u8, stream));
    }
    c.@delegate.RemoveStreams(streamingStreams.ꓸꓸꓸ);
}

partial struct compatStreamAdapter {
    internal streamhttp.Stream @delegate;
}

internal static partial (nint, error) Read⁔(/*this*/ ref compatStreamAdapter s, slice<byte> p) {
    return s.@delegate.Read(p);
}

internal static partial (nint, error) Write⁔(/*this*/ ref compatStreamAdapter s, slice<byte> p) {
    return s.@delegate.Write(p);
}

internal static partial error Close⁔(/*this*/ ref compatStreamAdapter s) {
    return s.@delegate.Close();
}

internal static partial error Reset⁔(/*this*/ ref compatStreamAdapter s) {
    return s.@delegate.Reset();
}

internal static partial http.Header Headers⁔(/*this*/ ref compatStreamAdapter s) {
    return s.@delegate.Headers();
}

internal static partial uint32 Identifier⁔(/*this*/ ref compatStreamAdapter s) {
    return s.@delegate.Identifier();
}

internal static error ForwardPorts⁔(/*this*/ ж<PortForwarder> Ꮡpf) { GoFrame ᒐ = default; try {
    ref var pf = ref Ꮡpf.DerefOrNull();

    defer(Ꮡpf.Close, ref ᒐ);

    error err = default;
    @string protocol = default;
    (pf.streamConn, protocol, err) = pf.dialer.Dial(PortForwardProtocolV1Name);
    if (err != nil) {
        return fmt.Errorf("error upgrading connection: %s"u8, err);
    }
    deferᶠ(Ꮡpf.Value.streamConn.Close, ref ᒐ);
    if (protocol != PortForwardProtocolV1Name) {
        return fmt.Errorf("unable to negotiate protocol: client supports %q, server returned %q"u8, PortForwardProtocolV1Name, protocol);
    }

    return Ꮡpf.forward();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error forward⁔(/*this*/ ж<PortForwarder> Ꮡpf) {
    ref var pf = ref Ꮡpf.DerefOrNull();

    error err = default;

    var listenSuccess = false;
    foreach (var i in range(len(pf.ports))) {
        var port = Ꮡ(pf.ports, i);
        err = Ꮡpf.listenOnPort(port);
        switch (ᐧ) {
        case {} when err == nil: {
            listenSuccess = true;
            break;
        }
        default: {
            if (pf.errOut != nil) {
                fmt.Fprintf(pf.errOut, "Unable to listen on port %d: %v\n"u8, port.Local, err);
            }
            break;
        }}

    }

    if (!listenSuccess) {
        return fmt.Errorf("unable to listen on any of the requested ports: %v"u8, pf.ports);
    }

    if (pf.Ready != nil) {
        close(pf.Ready);
    }

    var selᴛ1 = pf.stopChan;
    var selᴛ2 = pf.streamConn.CloseChan();
    switch (select(ᐸꟷ(selᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ2, ꓸꓸꓸ))) {
    case 0 when selᴛ1.ꟷᐳ(out _): {
        break;
    }
    case 1 when selᴛ2.ꟷᐳ(out _): {
        return ErrLostConnectionToPod;
    }}

    return default;
}

internal static error listenOnPort⁔(/*this*/ ж<PortForwarder> Ꮡpf, ж<ForwardedPort> port) {
    ref var pf = ref Ꮡpf.DerefOrNull();

    slice<error> errors = default;
    var failCounters = new map<@string, nint>(2);
    var successCounters = new map<@string, nint>(2);
    foreach (var (_, addr) in range(pf.addresses)) {
        var err = Ꮡpf.listenOnPortAndAddress(port, addr.protocol, addr.address);
        if (err != nil) {
            errors = append(errors, err);
            failCounters[addr.failureMode]++;
        } else {
            successCounters[addr.failureMode]++;
        }
    }
    if (successCounters["all"] == 0 && failCounters["all"] > 0) {
        return fmt.Errorf("%s: %v"u8, "Listeners failed to create with the following errors", errors);
    }
    if (failCounters["any"] > 0) {
        return fmt.Errorf("%s: %v"u8, "Listeners failed to create with the following errors", errors);
    }
    return default;
}

internal static partial error listenOnPortAndAddress⁔(/*this*/ ж<PortForwarder> Ꮡpf, ж<ForwardedPort> port, @string protocol, @string address) {
    ref var pf = ref Ꮡpf.DerefOrNull();

    var (listener, err) = pf.getListener(protocol, address, port);
    if (err != nil) {
        return err;
    }
    pf.listeners = append(pf.listeners, (io.Closer)(net_ListenerᴠCloser.ᐧFrom(listener)));
    goǃ(Ꮡpf.waitForConnection, listener, port.Value);
    return default;
}

internal static partial (net.Listener, error) getListener⁔(/*this*/ ref PortForwarder pf, @string protocol, @string hostname, ж<ForwardedPort> Ꮡport) {
    ref var port = ref Ꮡport.DerefOrNull();

    var (listener, err) = net.Listen(protocol, net.JoinHostPort(hostname, strconv.Itoa((nint)port.Local)));
    if (err != nil) {
        return (default, fmt.Errorf("unable to create listener: Error %s"u8, err));
    }
    @string listenerAddress = listener.Addr().String();
    var (host, localPort, _) = net.SplitHostPort(listenerAddress);
    (var localPortUInt, err) = strconv.ParseUint(localPort, 10, 16);

    if (err != nil) {
        fmt.Fprintf(pf.@out, "Failed to forward from %s:%d -> %d\n"u8, hostname, localPortUInt, port.Remote);
        return (default, fmt.Errorf("error parsing local port: %s from %s (%s)"u8, err, listenerAddress, host));
    }
    port.Local = (uint16)localPortUInt;
    if (pf.@out != nil) {
        var evalᴛ1 = strconv.Itoa((nint)localPortUInt);
        var evalᴛ2 = net.JoinHostPort(hostname, evalᴛ1);
        fmt.Fprintf(pf.@out, "Forwarding from %s -> %d\n"u8, evalᴛ2, port.Remote);
    }

    return (listener, default);
}

internal static partial void waitForConnection⁔(/*this*/ ж<PortForwarder> Ꮡpf, net.Listener listener, ForwardedPort port) {
    ref var pf = ref Ꮡpf.DerefOrNull();

    for (;;) {
        var selᴛ3 = pf.streamConn.CloseChan();
        switch (builtin.trySelect(ᐸꟷ(selᴛ3, ꓸꓸꓸ))) {
        case 0 when selᴛ3.ꟷᐳ(out _): {
            return;
        }
        default: {
            var (conn, err) = listener.Accept();
            if (err != nil) {
                if (!strings.Contains(strings.ToLower(err.Error()), networkClosedError)) {
                    runtime.HandleErrorWithLogger(pf.logger, err, "Error accepting connection", "localPort", port.Local);
                }
                return;
            }
            goǃ(Ꮡpf.handleConnection, conn, port);
            break;
        }}
    }
}

internal static nint nextRequestID⁔(/*this*/ ж<PortForwarder> Ꮡpf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var pf = ref Ꮡpf.DerefOrNull();

    pf.requestIDLock.Lock();
    /* defer pf.requestIDLock.Unlock() */ ᒐd1 = true;
    nint id = pf.requestID;
    pf.requestID++;
    return id;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡpf.DerefOrNull().requestIDLock.Unlock(); ᒐ.Run(); } }

internal partial struct handleConnection_readAllResult /*dyn*/ {
    internal slice<byte> message;
    internal error err;
}

internal static partial void handleConnection⁔(/*this*/ ж<PortForwarder> Ꮡpf, net.Conn conn, ForwardedPort port) { GoFrame ᒐ = default; try {
    ref var pf = ref Ꮡpf.DerefOrNull();

    deferᶠ(conn.Close, ref ᒐ);

    if (pf.@out != nil) {
        fmt.Fprintf(pf.@out, "Handling connection for %d\n"u8, port.Local);
    }

    nint requestID = Ꮡpf.nextRequestID();

    var headers = new http.Header(new map<@string, slice<@string>>{});
    headers.Set(v1.StreamType, v1.StreamTypeError);
    headers.Set(v1.PortHeader, fmt.Sprintf("%d"u8, port.Remote));
    headers.Set(v1.PortForwardRequestIDHeader, strconv.Itoa(requestID));
    var (errorStream, err) = pf.streamConn.CreateStream(headers);
    if (err != nil) {
        runtime.HandleErrorWithLogger(pf.logger, err, "Error creating error stream", "localPort", port.Local, "remotePort", port.Remote);
        return;
    }
    errorStream.Close();
    defer((ᴛ0, ᴛ1) => ᴛ0.RemoveStreams(ᴛ1), builtin.nonnil(Ꮡpf.Value.streamConn), errorStream, ref ᒐ);
    var errorChan = new channel<handleConnection_readAllResult>(0);
    var errorChanʗ1 = errorChan;
    var errorStreamʗ1 = errorStream;
    goǃ([GoFunc("(*PortForwarder).handleConnection.func1")] () => {
        var (message, errΔ1) = io.ReadAll(errorStreamʗ1);
        errorChanʗ1.ᐸꟷ(new handleConnection_readAllResult(
            message: message,
            err: errΔ1
        ));
        close(errorChanʗ1);
    });

    headers.Set(v1.StreamType, v1.StreamTypeData);
    (var dataStream, err) = pf.streamConn.CreateStream(headers);
    if (err != nil) {
        runtime.HandleErrorWithLogger(pf.logger, err, "Error creating forwarding stream", "localPort", port.Local, "remotePort", port.Remote);
        return;
    }
    defer((ᴛ0, ᴛ1) => ᴛ0.RemoveStreams(ᴛ1), builtin.nonnil(Ꮡpf.Value.streamConn), dataStream, ref ᒐ);

    var localError = new channel<EmptyStruct>(0);
    var remoteDone = new channel<EmptyStruct>(0);

    var dataStreamʗ1 = dataStream;
    var portʗ1 = port;
    var remoteDoneʗ1 = remoteDone;
    goǃ([GoFunc("(*PortForwarder).handleConnection.func2")] () => {
        var (_, errΔ2) = io.Copy(net_ConnᴠWriter.ᐧFrom(conn), dataStreamʗ1); if (errΔ2 != nil && !strings.Contains(strings.ToLower(errΔ2.Error()), networkClosedError)) {
            runtime.HandleErrorWithLogger(Ꮡpf.Value.logger, errΔ2, "Error copying from remote stream to local connection", "localPort", portʗ1.Local, "remotePort", portʗ1.Remote);
        }

        close(remoteDoneʗ1);
    });

    var dataStreamʗ2 = dataStream;
    var localErrorʗ1 = localError;
    var portʗ2 = port;
    goǃ([GoFunc("(*PortForwarder).handleConnection.func3")] () => { GoFrame ᒐ = default; try {
        deferᶠ(dataStreamʗ2.Close, ref ᒐ);

        var (_, errΔ3) = io.Copy(dataStreamʗ2, net_ConnᴠReader.ᐧFrom(conn)); if (errΔ3 != nil && !strings.Contains(strings.ToLower(errΔ3.Error()), networkClosedError)) {
            runtime.HandleErrorWithLogger(Ꮡpf.Value.logger, errΔ3, "Error copying from local connection to remote stream", "localPort", portʗ2.Local, "remotePort", portʗ2.Remote);
            close(localErrorʗ1);
        }
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });

    var remoteDoneᴛ1 = remoteDone;
    var localErrorᴛ1 = localError;
    switch (select(ᐸꟷ(remoteDoneᴛ1, ꓸꓸꓸ), ᐸꟷ(localErrorᴛ1, ꓸꓸꓸ))) {
    case 0 when remoteDoneᴛ1.ꟷᐳ(out _): {
        break;
    }
    case 1 when localErrorᴛ1.ꟷᐳ(out _): {
        break;
    }}

    _ = dataStream.Reset();

    var errResult = ᐸꟷ(errorChan);
    switch (ᐧ) {
    case {} when errResult.err != nil: {
        runtime.HandleErrorWithLogger(pf.logger, errResult.err, "Error reading from error stream", "localPort", port.Local, "remotePort", port.Remote);
        pf.streamConn.Close();
        break;
    }
    case {} when len(errResult.message) is > 0: {
        var evalᴛ1 = errors.New((@string)errResult.message);
        runtime.HandleErrorWithLogger(pf.logger, evalᴛ1, "An error occurred forwarding", "localPort", port.Local, "remotePort", port.Remote);
        pf.streamConn.Close();
        break;
    }}

} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void Close⁔(/*this*/ ref PortForwarder pf) {
    foreach (var (_, l) in range(pf.listeners)) {
        var err = l.Close(); if (err != nil) {
            runtime.HandleErrorWithLogger(pf.logger, err, "Error closing listener");
        }
    }
}

internal static (slice<ForwardedPort>, error) GetPorts⁔(/*this*/ ref PortForwarder pf) {
    if (pf.Ready == nil) {
        return (default, fmt.Errorf("no Ready channel provided"u8));
    }
    var selᴛ6 = pf.Ready;
    switch (builtin.trySelect(ᐸꟷ(selᴛ6, ꓸꓸꓸ))) {
    case 0 when selᴛ6.ꟷᐳ(out _): {
        return (pf.ports, default);
    }
    default: {
        return (default, fmt.Errorf("listeners not ready"u8));
    }}
}

} // end portforward_package
